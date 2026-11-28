using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposuService _depo = new();
        private Guid? _seciliNotId = null;

        // Sol Panel Kontrolleri
        private TextBox txtArama = null!;
        private ComboBox cmbKategoriFiltre = null!;
        private ListBox lstNotlar = null!;
        private Label lblNotSayisi = null!;

        // Sağ Panel Kontrolleri
        private TextBox txtBaslik = null!;
        private ComboBox cmbKategoriSecim = null!;
        private RichTextBox rtbIcerik = null!;
        private Label lblTarihBilgisi = null!;
        private CheckBox chkOtomatikKayit = null!;

        // Biçimlendirme Butonları
        private Button btnKalin = null!;
        private Button btnItalik = null!;
        private Button btnAltiCizili = null!;

        // İşlem Butonları
        private Button btnYeniNot = null!;
        private Button btnKaydetGuncelle = null!;
        private Button btnSil = null!;
        private Button btnDisaAktarTxt = null!;
        private Button btnManuelJsonKaydet = null!;

        // Alt Durum Çubuğu
        private Label lblDurum = null!;

        private readonly string[] _kategoriler = { "Genel", "Ders Notları", "Proje", "Yapılacaklar", "Kişisel" };

        public Form1()
        {
            InitializeComponent();
            SetupCustomUI();
            BindEvents();
            BaslangicVerileriniYukle();
        }

        private void SetupCustomUI()
        {
            this.Text = "YMH219 - Akıllı Not Defteri (JSON Serileştirme & Dosya Yönetimi)";
            this.Size = new Size(1060, 700);
            this.MinimumSize = new Size(960, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 246, 250);
            this.Font = new Font("Segoe UI", 9.5F);

            // Alt Durum Çubuğu
            Panel statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.FromArgb(232, 237, 245),
                Padding = new Padding(14, 8, 14, 8)
            };

            lblDurum = new Label
            {
                Text = "● Hazır",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 64, 175),
                Location = new Point(14, 8)
            };
            statusPanel.Controls.Add(lblDurum);

            // Ana 2 Sütunlu Yerleşim (%38 Sol Liste, %62 Sağ Editör)
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12)
            };
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));

            // --- SOL PANEL: ARAMA, FİLTRE VE NOT LİSTESİ ---
            GroupBox grpSol = new GroupBox
            {
                Text = "  Kayıtlı Notlar  ",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            Font regularFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            Label lblAra = new Label { Text = "Ara:", AutoSize = true, Location = new Point(14, 32), Font = regularFont };
            txtArama = new TextBox
            {
                Location = new Point(55, 29),
                Width = 305,
                Font = regularFont,
                PlaceholderText = "Başlık veya içerikte ara..."
            };

            Label lblFiltre = new Label { Text = "Kategori:", AutoSize = true, Location = new Point(14, 66), Font = regularFont };
            cmbKategoriFiltre = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(82, 63),
                Width = 175,
                Font = regularFont
            };
            cmbKategoriFiltre.Items.Add("Tümü");
            cmbKategoriFiltre.Items.AddRange(_kategoriler);
            cmbKategoriFiltre.SelectedIndex = 0;

            lblNotSayisi = new Label
            {
                Text = "0 Not",
                AutoSize = true,
                Location = new Point(275, 66),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            lstNotlar = new ListBox
            {
                Location = new Point(14, 102),
                Size = new Size(346, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 62,
                BackColor = Color.White
            };
            lstNotlar.DrawItem += LstNotlar_DrawItem;

            grpSol.Controls.AddRange(new Control[]
            {
                lblAra, txtArama, lblFiltre, cmbKategoriFiltre, lblNotSayisi, lstNotlar
            });

            // --- SAĞ PANEL: NOT EDİTÖRÜ VE İŞLEMLER ---
            GroupBox grpSag = new GroupBox
            {
                Text = "  Not Düzenleyici  ",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            Label lblBaslik = new Label { Text = "Başlık:", AutoSize = true, Location = new Point(16, 32), Font = regularFont };
            txtBaslik = new TextBox
            {
                Location = new Point(76, 29),
                Width = 340,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                PlaceholderText = "Not başlığını girin..."
            };

            Label lblKat = new Label { Text = "Kategori:", AutoSize = true, Location = new Point(428, 32), Font = regularFont };
            cmbKategoriSecim = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(496, 29),
                Width = 115,
                Font = regularFont
            };
            cmbKategoriSecim.Items.AddRange(_kategoriler);
            cmbKategoriSecim.SelectedIndex = 0;

            // Zengin Metin Biçimlendirme Araç Çubuğu
            Panel formatBar = new Panel
            {
                Location = new Point(16, 66),
                Size = new Size(595, 36),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            btnKalin = CreateToolbarButton("B", new Point(8, 4), FontStyle.Bold);
            btnItalik = CreateToolbarButton("I", new Point(46, 4), FontStyle.Italic);
            btnAltiCizili = CreateToolbarButton("U", new Point(84, 4), FontStyle.Underline);

            chkOtomatikKayit = new CheckBox
            {
                Text = "Otomatik JSON Kayıt",
                Checked = true,
                AutoSize = true,
                Location = new Point(140, 8),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            lblTarihBilgisi = new Label
            {
                Text = "Yeni Not",
                AutoSize = false,
                Size = new Size(275, 24),
                Location = new Point(312, 7),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            formatBar.Controls.AddRange(new Control[]
            {
                btnKalin, btnItalik, btnAltiCizili, chkOtomatikKayit, lblTarihBilgisi
            });

            rtbIcerik = new RichTextBox
            {
                Location = new Point(16, 110),
                Size = new Size(595, 422),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Alt İşlem Butonları
            btnYeniNot = CreateActionButton("+ Yeni Not", new Point(16, 544), new Size(105, 38), Color.FromArgb(100, 116, 139), Color.White);
            btnKaydetGuncelle = CreateActionButton("✔ Notu Ekle", new Point(128, 544), new Size(135, 38), Color.FromArgb(34, 150, 80), Color.White);
            btnSil = CreateActionButton("🗑 Sil", new Point(270, 544), new Size(88, 38), Color.FromArgb(215, 58, 73), Color.White);
            btnDisaAktarTxt = CreateActionButton("📄 .txt Dışa Aktar", new Point(365, 544), new Size(125, 38), Color.FromArgb(25, 113, 225), Color.White);
            btnManuelJsonKaydet = CreateActionButton("💾 JSON Kaydet", new Point(497, 544), new Size(114, 38), Color.FromArgb(235, 175, 25), Color.Black);

            btnYeniNot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydetGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDisaAktarTxt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnManuelJsonKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            grpSag.Controls.AddRange(new Control[]
            {
                lblBaslik, txtBaslik, lblKat, cmbKategoriSecim,
                formatBar, rtbIcerik,
                btnYeniNot, btnKaydetGuncelle, btnSil, btnDisaAktarTxt, btnManuelJsonKaydet
            });

            mainGrid.Controls.Add(grpSol, 0, 0);
            mainGrid.Controls.Add(grpSag, 1, 0);

            this.Controls.Add(mainGrid);
            this.Controls.Add(statusPanel);
        }

        private static Button CreateToolbarButton(string text, Point location, FontStyle style)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = new Size(32, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, style),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderColor = Color.FromArgb(203, 213, 225), BorderSize = 1 }
            };
        }

        private static Button CreateActionButton(string text, Point location, Size size, Color backColor, Color foreColor)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstNotlar.Items.Count) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bgColor = isSelected ? Color.FromArgb(238, 244, 255) : Color.White;

            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            {
                g.FillRectangle(bgBrush, e.Bounds);
            }

            if (lstNotlar.Items[e.Index] is Not not)
            {
                int left = e.Bounds.Left + 8;
                int top = e.Bounds.Top + 6;

                // Kategori Rozeti (Köşeleri yuvarlatılmış)
                string katText = not.Kategori;
                Font badgeFont = new Font("Segoe UI", 8F, FontStyle.Bold);
                SizeF katSize = g.MeasureString(katText, badgeFont);
                Rectangle badgeRect = new Rectangle(left, top, (int)katSize.Width + 14, 20);

                using (GraphicsPath path = CreateRoundedRect(badgeRect, 6))
                using (SolidBrush badgeBg = new SolidBrush(Color.FromArgb(219, 234, 254)))
                using (SolidBrush badgeFg = new SolidBrush(Color.FromArgb(29, 78, 216)))
                {
                    g.FillPath(badgeBg, path);
                    g.DrawString(katText, badgeFont, badgeFg, badgeRect.X + 7, badgeRect.Y + 2);
                }

                // Tarih Bilgisi (Sağ Üst)
                string tarihText = not.TarihRozeti;
                Font dateFont = new Font("Segoe UI", 8F, FontStyle.Regular);
                SizeF dateSize = g.MeasureString(tarihText, dateFont);
                using (SolidBrush dateBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
                {
                    g.DrawString(tarihText, dateFont, dateBrush, e.Bounds.Right - dateSize.Width - 10, top + 2);
                }

                // Başlık (Alt Satır)
                Rectangle titleRect = new Rectangle(left, top + 25, e.Bounds.Width - 18, 22);
                Font titleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                TextRenderer.DrawText(g, not.Baslik, titleFont, titleRect, Color.FromArgb(30, 41, 59),
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                // Alt Ayırıcı Çizgi
                using (Pen linePen = new Pen(Color.FromArgb(226, 232, 240)))
                {
                    g.DrawLine(linePen, e.Bounds.Left + 6, e.Bounds.Bottom - 1, e.Bounds.Right - 6, e.Bounds.Bottom - 1);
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

        private void BaslangicVerileriniYukle()
        {
            var sonuc = _depo.Yukle();
            ListeyiYenile();
            DurumGuncelle(sonuc.Mesaj, sonuc.Basarili);

            if (!sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Dosya Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BindEvents()
        {
            // Arama ve Kategori Filtresi
            txtArama.TextChanged += (s, e) => ListeyiYenile();
            cmbKategoriFiltre.SelectedIndexChanged += (s, e) => ListeyiYenile();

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

                    lblTarihBilgisi.Text = $"Oluşturma: {secili.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son: {secili.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
                    btnKaydetGuncelle.Text = "✔ Güncelle";
                    btnSil.Enabled = true;
                }
            };

            // Biçimlendirme Butonları
            btnKalin.Click += (s, e) => StilDegistir(FontStyle.Bold);
            btnItalik.Click += (s, e) => StilDegistir(FontStyle.Italic);
            btnAltiCizili.Click += (s, e) => StilDegistir(FontStyle.Underline);

            // Yeni Not Formunu Temizle
            btnYeniNot.Click += (s, e) => FormuSifirla();

            // Not Ekle veya Güncelle
            btnKaydetGuncelle.Click += (s, e) =>
            {
                try
                {
                    string baslik = txtBaslik.Text;
                    string icerik = rtbIcerik.Text;
                    string rtf = rtbIcerik.Rtf;
                    string kategori = cmbKategoriSecim.SelectedItem?.ToString() ?? "Genel";

                    if (_seciliNotId == null)
                    {
                        var eklenen = _depo.Ekle(baslik, icerik, rtf, kategori);
                        _seciliNotId = eklenen.Id;
                        btnKaydetGuncelle.Text = "✔ Güncelle";
                        DurumGuncelle($"'{eklenen.Baslik}' başlıklı not eklendi.", true);
                    }
                    else
                    {
                        _depo.Guncelle(_seciliNotId.Value, baslik, icerik, rtf, kategori);
                        DurumGuncelle($"'{baslik.Trim()}' başlıklı not güncellendi.", true);
                    }

                    ListeyiYenile();

                    if (chkOtomatikKayit.Checked)
                    {
                        var kayitSonuc = _depo.Kaydet();
                        DurumGuncelle(kayitSonuc.Mesaj, kayitSonuc.Basarili);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // Not Silme
            btnSil.Click += (s, e) =>
            {
                if (_seciliNotId == null)
                {
                    MessageBox.Show("Silmek için önce listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var onay = MessageBox.Show("Seçili notu kalıcı olarak silmek istiyor musunuz?", "Silme Onayı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes && _depo.Sil(_seciliNotId.Value))
                {
                    FormuSifirla();
                    ListeyiYenile();

                    if (chkOtomatikKayit.Checked)
                    {
                        var kayitSonuc = _depo.Kaydet();
                        DurumGuncelle($"Not silindi. {kayitSonuc.Mesaj}", kayitSonuc.Basarili);
                    }
                    else
                    {
                        DurumGuncelle("Not listeden silindi (JSON kaydı bekleniyor).", true);
                    }
                }
            };

            // Düz Metin (.txt) Olarak Dışa Aktarma
            btnDisaAktarTxt.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
                {
                    MessageBox.Show("Dışa aktarılacak bir not içeriği bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var geciciNot = new Not
                {
                    Baslik = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Basliksiz_Not" : txtBaslik.Text.Trim(),
                    Icerik = rtbIcerik.Text,
                    Kategori = cmbKategoriSecim.SelectedItem?.ToString() ?? "Genel",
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
                        DurumGuncelle($"Not .txt dosyası olarak dışa aktarıldı: {sfd.FileName}", true);
                        MessageBox.Show("Not başarıyla .txt dosyasına aktarıldı.", "Dışa Aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya yazma hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            // Manuel JSON Kaydetme
            btnManuelJsonKaydet.Click += (s, e) =>
            {
                var sonuc = _depo.Kaydet();
                DurumGuncelle(sonuc.Mesaj, sonuc.Basarili);
                if (!sonuc.Basarili)
                {
                    MessageBox.Show(sonuc.Mesaj, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Kapanırken Otomatik Kaydet
            this.FormClosing += (s, e) =>
            {
                if (chkOtomatikKayit.Checked)
                {
                    _depo.Kaydet();
                }
            };
        }

        private void StilDegistir(FontStyle hedefStil)
        {
            Font mevcutFont = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            FontStyle yeniStil = mevcutFont.Style.HasFlag(hedefStil)
                ? mevcutFont.Style & ~hedefStil
                : mevcutFont.Style | hedefStil;

            rtbIcerik.SelectionFont = new Font(mevcutFont, yeniStil);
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

        private void FormuSifirla()
        {
            _seciliNotId = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            cmbKategoriSecim.SelectedIndex = 0;
            lblTarihBilgisi.Text = "Yeni Not";
            btnKaydetGuncelle.Text = "✔ Notu Ekle";
            txtBaslik.Focus();
            DurumGuncelle("Yeni not girişi için hazır.", true);
        }

        private void DurumGuncelle(string mesaj, bool basarili)
        {
            lblDurum.Text = $"● {mesaj}";
            lblDurum.ForeColor = basarili ? Color.FromArgb(30, 64, 175) : Color.FromArgb(185, 28, 28);
        }
    }
}