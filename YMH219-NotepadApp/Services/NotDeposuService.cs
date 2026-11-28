using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services
{
    public class NotDeposuService
    {
        private readonly string _dosyaYolu;
        private readonly JsonSerializerOptions _jsonOptions;

        public List<Not> Notlar { get; private set; } = new();

        public NotDeposuService(string dosyaAdi = "notlar.json")
        {
            _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public (bool Basarili, string Mesaj) Yukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                {
                    Notlar = new List<Not>();
                    return (true, "Kayıt dosyası bulunamadı; yeni not defteri oturumu başlatıldı.");
                }

                string jsonIcerik = File.ReadAllText(_dosyaYolu, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(jsonIcerik))
                {
                    Notlar = new List<Not>();
                    return (true, "Kayıt dosyası boş; yeni liste oluşturuldu.");
                }

                Notlar = JsonSerializer.Deserialize<List<Not>>(jsonIcerik, _jsonOptions) ?? new List<Not>();
                return (true, $"{Notlar.Count} adet not JSON dosyasından yüklendi.");
            }
            catch (JsonException ex)
            {
                string yedekYolu = _dosyaYolu + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                try { File.Copy(_dosyaYolu, yedekYolu, true); } catch { }
                Notlar = new List<Not>();
                return (false, $"Kayıt dosyası bozuk olduğu için yedeklendi ({ex.Message}).");
            }
            catch (Exception ex)
            {
                Notlar = new List<Not>();
                return (false, $"Notlar yüklenirken dosya hatası oluştu: {ex.Message}");
            }
        }

        public (bool Basarili, string Mesaj) Kaydet()
        {
            try
            {
                string jsonIcerik = JsonSerializer.Serialize(Notlar, _jsonOptions);
                File.WriteAllText(_dosyaYolu, jsonIcerik, Encoding.UTF8);
                return (true, $"Değişiklikler JSON dosyasına kaydedildi ({DateTime.Now:HH:mm:ss}).");
            }
            catch (Exception ex)
            {
                return (false, $"Dosyaya kaydetme hatası: {ex.Message}");
            }
        }

        public Not Ekle(string baslik, string icerik, string rtfIcerik, string kategori,
            List<GorevMaddesi>? gorevler = null, string kutuSekli = "Daire", int sekilRengiArgb = 0)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş bırakılamaz.");

            var yeniNot = new Not
            {
                Baslik = baslik.Trim(),
                Icerik = icerik,
                ZenginMetinRtf = rtfIcerik,
                Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim(),
                Gorevler = gorevler ?? new List<GorevMaddesi>(),
                GorevKutuSekli = kutuSekli,
                GorevSekilRengiArgb = sekilRengiArgb == 0 ? System.Drawing.Color.FromArgb(37, 99, 235).ToArgb() : sekilRengiArgb,
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };

            Notlar.Insert(0, yeniNot);
            return yeniNot;
        }

        public void Guncelle(Guid id, string baslik, string icerik, string rtfIcerik, string kategori,
            List<GorevMaddesi>? gorevler = null, string kutuSekli = "Daire", int sekilRengiArgb = 0)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş bırakılamaz.");

            var mevcut = Notlar.FirstOrDefault(n => n.Id == id)
                ?? throw new KeyNotFoundException("Güncellenecek not bulunamadı.");

            mevcut.Baslik = baslik.Trim();
            mevcut.Icerik = icerik;
            mevcut.ZenginMetinRtf = rtfIcerik;
            mevcut.Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
            mevcut.Gorevler = gorevler ?? new List<GorevMaddesi>();
            mevcut.GorevKutuSekli = kutuSekli;
            if (sekilRengiArgb != 0) mevcut.GorevSekilRengiArgb = sekilRengiArgb;
            mevcut.DuzenlemeTarihi = DateTime.Now;
        }

        public bool Sil(Guid id)
        {
            var silinecek = Notlar.FirstOrDefault(n => n.Id == id);
            if (silinecek == null) return false;
            return Notlar.Remove(silinecek);
        }

        public List<Not> Filtrele(string aramaMetni, string kategori)
        {
            IEnumerable<Not> sorgu = Notlar;

            if (!string.IsNullOrWhiteSpace(kategori) && kategori != "Tümü")
            {
                sorgu = sorgu.Where(n => n.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                string aranan = aramaMetni.Trim();
                sorgu = sorgu.Where(n =>
                    n.Baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    n.Icerik.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    n.Gorevler.Any(g => g.Metin.Contains(aranan, StringComparison.OrdinalIgnoreCase)));
            }

            return sorgu.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        public void DisaAktarTxt(Not not, string hedefDosyaYolu)
        {
            using StreamWriter writer = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8);
            writer.WriteLine($"Başlık           : {not.Baslik}");
            writer.WriteLine($"Kategori         : {not.Kategori}");
            writer.WriteLine($"Oluşturma Tarihi : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine($"Düzenleme Tarihi : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine(new string('-', 50));

            if (not.Kategori == "Yapılacaklar" && not.Gorevler.Count > 0)
            {
                foreach (var g in not.Gorevler)
                {
                    writer.WriteLine($"{(g.Tamamlandi ? "[✔]" : "[ ]")} {g.Metin}");
                }
            }
            else
            {
                writer.WriteLine(not.Icerik);
            }
        }
    }
}