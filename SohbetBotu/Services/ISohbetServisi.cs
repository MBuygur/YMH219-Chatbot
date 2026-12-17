using SohbetBotu.Models;

namespace SohbetBotu.Services;

/// <summary>
/// Sohbet mantığının arayüzü. Form yalnızca bu arayüzü bilir; hangi LLM servisinin
/// (yerel Ollama, bulut API...) kullanıldığı servis sınıfının içinde kalır.
/// </summary>
public interface ISohbetServisi
{
    /// <summary>Kullanılacak model adı (ör. gemma3:4b).</summary>
    string Model { get; set; }

    /// <summary>Bota verilen sistem talimatı (rol). Boş olabilir.</summary>
    string? SistemTalimati { get; set; }

    /// <summary>Kullanıcı ve bot mesajlarından oluşan konuşma geçmişi (bağlam).</summary>
    IReadOnlyList<Mesaj> Gecmis { get; }

    /// <summary>Mesajı geçmişe ekler, tüm geçmişle birlikte modele gönderir ve botun yanıtını döndürür.</summary>
    Task<Mesaj> GonderAsync(string metin, CancellationToken iptal = default);

    /// <summary>Serviste yüklü modellerin adlarını döndürür.</summary>
    Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default);

    void GecmisiTemizle();

    void GecmisiYukle(IEnumerable<Mesaj> mesajlar);
}
