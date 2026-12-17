using System.Diagnostics;
using System.Text.RegularExpressions;
using SohbetBotu.Models;
using SohbetBotu.Services;

namespace SohbetBotu;

public partial class AnaForm : Form
{
    private static readonly Color KullaniciRengi = Color.FromArgb(0, 84, 166);
    private static readonly Color BotRengi = Color.FromArgb(0, 122, 74);
    private static readonly Color NotRengi = Color.FromArgb(110, 110, 110);
    private static readonly Color HataRengi = Color.Firebrick;
    private static readonly Color KodArkaPlani = Color.FromArgb(242, 242, 242);

    private readonly ISohbetServisi _servis;
    private readonly System.Windows.Forms.Timer _sayac = new() { Interval = 500 };
    private readonly Stopwatch _sure = new();
    private CancellationTokenSource? _iptal; // null değilse bir istek sürüyor
    private bool _yukleniyor;                 // ComboBox'lar koddan doldurulurken olayları yok saymak için

    // OLLAMA_ADRESI ve SOHBET_MODELI ortam değişkenleri isteğe bağlıdır (varsayılan: localhost:11434, gemma3:4b)
    public AnaForm() : this(new ChatServisi(
        Environment.GetEnvironmentVariable("OLLAMA_ADRESI"),
        Environment.GetEnvironmentVariable("SOHBET_MODELI") ?? ChatServisi.VarsayilanModel))
    {
    }

    public AnaForm(ISohbetServisi servis)
    {
        InitializeComponent();
        _servis = servis;
        _sayac.Tick += (_, _) => DurumYaz($"Bot yazıyor... ({_servis.Model}, {_sure.Elapsed.TotalSeconds:0} sn)", SystemColors.ControlText);
    }

    // ---------------- Açılış ----------------

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        _yukleniyor = true;
        cmbRol.DataSource = BotRolu.Hazirlar.ToList();
        cmbModel.Items.Add(_servis.Model);
        cmbModel.SelectedIndex = 0;
        _yukleniyor = false;

        _servis.SistemTalimati = SeciliRol()?.Talimat;
        HosgeldinYaz();
        BaglamGuncelle();
    }

    private async void AnaForm_Shown(object? sender, EventArgs e)
    {
        txtMesaj.Focus();
        await ModelleriYukleAsync();
    }

    private void HosgeldinYaz()
    {
        NotYaz("Merhaba! Ben bilgisayarda yerel çalışan bir dil modeliyle (Ollama) sohbet eden bir botum. " +
               "Mesajını yaz ve Enter'a bas. Önceki mesajları hatırlarım; sıfırlamak için /temizle yaz.");
    }

    private async Task ModelleriYukleAsync()
    {
        DurumYaz("Model listesi alınıyor...", SystemColors.ControlText);
        btnModelYenile.Enabled = false;
        try
        {
            IReadOnlyList<string> modeller = await _servis.ModelleriGetirAsync();
            if (modeller.Count == 0)
            {
                string uyari = $"Ollama çalışıyor ama yüklü model yok. Komut satırında \"ollama pull {ChatServisi.VarsayilanModel}\" ile bir model indirin.";
                NotYaz(uyari, HataRengi);
                DurumYaz(uyari, HataRengi);
                return;
            }

            string onceki = _servis.Model;
            _yukleniyor = true;
            cmbModel.Items.Clear();
            foreach (string m in modeller)
                cmbModel.Items.Add(m);
            cmbModel.SelectedItem = modeller.Contains(onceki) ? onceki : modeller[0];
            _yukleniyor = false;
            _servis.Model = (string)cmbModel.SelectedItem!;

            DurumYaz($"Hazır · {modeller.Count} model bulundu, seçili model: {_servis.Model}", Color.DarkGreen);
        }
        catch (ChatHatasi hata)
        {
            NotYaz(hata.Message, HataRengi);
            DurumYaz(hata.Message, HataRengi);
        }
        finally
        {
            _yukleniyor = false;
            btnModelYenile.Enabled = _iptal == null;
        }
    }

    // ---------------- Mesaj gönderme ----------------

    private async void btnGonder_Click(object? sender, EventArgs e)
    {
        if (_iptal != null)
        {
            _iptal.Cancel(); // istek sürerken düğme "İptal" görevi görür
            return;
        }
        await GonderAsync();
    }

    private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        // Enter gönderir, Shift+Enter yeni satır ekler
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            if (_iptal == null)
                await GonderAsync();
        }
    }

    private async Task GonderAsync()
    {
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            DurumYaz("Lütfen bir mesaj yazın.", HataRengi);
            return;
        }
        if (metin.StartsWith('/'))
        {
            KomutCalistir(metin);
            return;
        }
        if (metin.Length > ChatServisi.AzamiKarakter)
        {
            MessageBox.Show(this, $"Mesaj en fazla {ChatServisi.AzamiKarakter} karakter olabilir (şu an {metin.Length}).",
                "Mesaj çok uzun", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        KullaniciYaz(Mesaj.Kullanici(metin));
        txtMesaj.Clear();
        IstekBasladi();
        ChatHatasi? hata = null;
        try
        {
            Mesaj yanit = await _servis.GonderAsync(metin, _iptal!.Token);
            IstekBitti();
            BotYaz(yanit, _servis.Model);
            DurumYaz($"Yanıt alındı ({_sure.Elapsed.TotalSeconds:0.0} sn) · {_servis.Model}", Color.DarkGreen);
        }
        catch (ChatHatasi h)
        {
            hata = h;
        }
        catch (OperationCanceledException)
        {
            IstekBitti();
            NotYaz("İstek iptal edildi; mesaj bağlama eklenmedi ve kutuya geri yazıldı.");
            DurumYaz("İstek iptal edildi.", SystemColors.ControlText);
            txtMesaj.Text = metin;
        }
        finally
        {
            if (_iptal != null) IstekBitti();
            BaglamGuncelle();
        }

        if (hata != null)
        {
            // Arayüz önce normale döner, sonra kullanıcı uyarılır (uyarı kutusu açıkken "yazıyor" görünmesin)
            NotYaz(hata.Message + " (Mesajınız bağlama eklenmedi; kutuya geri yazıldı.)", HataRengi);
            DurumYaz(hata.Message, HataRengi);
            txtMesaj.Text = metin;
            MessageBox.Show(this, hata.Message, "Yanıt alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMesaj.Focus();
        }
    }

    private void IstekBasladi()
    {
        _iptal = new CancellationTokenSource();
        btnGonder.Text = "İptal";
        DigerKontrolleriAyarla(false);
        prgIstek.Visible = true;
        _sure.Restart();
        _sayac.Start();
        DurumYaz($"Bot yazıyor... ({_servis.Model})", SystemColors.ControlText);
    }

    private void IstekBitti()
    {
        _sayac.Stop();
        _sure.Stop();
        _iptal?.Dispose();
        _iptal = null;
        btnGonder.Text = "Gönder";
        DigerKontrolleriAyarla(true);
        prgIstek.Visible = false;
        txtMesaj.Focus();
    }

    private void DigerKontrolleriAyarla(bool etkin)
    {
        cmbModel.Enabled = cmbRol.Enabled = btnModelYenile.Enabled = etkin;
        btnAc.Enabled = btnKaydet.Enabled = btnTemizle.Enabled = etkin;
        txtMesaj.ReadOnly = !etkin;
    }

    // ---------------- Komutlar ----------------

    private void KomutCalistir(string komut)
    {
        txtMesaj.Clear();
        switch (komut.ToLowerInvariant())
        {
            case "/temizle":
                SohbetiTemizle();
                break;
            case "/yardim":
            case "/yardım":
                NotYaz("Komutlar:  /temizle → konuşma geçmişini siler  ·  /yardim → bu listeyi gösterir. " +
                       "Model ve bot rolü üstteki listelerden değiştirilebilir.");
                break;
            default:
                NotYaz($"Bilinmeyen komut: {komut}. Komutları görmek için /yardim yazın.", HataRengi);
                break;
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        if (_servis.Gecmis.Count > 0 &&
            MessageBox.Show(this, "Konuşma geçmişi silinsin mi? Bot önceki mesajları unutacak.", "Sohbeti Temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        SohbetiTemizle();
    }

    private void SohbetiTemizle()
    {
        _servis.GecmisiTemizle();
        rtbSohbet.Clear();
        HosgeldinYaz();
        BaglamGuncelle();
        DurumYaz("Sohbet temizlendi; bot önceki mesajları artık bilmiyor.", SystemColors.ControlText);
        txtMesaj.Focus();
    }

    // ---------------- Model ve rol seçimi ----------------

    private void cmbModel_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor || cmbModel.SelectedItem is not string model || model == _servis.Model)
            return;
        _servis.Model = model;
        NotYaz($"Model değiştirildi: {model} (konuşma geçmişi korunur).");
        DurumYaz($"Seçili model: {model}", SystemColors.ControlText);
    }

    private async void btnModelYenile_Click(object? sender, EventArgs e) => await ModelleriYukleAsync();

    private BotRolu? SeciliRol() => cmbRol.SelectedItem as BotRolu;

    private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor || SeciliRol() is not BotRolu rol)
            return;
        _servis.SistemTalimati = rol.Talimat;
        NotYaz($"Bot rolü: {rol.Ad}. Talimat: \"{rol.Talimat}\"");
    }

    // ---------------- Dosyaya kaydetme / okuma ----------------

    private async void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_servis.Gecmis.Count == 0)
        {
            DurumYaz("Kaydedilecek bir sohbet yok.", SystemColors.ControlText);
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = "Sohbeti Kaydet",
            Filter = "Sohbet dosyası (*.json)|*.json",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        var kayit = new SohbetKaydi
        {
            Model = _servis.Model,
            RolAdi = SeciliRol()?.Ad,
            SistemTalimati = _servis.SistemTalimati,
            Mesajlar = _servis.Gecmis.ToList(),
        };
        try
        {
            await SohbetDosyasi.KaydetAsync(pencere.FileName, kayit);
            DurumYaz($"Sohbet kaydedildi: {pencere.FileName}", Color.DarkGreen);
        }
        catch (ChatHatasi hata)
        {
            DurumYaz(hata.Message, HataRengi);
            MessageBox.Show(this, hata.Message, "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnAc_Click(object? sender, EventArgs e)
    {
        using var pencere = new OpenFileDialog
        {
            Title = "Sohbet Aç",
            Filter = "Sohbet dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            SohbetKaydi kayit = await SohbetDosyasi.YukleAsync(pencere.FileName);
            SohbetiYukle(kayit, Path.GetFileName(pencere.FileName));
        }
        catch (ChatHatasi hata)
        {
            DurumYaz(hata.Message, HataRengi);
            MessageBox.Show(this, hata.Message, "Dosya açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SohbetiYukle(SohbetKaydi kayit, string dosyaAdi)
    {
        _servis.GecmisiYukle(kayit.Mesajlar);

        _yukleniyor = true;
        if (BotRolu.Hazirlar.FirstOrDefault(r => r.Ad == kayit.RolAdi) is BotRolu rol)
            cmbRol.SelectedItem = rol;
        if (cmbModel.Items.Contains(kayit.Model))
            cmbModel.SelectedItem = kayit.Model;
        _yukleniyor = false;
        _servis.SistemTalimati = kayit.SistemTalimati ?? SeciliRol()?.Talimat;
        if (cmbModel.SelectedItem is string seciliModel)
            _servis.Model = seciliModel;

        rtbSohbet.Clear();
        NotYaz($"Sohbet yüklendi: {dosyaAdi} ({kayit.KayitTarihi:dd.MM.yyyy HH:mm}, {kayit.Mesajlar.Count} mesaj). " +
               "Bot bu mesajları bağlam olarak kullanır.");
        foreach (Mesaj m in _servis.Gecmis)
        {
            if (m.Rol == Mesaj.KullaniciRolu) KullaniciYaz(m);
            else BotYaz(m, kayit.Model);
        }
        if (!cmbModel.Items.Contains(kayit.Model))
            NotYaz($"Kayıttaki model ({kayit.Model}) yüklü değil; sohbet {_servis.Model} ile devam edecek.", HataRengi);
        BaglamGuncelle();
        DurumYaz($"Sohbet yüklendi: {dosyaAdi}", Color.DarkGreen);
    }

    // ---------------- Sohbet penceresine yazma ----------------

    private void KullaniciYaz(Mesaj m)
    {
        BaslikYaz("Sen", KullaniciRengi, m.Tarih);
        Yaz(m.Icerik + "\n", Color.Black);
        SonaKaydir();
    }

    private void BotYaz(Mesaj m, string model)
    {
        BaslikYaz($"Bot · {model}", BotRengi, m.Tarih);
        MarkdownYaz(m.Icerik);
        SonaKaydir();
    }

    private void NotYaz(string metin, Color? renk = null)
    {
        if (rtbSohbet.TextLength > 0)
            Yaz("\n", Color.Black);
        Yaz((renk == HataRengi ? "⚠ " : "") + metin + "\n", renk ?? NotRengi, FontStyle.Italic, 9.5f);
        SonaKaydir();
    }

    private void BaslikYaz(string kim, Color renk, DateTime tarih)
    {
        if (rtbSohbet.TextLength > 0)
            Yaz("\n", Color.Black);
        Yaz(kim, renk, FontStyle.Bold);
        Yaz($"   {tarih:HH:mm}\n", NotRengi, FontStyle.Regular, 8.5f);
    }

    private void Yaz(string metin, Color renk, FontStyle stil = FontStyle.Regular, float boyut = 10.5f,
                     string yaziTipi = "Segoe UI", Color? arkaPlan = null)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionFont = new Font(yaziTipi, boyut, stil);
        rtbSohbet.SelectionColor = renk;
        rtbSohbet.SelectionBackColor = arkaPlan ?? rtbSohbet.BackColor;
        rtbSohbet.AppendText(metin);
    }

    private void SonaKaydir()
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    private static readonly Regex BaslikIfadesi = new(@"^\s{0,3}#{1,6}\s+");
    private static readonly Regex MaddeIfadesi = new(@"^(\s*)[\*\-]\s+");

    /// <summary>
    /// Modellerin sık kullandığı basit Markdown'ı (kod bloğu, **kalın**, `kod`, başlık, madde) okunur biçimde yazar.
    /// </summary>
    private void MarkdownYaz(string metin)
    {
        bool kodBlogu = false;
        foreach (string hamSatir in metin.Replace("\r\n", "\n").Split('\n'))
        {
            if (hamSatir.TrimStart().StartsWith("```"))
            {
                kodBlogu = !kodBlogu;
                continue;
            }
            if (kodBlogu)
            {
                Yaz(hamSatir + "\n", Color.FromArgb(30, 30, 30), FontStyle.Regular, 9.5f, "Consolas", KodArkaPlani);
                continue;
            }

            string satir = hamSatir;
            bool baslik = BaslikIfadesi.IsMatch(satir);
            if (baslik)
                satir = BaslikIfadesi.Replace(satir, "");
            satir = MaddeIfadesi.Replace(satir, m => m.Groups[1].Value + "  • ");

            string[] kalinParcalar = satir.Split("**");
            for (int i = 0; i < kalinParcalar.Length; i++)
            {
                bool kalin = baslik || i % 2 == 1;
                string[] kodParcalar = kalinParcalar[i].Split('`');
                for (int j = 0; j < kodParcalar.Length; j++)
                {
                    if (kodParcalar[j].Length == 0) continue;
                    if (j % 2 == 1)
                        Yaz(kodParcalar[j], Color.FromArgb(160, 30, 80), FontStyle.Regular, 9.5f, "Consolas", KodArkaPlani);
                    else
                        Yaz(kodParcalar[j], Color.Black, kalin ? FontStyle.Bold : FontStyle.Regular);
                }
            }
            Yaz("\n", Color.Black);
        }
    }

    // ---------------- Durum çubuğu ----------------

    private void DurumYaz(string mesaj, Color renk)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = renk;
    }

    private void BaglamGuncelle() => lblBaglam.Text = $"Bağlam: {_servis.Gecmis.Count} mesaj";

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        _sayac.Dispose();
        (_servis as IDisposable)?.Dispose();
    }
}
