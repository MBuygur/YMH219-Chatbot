using System.Text.Encodings.Web;
using System.Text.Json;
using SohbetBotu.Models;

namespace SohbetBotu.Services;

/// <summary>Dosyaya kaydedilen sohbetin içeriği.</summary>
public class SohbetKaydi
{
    public string Model { get; set; } = "";
    public string? RolAdi { get; set; }
    public string? SistemTalimati { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public List<Mesaj> Mesajlar { get; set; } = new();
}

/// <summary>
/// Sohbeti JSON dosyasına kaydeder ve dosyadan okur.
/// </summary>
public static class SohbetDosyasi
{
    // Türkçe karakterler dosyada okunabilir kalsın
    private static readonly JsonSerializerOptions Ayarlar = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static async Task KaydetAsync(string yol, SohbetKaydi kayit)
    {
        try
        {
            string json = JsonSerializer.Serialize(kayit, Ayarlar);
            await File.WriteAllTextAsync(yol, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ChatHatasi($"Sohbet kaydedilemedi: {ex.Message}", ex);
        }
    }

    public static async Task<SohbetKaydi> YukleAsync(string yol)
    {
        try
        {
            string json = await File.ReadAllTextAsync(yol);
            SohbetKaydi? kayit = JsonSerializer.Deserialize<SohbetKaydi>(json, Ayarlar);
            if (kayit?.Mesajlar == null)
                throw new ChatHatasi("Dosya bir sohbet kaydı içermiyor.");
            return kayit;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ChatHatasi($"Sohbet dosyası okunamadı: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new ChatHatasi("Dosya geçerli bir sohbet kaydı değil (JSON biçimi hatalı).", ex);
        }
    }
}
