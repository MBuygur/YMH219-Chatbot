using System.Text.Json.Serialization;

namespace SohbetBotu.Models;

/// <summary>
/// Sohbetteki tek bir mesaj. Rol değerleri Ollama /api/chat biçimiyle aynıdır:
/// "system" (talimat), "user" (kullanıcı), "assistant" (bot).
/// </summary>
public class Mesaj
{
    public const string SistemRolu = "system";
    public const string KullaniciRolu = "user";
    public const string BotRolu = "assistant";

    [JsonPropertyName("role")]
    public string Rol { get; set; } = KullaniciRolu;

    [JsonPropertyName("content")]
    public string Icerik { get; set; } = "";

    // Yalnızca geçmiş dosyasında tutulur; API'ye gönderilmez (bkz. ChatServisi)
    [JsonPropertyName("tarih")]
    public DateTime Tarih { get; set; } = DateTime.Now;

    public Mesaj() { }

    public Mesaj(string rol, string icerik)
    {
        if (rol != SistemRolu && rol != KullaniciRolu && rol != BotRolu)
            throw new ArgumentException($"Geçersiz rol: {rol}", nameof(rol));
        Rol = rol;
        Icerik = icerik;
    }

    public static Mesaj Kullanici(string icerik) => new(KullaniciRolu, icerik);
    public static Mesaj Bot(string icerik) => new(BotRolu, icerik);
    public static Mesaj Sistem(string icerik) => new(SistemRolu, icerik);

    public override string ToString() => $"[{Rol}] {Icerik}";
}
