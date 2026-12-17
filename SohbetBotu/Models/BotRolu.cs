namespace SohbetBotu.Models;

/// <summary>
/// Bota verilecek hazır bir sistem talimatı (rol). Arayüzdeki "Bot rolü" listesinde görünür.
/// </summary>
public class BotRolu
{
    public string Ad { get; }
    public string Talimat { get; }

    public BotRolu(string ad, string talimat)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Rol adı boş olamaz.", nameof(ad));
        Ad = ad;
        Talimat = talimat;
    }

    public override string ToString() => Ad;

    public static IReadOnlyList<BotRolu> Hazirlar { get; } = new List<BotRolu>
    {
        new("Genel asistan",
            "Sen yardımsever bir sohbet asistanısın. Kullanıcı hangi dilde yazarsa o dilde, açık ve kısa yanıt ver."),
        new("NTP ders asistanı",
            "Sen Nesne Tabanlı Programlama (C#, .NET) dersi için bir ders asistanısın. Türkçe yanıt ver. " +
            "Kavramları öğrenci seviyesinde açıkla, gerektiğinde kısa C# kod örnekleri ver. " +
            "Ödevin tamamını yazmak yerine öğrencinin kendi çözümüne ulaşmasına yardım et."),
        new("İngilizce pratik",
            "Sen bir İngilizce konuşma partnerisin. Kullanıcıyla basit İngilizce sohbet et; " +
            "kullanıcının cümlesinde hata varsa yanıtının sonunda Türkçe olarak kısaca düzelt."),
        new("Kısa yanıt",
            "Yanıtlarını en fazla iki cümle ile, kullanıcının dilinde ver."),
    };
}
