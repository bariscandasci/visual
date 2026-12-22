# Visual Programming (C#) Bitirme Projesi – Çalışma Kağıdı

> **Proje Adı:** Kampüs Ekipman Takip Sistemi (`KampusEkipmanTakip`)  
> **Not Dağılımı:** İşlevsellik %15 | Arayüz %15 | Kod Kalitesi (OOP + DB) %20 | **Sunum & Kod Savunması %50**  
> **Sunum Süresi:** 10 Dakika (Canlı Demo + Tasarım/Veritabanı Anlatımı + Jüri Soruları)

---

## 1. 10 Dakikalık Sunum Akışı (Dakika Dakika Plan)

| Dakika | Bölüm | Ne Anlatacaksın? |
| :--- | :--- | :--- |
| **0:00 – 1:30** | **Problem & Fikir** | "Üniversite kulüplerinde kamera, çadır, projektör gibi ortak ekipmanlar kâğıtta veya WhatsApp'ta takip ediliyor ve kayboluyor. Biz bunu çözen, rol tabanlı bir masaüstü takip uygulaması yaptık." |
| **1:30 – 3:00** | **Sistem & OOP Tasarımı** | 4 ana model sınıfımız var (`User`, `Category`, `Equipment`, `Borrowing`). Hepsi `BaseEntity` soyut sınıfından kalıtım (Inheritance) alıyor ve `GetSummary()` metodunu eziyor (Polymorphism). Veritabanı işlerini tek merkezden `DatabaseHelper` sınıfı yönetiyor. |
| **3:00 – 4:30** | **Veritabanı (SQLite)** | 4 ilişkisel tablo (`Users`, `Categories`, `Equipments`, `Borrowings`). `Equipments` kategoriye, `Borrowings` ise hem ekipmana hem işlemi yapan kullanıcıya Foreign Key ile bağlı. |
| **4:30 – 8:00** | **Canlı Demo** | Uygulamayı çalıştır ve sırayla aşağıdakileri göster (Adım adım senaryo Bölüm 2'de). |
| **8:00 – 10:00** | **Soru – Cevap** | Hocanın/jürinin kod ve veritabanı sorularını yanıtla (Hazır cevaplar Bölüm 4'te). |

---

## 2. Canlı Demo Senaryosu (Sırayla Yapacakların)

1. **Giriş Ekranı (`LoginForm`):**
   - Önce `gorevli` / `1234` ile giriş yap. *"Şifreyi Göster"* kutucuğunu (`CheckBox`) göster.
   - `MainForm` açılınca **Admin Paneli** butonunun gri (pasif) olduğunu göster: *"Rol bazlı yetkilendirme çalıştığı için görevli hesabı admin paneline giremiyor."*
   - Çıkış yapıp tekrar `admin` / `1234` ile giriş yap. Artık **Admin Paneli** aktif!
2. **Ekipman Yönetimi (`EquipmentForm`):**
   - Tabloyu (`DataGridView`) göster, *"Sadece Müsait Olanlar"* `CheckBox`'ını işaretle.
   - Yeni bir ekipman ekle (Örn: *"DJI Gimbal"*, Kategori: `Kamera & Video`, Durum: `Yeni`, Ücret: `45`).
   - Tabloda yeni satıra tıkla, ücretini `50` yapıp **Güncelle** butonuna bas (CRUD: Create, Read, Update).
3. **Ödünç & İade (`BorrowForm`):**
   - Az önce eklediğin ekipmanı seç, öğrenci adı/telefonu yaz, `DateTimePicker` ile tarih seç. Gün sayısına göre tutarın otomatik hesaplandığını göster ve **Ekipmanı Ödünç Ver**'e bas.
   - Yukarıdaki `RadioButton` filtrelerinden *"Sadece Ödünçte"*yi seç.
   - Bir satırı seçip **Seçili Ekipmanı İade Al**'a bas -> Ekipmanın tekrar müsait olduğunu söyle.
4. **Raporlar & Dışa Aktar (`ReportsForm`):**
   - Kategori bazlı özet tabloyu ve alttaki çubuk grafiği göster.
   - **Excel / CSV Olarak Dışa Aktar** butonuna basıp masaüstüne kaydet.
5. **Ana Ekran (`MainForm`):**
   - Kapatıp ana ekrana dönünce üstteki 4 istatistik kartının otomatik güncellendiğini göster.

---

## 3. Hızlı Teknik Özet (Gereksinim Eşleştirme Tablosu)

Hoca *"Şu gereksinimi nerede kullandın?"* derse doğrudan yerini söyle:

- **OOP (Kalıtım & Polimorfizm):** `Models/BaseEntity.cs` (soyut temel sınıf) -> `User`, `Category`, `Equipment`, `Borrowing` sınıfları bundan miras alır (`: BaseEntity`) ve `GetSummary()` metodunu `override` eder.
- **Kapsülleme (Encapsulation):** Tüm özellikler `get; set;` property'leri ile tanımlı, `DatabaseHelper` içindeki `DbPath` ve `GetConnection()` `private` olarak gizlenmiştir.
- **Arayüz Kontrolleri:**
  - `TextBox`, `Label`, `Button`: Tüm formlarda.
  - `ComboBox`: Kategori/Durum seçimi (`EquipmentForm`), Ekipman seçimi (`BorrowForm`), Rol seçimi (`AdminForm`).
  - `CheckBox`: Şifreyi göster (`LoginForm`), Müsaitlik & filtre (`EquipmentForm`).
  - `RadioButton`: Tümü / Ödünçte / İade Edildi (`BorrowForm`).
  - `DateTimePicker`: Veriliş ve iade tarihleri (`BorrowForm`).
  - `DataGridView`: Ekipman, Ödünç, Admin ve Rapor formlarında.
  - `MenuStrip`, `Panel`, `GroupBox`: `MainForm` üst menüsü, dashboard kartları (`Panel`) ve form kutuları (`GroupBox`).
- **Veri Doğrulama & Hata Yönetimi:** Tüm formlarda boş alan ve sayı kontrolü (`decimal.TryParse`), veritabanı işlemlerinde `try-catch` blokları ve kullanıcıya `MessageBox` uyarıları.

---

## 4. Jüri / Hoca Soru-Cevap Bankası (En Çok Sorulan 10 Soru)

**1. Neden SQLite seçtin?**
> "Kurulum gerektirmeyen, tek bir `.db` dosyası olarak proje klasöründe çalışan bir veritabanı olduğu için taşınabilirliği yüksek. Farklı bilgisayarda sunum yaparken SQL Server servisi kurmaya gerek kalmadan doğrudan çalışıyor."

**2. Tablolar arasındaki ilişkileri (Foreign Key) anlatır mısın?**
> "4 tablomuz var: `Users`, `Categories`, `Equipments`, `Borrowings`. `Equipments` tablosundaki `CategoryId` alanı `Categories(Id)`'ye bağlı. `Borrowings` tablosunda ise hem `EquipmentId` (`Equipments`'a bağlı) hem de `CreatedByUserId` (`Users`'a bağlı) yabancı anahtarları var."

**3. SQL Injection'a karşı önlem aldın mı?**
> "Evet, `DatabaseHelper.cs` içindeki tüm SQL sorgularında string birleştirme yerine `cmd.Parameters.AddWithValue("@param", ...)` ile parametreli sorgu kullandım."

**4. Ekipman ödünç verilince iki tabloyu birden nasıl güncelliyorsun? Yarım kalırsa ne olur?**
> "`CreateBorrowing` ve `ReturnBorrowing` metotlarında `BeginTransaction()` kullandım. Hem `Borrowings` tablosuna kayıt ekleniyor hem de `Equipments` tablosunda `IsAvailable = 0` yapılıyor. Hata olursa `trans.Rollback()` ile ikisi de geri alınıyor."

**5. Neden `BaseEntity` sınıfı oluşturdun?**
> "Tüm varlık sınıflarında ortak olan `Id` ve `CreatedAt` alanlarını tekrar yazmamak için `abstract class BaseEntity` oluşturdum. Böylece OOP'deki Kalıtım (Inheritance) ve `override GetSummary()` ile Polimorfizm prensiplerini uyguladım."

**6. `Admin` ve `Staff` rolleri arasındaki fark nedir?**
> "`MainForm_Load` içinde `CurrentUser.Role` kontrol ediliyor. Kullanıcı `Staff` ise Admin Paneli butonu ve menüsü kapatılıyor (`Enabled = false`), ayrıca `EquipmentForm` içindeki Sil butonu pasif yapılıyor."

**7. Kategori silmeye çalışınca içinde ekipman varsa ne oluyor?**
> "Veritabanında `ON DELETE RESTRICT` kuralı var. `AdminForm`'da `try-catch` ile bu hatayı yakalayıp kullanıcıya *'Bu kategoriye bağlı ekipman olduğu için silinemez'* uyarısı gösteriyoruz."

**8. Günlük ücret ve toplam tutar nasıl hesaplanıyor?**
> "`BorrowForm`'daki `CalculateTotalCost()` metodu iki `DateTimePicker` arasındaki gün farkını alıyor (en az 1 gün kabul ediyor) ve seçili ekipmanın `DailyFee` değeriyle çarpıyor."

**9. Rapor grafiğini hangi kütüphaneyle çizdin?**
> "Harici paket yüklemeden C#'ın kendi GDI+ (`System.Drawing.Graphics`) kütüphanesiyle `pnlChart_Paint` olayında dinamik yatay çubuk grafik çizdirdim."

**10. CSV dışa aktarma neden Excel'de Türkçe karakterleri bozmuyor?**
> "`ReportsForm.cs` içinde `File.WriteAllText(..., new UTF8Encoding(true))` kullandım. `true` parametresi UTF-8 BOM eklediği için Excel Türkçe karakterleri (`ğ, ü, ş, ı, ö, ç`) sorunsuz açıyor."
