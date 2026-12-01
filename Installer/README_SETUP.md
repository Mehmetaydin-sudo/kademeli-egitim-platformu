# Taşınabilir Kurulum Paketi (Gömülü PostgreSQL 18) Hazırlama Rehberi

Bu kurulum paketi, son kullanıcı bilgisayarına ayrıca PostgreSQL kurmadan, yönetici izni (UAC) veya şifre sihirbazı göstermeden uygulamayı tek tıkla çalıştırmak için hazırlanmıştır.

## 3 Adımda Kurulum Dosyası (`Setup.exe`) Üretme

1. **PostgreSQL 18 Taşınabilir ZIP Paketini İndirin ve Yerleştirin:**
   - EnterpriseDB resmi indirme sayfasından **PostgreSQL 18 Windows x64 ZIP (binaries)** arşivini (`postgresql-18.x-x-windows-x64-binaries.zip`) indirin:
     https://www.enterprisedb.com/download-postgresql-binaries
   - ZIP arşivinin içindeki `pgsql/` klasörünü doğrudan şu konuma çıkarın:
     ```text
     Installer/Prerequisites/pgsql/
     ```
   - Çıkarma sonrasında `Installer/Prerequisites/pgsql/bin/initdb.exe` ve `Installer/Prerequisites/pgsql/bin/pg_ctl.exe` dosyalarının mevcut olduğunu doğrulayın. *(Bu klasör `.gitignore` içindedir, GitHub'a gönderilmez.)*

2. **Uygulamayı `Installer/publish` Klasörüne Yayınlayın:**
   Proje kök dizininde hazırlanan yayın betiğini çalıştırın:
   ```powershell
   .\Installer\publish.ps1
   ```
   *(Betik, projeyi `--self-contained true` olarak `win-x64` hedefiyle `Installer/publish/` altına derler ve varsa yerel `appsettings.json` dosyasını paketten temizler. Geliştirme sırasında kurulum almadan gömülü modu test etmek isterseniz `pgsql/` klasörünü doğrudan `bin/Debug/net8.0-windows/pgsql/` içine de kopyalayabilirsiniz.)*

3. **Inno Setup ile `Setup.exe` Paketini Derleyin:**
   - [Inno Setup 6](https://jrsoftware.org/isinfo.php) ile `Installer/setup.iss` dosyasını açıp derleyin (veya terminalden `ISCC.exe Installer\setup.iss` çalıştırın).
   - Yönetici izni ve harici servis gerektirmeyen taşınabilir kurulum dosyası `Installer/Output/` klasöründe oluşturulacaktır.
