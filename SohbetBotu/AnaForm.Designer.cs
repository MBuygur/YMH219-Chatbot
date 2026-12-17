namespace SohbetBotu;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnModelYenile = new Button();
        lblRol = new Label();
        cmbRol = new ComboBox();
        btnAc = new Button();
        btnKaydet = new Button();
        btnTemizle = new Button();
        rtbSohbet = new RichTextBox();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        lblIpucu = new Label();
        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblBaglam = new ToolStripStatusLabel();
        prgIstek = new ToolStripProgressBar();
        ipucu = new ToolTip(components);
        stsDurum.SuspendLayout();
        SuspendLayout();
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Location = new Point(12, 16);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";
        //
        // cmbModel
        //
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Location = new Point(60, 12);
        cmbModel.Name = "cmbModel";
        cmbModel.Size = new Size(190, 23);
        cmbModel.TabIndex = 0;
        cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
        //
        // btnModelYenile
        //
        btnModelYenile.Location = new Point(254, 11);
        btnModelYenile.Name = "btnModelYenile";
        btnModelYenile.Size = new Size(30, 25);
        btnModelYenile.TabIndex = 1;
        btnModelYenile.Text = "↻";
        ipucu.SetToolTip(btnModelYenile, "Ollama'daki model listesini yenile");
        btnModelYenile.Click += btnModelYenile_Click;
        //
        // lblRol
        //
        lblRol.AutoSize = true;
        lblRol.Location = new Point(300, 16);
        lblRol.Name = "lblRol";
        lblRol.Text = "Bot rolü:";
        //
        // cmbRol
        //
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Location = new Point(358, 12);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(170, 23);
        cmbRol.TabIndex = 2;
        cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
        //
        // btnAc
        //
        btnAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAc.Location = new Point(592, 10);
        btnAc.Name = "btnAc";
        btnAc.Size = new Size(86, 27);
        btnAc.TabIndex = 3;
        btnAc.Text = "Sohbet Aç";
        ipucu.SetToolTip(btnAc, "Kaydedilmiş bir sohbeti dosyadan yükle");
        btnAc.Click += btnAc_Click;
        //
        // btnKaydet
        //
        btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKaydet.Location = new Point(684, 10);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(86, 27);
        btnKaydet.TabIndex = 4;
        btnKaydet.Text = "Kaydet";
        ipucu.SetToolTip(btnKaydet, "Sohbeti JSON dosyasına kaydet");
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTemizle.Location = new Point(776, 10);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(112, 27);
        btnTemizle.TabIndex = 5;
        btnTemizle.Text = "Sohbeti Temizle";
        ipucu.SetToolTip(btnTemizle, "Konuşma geçmişini sil (bot önceki mesajları unutur)");
        btnTemizle.Click += btnTemizle_Click;
        //
        // rtbSohbet
        //
        rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
        rtbSohbet.DetectUrls = false;
        rtbSohbet.Font = new Font("Segoe UI", 10.5F);
        rtbSohbet.Location = new Point(12, 46);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.Size = new Size(876, 452);
        rtbSohbet.TabIndex = 6;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // txtMesaj
        //
        txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMesaj.Font = new Font("Segoe UI", 10.5F);
        txtMesaj.Location = new Point(12, 506);
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın...";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.Size = new Size(762, 62);
        txtMesaj.TabIndex = 7;
        txtMesaj.KeyDown += txtMesaj_KeyDown;
        //
        // btnGonder
        //
        btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGonder.Location = new Point(780, 506);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(108, 62);
        btnGonder.TabIndex = 8;
        btnGonder.Text = "Gönder";
        btnGonder.Click += btnGonder_Click;
        //
        // lblIpucu
        //
        lblIpucu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblIpucu.AutoSize = true;
        lblIpucu.ForeColor = SystemColors.GrayText;
        lblIpucu.Location = new Point(12, 573);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Text = "Enter: gönder  ·  Shift+Enter: yeni satır  ·  /temizle: sohbeti sıfırla  ·  /yardim: komutlar";
        //
        // stsDurum
        //
        stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum, lblBaglam, prgIstek });
        stsDurum.Name = "stsDurum";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblBaglam
        //
        lblBaglam.Name = "lblBaglam";
        lblBaglam.Text = "Bağlam: 0 mesaj";
        //
        // prgIstek
        //
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(110, 16);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.Visible = false;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 616);
        Controls.Add(lblModel);
        Controls.Add(cmbModel);
        Controls.Add(btnModelYenile);
        Controls.Add(lblRol);
        Controls.Add(cmbRol);
        Controls.Add(btnAc);
        Controls.Add(btnKaydet);
        Controls.Add(btnTemizle);
        Controls.Add(rtbSohbet);
        Controls.Add(txtMesaj);
        Controls.Add(btnGonder);
        Controls.Add(lblIpucu);
        Controls.Add(stsDurum);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(760, 480);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Sohbet Botu (Ollama)";
        Load += AnaForm_Load;
        Shown += AnaForm_Shown;
        FormClosing += AnaForm_FormClosing;
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnModelYenile;
    private Label lblRol;
    private ComboBox cmbRol;
    private Button btnAc;
    private Button btnKaydet;
    private Button btnTemizle;
    private RichTextBox rtbSohbet;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Label lblIpucu;
    private StatusStrip stsDurum;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblBaglam;
    private ToolStripProgressBar prgIstek;
    private ToolTip ipucu;
}
