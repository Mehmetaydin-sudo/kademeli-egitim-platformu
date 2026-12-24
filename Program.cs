using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using KademeliEgitimPlatformu.Services;

namespace KademeliEgitimPlatformu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Standart / Test Sürümü (5-6 soru) çalışma modunu başlatma parametrelerinden yükle.
            UygulamaModuServisi.BaslangicAyariniYukle(args);

            // Beklenmeyen hatalarda uygulamanın sessizce kapanması yerine
            // kullanıcıya anlaşılır bir mesaj göster ve hatayı günlüğe yaz.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HataGoster(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => HataGoster(e.ExceptionObject as Exception);
            AppDomain.CurrentDomain.ProcessExit += (_, _) => YerelPostgresYoneticisi.Durdur();

            try
            {
                if (YerelPostgresYoneticisi.GomuluPostgresMevcutMu)
                {
                    // Taşınabilir PostgreSQL 18 varsa ilk kurulumda (initdb) kullanıcı beklemesiz kalmasın
                    // diye hafif bir açılış bilgi penceresi eşliğinde otomatik başlat ve şemayı hazırla.
                    GomuluVeritabaniniBaslatVeHazirla();
                }

                // Ana mesaj döngüsü bittiğinde gömülü PostgreSQL sürecini temizce durdur.
                Application.ApplicationExit += (_, _) => YerelPostgresYoneticisi.Durdur();
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            finally
            {
                YerelPostgresYoneticisi.Durdur();
            }
        }

        private static void GomuluVeritabaniniBaslatVeHazirla()
        {
            Exception? baslatmaHatasi = null;
            bool ilkKurulumMu = !File.Exists(Path.Combine(YerelPostgresYoneticisi.VarsayilanVeriDizini, "PG_VERSION"));

            using var beklemeFormu = new Form
            {
                Text = "Kademeli Eğitim Platformu",
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                ClientSize = new Size(420, 128),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                ShowInTaskbar = true,
                TopMost = true
            };
            UygulamaIkonu.Uygula(beklemeFormu);

            var cerceve = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(22, 32, 50)
            };
            cerceve.Paint += (_, e) =>
            {
                using var kalem = new Pen(Color.FromArgb(56, 189, 248), 1.5f);
                e.Graphics.DrawRectangle(kalem, 0, 0, cerceve.Width - 1, cerceve.Height - 1);
            };

            var lblBaslik = new Label
            {
                Text = "🎓 Kademeli Eğitim Platformu",
                Font = FontOnbellegi.Al("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Dock = DockStyle.Top,
                Height = 32
            };

            var lblDurum = new Label
            {
                Text = ilkKurulumMu
                    ? "İlk açılış: Yerel PostgreSQL 18 veritabanı oluşturuluyor, lütfen bekleyin..."
                    : "Yerel PostgreSQL 18 veritabanı başlatılıyor...",
                Font = FontOnbellegi.Al("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(203, 213, 225),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            cerceve.Controls.Add(lblDurum);
            cerceve.Controls.Add(lblBaslik);
            beklemeFormu.Controls.Add(cerceve);

            beklemeFormu.Shown += async (_, _) =>
            {
                try
                {
                    await Task.Run(() =>
                    {
                        string gomuluBaglantiDizesi = YerelPostgresYoneticisi.BaslatVeBaglantiAl();
                        VeritabaniBaglantisi.GomuluBaglantiAyarla(gomuluBaglantiDizesi);
                        VeritabaniBaglantisi.TablolariHazirla();
                    });
                }
                catch (Exception ex)
                {
                    baslatmaHatasi = ex;
                }
                finally
                {
                    if (!beklemeFormu.IsDisposed)
                        beklemeFormu.Close();
                }
            };

            beklemeFormu.ShowDialog();

            if (baslatmaHatasi != null)
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(baslatmaHatasi).Throw();
        }

        private static void HataGoster(Exception? ex)
        {
            string ayrinti = ex?.ToString() ?? "Bilinmeyen hata";

            try
            {
                string gunlukYolu = Path.Combine(VeriYolu.VeriKlasoru, "hata.log");
                File.AppendAllText(gunlukYolu,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ayrinti}{Environment.NewLine}{Environment.NewLine}");
            }
            catch
            {
                // Günlük yazılamasa bile kullanıcıya mesaj gösterilir.
            }

            MessageBox.Show(
                "Beklenmeyen bir hata oluştu.\n\n" +
                (ex?.Message ?? "Bilinmeyen hata") +
                "\n\nAyrıntılar hata.log dosyasına yazıldı.",
                "Kademeli Eğitim Platformu — Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
