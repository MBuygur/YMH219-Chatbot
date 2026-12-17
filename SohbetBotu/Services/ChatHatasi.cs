namespace SohbetBotu.Services;

/// <summary>
/// Kullanıcıya doğrudan gösterilebilecek, anlaşılır mesaj taşıyan hata.
/// Servis teknik hataları (HttpRequestException, JsonException...) bu türe çevirir.
/// </summary>
public class ChatHatasi : Exception
{
    public ChatHatasi(string mesaj) : base(mesaj) { }

    public ChatHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
