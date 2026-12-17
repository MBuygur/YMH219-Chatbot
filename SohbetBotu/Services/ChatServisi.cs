using System.Net;
using System.Text;
using System.Text.Json;
using SohbetBotu.Models;

namespace SohbetBotu.Services;

/// <summary>
/// Yerel Ollama sunucusunun /api/chat uç noktasıyla konuşan sohbet servisi.
/// Konuşma geçmişini kendisi tutar ve her istekte tüm geçmişi gönderir; böylece model
/// önceki mesajların bağlamını korur. API anahtarı gerekmez.
/// </summary>
public class ChatServisi : ISohbetServisi, IDisposable
{
    public const string VarsayilanAdres = "http://localhost:11434/";
    public const string VarsayilanModel = "gemma3:4b";
    public const int AzamiKarakter = 4000;

    private readonly HttpClient _http;
    private readonly List<Mesaj> _gecmis = new();

    // Ollama'nın beklediği istek gövdesi. Yalnızca role ve content gönderilir.
    private record IstekMesaji(string role, string content);
    private record ChatIstegi(string model, List<IstekMesaji> messages, bool stream);

    public string Adres { get; }
    public string Model { get; set; }
    public string? SistemTalimati { get; set; }
    public IReadOnlyList<Mesaj> Gecmis => _gecmis;

    public ChatServisi(string? adres = null, string model = VarsayilanModel)
    {
        Adres = string.IsNullOrWhiteSpace(adres) ? VarsayilanAdres : adres.TrimEnd('/') + "/";
        Model = model;
        _http = new HttpClient
        {
            BaseAddress = new Uri(Adres),
            // Model ilk istekte belleğe yüklenirken yanıt uzun sürebilir
            Timeout = TimeSpan.FromMinutes(3),
        };
    }

    public async Task<Mesaj> GonderAsync(string metin, CancellationToken iptal = default)
    {
        metin = (metin ?? "").Trim();
        if (metin.Length == 0)
            throw new ChatHatasi("Lütfen bir mesaj yazın.");
        if (metin.Length > AzamiKarakter)
            throw new ChatHatasi($"Mesaj en fazla {AzamiKarakter} karakter olabilir (şu an {metin.Length}).");
        if (string.IsNullOrWhiteSpace(Model))
            throw new ChatHatasi("Lütfen bir model seçin.");

        Mesaj kullaniciMesaji = Mesaj.Kullanici(metin);
        _gecmis.Add(kullaniciMesaji);
        try
        {
            string yanit = await IstekGonderAsync(iptal);
            Mesaj botMesaji = Mesaj.Bot(yanit);
            _gecmis.Add(botMesaji);
            return botMesaji;
        }
        catch
        {
            // Yanıt alınamadıysa soruyu geçmişten çıkar; bağlam tutarlı kalsın, kullanıcı tekrar sorabilsin
            _gecmis.Remove(kullaniciMesaji);
            throw;
        }
    }

    private async Task<string> IstekGonderAsync(CancellationToken iptal)
    {
        var mesajlar = new List<IstekMesaji>();
        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            mesajlar.Add(new IstekMesaji(Mesaj.SistemRolu, SistemTalimati));
        foreach (Mesaj m in _gecmis)
            mesajlar.Add(new IstekMesaji(m.Rol, m.Icerik));

        string govde = JsonSerializer.Serialize(new ChatIstegi(Model, mesajlar, stream: false));
        using var icerik = new StringContent(govde, Encoding.UTF8, "application/json");

        string cevapMetni;
        HttpStatusCode durum;
        try
        {
            using HttpResponseMessage cevap = await _http.PostAsync("api/chat", icerik, iptal);
            durum = cevap.StatusCode;
            cevapMetni = await cevap.Content.ReadAsStringAsync(iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new ChatHatasi(
                $"Sohbet servisine ulaşılamadı ({Adres}). Ollama'nın kurulu ve çalışır durumda olduğundan " +
                "emin olup tekrar deneyin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new ChatHatasi("Model zamanında yanıt vermedi (zaman aşımı). Daha kısa bir mesajla tekrar deneyin.", ex);
        }

        if (durum != HttpStatusCode.OK)
            throw DurumHatasi(durum, HataMetniniOku(cevapMetni));

        return CevabiCozumle(cevapMetni);
    }

    private ChatHatasi DurumHatasi(HttpStatusCode durum, string? detay)
    {
        if (durum == HttpStatusCode.NotFound && detay != null && detay.Contains("not found", StringComparison.OrdinalIgnoreCase))
            return new ChatHatasi($"'{Model}' modeli bulunamadı. Komut satırında \"ollama pull {Model}\" ile indirip tekrar deneyin.");
        return new ChatHatasi($"Sohbet servisi hata döndürdü (HTTP {(int)durum}). {detay}".TrimEnd());
    }

    // Ollama hata durumunda {"error":"..."} döndürür
    private static string? HataMetniniOku(string json)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            return belge.RootElement.TryGetProperty("error", out JsonElement hata) ? hata.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string CevabiCozumle(string json)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;
            if (kok.TryGetProperty("error", out JsonElement hata))
                throw new ChatHatasi($"Sohbet servisi hata döndürdü: {hata.GetString()}");

            string yanit = kok.GetProperty("message").GetProperty("content").GetString() ?? "";
            if (string.IsNullOrWhiteSpace(yanit))
                throw new ChatHatasi("Model boş bir yanıt döndürdü. Lütfen tekrar deneyin.");
            return yanit.Trim();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ChatHatasi("Servisten beklenmeyen bir cevap geldi; yanıt okunamadı.", ex);
        }
    }

    public async Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default)
    {
        try
        {
            string json = await _http.GetStringAsync("api/tags", iptal);
            using JsonDocument belge = JsonDocument.Parse(json);
            var adlar = new List<string>();
            foreach (JsonElement model in belge.RootElement.GetProperty("models").EnumerateArray())
            {
                string? ad = model.GetProperty("name").GetString();
                if (!string.IsNullOrEmpty(ad))
                    adlar.Add(ad);
            }
            adlar.Sort(StringComparer.OrdinalIgnoreCase);
            return adlar;
        }
        catch (HttpRequestException ex)
        {
            throw new ChatHatasi($"Sohbet servisine ulaşılamadı ({Adres}); model listesi alınamadı.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new ChatHatasi("Model listesi zamanında alınamadı (zaman aşımı).", ex);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ChatHatasi("Model listesi okunamadı; servisten beklenmeyen bir cevap geldi.", ex);
        }
    }

    public void GecmisiTemizle() => _gecmis.Clear();

    public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
    {
        _gecmis.Clear();
        // Sistem mesajları ayrı tutulur (SistemTalimati); geçmişe yalnızca kullanıcı/bot mesajları alınır
        _gecmis.AddRange(mesajlar.Where(m => m.Rol is Mesaj.KullaniciRolu or Mesaj.BotRolu));
    }

    public void Dispose() => _http.Dispose();
}
