using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Npgsql;

namespace KademeliEgitimPlatformu.Services
{
    /// <summary>
    /// Uygulama dizininde gömülü/taşınabilir PostgreSQL 18 (pgsql\bin) ikili dosyaları bulunduğunda
    /// yönetici izni veya harici kurulum gerektirmeden veritabanı kümesini %LocalAppData% altında
    /// sessizce oluşturur, başlatır, 'kademeli_egitim' veritabanını hazırlar ve uygulama kapanırken durdurur.
    /// </summary>
    public static class YerelPostgresYoneticisi
    {
        public const int VarsayilanPort = 5439;
        public const string VarsayilanKullanici = "postgres";
        public const string HedefVeritabaniAdi = "kademeli_egitim";

        private const string UygulamaKlasorAdi = "KademeliEgitimPlatformu";
        private const string SifreDosyaAdi = "pg_auth.key";
        private static readonly UTF8Encoding BomsuzUtf8 = new(encoderShouldEmitUTF8Identifier: false);
        private static readonly object Kilit = new();

        private static bool _gomuluOturumAktif;
        private static bool _varsayilanVeriDiziniKullanildi;
        private static string? _aktifPgCtlYolu;
        private static string? _aktifVeriDizini;

        /// <summary>Uygulama dizini altındaki beklenen gömülü PostgreSQL bin klasörü yolu.</summary>
        public static string VarsayilanPgsqlBinDizini =>
            Path.Combine(AppContext.BaseDirectory, "pgsql", "bin");

        /// <summary>
        /// Uygulama dizininde gömülü PostgreSQL ikili dosyalarının (initdb.exe ve pg_ctl.exe)
        /// mevcut olup olmadığını döndürür.
        /// </summary>
        public static bool GomuluPostgresMevcutMu =>
            GomuluPostgresKlasoruGecerliMi(VarsayilanPgsqlBinDizini);

        /// <summary>Gömülü PostgreSQL çalışma zamanı veri dizini (%LocalAppData%\KademeliEgitimPlatformu\pgdata).</summary>
        public static string VarsayilanVeriDizini => VarsayilanVeriDizininiBelirle();

        /// <summary>Gömülü PostgreSQL bu oturumda başarıyla hazırlandıysa aktif bağlantı dizesi.</summary>
        public static string? AktifBaglantiDizesi { get; private set; }

        /// <summary>Gömülü PostgreSQL'in dinlediği aktif yerel port (çalışmıyorsa 0).</summary>
        public static int AktifPort { get; private set; }

        /// <summary>Gömülü PostgreSQL sunucusunun bu oturumda başlatılıp aktif olup olmadığını belirtir.</summary>
        public static bool CalisiyorMu => !string.IsNullOrWhiteSpace(AktifBaglantiDizesi) && AktifPort > 0;

        /// <summary>
        /// Verilen bin klasöründe initdb.exe ve pg_ctl.exe dosyalarının her ikisinin de bulunup bulunmadığını doğrular.
        /// </summary>
        public static bool GomuluPostgresKlasoruGecerliMi(string? pgsqlBinDizini)
        {
            if (string.IsNullOrWhiteSpace(pgsqlBinDizini))
                return false;

            string initdbYolu = Path.Combine(pgsqlBinDizini, "initdb.exe");
            string pgCtlYolu = Path.Combine(pgsqlBinDizini, "pg_ctl.exe");
            return File.Exists(initdbYolu) && File.Exists(pgCtlYolu);
        }

        /// <summary>
        /// Önce tercih edilen portu (varsayılan 5439) dener; meşgulse işletim sisteminden boş bir yerel TCP portu alır.
        /// </summary>
        public static int BosYerelPortBul(int tercihEdilenPort = VarsayilanPort)
        {
            if (tercihEdilenPort is > 0 and <= 65535 && YerelPortMusaitMi(tercihEdilenPort))
                return tercihEdilenPort;

            var dinleyici = new TcpListener(IPAddress.Loopback, 0);
            try
            {
                dinleyici.Start();
                return ((IPEndPoint)dinleyici.LocalEndpoint).Port;
            }
            finally
            {
                dinleyici.Stop();
            }
        }

        /// <summary>
        /// Gömülü PostgreSQL 18 örneğini (gerekirse ilk kez initdb ile oluşturarak) sessizce başlatır,
        /// bağlantı hazır olana kadar bekler, 'kademeli_egitim' veritabanını oluşturur ve hazır bağlantı dizesini döndürür.
        /// </summary>
        public static string BaslatVeBaglantiAl(
            string? ozelPgsqlBinDizini = null,
            string? ozelVeriDizini = null,
            TimeSpan? zamanAsimi = null)
        {
            lock (Kilit)
            {
                if (!string.IsNullOrWhiteSpace(AktifBaglantiDizesi) &&
                    string.IsNullOrWhiteSpace(ozelPgsqlBinDizini) &&
                    string.IsNullOrWhiteSpace(ozelVeriDizini))
                {
                    return AktifBaglantiDizesi;
                }

                string pgsqlBinDizini = string.IsNullOrWhiteSpace(ozelPgsqlBinDizini)
                    ? VarsayilanPgsqlBinDizini
                    : ozelPgsqlBinDizini;

                if (!GomuluPostgresKlasoruGecerliMi(pgsqlBinDizini))
                {
                    throw new DirectoryNotFoundException(
                        $"Gömülü PostgreSQL ikili dosyaları ('initdb.exe' ve 'pg_ctl.exe') '{pgsqlBinDizini}' konumunda bulunamadı.");
                }

                string veriDiziniHam = string.IsNullOrWhiteSpace(ozelVeriDizini)
                    ? VarsayilanVeriDizini
                    : ozelVeriDizini;
                string veriDizini = Path.GetFullPath(veriDiziniHam)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                bool varsayilanVeriDiziniMi = string.IsNullOrWhiteSpace(ozelVeriDizini);

                string kokVeriKlasoru = Path.GetDirectoryName(veriDizini)
                    ?? Path.GetTempPath();
                Directory.CreateDirectory(kokVeriKlasoru);

                // İlk açılışta kullanıcı uygulamaya çift tıklarsa iki sürecin aynı anda
                // initdb / pgdata silme yarışına girmesini süreçler arası Mutex ile engelle.
                using var baslatmaKilidi = new Mutex(false, MutexAdiOlustur(veriDizini));
                bool kilitAlindi = false;
                try
                {
                    try
                    {
                        kilitAlindi = baslatmaKilidi.WaitOne(TimeSpan.FromSeconds(60));
                    }
                    catch (AbandonedMutexException)
                    {
                        // Önceki süreç beklenmedik şekilde sonlandıysa kilidi devral ve devam et.
                        kilitAlindi = true;
                    }

                    if (!kilitAlindi)
                    {
                        throw new TimeoutException(
                            "Başka bir Kademeli Eğitim Platformu örneği veritabanını hazırlarken zaman aşımı oluştu.");
                    }

                    string initdbYolu = Path.Combine(pgsqlBinDizini, "initdb.exe");
                    string pgCtlYolu = Path.Combine(pgsqlBinDizini, "pg_ctl.exe");
                    string pgVersionYolu = Path.Combine(veriDizini, "PG_VERSION");
                    string sifreDosyaYolu = Path.Combine(kokVeriKlasoru, SifreDosyaAdi);

                    string yerelSifre;
                    if (!File.Exists(pgVersionYolu))
                    {
                        // Yarım kalmış önceki bir initdb denemesi varsa temizle.
                        if (Directory.Exists(veriDizini))
                        {
                            Directory.Delete(veriDizini, recursive: true);
                        }

                        yerelSifre = YeniYerelSifreUretVeKaydet(sifreDosyaYolu);
                        KumeOlustur(initdbYolu, pgsqlBinDizini, veriDizini, kokVeriKlasoru, yerelSifre);
                    }
                    else
                    {
                        yerelSifre = KayitliYerelSifreyiOku(sifreDosyaYolu, veriDizini);
                    }

                    TimeSpan beklemeSuresi = zamanAsimi ?? TimeSpan.FromSeconds(25);
                    int secilenPort;
                    bool buOturumBaslatti;

                    if (MevcutSunucuCalisiyorMu(pgCtlYolu, pgsqlBinDizini, veriDizini, out int calisanPort))
                    {
                        secilenPort = calisanPort > 0 ? calisanPort : VarsayilanPort;
                        buOturumBaslatti = false;
                    }
                    else
                    {
                        EskiPidDosyasiniTemizle(veriDizini);
                        secilenPort = BosYerelPortBul(VarsayilanPort);
                        SunucuyuBaslat(pgCtlYolu, pgsqlBinDizini, veriDizini, secilenPort);
                        buOturumBaslatti = true;
                    }

                    string yonetimBaglantiDizesi = BaglantiDizesiOlustur(
                        secilenPort,
                        "postgres",
                        yerelSifre,
                        havuzKullan: false,
                        baglantiZamanAsimiSaniye: 3);

                    try
                    {
                        BaglantiHazirOlanaKadarBekle(yonetimBaglantiDizesi, veriDizini, beklemeSuresi);
                        HedefVeritabaniniHazirla(yonetimBaglantiDizesi);
                    }
                    catch
                    {
                        if (buOturumBaslatti)
                        {
                            SunucuyuSessizceDurdur(pgCtlYolu, pgsqlBinDizini, veriDizini);
                        }
                        throw;
                    }

                    string hazirBaglantiDizesi = BaglantiDizesiOlustur(
                        secilenPort,
                        HedefVeritabaniAdi,
                        yerelSifre,
                        havuzKullan: true,
                        baglantiZamanAsimiSaniye: 15);

                    _gomuluOturumAktif = true;
                    _varsayilanVeriDiziniKullanildi = varsayilanVeriDiziniMi;
                    _aktifPgCtlYolu = pgCtlYolu;
                    _aktifVeriDizini = veriDizini;
                    AktifPort = secilenPort;
                    AktifBaglantiDizesi = hazirBaglantiDizesi;

                    return hazirBaglantiDizesi;
                }
                finally
                {
                    if (kilitAlindi)
                    {
                        try { baslatmaKilidi.ReleaseMutex(); } catch { }
                    }
                }
            }
        }

        /// <summary>
        /// Bu oturumda başlatılan gömülü PostgreSQL 18 sürecini 'pg_ctl stop -m fast' ile temizce kapatır.
        /// Birden fazla kez çağrıldığında güvenle yoksayılır (idempotent).
        /// </summary>
        public static void Durdur()
        {
            string? pgCtlYolu;
            string? veriDizini;
            bool varsayilanVeriDiziniMi;

            lock (Kilit)
            {
                if (!_gomuluOturumAktif ||
                    string.IsNullOrWhiteSpace(_aktifPgCtlYolu) ||
                    string.IsNullOrWhiteSpace(_aktifVeriDizini))
                {
                    return;
                }

                pgCtlYolu = _aktifPgCtlYolu;
                veriDizini = _aktifVeriDizini;
                varsayilanVeriDiziniMi = _varsayilanVeriDiziniKullanildi;
                _gomuluOturumAktif = false;
                _varsayilanVeriDiziniKullanildi = false;
                AktifPort = 0;
                AktifBaglantiDizesi = null;
            }

            try
            {
                NpgsqlConnection.ClearAllPools();
            }
            catch
            {
                // Kapanışta havuz temizleme hatası süreci engellememelidir.
            }

            // Aynı uygulamadan başka bir pencere hâlâ açıksa gömülü PostgreSQL'i onun altından kapatma;
            // son kapanan örnek süreci temizce durduracaktır.
            if (varsayilanVeriDiziniMi && BaskaUygulamaOrnegiCalisiyorMu())
                return;

            string? binDizini = Path.GetDirectoryName(pgCtlYolu);
            SunucuyuSessizceDurdur(pgCtlYolu, binDizini ?? AppContext.BaseDirectory, veriDizini);
        }

        private static string MutexAdiOlustur(string veriDizini)
        {
            // FNV-1a 64-bit deterministik yol imzası (kriptografik olmayan yerel Mutex anahtarı).
            ulong imza = 14695981039346656037UL;
            foreach (byte b in BomsuzUtf8.GetBytes(veriDizini.ToUpperInvariant()))
            {
                imza ^= b;
                imza *= 1099511628211UL;
            }
            return $"Local\\KEP_GomuluPg_{imza:X16}";
        }

        private static bool BaskaUygulamaOrnegiCalisiyorMu()
        {
            try
            {
                using Process mevcut = Process.GetCurrentProcess();
                Process[] ayniAdli = Process.GetProcessesByName(mevcut.ProcessName);
                try
                {
                    foreach (Process surec in ayniAdli)
                    {
                        if (surec.Id != mevcut.Id)
                            return true;
                    }
                    return false;
                }
                finally
                {
                    foreach (Process surec in ayniAdli)
                    {
                        try { surec.Dispose(); } catch { }
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private static string VarsayilanVeriDizininiBelirle()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrWhiteSpace(localAppData))
            {
                return Path.Combine(localAppData, UygulamaKlasorAdi, "pgdata");
            }

            return Path.Combine(VeriYolu.VeriKlasoru, "pgdata");
        }

        private static bool YerelPortMusaitMi(int port)
        {
            var dinleyici = new TcpListener(IPAddress.Loopback, port);
            try
            {
                dinleyici.Start();
                return true;
            }
            catch (SocketException)
            {
                return false;
            }
            finally
            {
                try { dinleyici.Stop(); } catch { }
            }
        }

        private static string YeniYerelSifreUretVeKaydet(string sifreDosyaYolu)
        {
            byte[] rastgeleBaytlar = RandomNumberGenerator.GetBytes(24);
            string sifre = Convert.ToHexString(rastgeleBaytlar);
            File.WriteAllText(sifreDosyaYolu, sifre, BomsuzUtf8);
            return sifre;
        }

        private static string KayitliYerelSifreyiOku(string sifreDosyaYolu, string veriDizini)
        {
            if (!File.Exists(sifreDosyaYolu))
            {
                throw new InvalidOperationException(
                    $"Gömülü PostgreSQL veri dizini ('{veriDizini}') mevcut ancak yerel kimlik anahtarı " +
                    $"('{sifreDosyaYolu}') bulunamadı. Veritabanını sıfırlamak için bu klasörü yedekleyip silebilirsiniz.");
            }

            string sifre = File.ReadAllText(sifreDosyaYolu, BomsuzUtf8).Trim();
            if (string.IsNullOrWhiteSpace(sifre))
            {
                throw new InvalidOperationException(
                    $"Gömülü PostgreSQL yerel kimlik anahtarı dosyası ('{sifreDosyaYolu}') boş veya bozuk.");
            }

            return sifre;
        }

        private static void KumeOlustur(
            string initdbYolu,
            string pgsqlBinDizini,
            string veriDizini,
            string geciciKlasor,
            string yerelSifre)
        {
            string geciciSifreDosyasi = Path.Combine(geciciKlasor, $".pgpw-{Guid.NewGuid():N}.tmp");
            File.WriteAllText(geciciSifreDosyasi, yerelSifre, BomsuzUtf8);

            try
            {
                string argumanlar =
                    $"-D \"{veriDizini}\" -U {VarsayilanKullanici} -E UTF8 --no-locale -A scram-sha-256 --pwfile=\"{geciciSifreDosyasi}\"";

                (int cikisKodu, string cikti, string hata) = KomutuCalistir(
                    initdbYolu,
                    argumanlar,
                    pgsqlBinDizini,
                    zamanAsimiMs: 60_000);

                if (cikisKodu != 0)
                {
                    throw new InvalidOperationException(
                        $"Gömülü PostgreSQL veritabanı kümesi oluşturulamadı (initdb çıkış kodu: {cikisKodu}).\n" +
                        $"{(!string.IsNullOrWhiteSpace(hata) ? hata : cikti)}");
                }
            }
            finally
            {
                try
                {
                    if (File.Exists(geciciSifreDosyasi))
                    {
                        File.WriteAllText(geciciSifreDosyasi, string.Empty, BomsuzUtf8);
                        File.Delete(geciciSifreDosyasi);
                    }
                }
                catch
                {
                    // Geçici şifre dosyası silinemese bile başlatma akışı bozulmaz.
                }
            }
        }

        private static bool MevcutSunucuCalisiyorMu(
            string pgCtlYolu,
            string pgsqlBinDizini,
            string veriDizini,
            out int port)
        {
            port = 0;
            string pidDosyasi = Path.Combine(veriDizini, "postmaster.pid");
            if (!File.Exists(pidDosyasi))
                return false;

            (int cikisKodu, _, _) = KomutuCalistir(
                pgCtlYolu,
                $"-D \"{veriDizini}\" status",
                pgsqlBinDizini,
                zamanAsimiMs: 5_000);

            if (cikisKodu != 0)
                return false;

            port = PostmasterPidPortunuOku(pidDosyasi);
            return true;
        }

        private static void EskiPidDosyasiniTemizle(string veriDizini)
        {
            string pidDosyasi = Path.Combine(veriDizini, "postmaster.pid");
            if (!File.Exists(pidDosyasi))
                return;

            try
            {
                string[] satirlar = File.ReadAllLines(pidDosyasi);
                if (satirlar.Length > 0 && int.TryParse(satirlar[0].Trim(), out int pid) && pid > 0)
                {
                    try
                    {
                        using Process surec = Process.GetProcessById(pid);
                        if (!surec.HasExited &&
                            surec.ProcessName.Contains("postgres", StringComparison.OrdinalIgnoreCase))
                        {
                            return;
                        }
                    }
                    catch (ArgumentException)
                    {
                        // Süreç artık çalışmıyor; eski postmaster.pid güvenle silinebilir.
                    }
                }

                File.Delete(pidDosyasi);
            }
            catch
            {
                // Temizlik başarısız olsa bile pg_ctl kendi kontrolünü yapacaktır.
            }
        }

        private static int PostmasterPidPortunuOku(string pidDosyasi)
        {
            try
            {
                string[] satirlar = File.ReadAllLines(pidDosyasi);
                // PostgreSQL postmaster.pid dosyasında 4. satır (index 3) dinlenen port numarasıdır.
                if (satirlar.Length >= 4 && int.TryParse(satirlar[3].Trim(), out int port) && port is > 0 and <= 65535)
                {
                    return port;
                }
            }
            catch
            {
                // Okunamazsa 0 döner ve varsayılan port denenir.
            }

            return 0;
        }

        private static void SunucuyuBaslat(
            string pgCtlYolu,
            string pgsqlBinDizini,
            string veriDizini,
            int port)
        {
            string gunlukYolu = Path.Combine(veriDizini, "postgres.log");
            string argumanlar = $"-D \"{veriDizini}\" -l \"{gunlukYolu}\" -o \"-p {port} -h 127.0.0.1\" start";

            // ÖNEMLİ: pg_ctl start arka planda postgres.exe alt sürecini doğurur.
            // StandardOutput/StandardError yönlendirilirse alt süreç boru tutamacını miras alıp
            // okuma çağrısını kilitleyebileceğinden yalnızca -l ile günlük dosyasına yazılır.
            var baslatmaBilgisi = SurecBaslatmaBilgisiOlustur(
                pgCtlYolu,
                argumanlar,
                pgsqlBinDizini,
                ciktiYonlendir: false);

            using var surec = Process.Start(baslatmaBilgisi)
                ?? throw new InvalidOperationException("pg_ctl.exe süreci başlatılamadı.");

            if (surec.WaitForExit(15_000) && surec.ExitCode != 0)
            {
                string gunlukOzeti = GunlukSonSatirlariniOku(gunlukYolu);
                throw new InvalidOperationException(
                    $"Gömülü PostgreSQL 18 başlatılamadı (pg_ctl çıkış kodu: {surec.ExitCode})." +
                    (string.IsNullOrWhiteSpace(gunlukOzeti) ? string.Empty : $"\n\nGünlük:\n{gunlukOzeti}"));
            }
        }

        private static void BaglantiHazirOlanaKadarBekle(
            string yonetimBaglantiDizesi,
            string veriDizini,
            TimeSpan zamanAsimi)
        {
            var kronometre = Stopwatch.StartNew();
            Exception? sonHata = null;

            while (kronometre.Elapsed < zamanAsimi)
            {
                try
                {
                    using var baglanti = new NpgsqlConnection(yonetimBaglantiDizesi);
                    baglanti.Open();
                    return;
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "28P01" || pgEx.SqlState == "28000")
                {
                    // Sunucu ayakta ancak parola reddedildi; daha fazla beklemeye gerek yok.
                    throw new InvalidOperationException(
                        "Gömülü PostgreSQL 18 kimlik doğrulaması başarısız oldu. " +
                        "Yerel veri dizini ile anahtar dosyası uyumsuz olabilir.",
                        pgEx);
                }
                catch (Exception ex) when (ex is NpgsqlException || ex is SocketException || ex is TimeoutException)
                {
                    sonHata = ex;
                    Thread.Sleep(250);
                }
            }

            string gunlukOzeti = GunlukSonSatirlariniOku(Path.Combine(veriDizini, "postgres.log"));
            throw new TimeoutException(
                $"Gömülü PostgreSQL 18 {zamanAsimi.TotalSeconds:0} saniye içinde bağlantıya hazır hale gelmedi." +
                (string.IsNullOrWhiteSpace(gunlukOzeti) ? string.Empty : $"\n\npostgres.log:\n{gunlukOzeti}"),
                sonHata);
        }

        private static void HedefVeritabaniniHazirla(string yonetimBaglantiDizesi)
        {
            using var baglanti = new NpgsqlConnection(yonetimBaglantiDizesi);
            baglanti.Open();

            using var kontrolKomutu = new NpgsqlCommand(
                "SELECT 1 FROM pg_database WHERE datname = @ad;",
                baglanti);
            kontrolKomutu.Parameters.AddWithValue("@ad", HedefVeritabaniAdi);

            object? mevcut = kontrolKomutu.ExecuteScalar();
            if (mevcut == null)
            {
                using var olusturKomutu = new NpgsqlCommand(
                    $"CREATE DATABASE {HedefVeritabaniAdi} WITH ENCODING 'UTF8';",
                    baglanti);
                olusturKomutu.ExecuteNonQuery();
            }
        }

        private static void SunucuyuSessizceDurdur(string pgCtlYolu, string pgsqlBinDizini, string veriDizini)
        {
            try
            {
                if (!File.Exists(pgCtlYolu) || !Directory.Exists(veriDizini))
                    return;

                var baslatmaBilgisi = SurecBaslatmaBilgisiOlustur(
                    pgCtlYolu,
                    $"-D \"{veriDizini}\" stop -m fast",
                    pgsqlBinDizini,
                    ciktiYonlendir: false);

                using var surec = Process.Start(baslatmaBilgisi);
                surec?.WaitForExit(10_000);
            }
            catch
            {
                // Kapanış sırasında hata yutulur; uygulamanın çıkışı engellenmez.
            }
        }

        private static (int CikisKodu, string Cikti, string Hata) KomutuCalistir(
            string dosyaYolu,
            string argumanlar,
            string pgsqlBinDizini,
            int zamanAsimiMs)
        {
            var baslatmaBilgisi = SurecBaslatmaBilgisiOlustur(
                dosyaYolu,
                argumanlar,
                pgsqlBinDizini,
                ciktiYonlendir: true);

            using var surec = Process.Start(baslatmaBilgisi)
                ?? throw new InvalidOperationException($"'{Path.GetFileName(dosyaYolu)}' süreci başlatılamadı.");

            var ciktiTamponu = new StringBuilder();
            var hataTamponu = new StringBuilder();

            surec.OutputDataReceived += (_, e) =>
            {
                if (e.Data != null)
                    ciktiTamponu.AppendLine(e.Data);
            };
            surec.ErrorDataReceived += (_, e) =>
            {
                if (e.Data != null)
                    hataTamponu.AppendLine(e.Data);
            };

            surec.BeginOutputReadLine();
            surec.BeginErrorReadLine();

            if (!surec.WaitForExit(zamanAsimiMs))
            {
                try { surec.Kill(entireProcessTree: true); } catch { }
                throw new TimeoutException(
                    $"'{Path.GetFileName(dosyaYolu)}' komutu {zamanAsimiMs / 1000} saniye içinde tamamlanmadı.");
            }

            // Asenkron çıktı akışlarının tamamen boşalmasını bekle.
            surec.WaitForExit();
            return (surec.ExitCode, ciktiTamponu.ToString().Trim(), hataTamponu.ToString().Trim());
        }

        private static ProcessStartInfo SurecBaslatmaBilgisiOlustur(
            string dosyaYolu,
            string argumanlar,
            string pgsqlBinDizini,
            bool ciktiYonlendir)
        {
            var bilgi = new ProcessStartInfo
            {
                FileName = dosyaYolu,
                Arguments = argumanlar,
                WorkingDirectory = pgsqlBinDizini,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                RedirectStandardOutput = ciktiYonlendir,
                RedirectStandardError = ciktiYonlendir
            };

            // Gömülü pgsql\bin klasörünü PATH başına ekleyerek sistemdeki farklı libpq/OpenSSL DLL çakışmalarını önle.
            string mevcutPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            bilgi.Environment["PATH"] = pgsqlBinDizini + Path.PathSeparator + mevcutPath;
            bilgi.Environment["PGCLIENTENCODING"] = "UTF8";

            return bilgi;
        }

        private static string BaglantiDizesiOlustur(
            int port,
            string veritabani,
            string sifre,
            bool havuzKullan,
            int baglantiZamanAsimiSaniye)
        {
            var kurucu = new NpgsqlConnectionStringBuilder
            {
                Host = "127.0.0.1",
                Port = port,
                Database = veritabani,
                Username = VarsayilanKullanici,
                Password = sifre,
                Pooling = havuzKullan,
                Timeout = baglantiZamanAsimiSaniye
            };
            return kurucu.ConnectionString;
        }

        private static string GunlukSonSatirlariniOku(string gunlukYolu, int enFazlaSatir = 15)
        {
            try
            {
                if (!File.Exists(gunlukYolu))
                    return string.Empty;

                using var akis = new FileStream(gunlukYolu, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var okuyucu = new StreamReader(akis, Encoding.UTF8);
                string tumIcerik = okuyucu.ReadToEnd();
                if (string.IsNullOrWhiteSpace(tumIcerik))
                    return string.Empty;

                string[] satirlar = tumIcerik.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                int baslangic = Math.Max(0, satirlar.Length - enFazlaSatir);
                return string.Join(Environment.NewLine, satirlar[baslangic..]);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
