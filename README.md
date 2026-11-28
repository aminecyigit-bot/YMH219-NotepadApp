# YMH219-NotepadApp — Not Defteri ve Görev Yöneticisi Uygulaması

**Öğrenci Adı-Soyadı:** Amine Ceren Yiğit  
**Öğrenci Numarası:** 250541048  
**Ders:** Nesne Tabanlı Programlama (YMH 219)  
**GitHub:** [aminecyigit-bot](https://github.com/aminecyigit-bot)

---

## 1. Proje Adı ve Kısa Açıklama
**YMH219-NotepadApp**, kullanıcıların farklı kategoriler altında notlar oluşturabildiği, zengin metin biçimlendirme ve özel çizimli görev listeleri (`to-do`) hazırlayabildiği, tüm verileri JSON formatında serileştirerek bilgisayarda kalıcı olarak saklayan ve düz metin (`.txt`) olarak dışa aktarabilen bir C# Windows Forms uygulamasıdır.

---

## 2. Kullanılan Teknoloji / NuGet Paketleri
* **Programlama Dili ve Çatı:** C# / .NET Windows Forms (WinForms)
* **Dosya İşlemleri (File I/O):** `System.IO` (`File`, `StreamWriter`, `Path`)
* **Serileştirme:** `System.Text.Json` (`JsonSerializer`, `JsonSerializerOptions`)
* **Özel Arayüz Çizimi (GDI+):** `System.Drawing` ve `GraphicsPath` ile özel çizimli (`OwnerDrawFixed`) not kartları ve özelleştirilebilir şekilli görev satırları
* **Harici NuGet Paketi:** Harici paket bağımlılığı bulunmamaktadır; tamamen yerleşik .NET kütüphaneleri kullanılmıştır.

---

## 3. Uygulamanın Temel Özellikleri
* **Kalıcı JSON Serileştirme:** Eklenen, güncellenen veya silinen her not ve görev listesi otomatik olarak `notlar.json` dosyasına serileştirilir; uygulama kapatılıp yeniden açıldığında veriler eksiksiz geri yüklenir.
* **Hata Yönetimi:** Kayıt dosyası bulunamadığında yeni oturum başlatılır; JSON dosyası bozulmuşsa uygulama çökmeden bozuk dosyanın `.bak` yedeği alınır ve kullanıcı bilgilendirilir.
* **Kategoriye Özel Sayfa Yapısı (`Yapılacaklar` Modu):**
  * Standart kategorilerde (`Genel`, `Ders Notları`, `Proje`, `Kişisel`) kalın (`B`), italik (`I`), altı çizili (`U`), yazı boyutu ve yazı rengi destekli `RichTextBox` editörü sunulur.
  * `Yapılacaklar` kategorisi seçildiğinde el yazısı başlıklı çizgili `to-do` sayfası açılır; kullanıcı görev ekleyip tamamlandı olarak işaretleyebilir ve madde şeklini (`Daire`, `Kare`, `Kalp`, `Yıldız`, `Dikdörtgen`) ile şekil rengini özelleştirebilir.
* **Kontrollü Düzenleme Kilidi:** Kayıtlı notlar kazara değişikliği önlemek için salt okunur açılır; **Düzenle / Kilitle** butonuyla düzenleme yetkisi açılıp kapatılabilir.
* **Tema ve Arka Plan Özelleştirme:** `Ferah Açık`, `Pastel Lavanta`, `Adaçayı Yeşili` ve `Gece Modu` temalarının yanı sıra özel sayfa arka plan rengi seçimi yapılabilir.
* **Arama, Filtreleme ve Dışa Aktarma:** Başlık, içerik veya görev metnine göre canlı arama, kategoriye göre filtreleme ve seçili notu `StreamWriter` ile `.txt` dosyasına aktarma işlevi bulunur.

---

## 4. Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/aminecyigit-bot/YMH219-NotepadApp.git](https://github.com/aminecyigit-bot/YMH219-NotepadApp.git)