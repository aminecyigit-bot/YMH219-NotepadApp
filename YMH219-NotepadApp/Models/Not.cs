using System;

namespace YMH219_NotepadApp.Models
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string ZenginMetinRtf { get; set; } = string.Empty;
        public string Kategori { get; set; } = "Genel";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        public string TarihRozeti => DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");

        public override string ToString()
        {
            return $"[{Kategori}] {Baslik} ({TarihRozeti})";
        }
    }
}