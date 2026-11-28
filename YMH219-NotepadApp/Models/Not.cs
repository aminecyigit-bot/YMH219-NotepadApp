using System;
using System.Collections.Generic;

namespace YMH219_NotepadApp.Models
{
    public class GorevMaddesi
    {
        public string Metin { get; set; } = string.Empty;
        public bool Tamamlandi { get; set; }
    }

    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string ZenginMetinRtf { get; set; } = string.Empty;
        public string Kategori { get; set; } = "Genel";
        public string GorevKutuSekli { get; set; } = "Daire"; // Daire, Kare, Kalp, Yıldız, Dikdörtgen
        public int GorevSekilRengiArgb { get; set; } = System.Drawing.Color.FromArgb(37, 99, 235).ToArgb();
        public List<GorevMaddesi> Gorevler { get; set; } = new();
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        public string TarihRozeti => DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");

        public override string ToString()
        {
            return $"[{Kategori}] {Baslik} ({TarihRozeti})";
        }
    }
}