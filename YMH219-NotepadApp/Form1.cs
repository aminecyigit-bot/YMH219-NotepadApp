using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposuService _depo = new();
        private readonly ToolTip _toolTip = new();

        private Guid? _seciliNotId = null;
        private bool _duzenlemeAcik = true;
        private List<GorevMaddesi> _aktifGorevler = new();
        private Color _gorevSekilRengi = Color.FromArgb(30, 41, 59);

        // Ana Paneller
        private Panel pnlSol = null!;
        private Panel pnlSag = null!;
        private Panel pnlDurum = null!;
        private FlowLayoutPanel flpAltButonlar = null!;
        private FlowLayoutPanel flpFormatBar = null!;
        private Label lblSolBaslik = null!;
        private Label lblSagBaslik = null!;
        private Label lblKategoriBanner = null!;

        // Sol Panel Kontrolleri
        private TextBox txtArama = null!;
        private ComboBox cmbKategoriFiltre = null!;
        private ListBox lstNotlar = null!;
        private Label lblNotSayisi = null!;

        // Sağ Panel Üst Kontrolleri
        private ComboBox cmbTema = null!;
        private Button btnArkaPlanRenk = null!;
        private TextBox txtBaslik = null!;
        private ComboBox cmbKategoriSecim = null!;
        private Label lblTarihBilgisi = null!;
        private CheckBox chkOtomatikKayit = null!;

        // Zengin Metin Editörü ve Biçimlendirme
        private RichTextBox rtbIcerik = null!;
        private Button btnKalin = null!;
        private Button btnItalik = null!;
        private Button btnAltiCizili = null!;
        private ComboBox cmbFontBoyutu = null!;
        private Button btnYaziRengi = null!;

        // Yapılacaklar (to-do) Özel Sayfası
        private Panel pnlYapilacaklar = null!;
        private Label lblTodoKaligrafi = null!;
        private ComboBox cmbKutuSekli = null!;
        private Button btnSekilRengi = null!;
        private TextBox txtYeniGorev = null!;
        private Button btnGorevEkle = null!;
        private Button btnGorevSil = null!;
        private ListBox lstGorevler = null!;

        // Alt İşlem Butonları
        private Button btnYeniNot = null!;
        private Button btnKaydet = null!;
        private Button btnDuzenle = null!;
        private Button btnSil = null!;
        private Button btnDisaAktarTxt = null!;
        private Label lblDurum = null!;

        private readonly string[] _kategoriler = { "Genel", "Ders Notları", "Proje", "Yapılacaklar", "Kişisel" };

        // Tema Renkleri
        private Color _thmFormBg;
        private Color _thmSolBg;
        private Color _thmSagBg;
        private Color _thmCardBg;
        private Color _thmCardSelected;
        private Color _thmTextPrimary;
        private Color _thmTextSecondary;
        private Color _thmAccent;
        private Color _thmBorder;
        private bool _isDarkTheme;

        public Form1()
        {
            InitializeComponent();
            SetupCustomUI();
            BindEvents();
            TemayiUygula("Ferah Açık");
            BaslangicVerileriniYukle();
        }

        private void SetupCustomUI()
        {
            this.Text = "YMH219 — Kişisel Not ve Görev Stüdyosu";
            this.Size = new Size(1160, 760);
            this.MinimumSize = new Size(980, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);

            _toolTip.AutoPopDelay = 5000;
            _toolTip.InitialDelay = 300;
            _toolTip.ReshowDelay = 200;

            // Alt Durum Çubuğu (En altta sabit)
            pnlDurum = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Padding = new Padding(16, 8, 16, 8)
            };

            lblDurum = new Label
            {
                Text = "● Hazır",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            pnlDurum.Controls.Add(lblDurum);

            // Ana 2 Sütunlu Tablo (%35 Sol Liste, %65 Sağ Editör)
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12)
            };
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            mainGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ==================== SOL PANEL (KAYITLI NOTLAR) ====================
            pnlSol = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 6, 0),
                Padding = new Padding(14)
            };

            // Sol Liste (Ortayı tamamen doldurur)
            lstNotlar = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 66
            };
            lstNotlar.DrawItem += LstNotlar_DrawItem;

            // Sol Üst Kontroller (Üste sabitlenir, asla taşmaz)
            Panel pnlSolUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 112
            };

            lblSolBaslik = new Label
            {
                Text = "📚 Kayıtlı Notlar",
                Location = new Point(0, 2),
                AutoSize = true,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };

            lblNotSayisi = new Label
            {
                Text = "0 Not",
                Dock = DockStyle.Right,
                Width = 80,
                TextAlign = ContentAlignment.TopRight,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            Panel pnlSolBaslikSatir = new Panel { Dock = DockStyle.Top, Height = 32 };
            pnlSolBaslikSatir.Controls.Add(lblSolBaslik);
            pnlSolBaslikSatir.Controls.Add(lblNotSayisi);

            txtArama = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "🔍 Başlık, içerik veya görev ara..."
            };

            Panel pnlFiltreSatir = new Panel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(0, 8, 0, 0) };
            Label lblFiltre = new Label
            {
                Text = "Kategori Filtresi:",
                Dock = DockStyle.Left,
                Width = 115,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5F)
            };

            cmbKategoriFiltre = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            cmbKategoriFiltre.Items.Add("Tümü");
            cmbKategoriFiltre.Items.AddRange(_kategoriler);
            cmbKategoriFiltre.SelectedIndex = 0;

            pnlFiltreSatir.Controls.Add(cmbKategoriFiltre);
            pnlFiltreSatir.Controls.Add(lblFiltre);

            pnlSolUst.Controls.Add(pnlFiltreSatir);
            pnlSolUst.Controls.Add(txtArama);
            pnlSolUst.Controls.Add(pnlSolBaslikSatir);

            pnlSol.Controls.Add(lstNotlar);
            pnlSol.Controls.Add(pnlSolUst);

            // ==================== SAĞ PANEL (NOT DÜZENLEYİCİ) ====================
            pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 0, 0, 0),
                Padding = new Padding(16)
            };

            // 1) ALT İŞLEM BUTONLARI ŞERİDİ (En alta sabitlenir — HER ZAMAN GÖRÜNÜR)
            flpAltButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };

            btnYeniNot = CreateFerahButton("✨ Yeni Not", 112,
                Color.FromArgb(226, 232, 240), Color.FromArgb(30, 41, 59),
                "Yeni Not Oluştur: Mevcut ekranı temizler ve yeni bir sayfa açar");

            btnKaydet = CreateFerahButton("💾 Notu Kaydet", 136,
                Color.FromArgb(16, 148, 92), Color.White,
                "Notu Kaydet: Yazdığınız notu ve değişiklikleri kalıcı olarak kaydeder");

            btnDuzenle = CreateFerahButton("✏️ Düzenle", 116,
                Color.FromArgb(109, 40, 217), Color.White,
                "Düzenleme Modunu Aç/Kapat: Kayıtlı not üzerinde değişiklik yapmanızı sağlar");

            btnSil = CreateFerahButton("🗑️ Sil", 94,
                Color.FromArgb(220, 38, 38), Color.White,
                "Notu Sil: Seçili notu kalıcı olarak siler");

            btnDisaAktarTxt = CreateFerahButton("📄 .txt Aktar", 122,
                Color.FromArgb(37, 99, 235), Color.White,
                "Düz Metin (.txt) Olarak Dışa Aktar: Notu bilgisayarınıza .txt olarak kaydeder");

            flpAltButonlar.Controls.AddRange(new Control[]
            {
                btnYeniNot, btnKaydet, btnDuzenle, btnSil, btnDisaAktarTxt
            });

            // 2) SAĞ ÜST ALAN (Başlık, Tema, Arka Plan Rengi, Kategori Seçimi, Biçimlendirme)
            Panel pnlSagUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160
            };

            // Satır A: Büyük "Not Düzenleyici" başlığı + Tema Seçici + Özel Arka Plan Rengi
            Panel satira = new Panel { Dock = DockStyle.Top, Height = 38 };
            lblSagBaslik = new Label
            {
                Text = "✍️ Not Düzenleyici",
                Dock = DockStyle.Left,
                Width = 220,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };

            FlowLayoutPanel flpTema = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 340,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 3, 0, 0)
            };

            btnArkaPlanRenk = new Button
            {
                Text = "🖌️ Arka Plan",
                Size = new Size(102, 28),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _toolTip.SetToolTip(btnArkaPlanRenk, "Sayfa Arka Plan Rengini Özel Olarak Seç");

            cmbTema = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 140,
                Font = new Font("Segoe UI", 9.5F)
            };
            cmbTema.Items.AddRange(new object[] { "Ferah Açık", "Pastel Lavanta", "Adaçayı Yeşili", "Gece Modu" });
            cmbTema.SelectedIndex = 0;
            _toolTip.SetToolTip(cmbTema, "Hazır Uygulama Teması Seçin");

            Label lblTema = new Label
            {
                Text = "🎨 Tema:",
                AutoSize = true,
                Padding = new Padding(0, 5, 4, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            flpTema.Controls.Add(btnArkaPlanRenk);
            flpTema.Controls.Add(cmbTema);
            flpTema.Controls.Add(lblTema);

            satira.Controls.Add(flpTema);
            satira.Controls.Add(lblSagBaslik);

            // Satır B: Not Başlığı + Kategori Seçimi (Yeni not oluştururken her zaman görünür)
            Panel satirB = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(0, 6, 0, 4) };

            Label lblBaslik = new Label
            {
                Text = "Başlık:",
                Dock = DockStyle.Left,
                Width = 58,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            Panel pnlKatSec = new Panel { Dock = DockStyle.Right, Width = 220, Padding = new Padding(10, 0, 0, 0) };
            Label lblKat = new Label
            {
                Text = "Kategori:",
                Dock = DockStyle.Left,
                Width = 72,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            cmbKategoriSecim = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            cmbKategoriSecim.Items.AddRange(_kategoriler);
            cmbKategoriSecim.SelectedIndex = 0;
            _toolTip.SetToolTip(cmbKategoriSecim, "Not Kategorisi Seçin (Yapılacaklar seçilirse özel görev sayfası açılır)");
            pnlKatSec.Controls.Add(cmbKategoriSecim);
            pnlKatSec.Controls.Add(lblKat);

            txtBaslik = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                PlaceholderText = "Not başlığını buraya yazın..."
            };

            satirB.Controls.Add(txtBaslik);
            satirB.Controls.Add(pnlKatSec);
            satirB.Controls.Add(lblBaslik);

            // Satır C: Kategori Bilgi Şeridi
            lblKategoriBanner = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            // Satır D: Zengin Metin Biçimlendirme Çubuğu
            flpFormatBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 44,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 6, 4, 4)
            };

            btnKalin = CreateStyleButton("B", FontStyle.Bold, "Kalın Yazı (Aktifken vurgulu görünür)");
            btnItalik = CreateStyleButton("I", FontStyle.Italic, "İtalik Yazı (Aktifken vurgulu görünür)");
            btnAltiCizili = CreateStyleButton("U", FontStyle.Underline, "Altı Çizili Yazı (Aktifken vurgulu görünür)");

            cmbFontBoyutu = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 58,
                Margin = new Padding(6, 2, 4, 0),
                Font = new Font("Segoe UI", 9.5F)
            };
            cmbFontBoyutu.Items.AddRange(new object[] { "9", "10", "11", "12", "14", "16", "18", "22", "26" });
            cmbFontBoyutu.SelectedItem = "11";
            _toolTip.SetToolTip(cmbFontBoyutu, "Yazı Boyutu");

            btnYaziRengi = new Button
            {
                Text = "🎨 Yazı Rengi",
                Size = new Size(102, 29),
                Margin = new Padding(4, 1, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _toolTip.SetToolTip(btnYaziRengi, "Seçili Metnin Rengini Değiştir");

            chkOtomatikKayit = new CheckBox
            {
                Text = "Otomatik Kayıt",
                Checked = true,
                AutoSize = true,
                Margin = new Padding(4, 5, 10, 0),
                Font = new Font("Segoe UI", 9F)
            };

            lblTarihBilgisi = new Label
            {
                Text = "Yeni Kayıt",
                AutoSize = true,
                Margin = new Padding(6, 6, 0, 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic)
            };

            flpFormatBar.Controls.AddRange(new Control[]
            {
                btnKalin, btnItalik, btnAltiCizili, cmbFontBoyutu, btnYaziRengi, chkOtomatikKayit, lblTarihBilgisi
            });

            pnlSagUst.Controls.Add(flpFormatBar);
            pnlSagUst.Controls.Add(lblKategoriBanner);
            pnlSagUst.Controls.Add(satirB);
            pnlSagUst.Controls.Add(satira);

            // 3) ORTA İÇERİK ALANI: STANDART EDİTÖR VEYA ÖZEL "to-do" SAYFASI
            rtbIcerik = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };

            // ÖZEL "to-do" SAYFASI (Gönderdiğin görseldeki el yazısı başlık + çizgili satırlar + özelleştirilebilir şekiller)
            pnlYapilacaklar = new Panel
            {
                Dock = DockStyle.Fill,
                Visible = false,
                Padding = new Padding(12, 4, 12, 6),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Üst El Yazısı "to-do" Başlığı
            lblTodoKaligrafi = new Label
            {
                Text = "to-do",
                Dock = DockStyle.Top,
                Height = 56,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe Script", 26F, FontStyle.Bold | FontStyle.Italic)
            };

            // Şekil ve Renk Seçim Çubuğu
            FlowLayoutPanel flpSekilBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 38,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 4, 4, 4)
            };

            Label lblSekil = new Label
            {
                Text = "Madde Şekli:",
                AutoSize = true,
                Margin = new Padding(0, 5, 4, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            cmbKutuSekli = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 155,
                Font = new Font("Segoe UI", 9.5F)
            };
            cmbKutuSekli.Items.AddRange(new object[]
            {
                "Daire (○)",
                "Kare (☐)",
                "Kalp (♡)",
                "Yıldız (☆)",
                "Dikdörtgen (▭)"
            });
            cmbKutuSekli.SelectedIndex = 0;
            _toolTip.SetToolTip(cmbKutuSekli, "Görev maddelerinin solundaki şekli seçin");

            btnSekilRengi = new Button
            {
                Text = "🎨 Şekil Rengi",
                Size = new Size(106, 28),
                Margin = new Padding(8, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _toolTip.SetToolTip(btnSekilRengi, "Madde işaretlerinin rengini değiştirin");

            Label lblGorevIpucu = new Label
            {
                Text = "💡 Tamamlamak için satıra tıklayın",
                AutoSize = true,
                Margin = new Padding(6, 5, 0, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic)
            };

            flpSekilBar.Controls.AddRange(new Control[] { lblSekil, cmbKutuSekli, btnSekilRengi, lblGorevIpucu });

            // Yeni Görev Ekleme Satırı
            Panel pnlGorevGiris = new Panel { Dock = DockStyle.Top, Height = 38, Padding = new Padding(4, 2, 4, 6) };
            btnGorevSil = new Button
            {
                Text = "Sil",
                Dock = DockStyle.Right,
                Width = 62,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(225, 29, 72),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };

            btnGorevEkle = new Button
            {
                Text = "+ Ekle",
                Dock = DockStyle.Right,
                Width = 82,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(16, 148, 92),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };

            txtYeniGorev = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "Yeni yapılacak maddeyi yazın..."
            };

            pnlGorevGiris.Controls.Add(txtYeniGorev);
            pnlGorevGiris.Controls.Add(btnGorevEkle);
            pnlGorevGiris.Controls.Add(btnGorevSil);

            // Çizgili Satırlı Özel Görev Listesi
            lstGorevler = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 40
            };
            lstGorevler.DrawItem += LstGorevler_DrawItem;

            pnlYapilacaklar.Controls.Add(lstGorevler);
            pnlYapilacaklar.Controls.Add(pnlGorevGiris);
            pnlYapilacaklar.Controls.Add(flpSekilBar);
            pnlYapilacaklar.Controls.Add(lblTodoKaligrafi);

            // Sağ panel yerleşim sırası (Fill en önce eklenir)
            pnlSag.Controls.Add(rtbIcerik);
            pnlSag.Controls.Add(pnlYapilacaklar);
            pnlSag.Controls.Add(pnlSagUst);
            pnlSag.Controls.Add(flpAltButonlar);

            mainGrid.Controls.Add(pnlSol, 0, 0);
            mainGrid.Controls.Add(pnlSag, 1, 0);

            this.Controls.Add(mainGrid);
            this.Controls.Add(pnlDurum);
        }

        private Button CreateStyleButton(string text, FontStyle style, string tooltipText)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(34, 30),
                Margin = new Padding(0, 1, 4, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, style),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            _toolTip.SetToolTip(btn, tooltipText);
            return btn;
        }

        private Button CreateFerahButton(string text, int width, Color backColor, Color foreColor, string tooltipText)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 38),
                Margin = new Padding(0, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            _toolTip.SetToolTip(btn, tooltipText);
            return btn;
        }

        // ==================== TEMA VE ARKA PLAN YÖNETİMİ ====================
        private void TemayiUygula(string temaAdi)
        {
            _isDarkTheme = temaAdi == "Gece Modu";

            switch (temaAdi)
            {
                case "Pastel Lavanta":
                    _thmFormBg = Color.FromArgb(237, 233, 254);
                    _thmSolBg = Color.FromArgb(243, 240, 255);
                    _thmSagBg = Color.FromArgb(255, 255, 255);
                    _thmCardBg = Color.FromArgb(250, 248, 255);
                    _thmCardSelected = Color.FromArgb(221, 214, 254);
                    _thmTextPrimary = Color.FromArgb(46, 16, 101);
                    _thmTextSecondary = Color.FromArgb(107, 114, 128);
                    _thmAccent = Color.FromArgb(124, 58, 237);
                    _thmBorder = Color.FromArgb(221, 214, 254);
                    break;

                case "Adaçayı Yeşili":
                    _thmFormBg = Color.FromArgb(228, 242, 235);
                    _thmSolBg = Color.FromArgb(238, 248, 243);
                    _thmSagBg = Color.FromArgb(255, 255, 255);
                    _thmCardBg = Color.FromArgb(248, 252, 250);
                    _thmCardSelected = Color.FromArgb(209, 250, 229);
                    _thmTextPrimary = Color.FromArgb(6, 78, 59);
                    _thmTextSecondary = Color.FromArgb(75, 85, 99);
                    _thmAccent = Color.FromArgb(5, 150, 105);
                    _thmBorder = Color.FromArgb(167, 243, 208);
                    break;

                case "Gece Modu":
                    _thmFormBg = Color.FromArgb(15, 23, 42);
                    _thmSolBg = Color.FromArgb(30, 41, 59);
                    _thmSagBg = Color.FromArgb(38, 49, 68);
                    _thmCardBg = Color.FromArgb(51, 65, 85);
                    _thmCardSelected = Color.FromArgb(71, 85, 105);
                    _thmTextPrimary = Color.FromArgb(241, 245, 249);
                    _thmTextSecondary = Color.FromArgb(148, 163, 184);
                    _thmAccent = Color.FromArgb(56, 189, 248);
                    _thmBorder = Color.FromArgb(71, 85, 105);
                    break;

                default: // Ferah Açık
                    _thmFormBg = Color.FromArgb(232, 238, 246);
                    _thmSolBg = Color.FromArgb(241, 246, 252);
                    _thmSagBg = Color.FromArgb(255, 255, 255);
                    _thmCardBg = Color.FromArgb(249, 251, 254);
                    _thmCardSelected = Color.FromArgb(219, 234, 254);
                    _thmTextPrimary = Color.FromArgb(30, 41, 59);
                    _thmTextSecondary = Color.FromArgb(100, 116, 139);
                    _thmAccent = Color.FromArgb(37, 99, 235);
                    _thmBorder = Color.FromArgb(203, 213, 225);
                    break;
            }

            ArkaPlanRenkleriniUygula(_thmSagBg);
        }

        private void ArkaPlanRenkleriniUygula(Color ozelSayfaRengi)
        {
            this.BackColor = _thmFormBg;
            pnlSol.BackColor = _thmSolBg;
            pnlSag.BackColor = ozelSayfaRengi;
            pnlDurum.BackColor = _thmSolBg;
            flpFormatBar.BackColor = _thmSolBg;
            pnlYapilacaklar.BackColor = ozelSayfaRengi;

            lblSolBaslik.ForeColor = _thmTextPrimary;
            lblSagBaslik.ForeColor = _thmTextPrimary;
            lblNotSayisi.ForeColor = _thmAccent;
            lblDurum.ForeColor = _thmAccent;
            lblTarihBilgisi.ForeColor = _thmTextSecondary;
            lblTodoKaligrafi.ForeColor = _thmTextPrimary;
            chkOtomatikKayit.ForeColor = _thmTextPrimary;

            lstNotlar.BackColor = _thmSolBg;
            lstGorevler.BackColor = ozelSayfaRengi;

            Color inputBg = _isDarkTheme ? Color.FromArgb(30, 41, 59) : Color.White;
            Color inputFg = _isDarkTheme ? Color.White : Color.FromArgb(30, 41, 59);

            txtArama.BackColor = inputBg;
            txtArama.ForeColor = inputFg;
            txtBaslik.BackColor = inputBg;
            txtBaslik.ForeColor = inputFg;
            txtYeniGorev.BackColor = inputBg;
            txtYeniGorev.ForeColor = inputFg;

            btnArkaPlanRenk.BackColor = inputBg;
            btnArkaPlanRenk.ForeColor = inputFg;
            btnSekilRengi.BackColor = inputBg;
            btnSekilRengi.ForeColor = inputFg;

            if (_duzenlemeAcik)
            {
                rtbIcerik.BackColor = ozelSayfaRengi;
                if (_isDarkTheme) rtbIcerik.ForeColor = Color.White;
            }

            TumEtiketleriRenklendir(this);
            KategoriSayfaYapisiGuncelle();
            BicimButonlariniGuncelle();
            lstNotlar.Invalidate();
            lstGorevler.Invalidate();
        }

        private void TumEtiketleriRenklendir(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && lbl != lblKategoriBanner && lbl != lblNotSayisi && lbl != lblDurum && lbl != lblTarihBilgisi)
                {
                    lbl.ForeColor = _thmTextPrimary;
                }
                if (c.HasChildren) TumEtiketleriRenklendir(c);
            }
        }

        // ==================== KATEGORİYE ÖZEL SAYFA YAPISI ====================
        private void KategoriSayfaYapisiGuncelle()
        {
            string kat = cmbKategoriSecim.SelectedItem?.ToString() ?? "Genel";
            bool yapilacaklarMi = kat == "Yapılacaklar";

            pnlYapilacaklar.Visible = yapilacaklarMi;
            flpFormatBar.Visible = !yapilacaklarMi;
            rtbIcerik.Visible = !yapilacaklarMi;

            switch (kat)
            {
                case "Yapılacaklar":
                    lblKategoriBanner.Text = "☑️ Yapılacaklar Sayfası — Görev ekleyin, madde şeklini ve rengini seçin";
                    lblKategoriBanner.BackColor = Color.FromArgb(254, 243, 199);
                    lblKategoriBanner.ForeColor = Color.FromArgb(146, 64, 14);
                    break;
                case "Ders Notları":
                    lblKategoriBanner.Text = "🎓 Ders Notları — Önemli başlıkları renk ve boyut ile vurgulayın";
                    lblKategoriBanner.BackColor = Color.FromArgb(219, 234, 254);
                    lblKategoriBanner.ForeColor = Color.FromArgb(30, 64, 175);
                    break;
                case "Proje":
                    lblKategoriBanner.Text = "🚀 Proje Notları — Mimari tasarım ve geliştirme adımları";
                    lblKategoriBanner.BackColor = Color.FromArgb(237, 233, 254);
                    lblKategoriBanner.ForeColor = Color.FromArgb(91, 33, 182);
                    break;
                case "Kişisel":
                    lblKategoriBanner.Text = "🌿 Kişisel Notlar — Günlük düşünceler ve özel kayıtlar";
                    lblKategoriBanner.BackColor = Color.FromArgb(209, 250, 229);
                    lblKategoriBanner.ForeColor = Color.FromArgb(6, 95, 70);
                    break;
                default:
                    lblKategoriBanner.Text = "📝 Genel Not Sayfası — Serbest metin ve zengin biçimlendirme";
                    lblKategoriBanner.BackColor = _isDarkTheme ? Color.FromArgb(51, 65, 85) : Color.FromArgb(241, 245, 249);
                    lblKategoriBanner.ForeColor = _thmTextPrimary;
                    break;
            }
        }

        // ==================== AKTİF STİL BUTONU VURGUSU ====================
        private void BicimButonlariniGuncelle()
        {
            Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;

            StilButonRengiAyarla(btnKalin, mevcut.Bold);
            StilButonRengiAyarla(btnItalik, mevcut.Italic);
            StilButonRengiAyarla(btnAltiCizili, mevcut.Underline);

            string boyutStr = ((int)Math.Round(mevcut.Size)).ToString();
            if (cmbFontBoyutu.Items.Contains(boyutStr))
            {
                cmbFontBoyutu.SelectedItem = boyutStr;
            }

            btnYaziRengi.BackColor = _isDarkTheme ? Color.FromArgb(51, 65, 85) : Color.White;
            btnYaziRengi.ForeColor = _thmTextPrimary;
        }

        private void StilButonRengiAyarla(Button btn, bool aktifMi)
        {
            if (aktifMi)
            {
                btn.BackColor = _thmAccent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = _thmAccent;
            }
            else
            {
                btn.BackColor = _isDarkTheme ? Color.FromArgb(51, 65, 85) : Color.FromArgb(248, 250, 252);
                btn.ForeColor = _thmTextSecondary;
                btn.FlatAppearance.BorderColor = _thmBorder;
            }
        }

        // ==================== DÜZENLEME MODU KİLİDİ ====================
        private void DuzenlemeModuAyarla(bool acikMi)
        {
            _duzenlemeAcik = acikMi;

            txtBaslik.ReadOnly = !acikMi;
            cmbKategoriSecim.Enabled = acikMi;
            rtbIcerik.ReadOnly = !acikMi;
            flpFormatBar.Enabled = acikMi;
            txtYeniGorev.Enabled = acikMi;
            btnGorevEkle.Enabled = acikMi;
            btnGorevSil.Enabled = acikMi;
            cmbKutuSekli.Enabled = acikMi;
            btnSekilRengi.Enabled = acikMi;

            if (acikMi)
            {
                btnDuzenle.Text = "🔒 Kilitle";
                btnDuzenle.BackColor = Color.FromArgb(245, 158, 11);
                btnDuzenle.ForeColor = Color.Black;
            }
            else
            {
                btnDuzenle.Text = "✏️ Düzenle";
                btnDuzenle.BackColor = Color.FromArgb(109, 40, 217);
                btnDuzenle.ForeColor = Color.White;
            }
        }

        // ==================== ÖZEL ÇİZİM: SOL NOT LİSTESİ ====================
        private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstNotlar.Items.Count) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (SolidBrush outerBrush = new SolidBrush(_thmSolBg))
            {
                g.FillRectangle(outerBrush, e.Bounds);
            }

            Rectangle cardRect = new Rectangle(e.Bounds.Left + 2, e.Bounds.Top + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
            Color cardBg = isSelected ? _thmCardSelected : _thmCardBg;

            using (GraphicsPath cardPath = CreateRoundedRect(cardRect, 10))
            using (SolidBrush cardBrush = new SolidBrush(cardBg))
            using (Pen borderPen = new Pen(isSelected ? _thmAccent : _thmBorder, isSelected ? 1.5f : 1f))
            {
                g.FillPath(cardBrush, cardPath);
                g.DrawPath(borderPen, cardPath);
            }

            if (lstNotlar.Items[e.Index] is Not not)
            {
                int left = cardRect.Left + 10;
                int top = cardRect.Top + 7;

                Font badgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
                SizeF katSize = g.MeasureString(not.Kategori, badgeFont);
                Rectangle badgeRect = new Rectangle(left, top, (int)katSize.Width + 14, 20);

                using (GraphicsPath badgePath = CreateRoundedRect(badgeRect, 6))
                using (SolidBrush badgeBg = new SolidBrush(_thmAccent))
                using (SolidBrush badgeFg = new SolidBrush(Color.White))
                {
                    g.FillPath(badgeBg, badgePath);
                    g.DrawString(not.Kategori, badgeFont, badgeFg, badgeRect.X + 7, badgeRect.Y + 2);
                }

                Font dateFont = new Font("Segoe UI", 8F, FontStyle.Regular);
                SizeF dateSize = g.MeasureString(not.TarihRozeti, dateFont);
                using (SolidBrush dateBrush = new SolidBrush(_thmTextSecondary))
                {
                    g.DrawString(not.TarihRozeti, dateFont, dateBrush, cardRect.Right - dateSize.Width - 10, top + 2);
                }

                Rectangle titleRect = new Rectangle(left, top + 24, cardRect.Width - 20, 22);
                Font titleFont = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                TextRenderer.DrawText(g, not.Baslik, titleFont, titleRect, _thmTextPrimary,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        // ==================== ÖZEL ÇİZİM: ÇİZGİLİ "to-do" GÖREV SATIRLARI ====================
        private void LstGorevler_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstGorevler.Items.Count) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (SolidBrush bg = new SolidBrush(isSelected ? _thmCardSelected : lstGorevler.BackColor))
            {
                g.FillRectangle(bg, e.Bounds);
            }

            if (lstGorevler.Items[e.Index] is GorevMaddesi gorev)
            {
                string seciliSekil = cmbKutuSekli.SelectedItem?.ToString() ?? "Daire";
                Rectangle iconBox = new Rectangle(e.Bounds.Left + 14, e.Bounds.Top + 9, 20, 20);

                using (Pen shapePen = new Pen(_gorevSekilRengi, 2f))
                using (SolidBrush fillBrush = new SolidBrush(_gorevSekilRengi))
                {
                    if (seciliSekil.StartsWith("Kare"))
                    {
                        if (gorev.Tamamlandi) g.FillRectangle(fillBrush, iconBox);
                        else g.DrawRectangle(shapePen, iconBox);
                    }
                    else if (seciliSekil.StartsWith("Dikdörtgen"))
                    {
                        Rectangle rectBox = new Rectangle(iconBox.X - 2, iconBox.Y + 3, 26, 15);
                        if (gorev.Tamamlandi) g.FillRectangle(fillBrush, rectBox);
                        else g.DrawRectangle(shapePen, rectBox);
                    }
                    else if (seciliSekil.StartsWith("Kalp"))
                    {
                        string heart = gorev.Tamamlandi ? "♥" : "♡";
                        using Font heartFont = new Font("Segoe UI Symbol", 15F, FontStyle.Bold);
                        g.DrawString(heart, heartFont, fillBrush, iconBox.X - 3, iconBox.Y - 4);
                    }
                    else if (seciliSekil.StartsWith("Yıldız"))
                    {
                        string star = gorev.Tamamlandi ? "★" : "☆";
                        using Font starFont = new Font("Segoe UI Symbol", 15F, FontStyle.Bold);
                        g.DrawString(star, starFont, fillBrush, iconBox.X - 3, iconBox.Y - 4);
                    }
                    else // Daire (Görseldeki varsayılan)
                    {
                        if (gorev.Tamamlandi) g.FillEllipse(fillBrush, iconBox);
                        else g.DrawEllipse(shapePen, iconBox);
                    }

                    // Daire, Kare ve Dikdörtgen tamamlandıysa içine beyaz tik çiz
                    if (gorev.Tamamlandi && !seciliSekil.StartsWith("Kalp") && !seciliSekil.StartsWith("Yıldız"))
                    {
                        using Pen checkPen = new Pen(Color.White, 2f);
                        g.DrawLines(checkPen, new[]
                        {
                            new Point(iconBox.X + 4, iconBox.Y + 10),
                            new Point(iconBox.X + 8, iconBox.Y + 15),
                            new Point(iconBox.X + 16, iconBox.Y + 5)
                        });
                    }
                }

                // Görev Metni
                int textLeft = e.Bounds.Left + 46;
                Rectangle textRect = new Rectangle(textLeft, e.Bounds.Top + 7, e.Bounds.Width - 62, 24);
                Font taskFont = new Font("Segoe UI", 10.5F, gorev.Tamamlandi ? FontStyle.Strikeout : FontStyle.Regular);
                Color taskColor = gorev.Tamamlandi ? _thmTextSecondary : _thmTextPrimary;

                TextRenderer.DrawText(g, gorev.Metin, taskFont, textRect, taskColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                // Görseldeki gibi satır altı çizgisi
                using (Pen linePen = new Pen(_isDarkTheme ? Color.FromArgb(100, 116, 139) : Color.FromArgb(148, 163, 184), 1.2f))
                {
                    g.DrawLine(linePen, textLeft, e.Bounds.Bottom - 4, e.Bounds.Right - 18, e.Bounds.Bottom - 4);
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ==================== OLAY BAĞLANTILARI ====================
        private void BindEvents()
        {
            cmbTema.SelectedIndexChanged += (s, e) =>
            {
                if (cmbTema.SelectedItem is string tema) TemayiUygula(tema);
            };

            btnArkaPlanRenk.Click += (s, e) =>
            {
                using ColorDialog cd = new ColorDialog { Color = pnlSag.BackColor };
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    ArkaPlanRenkleriniUygula(cd.Color);
                    DurumGuncelle("Sayfa arka plan rengi güncellendi.", true);
                }
            };

            txtArama.TextChanged += (s, e) => ListeyiYenile();
            cmbKategoriFiltre.SelectedIndexChanged += (s, e) => ListeyiYenile();
            cmbKategoriSecim.SelectedIndexChanged += (s, e) => KategoriSayfaYapisiGuncelle();
            cmbKutuSekli.SelectedIndexChanged += (s, e) => lstGorevler.Invalidate();

            btnSekilRengi.Click += (s, e) =>
            {
                using ColorDialog cd = new ColorDialog { Color = _gorevSekilRengi };
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    _gorevSekilRengi = cd.Color;
                    lstGorevler.Invalidate();
                }
            };

            // Listeden Not Seçme
            lstNotlar.SelectedIndexChanged += (s, e) =>
            {
                if (lstNotlar.SelectedItem is Not secili)
                {
                    _seciliNotId = secili.Id;
                    txtBaslik.Text = secili.Baslik;
                    cmbKategoriSecim.SelectedItem = cmbKategoriSecim.Items.Contains(secili.Kategori)
                        ? secili.Kategori
                        : "Genel";

                    if (!string.IsNullOrWhiteSpace(secili.ZenginMetinRtf))
                    {
                        try { rtbIcerik.Rtf = secili.ZenginMetinRtf; }
                        catch { rtbIcerik.Text = secili.Icerik; }
                    }
                    else
                    {
                        rtbIcerik.Text = secili.Icerik;
                    }

                    _aktifGorevler = secili.Gorevler
                        .Select(g => new GorevMaddesi { Metin = g.Metin, Tamamlandi = g.Tamamlandi })
                        .ToList();

                    _gorevSekilRengi = Color.FromArgb(secili.GorevSekilRengiArgb);

                    string sekilEslesme = cmbKutuSekli.Items.Cast<string>()
                        .FirstOrDefault(x => x.StartsWith(secili.GorevKutuSekli)) ?? "Daire (○)";
                    cmbKutuSekli.SelectedItem = sekilEslesme;
                    GorevListesiniYenile();

                    lblTarihBilgisi.Text = $"Oluşturma: {secili.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son: {secili.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";

                    DuzenlemeModuAyarla(false);
                    BicimButonlariniGuncelle();
                    DurumGuncelle($"'{secili.Baslik}' açıldı. Düzenlemek için 'Düzenle' butonuna basın.", true);
                }
            };

            // Biçimlendirme Olayları
            rtbIcerik.SelectionChanged += (s, e) => BicimButonlariniGuncelle();

            btnKalin.Click += (s, e) => StilDegistir(FontStyle.Bold);
            btnItalik.Click += (s, e) => StilDegistir(FontStyle.Italic);
            btnAltiCizili.Click += (s, e) => StilDegistir(FontStyle.Underline);

            cmbFontBoyutu.SelectedIndexChanged += (s, e) =>
            {
                if (float.TryParse(cmbFontBoyutu.SelectedItem?.ToString(), out float yeniBoyut))
                {
                    Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
                    rtbIcerik.SelectionFont = new Font(mevcut.FontFamily, yeniBoyut, mevcut.Style);
                    rtbIcerik.Focus();
                }
            };

            btnYaziRengi.Click += (s, e) =>
            {
                using ColorDialog cd = new ColorDialog { Color = rtbIcerik.SelectionColor };
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    rtbIcerik.SelectionColor = cd.Color;
                    rtbIcerik.Focus();
                }
            };

            // Yapılacaklar Görev Ekleme / Tamamlama / Silme
            btnGorevEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtYeniGorev.Text)) return;
                _aktifGorevler.Add(new GorevMaddesi { Metin = txtYeniGorev.Text.Trim(), Tamamlandi = false });
                txtYeniGorev.Clear();
                GorevListesiniYenile();
            };

            txtYeniGorev.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnGorevEkle.PerformClick();
                }
            };

            lstGorevler.Click += (s, e) =>
            {
                if (!_duzenlemeAcik) return;
                if (lstGorevler.SelectedItem is GorevMaddesi gorev)
                {
                    gorev.Tamamlandi = !gorev.Tamamlandi;
                    lstGorevler.Invalidate();
                }
            };

            btnGorevSil.Click += (s, e) =>
            {
                if (lstGorevler.SelectedItem is GorevMaddesi gorev)
                {
                    _aktifGorevler.Remove(gorev);
                    GorevListesiniYenile();
                }
            };

            btnYeniNot.Click += (s, e) => FormuSifirla();

            btnKaydet.Click += (s, e) =>
            {
                try
                {
                    string baslik = txtBaslik.Text;
                    string kategori = cmbKategoriSecim.SelectedItem?.ToString() ?? "Genel";
                    string kutuSekli = (cmbKutuSekli.SelectedItem?.ToString() ?? "Daire").Split(' ')[0];

                    string icerik = kategori == "Yapılacaklar"
                        ? string.Join(Environment.NewLine, _aktifGorevler.Select(g => $"{(g.Tamamlandi ? "[✔]" : "[ ]")} {g.Metin}"))
                        : rtbIcerik.Text;

                    string rtf = rtbIcerik.Rtf;
                    var gorevKopyasi = _aktifGorevler
                        .Select(g => new GorevMaddesi { Metin = g.Metin, Tamamlandi = g.Tamamlandi })
                        .ToList();

                    if (_seciliNotId == null)
                    {
                        var eklenen = _depo.Ekle(baslik, icerik, rtf, kategori, gorevKopyasi, kutuSekli, _gorevSekilRengi.ToArgb());
                        _seciliNotId = eklenen.Id;
                        DurumGuncelle($"'{eklenen.Baslik}' başarıyla kaydedildi.", true);
                    }
                    else
                    {
                        _depo.Guncelle(_seciliNotId.Value, baslik, icerik, rtf, kategori, gorevKopyasi, kutuSekli, _gorevSekilRengi.ToArgb());
                        DurumGuncelle($"'{baslik.Trim()}' güncellendi.", true);
                    }

                    ListeyiYenile();
                    DuzenlemeModuAyarla(false);

                    var kayitSonuc = _depo.Kaydet();
                    DurumGuncelle(kayitSonuc.Mesaj, kayitSonuc.Basarili);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Kayıt Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnDuzenle.Click += (s, e) =>
            {
                DuzenlemeModuAyarla(!_duzenlemeAcik);
                DurumGuncelle(_duzenlemeAcik ? "Düzenleme modu açıldı." : "Not salt okunur olarak kilitlendi.", true);
            };

            btnSil.Click += (s, e) =>
            {
                if (_seciliNotId == null)
                {
                    MessageBox.Show("Silmek için önce sol listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var onay = MessageBox.Show("Seçili notu kalıcı olarak silmek istediğinize emin misiniz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes && _depo.Sil(_seciliNotId.Value))
                {
                    FormuSifirla();
                    ListeyiYenile();
                    var kayitSonuc = _depo.Kaydet();
                    DurumGuncelle($"Not silindi. {kayitSonuc.Mesaj}", kayitSonuc.Basarili);
                }
            };

            btnDisaAktarTxt.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text) && _aktifGorevler.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak bir içerik bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var geciciNot = new Not
                {
                    Baslik = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Basliksiz_Not" : txtBaslik.Text.Trim(),
                    Icerik = rtbIcerik.Text,
                    Kategori = cmbKategoriSecim.SelectedItem?.ToString() ?? "Genel",
                    Gorevler = _aktifGorevler,
                    OlusturmaTarihi = DateTime.Now,
                    DuzenlemeTarihi = DateTime.Now
                };

                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Düz Metin Dosyası (*.txt)|*.txt",
                    FileName = $"{geciciNot.Baslik.Replace(" ", "_")}.txt"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _depo.DisaAktarTxt(geciciNot, sfd.FileName);
                        DurumGuncelle("Not .txt dosyası olarak dışa aktarıldı.", true);
                        MessageBox.Show("Not başarıyla .txt dosyasına aktarıldı.", "Dışa Aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya yazma hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            this.FormClosing += (s, e) =>
            {
                if (chkOtomatikKayit.Checked) _depo.Kaydet();
            };
        }

        private void BaslangicVerileriniYukle()
        {
            var sonuc = _depo.Yukle();
            ListeyiYenile();
            FormuSifirla();
            DurumGuncelle(sonuc.Mesaj, sonuc.Basarili);
        }

        private void StilDegistir(FontStyle hedefStil)
        {
            Font mevcutFont = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            FontStyle yeniStil = mevcutFont.Style.HasFlag(hedefStil)
                ? mevcutFont.Style & ~hedefStil
                : mevcutFont.Style | hedefStil;

            rtbIcerik.SelectionFont = new Font(mevcutFont, yeniStil);
            BicimButonlariniGuncelle();
            rtbIcerik.Focus();
        }

        private void ListeyiYenile()
        {
            string arama = txtArama.Text;
            string kategori = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";
            var filtrelenmis = _depo.Filtrele(arama, kategori);

            lstNotlar.Items.Clear();
            foreach (var not in filtrelenmis)
            {
                lstNotlar.Items.Add(not);
            }

            lblNotSayisi.Text = $"{filtrelenmis.Count} Not";
        }

        private void GorevListesiniYenile()
        {
            lstGorevler.Items.Clear();
            foreach (var g in _aktifGorevler)
            {
                lstGorevler.Items.Add(g);
            }
        }

        private void FormuSifirla()
        {
            _seciliNotId = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            _aktifGorevler.Clear();
            GorevListesiniYenile();
            cmbKategoriSecim.SelectedIndex = 0;
            lblTarihBilgisi.Text = "Yeni Kayıt";
            DuzenlemeModuAyarla(true);
            BicimButonlariniGuncelle();
            txtBaslik.Focus();
            DurumGuncelle("Yeni not oluşturmaya hazır.", true);
        }

        private void DurumGuncelle(string mesaj, bool basarili)
        {
            lblDurum.Text = $"● {mesaj}";
            lblDurum.ForeColor = basarili ? _thmAccent : Color.FromArgb(220, 38, 38);
        }
    }
}