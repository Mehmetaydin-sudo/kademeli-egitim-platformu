# 🎓 Kademeli Eğitim Platformu

Öğretmenlerin ve öğrencilerin **herhangi bir ders, branş veya uzmanlık alanı** için kendi soru paketlerini kolayca yükleyebildiği; **Kolay, Orta ve Zor** kademeli zorluk seviyeleri ile başarı barajı sistemini birleştiren, **%100 çevrimdışı** çalışan masaüstü eğitim ve sınav platformu.

---

## 🎯 Projenin Amacı

Kademeli Eğitim Platformu; öğrencilerin konuları ezberlemek yerine sıfırdan uzmanlığa doğru adım adım kavramasını hedefleyen genel amaçlı bir öğrenme ortamıdır. Matematikten yabancı dile, fen bilimlerinden hukuka veya mesleki derslere kadar **her alana uyarlanabilir**:

- Öğretmenler ve eğitmenler mevcut ders notlarını veya testlerini ekstra teknik formatla uğraşmadan (`.docx`, `.pdf`, `.xlsx`, `.csv`) platforma aktarabilir.
- Öğrenciler internet bağlantısına ihtiyaç duymadan kendi bilgisayarlarında kademeli sınavlara girer, yanlış yaptıkları sorularda hatanın sebebini anında öğrenir ve performans karneleriyle eksik konularını takip eder.
- İlk kurulumda veritabanına **623+ hazır soru** (Görsel Programlama 200, Veri Tabanları 200, Siber Güvenlik 200 ve çekirdek kod soruları) ve her yanlış şık için pedagojik **"Neden Yanlış?"** açıklamaları otomatik olarak yüklenir.

---

## 🚀 Öne Çıkan Özellikler

* **Her Alan İçin Kendi Soru Paketini Yükleme (`.docx`, `.pdf`, `.xlsx`, `.csv`):**
  * **Word (`.docx`) ve PDF (`.pdf`):** `DocumentFormat.OpenXml` ve `UglyToad.PdfPig` ile tamamen çevrimdışı olarak klasik test belgelerini, toplu cevap anahtarlarını (`1-B, 2-A` / `1. B`) ve Word tablolarını (`Soru | A | B | C | D | Cevap | Zorluk | Açıklama`) otomatik ayrıştırır.
  * **Önizleme ve Doğrulama Ekranı:** `.docx` veya `.pdf` seçildiğinde sorular veritabanına yazılmadan önce önizleme ekranında listelenir; `SoruDogrulayici` ile eksik şıklı veya cevapsız sorular vurgulanır ve yalnızca kullanıcının onayladığı geçerli sorular aktarılır.
  * **Excel (`.xlsx`) ve `.csv`:** `ClosedXML` ile toplu soru içe/dışa aktarım ve USB soru paketi üretimi (`tools/SoruPaketleyici`) desteklenir. Tüm içe aktarımlar mevcut ilerlemeyi ezmeden `NpgsqlTransaction` içinde çalışır.
* **Pedagojik "Neden Yanlış?" Açıklaması:** Yanlış bir şık seçildiğinde yalnızca doğru cevabı göstermekle kalmaz; hatanın kaynağını sade ve öğretici bir dille anında açıklar.
* **Kademeli Zorluk Geçişi ve Seviye Barajı Kuralları:**
  * **Kolay Seviye:** Her zaman açıktır; temel kavramların pekiştirilmesi için başlangıç adımıdır.
  * **Kolay → Orta Geçişi (%70 Başarı Barajı):** Katı engel yerine **Seviye Geçiş Ara Sınavı** uygulanır; baraj aşıldığında Orta seviye kilidi kalıcı olarak açılır.
  * **Orta → Zor Geçişi (%75 Başarı Barajı):** Orta → Zor Seviye Geçiş Ara Sınavı başarıyla tamamlandığında ileri seviye (Zor mod) kilidi kalıcı olarak açılır.
* **İstatistik, Zayıf Konu Tespiti ve Performans Karnesi Dışa Aktarma:**
  * Modül/konu bazlı başarı yüzdeleri, sınav geçmişi ve yanlış yapılan sorular kalıcı olarak kaydedilir.
  * Yanlış cevaplar (soru metni, verilen cevap, doğru cevap ve pedagojik açıklama) **Hata ve Performans Karnesi** olarak izlenir ve `.txt` raporu halinde dışa aktarılabilir.
  * Her sınavda sorular ve şıklar karıştırılır (`SoruGorunumu`), klavye kısayolları (`1`–`4` ve `Enter`) ve ipucu jetonu sistemi öğrenme deneyimini destekler.
* **Sadeleştirilmiş Arayüz ve Seçilebilir Ara Sınavlar Listesi:**
  * Ana ekran, tekrar eden karmaşık kartlar kaldırılarak 3 temiz bölüme sadeleştirilmiştir (Üst Çubuk, 3 Ders Modülü Kartı ve Alt İki Sütunlu Kademe/Ara Sınav Alanı).
  * Ara sınavlar ders kartlarının altından ayrılmış; tüm Modül Ara Sınavları ve Seviye Geçiş Ara Sınavları tek bir **seçilebilir Ara Sınavlar Listesi** halinde sunulmuştur.
* **Test Sürümü (5–6 Soru Modu):**
  * Tüm kademe geçişlerini, ara sınavları, puanlamayı, hata karnesini ve rozetleri hızlıca test edebilmek için **Test Sürümü** (`Normal: 6 soru`, `Ara Sınav / Seviye Geçiş: 5 soru`) bulunur.
  * Sol menüdeki **🧪 Test Sürümü** anahtarı, `--test` / `--test-surumu` komut satırı parametresi, `KEP_TEST_SURUMU=1` ortam değişkeni veya `appsettings.json` (`UygulamaModu:TestSurumu`) ile açılabilir; gerçek kullanıcı ilerlemesinden izole bir test profili (`test:` öneki) kullanır ve tek tıkla sıfırlanabilir.
* **İlişkisel Veritabanı ER Diyagramı ve Uygulama İçi Görsel Diyagram:**
  * PostgreSQL 18 şeması klasik bağımsız tablolar yerine **9 ilişkisel tablo ve 11 Foreign Key (FK)** kısıtıyla 3NF ER diyagramı yapısındadır ([database/VERITABANI_DIYAGRAMI.md](database/VERITABANI_DIYAGRAMI.md)).
  * Uygulama içindeki **🗄️ Veritabanı Diyagramı** ekranı (`VeritabaniDiyagramFormu`), tüm tabloları, PK/FK anahtarlarını, 1:N / 1:0..1 ilişkilerini ve canlı kayıt sayılarını interaktif görsel diyagram olarak çizer; PNG ve Mermaid çıktısı verir.
* **%100 Çevrimdışı Yerel Masaüstü Mimarisi:**
  * Harici sunucu veya internet bağlantısı gerektirmez; Windows Forms (.NET 8) üzerinde yerel **PostgreSQL 18 (`Npgsql`)** veritabanıyla çalışır.
  * Parola ve hassas özetleme işlemlerinde `BCrypt.Net-Next` (tuzlu özetleme), tüm SQL sorgularında ise SQL Injection'a karşı parametreli sorgular kullanılır.

---

## 🛠️ Kurulum ve Başlangıç

### ⚡ Son Kullanıcı İçin Tek Tıkla Kurulum (Önerilen)
Harici **.NET 8** veya **PostgreSQL 18** kurulumu, yönetici izni (UAC) veya şifre yapılandırması **gerektirmez**:

1. [Releases](https://github.com/Mehmetaydin-sudo/kademeli-egitim-platformu/releases) sayfasından **`KademeliEgitimPlatformu_Setup_v1.1.0.exe`** dosyasını indirin ve çalıştırın.
2. Kurulum tamamlandığında **Kademeli Eğitim Platformu** kısayolundan uygulamayı başlatın.
3. İlk açılışta gömülü taşınabilir **PostgreSQL 18** veritabanı `%LocalAppData%\KademeliEgitimPlatformu\pgdata` altında otomatik hazırlanır, 623+ hazır soru yüklenir ve doğrudan ana ekran açılır.
4. Kendi `Setup.exe` paketinizi derlemek için [Installer/README_SETUP.md](Installer/README_SETUP.md), Windows 11 Akıllı Uygulama Denetimi (Smart App Control) için dijital kod imzalama kurulumunda ise [Installer/KOD_IMZALAMA_REHBERI.md](Installer/KOD_IMZALAMA_REHBERI.md) ve [SECURITY.md](SECURITY.md) belgelerini inceleyin.

---

### 💻 Geliştirici Kurulumu (Kaynak Koddan Derleme)

#### Gereksinimler
* **İşletim Sistemi:** Windows 10 veya Windows 11
* **SDK:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* **Veritabanı:** Yerel **PostgreSQL 18** (`localhost:5432`) *(veya gömülü mod için `Installer/Prerequisites/pgsql/`)*

#### 1. Projeyi Klonlama
```bash
git clone https://github.com/Mehmetaydin-sudo/kademeli-egitim-platformu.git
cd kademeli-egitim-platformu
```

#### 2. Veritabanı ve Şema Hazırlığı
Yerel PostgreSQL 18 üzerinde `kademeli_egitim` veritabanını oluşturun ve `database/schema.sql` dosyasını çalıştırın (uygulama açılışında eksik tabloları da otomatik doğrular):

```bash
psql -U postgres -h localhost -p 5432 -c "CREATE DATABASE kademeli_egitim WITH ENCODING 'UTF8';"
psql -U postgres -h localhost -p 5432 -d kademeli_egitim -f database/schema.sql
```

#### 3. Bağlantı Yapılandırması (`appsettings.example.json` → `appsettings.json`)
Proje kök dizinindeki `appsettings.example.json` dosyasını `appsettings.json` adıyla kopyalayın ve yerel PostgreSQL parolanızı girin (`appsettings.json` güvenlik gereği `.gitignore` içindedir):

```powershell
Copy-Item appsettings.example.json appsettings.json
```

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=kademeli_egitim;Username=postgres;Password=BURAYA_SIFRE_GELECEK"
  }
}
```

#### 4. Derleme, Çalıştırma ve Test
```bash
# Çözümü derle
dotnet build KademeliEgitimPlatformu.slnx

# Uygulamayı Standart Sürümde başlat (Normal: 15, Ara Sınav: 10 soru)
dotnet run --project KademeliEgitimPlatformu.csproj

# Uygulamayı Test Sürümünde başlat (Normal: 6, Ara Sınav: 5 soru)
dotnet run --project KademeliEgitimPlatformu.csproj -- --test

# Tüm xUnit birim ve entegrasyon testlerini çalıştır
dotnet test tests/KademeliEgitimPlatformu.Tests/KademeliEgitimPlatformu.Tests.csproj
```

---

## 📄 Desteklenen Soru Yükleme Formatları

### Word (`.docx`) ve PDF (`.pdf`)
* **Soru Başlangıcı:** `1.`, `1)`, `Soru 1:` vb.
* **Şıklar:** `A)`, `A.`, `a)` … `D)` / `D.` (alt alta veya aynı satırda).
* **Doğru Cevap:** `Cevap: B`, `Doğru Cevap: B`, `Yanıt: B` satırları veya belge sonunda toplu cevap anahtarı (`Cevap Anahtarı: 1-B, 2-A` ya da `1. B` / `2. A`).
* **Opsiyonel Alanlar:** `Zorluk:` (`Kolay`/`Orta`/`Zor` — varsayılan `Orta`), `Modül:` (yoksa önizleme ekranında seçilen modül), `Açıklama:` / `Neden Yanlış:`, `Kod:`, `Etiket:`.
* **Word Tablosu:** `Soru | A | B | C | D | Cevap | Zorluk | Açıklama` sütunları otomatik algılanır.

### Excel (`.xlsx`) ve `.csv`
Sütun sırası: `Disiplin`, `Zorluk`, `Etiket`, `Baslik`, `KodBlogu`, `SecenekA`, `SecenekB`, `SecenekC`, `SecenekD`, `DogruSecenekIndex`, `AciklamaA`, `AciklamaB`, `AciklamaC`, `AciklamaD`.

---

## 👥 Ekip ve Katkı Rehberi

### Proje Ekibi
* **Mehmet Aydın** ([@Mehmetaydin-sudo](https://github.com/Mehmetaydin-sudo)) — Proje Lideri, Yazılım Mimarisi & Veritabanı
* **Yağız Domaç** — Arayüz (UI/UX) Tasarımı, Oyunlaştırma & Testler
* **Ünal Küçük** — İçerik Mimarisi, Soru Havuzu & Pedagojik Açıklamalar
* **İsmail Can Şal** — Modül Geliştirme, Senaryolar & Kalite Kontrol

### Branch ve Pull Request İş Akışı
`main` dalı korumalıdır; doğrudan `main` dalına push veya merge yapılmaz. Tüm ekip üyeleri aşağıdaki akışı izler:

1. **Güncel daldan yeni görev dalı açın:**
   ```bash
   git checkout main
   git pull origin main
   git checkout -b gorev/kisa-gorev-adi
   ```
   *(Örnek: `gorev/pdf-onizleme`, `gorev/karne-filtreleme`, `gorev/yeni-modul-ekleme`)*
2. **Kurallara uygun geliştirme yapın:**
   * `*.Designer.cs` dosyalarını açık onay olmadan düzenlemeyin; arayüz değişikliklerini ilgili formun `.cs` code-behind dosyasında yapın.
   * Veritabanı işlemlerini `Services/` katmanı üzerinden, parametreli Npgsql sorguları ve `using` bloklarıyla yürütün.
   * Proje kurallarının tamamı için [GEMINI.md](GEMINI.md) dosyasına bakın.
3. **Derleme ve test doğrulaması yapın:**
   ```bash
   dotnet build KademeliEgitimPlatformu.slnx
   dotnet test tests/KademeliEgitimPlatformu.Tests/KademeliEgitimPlatformu.Tests.csproj
   ```
4. **Dalınızı pushlayın ve Pull Request açın:**
   ```bash
   git push -u origin gorev/kisa-gorev-adi
   ```
   * GitHub üzerinden `gorev/...` dalından `main` (veya aktif geliştirme dalına) Pull Request açın.
   * CI (`Derle ve Test Et`) kontrollerinin yeşil geçmesini bekleyin ve `CODEOWNERS` kuralı gereği proje lideri **@Mehmetaydin-sudo** onayından sonra merge işlemini tamamlayın.

---

## 🗂️ Proje Yapısı

```text
KademeliEgitimPlatformu/
├── Assets/
│   └── app.ico                          # Çoklu çözünürlüklü (16–256 px) özel uygulama ve kurulum ikonu
├── database/
│   ├── schema.sql                       # PostgreSQL 18 ilişkisel (9 tablo, 11 FK) şeması ve v3->v4 migrasyonu
│   └── VERITABANI_DIYAGRAMI.md          # Mermaid ER diyagramı, PK/FK ve normalizasyon dokümantasyonu
├── Installer/
│   ├── publish.ps1                      # Self-contained (win-x64) yayınlama betiği
│   ├── setup.iss                        # Yönetici izni gerektirmeyen taşınabilir Inno Setup betiği
│   └── README_SETUP.md                  # 3 adımlı taşınabilir Setup.exe üretim rehberi
├── Models/                              # Soru, HavuzSoruKaydi, Kullanici, SinavTuru, SoruGorunumu, YanlisKaydi
├── Services/
│   ├── UygulamaModuServisi.cs           # Standart (15/10 soru) ve Test Sürümü (6/5 soru) çalışma modu yöneticisi
│   ├── VeritabaniDiyagramServisi.cs     # Canlı PostgreSQL 18 ER diyagram modeli, FK doğrulama ve Mermaid üretici
│   ├── SoruHavuzu/
│   │   ├── GorselProgramlamaSorulari.cs # 200 Görsel Programlama sorusu (Kolay/Orta/Zor/Ara Sınav)
│   │   ├── VeriTabaniSorulari.cs        # 200 Veri Tabanları sorusu (Kolay/Orta/Zor/Ara Sınav)
│   │   └── SiberGuvenlikSorulari.cs     # 200 Siber Güvenlik sorusu (Kolay/Orta/Zor/Ara Sınav)
│   ├── HazirSoruHavuzuServisi.cs        # Hazır havuz dönüştürücü, "Neden Yanlış?" normalleştirme ve dengeli oturum seçimi
│   ├── YerelPostgresYoneticisi.cs       # Gömülü / taşınabilir PostgreSQL 18 başlatma, initdb ve kapanış yöneticisi
│   ├── UygulamaIkonu.cs                 # Gömülü uygulama simgesi önbelleği ve tüm formlara ikon uygulama yardımcısı
│   ├── VeritabaniBaglantisi.cs          # Gömülü mod + appsettings.json + Npgsql merkezi bağlantı yönetimi
│   ├── SoruServisi.cs                   # PostgreSQL soru havuzu (623+ hazır soru) + ClosedXML (.xlsx/.csv)
│   ├── BelgeSoruDonusturucu.cs          # Çevrimdışı Word (.docx) ve PDF (.pdf) ayrıştırıcı
│   ├── SoruDogrulayici.cs               # Merkezi soru alan/şık/cevap doğrulama kuralları
│   ├── KademeServisi.cs                 # Kademeli seviye geçiş ve başarı barajı kuralları
│   ├── IlerlemeServisi.cs               # İlerleme ve seviye geçiş ara sınav kayıtları
│   ├── KarneServisi.cs                  # Yanlış cevap takibi ve performans karnesi raporu
│   ├── KullaniciServisi.cs              # BCrypt.Net-Next tuzlu parola yönetimi
│   ├── PuanlamaServisi.cs               # Başarı hesaplama servisi
│   └── SimulatorServisi.cs              # Uygulamalı kod analizi bileşeni
├── tools/SoruPaketleyici/               # CLI tabanlı .xlsx / .csv soru paketleyici
├── tests/KademeliEgitimPlatformu.Tests/ # xUnit birim ve entegrasyon testleri
├── BelgeOnizlemeFormu.cs                # .docx / .pdf önizleme ve doğrulama penceresi
├── VeritabaniDiyagramFormu.cs           # Uygulama içi interaktif görsel Veritabanı ER Diyagramı penceresi
├── Form1.cs / Form1.AnaMenu.cs / Form1.Sinav.cs / Form1.Simulator.cs
├── appsettings.example.json             # Örnek veritabanı yapılandırması
└── KademeliEgitimPlatformu.csproj
```

---

## 📌 Sürüm Özeti (Changelog)

* **v1.1.0 (Güncel):** Sadeleştirilmiş arayüz, Test Sürümü (5–6 soru), seçilebilir Ara Sınavlar Listesi, İlişkisel ER Diyagramı mimarisi ve kapsamlı hata düzeltmeleri — Ana ekran tekrar eden kartlardan arındırılarak 3 ferah bölüme sadeleştirildi; ara sınavlar ders kartlarının altından ayrılıp tek bir seçilebilir **Ara Sınavlar Listesi**ne taşındı; özellikleri hızlıca doğrulamak için izole ilerlemeli **Test Sürümü (`Normal: 6 soru, Ara Sınav: 5 soru`)** (`Services/UygulamaModuServisi.cs`, sol menü anahtarı, `--test` CLI, `appsettings.json`) eklendi; PostgreSQL 18 şeması 9 ilişkisel tablo ve 11 aktif Foreign Key ile diyagram yapısına geçirildi (`database/schema.sql`, `database/VERITABANI_DIYAGRAMI.md`, `Services/VeritabaniDiyagramServisi.cs`, uygulama içi görsel `VeritabaniDiyagramFormu.cs`); çift FK kısıtı, eski kurulumlarda `yanlis_cevaplar.soru_id` migrasyonu/FK kaydı, Orta Mod kilidi açılmadan Orta→Zor geçiş sınavı seçimi, `VeritabaniAyarFormu` gömülü mod kaydet butonu, `SplitContainer` boyutlandırma, tema font yenileme ve `GorselProgramlamaSorulari` PDF altbilgi kalıntısı bugları düzeltildi (**120/120 xUnit testi**).
* **v1.0.1:** Siber Güvenlik 200 soruluk hazır soru havuzu, hata düzeltme ve kararlılık güncellemesi — `Services/SoruHavuzu/SiberGuvenlikSorulari.cs` ile 200 yeni Siber Güvenlik sorusu (50 Kolay, 50 Orta, 50 Zor, 50 Ara Sınav + 600 pedagojik "Neden Yanlış?" açıklaması), toplam **623+ hazır soru** ve `soruHavuzuSurumu: 3` otomatik veritabanı tohumlaması; `SimulatorServisi.VarsayilanGorevDogrula` ile Roslyn sözdizimi ağacı üzerinden gerçek görev doğrulaması, simülatörde tek seferlik XP olay kilidi (`SIM_GOREV_YETKIKONTROL`) ve gerçek ilerlemeye bağlı dinamik rozet kartları; `KademeServisi` ile normal/karma sınavlarda kademe kilidine uygun zorluk süzmesi ve Türkçe disiplin başlıkları; sınav şıklarında açık/koyu tema uyumluluğu ve rastgele 2 yanlış şık elemesi; pencere arka planda/simge durumundayken duraklayan çalışma süresi sayacı; kurulumda varsayılan işaretli masaüstü kısayolu, otomatik GitHub Release yayınlama ve **110/110 xUnit testi**.
* **v1.0.0:** İlk kararlı yayın — çoklu çözünürlüklü (16–256 px, şeffaf köşeli Fluent Design) özel uygulama ve kurulum ikonu (`Assets/app.ico`, `Services/UygulamaIkonu.cs`), tüm formlar ve açılış penceresinde marka bütünlüğü, son kullanıcı tek tıkla kurulum rehberi (`KademeliEgitimPlatformu_Setup_v1.0.0.exe`) ve **101/101 xUnit testi** ile tam doğrulama.
* **v0.9.6:** Gömülü PostgreSQL 18 uçtan uca kararlılık ve kurulum optimizasyonu — `YerelPostgresYoneticisi` içinde ilk açılışta çift tıklama/`initdb` yarış koşulunu önleyen süreçler arası `Mutex` kilidi, çoklu pencere kapanış koruması ve yol normalleştirmesi; `Program.cs` içine `FontOnbellegi` destekli ilk açılış bekleme penceresi (`ShowDialog`); `Installer/setup.iss` içinde `pgAdmin 4`/`doc`/`include`/`StackBuilder` hariç tutularak kurulum boyutunda **~826 MB (%85)** tasarruf; canlı E2E (soğuk/sıcak açılış, Türkçe/boşluklu yol, port çakışması, eski `postmaster.pid` kurtarma) ve **100/100 xUnit testi** ile doğrulandı.
* **v0.9.5:** Gömülü / taşınabilir PostgreSQL 18 ve tek tıkla kurulum (`Setup.exe`) altyapısı — `Services/YerelPostgresYoneticisi.cs` ile uygulama dizininde `pgsql\bin` bulunduğunda `%LocalAppData%\KademeliEgitimPlatformu\pgdata` altında sessiz `initdb`/`pg_ctl` başlatma (varsayılan port `5439`, meşgulse otomatik boş yerel port), otomatik `kademeli_egitim` veritabanı ve şema hazırlığı, şifre sihirbazı olmadan doğrudan ana ekrana geçiş ve kapanışta `pg_ctl stop -m fast` temizliği; yönetici izni gerektirmeyen (`PrivilegesRequired=lowest`) Inno Setup betiği (`Installer/setup.iss`), `Installer/publish.ps1`, `Installer/README_SETUP.md`, harici PostgreSQL + GitHub Actions CI/CD tam uyumu ve **100/100 xUnit testi**.
* **v0.9.2:** Genişletilmiş hazır soru havuzu ve pedagojik geri bildirim entegrasyonu — Ünal Küçük'ün hazırladığı **400 yeni soru** (`Görsel Programlama` 200 + `Veri Tabanları` 200; her seviye için 50 Kolay, 50 Orta, 50 Zor, 50 Ara Sınav) ile toplam **423+ hazır soru** ve **1.200+ pedagojik "Neden Yanlış?" açıklaması** PostgreSQL 18 `meta` sürüm takibiyle (`soruHavuzuSurumu`) mevcut kullanıcı verilerini ezmeden otomatik tohumlanır; `HazirSoruHavuzuServisi` ile şık karıştırma uyumlu açıklama normalleştirme, disiplin dengeli sınav oturumu seçimi (Normal: 15, Ara Sınav / Seviye Geçiş: 10 soru), kod bloğusuz sorularda dinamik sınav yerleşimi, `SoruHavuzuYonetimFormu` Ara Sınav filtresi ve **96/96 xUnit testi**.
* **v0.9.0:** Release adayı kullanıcı dostu özellik paketi — görsel PostgreSQL 18 ilk kurulum/bağlantı sihirbazı (`VeritabaniAyarFormu` + `Belgelerim\KademeliEgitimPlatformu\appsettings.json`), **Soru Havuzu Yönetimi** (`SoruHavuzuYonetimFormu`: arama, filtre, ekle/düzenle/sil, `.xlsx`/`.csv` dışa aktarma, tek tıkla örnek `.docx`/`.xlsx` şablonu oluşturma), belge önizlemede satır içi hızlı düzeltme (`SoruDuzenleFormu`), sınavdan çıkış onayı, sınav ilerleme çubuğu, Zor Seviye sınavı, 50 açık/koyu temada tam kontrast uyumu ve 86 xUnit testi.
* **v0.8.3:** Öğrenci profili, 8 kategorili (Bronz–Elmas) rozet vitrini ve takılabilir ünvanlar, XP/seviye çubuğu, günlük çalışma serisi, haftalık çalışma performansı grafiği, günlük görevler, 50 hazır tema + özel renk üretici ve PNG profil kartı dışa aktarma (`Services/KisisellestirmeServisi.cs`, `Form1.Kisisellestirme.cs`); tercihler PostgreSQL `meta` tablosunda saklanır, GDI+ font/kontrol sızıntıları giderildi ve 80/80 xUnit testi eklendi.
* **v0.8.2:** Genel sağlık kontrolü ve kararlılık iyileştirmeleri — `.docx`/`.pdf`/`.xlsx`/`.csv` içe aktarma ve önizleme modül değişiminde asenkron (`Task.Run`) işleme ile UI donma koruması, Türkçe Windows Excel ANSI (`Windows-1254`) `.csv` otomatik kodlama tespiti ve açık dosya (`FileShare.ReadWrite`) desteği, taranmış/boş PDF ile veri satırsız Word tablosu uyarıları, karne dışa aktarma hata yönetimi ve 75/75 xUnit regresyon testi.
* **v0.8.1:** Genel amaçlı **Kademeli Eğitim Platformu** konumlandırması; çevrimdışı Word (`.docx`) ve PDF (`.pdf`) soru dönüştürücü (`BelgeSoruDonusturucu`), merkezi `SoruDogrulayici`, kayıt öncesi önizleme ekranı (`BelgeOnizlemeFormu`), otomatik PostgreSQL şema kontrolü ve güvenli dosya yolu yönetimi.
* **v0.8.0:** Yerel PostgreSQL 18 (`Npgsql`), `BCrypt.Net-Next` tuzlu parola güvenliği, `ClosedXML` (`.xlsx`/`.csv`) veri aktarımı ve Seviye Geçiş Ara Sınavı sistemi.
* **v0.1.0 – v0.7.0:** WinForms (.NET 8) çekirdek arayüzü, kademeli zorluk kuralları, "Neden Yanlış?" pedagojik açıklamaları, hata karnesi ve xUnit test altyapısı.

---

## 📄 Lisans

Bu proje [MIT](LICENSE) lisansı ile lisanslanmıştır.
