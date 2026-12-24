using System;
using System.IO;
using System.Linq;
using KademeliEgitimPlatformu.Models;
using Microsoft.Extensions.Configuration;

namespace KademeliEgitimPlatformu.Services
{
    /// <summary>
    /// Uygulamanın Standart Sürüm (15 / 10 soru) ve hızlı özellik doğrulaması için
    /// Test Sürümü (5–6 soru) çalışma modlarını yönetir.
    ///
    /// Etkinleştirme yolları (öncelik sırasıyla):
    ///   1) Komut satırı argümanı: --test veya --test-surumu
    ///   2) Ortam değişkeni      : KEP_TEST_SURUMU=1 (veya true)
    ///   3) appsettings.json     : "UygulamaModu": { "TestSurumu": true }
    ///   4) Uygulama içi sol menüdeki "Test Sürümü (5-6 Soru)" anahtarı
    /// </summary>
    public static class UygulamaModuServisi
    {
        public const int StandartNormalSoruLimiti = 15;
        public const int StandartAraSinavSoruLimiti = 10;
        public const int StandartSeviyeGecisSoruLimiti = 10;

        public const int TestNormalSoruLimiti = 6;
        public const int TestAraSinavSoruLimiti = 5;
        public const int TestSeviyeGecisSoruLimiti = 5;

        private static readonly object Kilit = new();
        private static bool _testSurumuAktif;
        private static int _testNormalSoruLimiti = TestNormalSoruLimiti;
        private static int _testAraSinavSoruLimiti = TestAraSinavSoruLimiti;

        /// <summary>Test Sürümü (5–6 soru modu) şu an aktif mi?</summary>
        public static bool TestSurumuAktif
        {
            get { lock (Kilit) return _testSurumuAktif; }
        }

        /// <summary>Aktif modun kullanıcıya gösterilecek kısa etiketi.</summary>
        public static string ModEtiketi => TestSurumuAktif
            ? $"Test Sürümü ({AktifNormalLimit}/{AktifAraSinavLimit} Soru)"
            : "Standart Sürüm";

        /// <summary>Aktif modda normal/karma sınavların soru sayısı.</summary>
        public static int AktifNormalLimit => SinavSoruLimiti(SinavTuru.Normal);

        /// <summary>Aktif modda ara sınavların soru sayısı.</summary>
        public static int AktifAraSinavLimit => SinavSoruLimiti(SinavTuru.AraSinav);

        /// <summary>Verilen sınav türü ve mod için oturumda sorulacak soru limitini döndürür.</summary>
        public static int SinavSoruLimiti(SinavTuru sinavTuru, bool? testSurumu = null)
        {
            bool testModu;
            int testNormal;
            int testAra;
            lock (Kilit)
            {
                testModu = testSurumu ?? _testSurumuAktif;
                testNormal = _testNormalSoruLimiti;
                testAra = _testAraSinavSoruLimiti;
            }

            if (testModu)
            {
                return sinavTuru switch
                {
                    SinavTuru.AraSinav => testAra,
                    SinavTuru.KolayOrtaGecisSinavi or SinavTuru.OrtaZorGecisSinavi => testAra,
                    _ => testNormal
                };
            }

            return sinavTuru switch
            {
                SinavTuru.AraSinav => StandartAraSinavSoruLimiti,
                SinavTuru.KolayOrtaGecisSinavi or SinavTuru.OrtaZorGecisSinavi => StandartSeviyeGecisSoruLimiti,
                _ => StandartNormalSoruLimiti
            };
        }

        /// <summary>Test Sürümünü çalışma zamanında açar veya kapatır.</summary>
        public static void TestSurumuAyarla(bool aktif)
        {
            lock (Kilit)
            {
                _testSurumuAktif = aktif;
            }
        }

        /// <summary>
        /// Test Sürümü soru sayılarını güvenli aralıkta (5–6 soru varsayılan, 3–10 arası izinli) yapılandırır.
        /// </summary>
        public static void TestLimitleriniAyarla(int normalSoruSayisi, int araSinavSoruSayisi)
        {
            lock (Kilit)
            {
                _testNormalSoruLimiti = Math.Clamp(normalSoruSayisi, 3, 10);
                _testAraSinavSoruLimiti = Math.Clamp(araSinavSoruSayisi, 3, 10);
            }
        }

        /// <summary>
        /// Başlangıçta CLI argümanlarını, ortam değişkenini ve appsettings.json dosyasını okuyarak
        /// uygulamanın Standart mı yoksa Test Sürümü mü olarak başlayacağını belirler.
        /// </summary>
        public static bool BaslangicAyariniYukle(string[]? args = null)
        {
            bool varsayilanTest = false;
            int normalLimit = TestNormalSoruLimiti;
            int araLimit = TestAraSinavSoruLimiti;

            // 1) appsettings.json / kullanıcı ayar dosyası
            try
            {
                string? ayarKlasoru = AyarKlasorunuBul();
                var builder = new ConfigurationBuilder();
                if (!string.IsNullOrEmpty(ayarKlasoru))
                {
                    builder.SetBasePath(ayarKlasoru)
                        .AddJsonFile("appsettings.example.json", optional: true, reloadOnChange: false)
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
                }

                string kullaniciAyar = VeriYolu.KullaniciAyarDosyasiYolu;
                if (File.Exists(kullaniciAyar))
                    builder.AddJsonFile(kullaniciAyar, optional: true, reloadOnChange: false);

                IConfigurationRoot config = builder.Build();
                IConfigurationSection bolum = config.GetSection("UygulamaModu");
                if (bool.TryParse(bolum["TestSurumu"], out bool configTest))
                    varsayilanTest = configTest;
                if (int.TryParse(bolum["TestNormalSoruSayisi"], out int cfgNormal))
                    normalLimit = Math.Clamp(cfgNormal, 3, 10);
                if (int.TryParse(bolum["TestAraSinavSoruSayisi"], out int cfgAra))
                    araLimit = Math.Clamp(cfgAra, 3, 10);
            }
            catch
            {
                // Yapılandırma okunamazsa güvenli varsayılanlar korunur.
            }

            // 2) Ortam değişkeni (KEP_TEST_SURUMU=1 / true)
            string? envDeger = Environment.GetEnvironmentVariable("KEP_TEST_SURUMU");
            if (!string.IsNullOrWhiteSpace(envDeger))
            {
                string temiz = envDeger.Trim();
                if (temiz == "1" || temiz.Equals("true", StringComparison.OrdinalIgnoreCase))
                    varsayilanTest = true;
                else if (temiz == "0" || temiz.Equals("false", StringComparison.OrdinalIgnoreCase))
                    varsayilanTest = false;
            }

            // 3) Komut satırı argümanları (--test / --test-surumu / --normal)
            if (args != null && args.Length > 0)
            {
                if (args.Any(a =>
                    a.Equals("--test", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("--test-surumu", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("-t", StringComparison.OrdinalIgnoreCase)))
                {
                    varsayilanTest = true;
                }
                else if (args.Any(a =>
                    a.Equals("--normal", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("--standart", StringComparison.OrdinalIgnoreCase)))
                {
                    varsayilanTest = false;
                }
            }

            lock (Kilit)
            {
                _testSurumuAktif = varsayilanTest;
                _testNormalSoruLimiti = normalLimit;
                _testAraSinavSoruLimiti = araLimit;
            }

            return varsayilanTest;
        }

        private static string? AyarKlasorunuBul()
        {
            DirectoryInfo? dizin = new(AppContext.BaseDirectory);
            while (dizin != null)
            {
                if (File.Exists(Path.Combine(dizin.FullName, "appsettings.json")) ||
                    File.Exists(Path.Combine(dizin.FullName, "appsettings.example.json")))
                {
                    return dizin.FullName;
                }

                dizin = dizin.Parent;
            }

            return null;
        }
    }
}
