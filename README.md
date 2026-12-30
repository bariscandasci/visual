# Kampüs Ekipman Takip Sistemi (C# Windows Forms + SQLite)

Üniversite öğrenci kulüplerinin kamera, mikrofon, kamp çadırı, Arduino seti gibi ortak ekipmanlarını öğrencilere ödünç verip geri almasını kolaylaştıran masaüstü uygulamasıdır.

## Nasıl Çalıştırılır? (Visual Studio 2022 - Windows)

1. `KampusEkipmanTakip.sln` dosyasına çift tıklayarak projeyi **Visual Studio 2022** ile açın.
2. İnternet bağlantınız varken projeyi derleyin (`Ctrl + Shift + B`) veya doğrudan **Start (F5)** tuşuna basın. NuGet (`Microsoft.Data.Sqlite`) paketini Visual Studio otomatik indirecektir.
3. Uygulama açıldığında `kampus_ekipman.db` SQLite veritabanı ve örnek veriler **otomatik olarak** oluşturulur.

## Hazır Giriş Bilgileri

- **Admin (Kulüp Başkanı):** Kullanıcı Adı: `admin` | Şifre: `1234` *(Tüm modüllere + Kategori/Kullanıcı yönetimine + Silme işlemine erişir)*
- **Görevli (Staff):** Kullanıcı Adı: `gorevli` | Şifre: `1234` *(Ekipman ekleme, ödünç/iade ve raporları görür; Admin paneline ve silme butonuna erişemez)*
