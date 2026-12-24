using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace KademeliEgitimPlatformu.Services
{
    /// <summary>
    /// PostgreSQL 18 (kademeli_egitim) veritabanı bağlantılarını ve otomatik şema kurulumunu (Auto-Migration)
    /// merkezi olarak yönetir. Bağlantı dizesini AppContext.BaseDirectory altındaki appsettings.json içinden
    /// "ConnectionStrings:DefaultConnection" anahtarıyla Microsoft.Extensions.Configuration.Json ile okur.
    /// </summary>
    public static class VeritabaniBaglantisi
    {
        private const string VarsayilanBaglantiAdi = "DefaultConnection";
        private static readonly object Kilit = new();
        private static bool _semaHazir;
        private static string? _gomuluBaglantiDizesi;

        /// <summary>Gömülü/taşınabilir PostgreSQL 18 bağlantısının aktif olup olmadığını döndürür.</summary>
        public static bool GomuluModAktifMi => !string.IsNullOrWhiteSpace(_gomuluBaglantiDizesi);

        /// <summary>
        /// Gömülü PostgreSQL yöneticisinden elde edilen bağlantı dizesini çalışma zamanı için atar.
        /// Null/boş geçilirse harici yapılandırma (appsettings.json) moduna dönülür.
        /// </summary>
        public static void GomuluBaglantiAyarla(string? baglantiDizesi)
        {
            lock (Kilit)
            {
                _gomuluBaglantiDizesi = string.IsNullOrWhiteSpace(baglantiDizesi)
                    ? null
                    : baglantiDizesi;
                _semaHazir = false;
            }
        }

        /// <summary>database/schema.sql içinde yer alan ve uygulamada zorunlu olan 9 ilişkisel PostgreSQL tablosu.</summary>
        public static IReadOnlyList<string> ZorunluTablolar { get; } = new[]
        {
            "disiplinler",
            "zorluk_seviyeleri",
            "kullanicilar",
            "sorular",
            "kullanici_ilerleme",
            "ilerleme",
            "seviye_gecis_sinavlari",
            "yanlis_cevaplar",
            "meta"
        };

        /// <summary>
        /// AppContext.BaseDirectory üzerinden appsettings.json dosyasındaki DefaultConnection bağlantı dizesini okur.
        /// Özel bir bağlantı dizesi verilirse (ör. test ortamı) doğrudan onu döndürür.
        /// </summary>
        public static string BaglantiDizesiniAl(string? ozelBaglantiDizesi = null)
        {
            if (!string.IsNullOrWhiteSpace(ozelBaglantiDizesi))
                return ozelBaglantiDizesi;

            string? ortamBaglantisi = Environment.GetEnvironmentVariable("KEP_POSTGRES_CONNECTION");
            if (!string.IsNullOrWhiteSpace(ortamBaglantisi))
                return ortamBaglantisi;

            string? gomuluBaglanti;
            lock (Kilit)
            {
                gomuluBaglanti = _gomuluBaglantiDizesi;
            }
            if (!string.IsNullOrWhiteSpace(gomuluBaglanti))
                return gomuluBaglanti;

            string kullaniciAyarDosyasi = VeriYolu.KullaniciAyarDosyasiYolu;
            string ayarKlasoru = AyarKlasorunuBul();
            string ayarDosyasi = Path.Combine(ayarKlasoru, "appsettings.json");
            string ornekAyarDosyasi = Path.Combine(ayarKlasoru, "appsettings.example.json");

            if (!File.Exists(kullaniciAyarDosyasi) && !File.Exists(ayarDosyasi) && !File.Exists(ornekAyarDosyasi))
            {
                throw new InvalidOperationException(
                    $"Uygulama dizininde ({AppContext.BaseDirectory}) 'appsettings.json' yapılandırma dosyası bulunamadı. " +
                    "Lütfen 'appsettings.example.json' dosyasını 'appsettings.json' adıyla kopyalayıp PostgreSQL bağlantı bilgilerinizi girin.");
            }

            IConfigurationRoot yapilandirma;
            try
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(ayarKlasoru)
                    .AddJsonFile("appsettings.example.json", optional: true, reloadOnChange: false)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

                if (File.Exists(kullaniciAyarDosyasi))
                    builder.AddJsonFile(kullaniciAyarDosyasi, optional: true, reloadOnChange: false);

                yapilandirma = builder.Build();
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is FormatException || ex is JsonException)
            {
                throw new InvalidOperationException(
                    "'appsettings.json' yapılandırma dosyası bozuk veya geçersiz JSON biçimi içeriyor. " +
                    "Lütfen dosya içeriğini ve tırnak/virgül işaretlerini kontrol edin.",
                    ex);
            }

            string? baglantiDizesi = yapilandirma.GetConnectionString(VarsayilanBaglantiAdi);
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
            {
                throw new InvalidOperationException(
                    "Veritabanı bağlantı dizesi ('ConnectionStrings:DefaultConnection') " +
                    "appsettings.json içinde bulunamadı veya boş bırakılmış.");
            }

            return baglantiDizesi;
        }

        /// <summary>
        /// Yeni bir NpgsqlConnection açar ve döndürür.
        /// Çağıran kod bağlantıyı mutlaka 'using' bloğu içinde kullanmalıdır.
        /// </summary>
        public static NpgsqlConnection Ac(string? ozelBaglantiDizesi = null)
        {
            string baglantiMetni = BaglantiDizesiniAl(ozelBaglantiDizesi);
            var baglanti = new NpgsqlConnection(baglantiMetni);
            try
            {
                baglanti.Open();
                return baglanti;
            }
            catch
            {
                baglanti.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Veritabanında zorunlu tablolardan herhangi birinin eksik olup olmadığını kontrol eder.
        /// </summary>
        public static IReadOnlyList<string> EksikTablolariGetir(NpgsqlConnection baglanti)
        {
            ArgumentNullException.ThrowIfNull(baglanti);

            var mevcutTablolar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            const string sql = @"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'public';";

            using (var komut = new NpgsqlCommand(sql, baglanti))
            using (var okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    mevcutTablolar.Add(okuyucu.GetString(0));
                }
            }

            var eksikler = new List<string>();
            foreach (string tablo in ZorunluTablolar)
            {
                if (!mevcutTablolar.Contains(tablo))
                    eksikler.Add(tablo);
            }

            return eksikler;
        }

        /// <summary>
        /// Sıfır kurulumda 'kademeli_egitim' veritabanı yoksa oluşturmayı dener,
        /// eksik tablo olup olmadığını kontrol eder ve database/schema.sql (CREATE TABLE IF NOT EXISTS ...)
        /// betiğini güvenli şekilde çalıştırarak tüm tabloları hazırlar.
        /// </summary>
        public static void TablolariHazirla(string? ozelBaglantiDizesi = null)
        {
            if (_semaHazir && string.IsNullOrWhiteSpace(ozelBaglantiDizesi))
                return;

            lock (Kilit)
            {
                if (_semaHazir && string.IsNullOrWhiteSpace(ozelBaglantiDizesi))
                    return;

                string baglantiMetni = BaglantiDizesiniAl(ozelBaglantiDizesi);

                NpgsqlConnection? baglanti = null;
                try
                {
                    try
                    {
                        baglanti = new NpgsqlConnection(baglantiMetni);
                        baglanti.Open();
                    }
                    catch (PostgresException pgEx) when (pgEx.SqlState == "3D000")
                    {
                        baglanti?.Dispose();
                        VeritabaniYoksaOlustur(baglantiMetni);
                        baglanti = new NpgsqlConnection(baglantiMetni);
                        baglanti.Open();
                    }

                    IReadOnlyList<string> eksikTablolar = EksikTablolariGetir(baglanti);
                    if (eksikTablolar.Count > 0 || !_semaHazir || !SemaSurumuGuncelMi(baglanti))
                    {
                        string calistirilacakSema = SemaMetniniYukle();
                        using var komut = new NpgsqlCommand(calistirilacakSema, baglanti);
                        komut.ExecuteNonQuery();
                    }

                    if (string.IsNullOrWhiteSpace(ozelBaglantiDizesi))
                        _semaHazir = true;
                }
                finally
                {
                    baglanti?.Dispose();
                }
            }
        }

        /// <summary>
        /// Girilen PostgreSQL bilgileriyle bağlantıyı test eder; veritabanı veya tablolar
        /// eksikse otomatik oluşturup şemayı doğrular.
        /// </summary>
        public static (bool Basarili, string Mesaj) BaglantiyiTestEt(
            string host,
            int port,
            string veritabani,
            string kullaniciAdi,
            string sifre)
        {
            try
            {
                string dize = BaglantiDizesiOlustur(host, port, veritabani, kullaniciAdi, sifre);
                TablolariHazirla(dize);
                using var baglanti = Ac(dize);
                IReadOnlyList<string> eksikler = EksikTablolariGetir(baglanti);
                if (eksikler.Count > 0)
                    return (false, "Bağlantı kuruldu ancak şu tablolar oluşturulamadı: " + string.Join(", ", eksikler));

                return (true, $"PostgreSQL 18 bağlantısı başarılı! '{veritabani}' veritabanı ve tüm tablolar hazır.");
            }
            catch (Exception ex)
            {
                return (false, KullaniciDostuHataMesaji(ex));
            }
        }

        /// <summary>
        /// Bağlantı ayarlarını kullanıcının yazılabilir Belgelerim\KademeliEgitimPlatformu\appsettings.json
        /// dosyasına kaydeder (Program Files izin hatasına yol açmaz).
        /// </summary>
        public static string BaglantiAyariniKaydet(
            string host,
            int port,
            string veritabani,
            string kullaniciAdi,
            string sifre,
            string? hedefDosyaYolu = null)
        {
            string dize = BaglantiDizesiOlustur(host, port, veritabani, kullaniciAdi, sifre);
            string kayitYolu = string.IsNullOrWhiteSpace(hedefDosyaYolu)
                ? VeriYolu.KullaniciAyarDosyasiYolu
                : hedefDosyaYolu;

            string? klasor = Path.GetDirectoryName(Path.GetFullPath(kayitYolu));
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            var belge = new
            {
                ConnectionStrings = new
                {
                    DefaultConnection = dize
                },
                DatabaseSettings = new
                {
                    Provider = "PostgreSQL",
                    Version = "18",
                    CommandTimeoutSeconds = 30
                },
                KademeAyarlari = new
                {
                    KolayOrtaGecisBaraji = 70,
                    OrtaZorGecisBaraji = 75,
                    AraSinavSoruSayisi = 5
                },
                UygulamaModu = new
                {
                    TestSurumu = UygulamaModuServisi.TestSurumuAktif,
                    TestNormalSoruSayisi = UygulamaModuServisi.TestNormalSoruLimiti,
                    TestAraSinavSoruSayisi = UygulamaModuServisi.TestAraSinavSoruLimiti
                }
            };

            string json = JsonSerializer.Serialize(belge, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(kayitYolu, json, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            lock (Kilit)
            {
                _semaHazir = false;
            }

            return kayitYolu;
        }

        /// <summary>Mevcut yapılandırmadaki bağlantı bileşenlerini okur (hata durumunda güvenli varsayılanlar döner).</summary>
        public static NpgsqlConnectionStringBuilder MevcutAyarlariOku()
        {
            try
            {
                string dize = BaglantiDizesiniAl();
                var kurucu = new NpgsqlConnectionStringBuilder(dize);
                if (string.Equals(kurucu.Password, "BURAYA_SIFRE_GELECEK", StringComparison.Ordinal))
                    kurucu.Password = string.Empty;
                return kurucu;
            }
            catch
            {
                return new NpgsqlConnectionStringBuilder
                {
                    Host = "localhost",
                    Port = 5432,
                    Database = "kademeli_egitim",
                    Username = "postgres",
                    Password = string.Empty
                };
            }
        }

        public static string BaglantiDizesiOlustur(
            string host,
            int port,
            string veritabani,
            string kullaniciAdi,
            string sifre)
        {
            var kurucu = new NpgsqlConnectionStringBuilder
            {
                Host = string.IsNullOrWhiteSpace(host) ? "localhost" : host.Trim(),
                Port = port is > 0 and <= 65535 ? port : 5432,
                Database = string.IsNullOrWhiteSpace(veritabani) ? "kademeli_egitim" : veritabani.Trim(),
                Username = string.IsNullOrWhiteSpace(kullaniciAdi) ? "postgres" : kullaniciAdi.Trim(),
                Password = sifre ?? string.Empty
            };
            return kurucu.ConnectionString;
        }

        /// <summary>
        /// Veritabanı ve yapılandırma hatalarını son kullanıcının anlayacağı Türkçe açıklamaya dönüştürür.
        /// </summary>
        public static string KullaniciDostuHataMesaji(Exception ex)
        {
            if (ex == null)
                return "Bilinmeyen bir veritabanı hatası oluştu.";

            if (ex is PostgresException pgEx)
            {
                return pgEx.SqlState switch
                {
                    "28P01" or "28000" =>
                        "PostgreSQL kullanıcı adı veya şifresi hatalı.\n\n" +
                        "Çözüm: Uygulama klasöründeki 'appsettings.json' dosyasında yer alan " +
                        "'ConnectionStrings:DefaultConnection' içindeki Password değerini yerel PostgreSQL şifrenizle güncelleyin.",
                    "3D000" =>
                        "PostgreSQL sunucusunda 'kademeli_egitim' veritabanı bulunamadı ve otomatik oluşturulamadı.\n\n" +
                        "Çözüm: pgAdmin veya psql üzerinden 'CREATE DATABASE kademeli_egitim;' komutunu çalıştırın.",
                    "23505" =>
                        "Bu kayıt veritabanında zaten mevcut (benzersizlik kısıtı).\n\n" +
                        "Aynı başlık veya kullanıcı adıyla mükerrer kayıt eklenemez.",
                    "23503" =>
                        "İlişkisel bütünlük hatası (Foreign Key): Bağlı olduğu referans kayıt bulunamadı veya silinemez.",
                    _ =>
                        $"PostgreSQL veritabanı işlemi sırasında hata oluştu (Kod: {pgEx.SqlState}).\n\nAyrıntı: {pgEx.MessageText}"
                };
            }

            if (ex is JsonException || ex is InvalidDataException || ex is FormatException ||
                (ex is InvalidOperationException && ex.Message.Contains("appsettings", StringComparison.OrdinalIgnoreCase)))
            {
                return "Uygulama yapılandırma dosyası ('appsettings.json') eksik veya bozuk JSON içeriyor.\n\n" +
                       "Çözüm: Uygulama dizinindeki 'appsettings.example.json' dosyasını 'appsettings.json' olarak kopyalayıp " +
                       "PostgreSQL bağlantı bilgilerinizi (Host, Port, Username, Password) kontrol edin.\n\n" +
                       $"Ayrıntı: {ex.Message}";
            }

            if (ex is NpgsqlException || ex.InnerException is SocketException || ex is SocketException || ex is TimeoutException)
            {
                if (GomuluModAktifMi)
                {
                    return "Gömülü (taşınabilir) PostgreSQL 18 veritabanı örneğine bağlanılamadı.\n\n" +
                           "Lütfen uygulamayı kapatıp yeniden açın; sorun sürerse yerel güvenlik yazılımınızın " +
                           "'pgsql\\bin\\postgres.exe' dosyasını engellemediğinden emin olun.\n\n" +
                           $"Teknik Ayrıntı: {ex.Message}";
                }

                return "Yerel PostgreSQL 18 servisine bağlanılamadı.\n\n" +
                       "Lütfen şu adımları kontrol edin:\n" +
                       "1) Windows Hizmetler (services.msc) üzerinden 'postgresql-x64-18' servisinin çalıştığından emin olun.\n" +
                       "2) PostgreSQL'in 5432 portunu dinlediğini kontrol edin.\n" +
                       "3) 'appsettings.json' dosyasındaki bağlantı ayarlarının doğru olduğunu doğrulayın.\n\n" +
                       $"Teknik Ayrıntı: {ex.Message}";
            }

            return ex.Message;
        }

        private static void VeritabaniYoksaOlustur(string baglantiMetni)
        {
            var kurucu = new NpgsqlConnectionStringBuilder(baglantiMetni);
            string? hedefVeritabani = kurucu.Database;
            if (string.IsNullOrWhiteSpace(hedefVeritabani))
                return;

            // SQL injection önlemi: yalnızca harf, rakam ve alt çizgi içeren veritabanı adlarına izin ver.
            foreach (char c in hedefVeritabani)
            {
                if (!char.IsLetterOrDigit(c) && c != '_')
                    return;
            }

            kurucu.Database = "postgres";
            using var yonetimBaglantisi = new NpgsqlConnection(kurucu.ConnectionString);
            yonetimBaglantisi.Open();

            using var kontrolKomutu = new NpgsqlCommand(
                "SELECT 1 FROM pg_database WHERE datname = @ad;",
                yonetimBaglantisi);
            kontrolKomutu.Parameters.AddWithValue("@ad", hedefVeritabani);

            object? mevcut = kontrolKomutu.ExecuteScalar();
            if (mevcut == null)
            {
                using var olusturKomutu = new NpgsqlCommand(
                    $"CREATE DATABASE \"{hedefVeritabani}\" WITH ENCODING 'UTF8';",
                    yonetimBaglantisi);
                olusturKomutu.ExecuteNonQuery();
            }
        }

        private static bool SemaSurumuGuncelMi(NpgsqlConnection baglanti)
        {
            try
            {
                using var komut = new NpgsqlCommand(
                    "SELECT deger FROM meta WHERE anahtar = 'semaSurumu';",
                    baglanti);
                return string.Equals(komut.ExecuteScalar()?.ToString(), "4", StringComparison.Ordinal);
            }
            catch
            {
                return false;
            }
        }

        private static string SemaMetniniYukle()
        {
            string? semaDosyaYolu = SemaDosyasiYolunuBul();
            if (!string.IsNullOrEmpty(semaDosyaYolu) && File.Exists(semaDosyaYolu))
            {
                try
                {
                    string dosyaIcerigi = File.ReadAllText(semaDosyaYolu);
                    if (!string.IsNullOrWhiteSpace(dosyaIcerigi))
                        return dosyaIcerigi;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Dosya okunamazsa gömülü şema yedek olarak kullanılır.
                }
            }

            return SemaSql;
        }

        private static string? SemaDosyasiYolunuBul()
        {
            // Önce doğrudan AppContext.BaseDirectory\database\schema.sql kontrol edilir.
            string dogrudanYol = Path.Combine(AppContext.BaseDirectory, "database", "schema.sql");
            if (File.Exists(dogrudanYol))
                return dogrudanYol;

            DirectoryInfo? dizin = new(AppContext.BaseDirectory);
            while (dizin != null)
            {
                string aday = Path.Combine(dizin.FullName, "database", "schema.sql");
                if (File.Exists(aday))
                    return aday;

                dizin = dizin.Parent;
            }

            return null;
        }

        private static string AyarKlasorunuBul()
        {
            // Salt-okunur yapılandırma dosyaları her zaman AppContext.BaseDirectory tabanlı aranır.
            DirectoryInfo? dizin = new(AppContext.BaseDirectory);
            while (dizin != null)
            {
                if (File.Exists(Path.Combine(dizin.FullName, "appsettings.json")))
                    return dizin.FullName;

                dizin = dizin.Parent;
            }

            dizin = new DirectoryInfo(AppContext.BaseDirectory);
            while (dizin != null)
            {
                if (File.Exists(Path.Combine(dizin.FullName, "appsettings.example.json")))
                    return dizin.FullName;

                dizin = dizin.Parent;
            }

            return AppContext.BaseDirectory;
        }

        private const string SemaSql = @"
CREATE TABLE IF NOT EXISTS disiplinler (
    id          SMALLINT     PRIMARY KEY CHECK (id BETWEEN 0 AND 2),
    kod         VARCHAR(40)  NOT NULL UNIQUE,
    ad          VARCHAR(80)  NOT NULL,
    aciklama    TEXT         NOT NULL DEFAULT ''
);

INSERT INTO disiplinler (id, kod, ad, aciklama) VALUES
    (0, 'GorselProgramlama', 'Görsel Programlama', 'WinForms bileşenleri, olay yönetimi ve asenkron arayüz mimarisi.'),
    (1, 'VeriTabanlari',     'Veri Tabanları',     'PostgreSQL 18, ilişkisel ER diyagramı, SQL ve veri bütünlüğü.'),
    (2, 'SiberGuvenlik',     'Siber Güvenlik',     'Güvenli kodlama, BCrypt tuzlu özetleme ve saldırı analizi.')
ON CONFLICT (id) DO NOTHING;

CREATE TABLE IF NOT EXISTS zorluk_seviyeleri (
    id              SMALLINT     PRIMARY KEY CHECK (id BETWEEN 0 AND 2),
    kod             VARCHAR(20)  NOT NULL UNIQUE,
    ad              VARCHAR(40)  NOT NULL,
    gecis_baraji    INTEGER      NOT NULL DEFAULT 0 CHECK (gecis_baraji BETWEEN 0 AND 100)
);

INSERT INTO zorluk_seviyeleri (id, kod, ad, gecis_baraji) VALUES
    (0, 'Kolay', 'Kolay', 0),
    (1, 'Orta',  'Orta',  70),
    (2, 'Zor',   'Zor',   75)
ON CONFLICT (id) DO NOTHING;

CREATE TABLE IF NOT EXISTS kullanicilar (
    id               SERIAL PRIMARY KEY,
    kullanici_adi    VARCHAR(50)  NOT NULL UNIQUE,
    ad_soyad         VARCHAR(100) NOT NULL DEFAULT '',
    sifre_hash       VARCHAR(72)  NOT NULL,
    rol              VARCHAR(20)  NOT NULL DEFAULT 'Ogrenci'
                     CHECK (rol IN ('Ogrenci', 'Egitmen', 'Yonetici')),
    aktif_mi         BOOLEAN      NOT NULL DEFAULT TRUE,
    olusturma_tarihi TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    son_giris_tarihi TIMESTAMPTZ  NULL
);

CREATE INDEX IF NOT EXISTS ix_kullanicilar_kullanici_adi
    ON kullanicilar (kullanici_adi);

CREATE TABLE IF NOT EXISTS sorular (
    id                  SERIAL PRIMARY KEY,
    disiplin            SMALLINT     NOT NULL,
    zorluk              SMALLINT     NOT NULL,
    etiket              VARCHAR(50)  NULL,
    baslik              TEXT         NOT NULL UNIQUE,
    kod_blogu           TEXT         NULL,
    secenek_a           TEXT         NOT NULL,
    secenek_b           TEXT         NOT NULL,
    secenek_c           TEXT         NOT NULL,
    secenek_d           TEXT         NOT NULL,
    dogru_secenek_index SMALLINT     NOT NULL CHECK (dogru_secenek_index BETWEEN 0 AND 3),
    aciklama_a          TEXT         NULL,
    aciklama_b          TEXT         NULL,
    aciklama_c          TEXT         NULL,
    aciklama_d          TEXT         NULL,
    olusturma_tarihi    TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    guncelleme_tarihi   TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_sorular_disiplin
        FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_sorular_zorluk
        FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS ix_sorular_disiplin_zorluk
    ON sorular (disiplin, zorluk);

CREATE INDEX IF NOT EXISTS ix_sorular_etiket
    ON sorular (etiket);

CREATE TABLE IF NOT EXISTS kullanici_ilerleme (
    id                          SERIAL PRIMARY KEY,
    kullanici_id                INTEGER      NULL UNIQUE,
    gorsel_basari               INTEGER      NOT NULL DEFAULT 0 CHECK (gorsel_basari BETWEEN 0 AND 100),
    veritabani_basari           INTEGER      NOT NULL DEFAULT 0 CHECK (veritabani_basari BETWEEN 0 AND 100),
    siber_basari                INTEGER      NOT NULL DEFAULT 0 CHECK (siber_basari BETWEEN 0 AND 100),
    ipucu_jetonu                INTEGER      NOT NULL DEFAULT 3 CHECK (ipucu_jetonu >= 0),
    hata_avcisi_kazanildi       BOOLEAN      NOT NULL DEFAULT FALSE,
    gorsel_ara_sinav_gecti      BOOLEAN      NOT NULL DEFAULT FALSE,
    veritabani_ara_sinav_gecti  BOOLEAN      NOT NULL DEFAULT FALSE,
    siber_ara_sinav_gecti       BOOLEAN      NOT NULL DEFAULT FALSE,
    kolay_orta_ara_sinav_gecti  BOOLEAN      NOT NULL DEFAULT FALSE,
    orta_zor_ara_sinav_gecti    BOOLEAN      NOT NULL DEFAULT FALSE,
    orta_mod_gecti              BOOLEAN      NOT NULL DEFAULT FALSE,
    aktif_kademe                SMALLINT     NOT NULL DEFAULT 0,
    son_guncelleme              TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_kullanici_ilerleme_kullanici
        FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE CASCADE,
    CONSTRAINT fk_kullanici_ilerleme_kademe
        FOREIGN KEY (aktif_kademe) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_kullanici_ilerleme_varsayilan
    ON kullanici_ilerleme ((kullanici_id IS NULL))
    WHERE kullanici_id IS NULL;

CREATE TABLE IF NOT EXISTS ilerleme (
    anahtar VARCHAR(100) PRIMARY KEY,
    deger   INTEGER      NOT NULL
);

CREATE TABLE IF NOT EXISTS seviye_gecis_sinavlari (
    id                SERIAL PRIMARY KEY,
    kullanici_id      INTEGER      NULL,
    gecis_turu        VARCHAR(30)  NOT NULL
                      CHECK (gecis_turu IN ('KolaydanOrtaya', 'OrtadanZora', 'ModulAraSinav', 'NormalSinav')),
    disiplin          SMALLINT     NULL,
    hedef_zorluk      SMALLINT     NOT NULL,
    toplam_soru       INTEGER      NOT NULL CHECK (toplam_soru > 0),
    dogru_sayisi      INTEGER      NOT NULL CHECK (dogru_sayisi >= 0 AND dogru_sayisi <= toplam_soru),
    basari_yuzdesi    INTEGER      NOT NULL CHECK (basari_yuzdesi BETWEEN 0 AND 100),
    baraj_yuzdesi     INTEGER      NOT NULL DEFAULT 70 CHECK (baraj_yuzdesi BETWEEN 0 AND 100),
    basarili_mi       BOOLEAN      NOT NULL,
    gecen_sure_saniye INTEGER      NOT NULL DEFAULT 0 CHECK (gecen_sure_saniye >= 0),
    sinav_tarihi      TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_seviye_gecis_kullanici
        FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE SET NULL,
    CONSTRAINT fk_seviye_gecis_disiplin
        FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_seviye_gecis_zorluk
        FOREIGN KEY (hedef_zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS ix_seviye_gecis_sinavlari_kullanici_tarih
    ON seviye_gecis_sinavlari (kullanici_id, sinav_tarihi DESC);

CREATE TABLE IF NOT EXISTS yanlis_cevaplar (
    id            SERIAL PRIMARY KEY,
    kullanici_id  INTEGER      NULL,
    soru_id       INTEGER      NULL,
    tarih         TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    disiplin      SMALLINT     NOT NULL,
    zorluk        SMALLINT     NOT NULL,
    baslik        TEXT         NOT NULL,
    secilen_cevap TEXT         NOT NULL,
    dogru_cevap   TEXT         NOT NULL,
    aciklama      TEXT         NOT NULL DEFAULT '',
    CONSTRAINT fk_yanlis_cevaplar_kullanici
        FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE CASCADE,
    CONSTRAINT fk_yanlis_cevaplar_soru
        FOREIGN KEY (soru_id) REFERENCES sorular(id) ON DELETE SET NULL,
    CONSTRAINT fk_yanlis_cevaplar_disiplin
        FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_yanlis_cevaplar_zorluk
        FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS ix_yanlis_cevaplar_tarih
    ON yanlis_cevaplar (tarih DESC, id DESC);

CREATE TABLE IF NOT EXISTS meta (
    anahtar VARCHAR(100) PRIMARY KEY,
    deger   TEXT         NOT NULL
);

ALTER TABLE yanlis_cevaplar ADD COLUMN IF NOT EXISTS soru_id INTEGER NULL;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'sorular'::regclass AND a.attname = 'disiplin'
    ) THEN
        ALTER TABLE sorular ADD CONSTRAINT fk_sorular_disiplin FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'sorular'::regclass AND a.attname = 'zorluk'
    ) THEN
        ALTER TABLE sorular ADD CONSTRAINT fk_sorular_zorluk FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'kullanici_ilerleme'::regclass AND a.attname = 'aktif_kademe'
    ) THEN
        ALTER TABLE kullanici_ilerleme ADD CONSTRAINT fk_kullanici_ilerleme_kademe FOREIGN KEY (aktif_kademe) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'seviye_gecis_sinavlari'::regclass AND a.attname = 'disiplin'
    ) THEN
        ALTER TABLE seviye_gecis_sinavlari ADD CONSTRAINT fk_seviye_gecis_disiplin FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'seviye_gecis_sinavlari'::regclass AND a.attname = 'hedef_zorluk'
    ) THEN
        ALTER TABLE seviye_gecis_sinavlari ADD CONSTRAINT fk_seviye_gecis_zorluk FOREIGN KEY (hedef_zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'yanlis_cevaplar'::regclass AND a.attname = 'soru_id'
    ) THEN
        ALTER TABLE yanlis_cevaplar ADD CONSTRAINT fk_yanlis_cevaplar_soru FOREIGN KEY (soru_id) REFERENCES sorular(id) ON DELETE SET NULL;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'yanlis_cevaplar'::regclass AND a.attname = 'disiplin'
    ) THEN
        ALTER TABLE yanlis_cevaplar ADD CONSTRAINT fk_yanlis_cevaplar_disiplin FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'yanlis_cevaplar'::regclass AND a.attname = 'zorluk'
    ) THEN
        ALTER TABLE yanlis_cevaplar ADD CONSTRAINT fk_yanlis_cevaplar_zorluk FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
END $$;

INSERT INTO meta (anahtar, deger)
VALUES ('semaSurumu', '4')
ON CONFLICT (anahtar) DO UPDATE SET deger = EXCLUDED.deger;";
    }
}
