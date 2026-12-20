# YMH219-Chatbot — LLM ile Sohbet Botu

Nesne Tabanlı Programlama (YMH 219) dersi ek ödevi kapsamında geliştirilmiş bir **Windows Forms** sohbet uygulamasıdır.
Uygulama, bilgisayarda **yerel olarak çalışan** bir büyük dil modeline (**Ollama** üzerinden, varsayılan model
`gemma3:4b`) `HttpClient` ile **asenkron POST** isteği gönderir. İstek gövdesi ve cevap **System.Text.Json** ile
hazırlanır/çözümlenir. Konuşma geçmişi bir koleksiyonda tutulup her istekte modele gönderildiği için bot önceki
mesajların **bağlamını korur**. Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir; servise ulaşılamadığında
kullanıcıya anlaşılır bir mesaj gösterilir ve uygulama çökmez.

## Kullanılan Teknoloji / NuGet Paketleri

| Bileşen | Açıklama |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz (RichTextBox, TextBox, ComboBox, Button, StatusStrip) |
| `System.Net.Http.HttpClient` | Ollama REST API'ye `POST /api/chat` ve `GET /api/tags` istekleri |
| `async` / `await`, `CancellationToken` | Arayüzü dondurmayan, iptal edilebilir istekler |
| `System.Text.Json` | JSON istek gövdesi (serileştirme), cevap çözümleme (`JsonDocument`), sohbetin dosyaya kaydı |
| `List<Mesaj>` | Konuşma geçmişi (bağlam yönetimi) |
| **[Ollama](https://ollama.com)** + **gemma3:4b** | Yerel, ücretsiz LLM sunucusu ve model — **API anahtarı gerekmez** |

**Ek NuGet paketi kullanılmamıştır**; yukarıdaki kütüphanelerin tamamı .NET ile birlikte gelir.

> **Neden yerel model?** Ollama ücretsizdir, internet ve API anahtarı gerektirmez; veriler bilgisayardan çıkmaz.
> Bu nedenle depoda hiçbir anahtar veya gizli bilgi yoktur. Bulut tabanlı bir API'ye geçilirse anahtar kaynak koda
> yazılmamalı; `.gitignore`'da hariç tutulan `appsettings.local.json` gibi yerel bir dosyada veya ortam değişkeninde
> saklanmalıdır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya .NET masaüstü iş yükü
yüklü Visual Studio 2026), [Ollama](https://ollama.com/download). Model için ~3,3 GB disk alanı; ekran kartı
önerilir ama zorunlu değildir (CPU'da daha yavaş çalışır).

1. **Ollama'yı kurun:** <https://ollama.com/download> adresinden Windows sürümünü indirip kurun
   (veya `winget install Ollama.Ollama`). Kurulumdan sonra Ollama arka planda çalışır (`http://localhost:11434`).
2. **Modeli indirin** (bir kez):
   ```powershell
   ollama pull gemma3:4b
   ```
3. **Depoyu klonlayın:**
   ```powershell
   git clone https://github.com/MBuygur/YMH219-Chatbot.git
   cd YMH219-Chatbot
   ```
4. **Çalıştırın:** `YMH219-Chatbot.slnx` dosyasını Visual Studio'da açıp `F5`'e basın, ya da:
   ```powershell
   dotnet run --project SohbetBotu
   ```

**İsteğe bağlı ayarlar (ortam değişkenleri):**

| Değişken | Varsayılan | Açıklama |
|---|---|---|
| `OLLAMA_ADRESI` | `http://localhost:11434` | Ollama farklı bir adreste/bilgisayarda çalışıyorsa |
| `SOHBET_MODELI` | `gemma3:4b` | Açılışta seçili olacak model (Ollama'da yüklü olmalı) |

## Uygulamanın Temel Özellikleri

- **Sohbet:** Mesaj yazılıp `Enter` (veya `Gönder`) ile gönderilir; `Shift+Enter` yeni satır ekler. Kullanıcı ve bot
  mesajları renkli başlık ve saatle gösterilir; botun yanıtlarındaki kalın yazı, madde işaretleri ve kod blokları
  okunur biçimde görüntülenir.
- **Bağlamın korunması:** Konuşma geçmişi `ChatServisi` içindeki `List<Mesaj>` koleksiyonunda tutulur ve her istekte
  sistem talimatıyla birlikte modele gönderilir. Durum çubuğundaki **"Bağlam: N mesaj"** göstergesi geçmişteki mesaj
  sayısını gösterir.
- **Arayüz donmaz:** İstek `async/await` ile gönderilir; bu sırada ilerleme çubuğu ve geçen süre gösterilir,
  `Gönder` düğmesi **İptal**'e dönüşür ve istek iptal edilebilir.
- **Hata yönetimi:** Ollama çalışmıyorsa, model yüklü değilse, istek zaman aşımına uğrarsa veya beklenmeyen bir cevap
  gelirse Türkçe ve anlaşılır bir mesaj sohbet penceresinde, durum çubuğunda ve uyarı kutusunda gösterilir; uygulama
  kapanmaz. Yanıt alınamayan mesaj bağlama eklenmez ve tekrar gönderilebilmesi için kutuya geri yazılır.
- **İsteğe bağlı geliştirmelerin tamamı:**
  - **Bot rolü / sistem talimatı:** "Genel asistan", "NTP ders asistanı", "İngilizce pratik", "Kısa yanıt".
  - **Model seçimi:** Ollama'da yüklü modeller (`GET /api/tags`) listelenir; `↻` ile liste yenilenir.
  - **Geçmişi temizleme komutu:** `/temizle` komutu veya `Sohbeti Temizle` düğmesi (onay sorulur). `/yardim` komutları listeler.
  - **Sohbeti dosyaya kaydetme/okuma:** `Kaydet` sohbeti (model, rol, mesajlar) JSON dosyasına yazar; `Sohbet Aç`
    kaydedilmiş sohbeti yükler ve bot bu mesajları bağlam olarak kullanmaya devam eder.

### Proje Yapısı (Nesne Tabanlı Tasarım)

```
SohbetBotu/
├── Program.cs                 Uygulama giriş noktası
├── AnaForm.cs / .Designer.cs  Arayüz ve kullanıcı etkileşimi (sohbet mantığı içermez, servisi çağırır)
├── Models/
│   ├── Mesaj.cs               Rol (system/user/assistant) + içerik + tarih
│   └── BotRolu.cs             Hazır sistem talimatları
└── Services/
    ├── ISohbetServisi.cs      Sohbet servisi arayüzü
    ├── ChatServisi.cs         Ollama /api/chat isteği, konuşma geçmişi, JSON, hata dönüştürme
    ├── ChatHatasi.cs          Kullanıcıya gösterilecek mesajı taşıyan özel istisna
    └── SohbetDosyasi.cs       Sohbeti JSON dosyasına kaydetme/okuma
```

Form, servise `ISohbetServisi` arayüzü üzerinden erişir; bu sayede ileride bulut tabanlı bir API için yeni bir servis
sınıfı yazılıp forma verilebilir. `ChatServisi`; `HttpRequestException`, zaman aşımı, HTTP durum kodları ve
`JsonException` gibi teknik hataları `ChatHatasi` türünde, kullanıcının anlayacağı mesajlara dönüştürür.

Ollama'ya gönderilen istek gövdesi örneği:

```json
{
  "model": "gemma3:4b",
  "messages": [
    { "role": "system", "content": "Sen yardımsever bir sohbet asistanısın..." },
    { "role": "user", "content": "Merhaba, benim adım Berat." },
    { "role": "assistant", "content": "Merhaba Berat! ..." },
    { "role": "user", "content": "Adım neydi?" }
  ],
  "stream": false
}
```

## Ekran Görüntüleri

**1. "NTP ders asistanı" rolüyle sohbet — botun yanıtında başlıklar ve C# kod bloğu biçimlendirilmiş olarak görünür**

![Ders asistanı rolüyle sohbet](docs/ekran-goruntuleri/01-sohbet-ve-kod.png)

**2. Bağlamın korunması — bot, önceki mesajdaki adı ve sorulan konuyu hatırlıyor (durum çubuğu: "Bağlam: 4 mesaj")**

![Bağlam korunuyor](docs/ekran-goruntuleri/02-baglam-korunuyor.png)

**3. Servise ulaşılamadığında (Ollama kapalı) gösterilen hata mesajı — uygulama kapanmaz**

![Servis kapalı hata mesajı](docs/ekran-goruntuleri/03-servis-kapali-hata.png)

**4. Bot rolü seçimi (sistem talimatı) ve `/yardim` komutu**

![Bot rolü ve komutlar](docs/ekran-goruntuleri/04-rol-ve-komutlar.png)

**5. `/temizle` komutundan sonra — geçmiş silindiği için bot artık adı bilmiyor (bağlam sıfırlandı)**

![Temizle sonrası](docs/ekran-goruntuleri/05-temizle-sonrasi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama yerel Ollama sunucusuna bağımlıdır; Ollama kurulu ve çalışır durumda olmalı, model önceden indirilmelidir.
- Yanıt süresi bilgisayarın donanımına bağlıdır. Model ilk istekte belleğe yüklendiği için ilk yanıt daha uzun sürer.
- Yanıtlar akış (streaming) olarak değil, tamamlandığında tek seferde gösterilir (`"stream": false`).
- Konuşma geçmişi büyüdükçe her istekte tüm geçmiş gönderildiğinden yanıt süresi uzar; modelin bağlam penceresini
  aşan çok uzun sohbetlerde en eski mesajlar model tarafından dikkate alınmayabilir.
- Küçük modeller (4B) zaman zaman hatalı veya uydurma bilgi verebilir; önemli bilgiler doğrulanmalıdır.
- Markdown biçimlendirmesi yalnızca temel öğeleri (kalın, satır içi kod, kod bloğu, başlık, madde) destekler.
- Uygulama Windows Forms kullandığı için yalnızca Windows'ta çalışır.
- Uygulama yasal ve eğitsel amaçla geliştirilmiştir.

**Test notu:** Uygulama Ollama 0.40.23 ve `gemma3:4b` ile (NVIDIA RTX 4060 Laptop GPU) denenmiştir; yanıtlar
genellikle 1–15 saniyede gelmiştir. `ChatServisi` ayrıca bir konsol test programıyla denenmiştir: boş/uzun mesaj,
servis kapalı, hata sonrası geçmişin değişmemesi, model listesi, bağlamın korunması, temizlik sonrası bağlamın
silinmesi ve olmayan model durumlarının tamamı beklendiği gibi sonuçlanmıştır.

## Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** | Mehmet Berat Uygur |
| **Öğrenci No** | 250541006 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Ödev** | Ek Ödev — LLM ile Sohbet Botu (Chatbot) |
