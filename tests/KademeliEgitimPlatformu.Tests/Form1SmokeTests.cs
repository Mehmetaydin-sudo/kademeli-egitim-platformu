using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using KademeliEgitimPlatformu.Services;
using Xunit;

namespace KademeliEgitimPlatformu.Tests
{
    public class Form1SmokeTests
    {
        /// <summary>
        /// Formun tüm ekranlarıyla (sadeleştirilmiş ana menü, seçilebilir ara sınav listesi,
        /// sınav, simülatör) hatasız oluşturulabildiğini doğrular. WinForms STA iş parçacığı ister.
        /// </summary>
        [Fact]
        public void Form1_ButunEkranlarla_Olusturulabilir()
        {
            Exception? hata = null;
            string? baslik = null;
            int araSinavListesiOgeSayisi = 0;

            bool oncekiTestModu = UygulamaModuServisi.TestSurumuAktif;
            UygulamaModuServisi.TestSurumuAyarla(false);

            var isParcacigi = new Thread(() =>
            {
                try
                {
                    using var form = new Form1();
                    baslik = form.Text;

                    ListView? araSinavListesi = TumKontrolleriGez(form).OfType<ListView>().FirstOrDefault();
                    araSinavListesiOgeSayisi = araSinavListesi?.Items.Count ?? 0;
                }
                catch (Exception ex)
                {
                    hata = ex;
                }
            })
            {
                IsBackground = true
            };
            isParcacigi.SetApartmentState(ApartmentState.STA);

            isParcacigi.Start();
            bool tamamlandi = isParcacigi.Join(TimeSpan.FromSeconds(60));
            UygulamaModuServisi.TestSurumuAyarla(oncekiTestModu);

            Assert.True(tamamlandi, "Form1 oluşturulması 60 saniyede tamamlanmadı (bekleyen bir ileti kutusu olabilir).");
            Assert.Null(hata);
            Assert.NotNull(baslik);
            Assert.Contains("Kademeli Eğitim Platformu", baslik);
            Assert.Contains("v1.1.0", baslik);
            Assert.Equal(5, araSinavListesiOgeSayisi);
        }

        [Fact]
        public void Form1_TestSurumuAcikken_BaslikVeSoruLimitiYansitilir()
        {
            Exception? hata = null;
            string? baslik = null;

            bool oncekiTestModu = UygulamaModuServisi.TestSurumuAktif;
            UygulamaModuServisi.TestSurumuAyarla(true);

            var isParcacigi = new Thread(() =>
            {
                try
                {
                    using var form = new Form1();
                    baslik = form.Text;
                }
                catch (Exception ex)
                {
                    hata = ex;
                }
            })
            {
                IsBackground = true
            };
            isParcacigi.SetApartmentState(ApartmentState.STA);

            isParcacigi.Start();
            bool tamamlandi = isParcacigi.Join(TimeSpan.FromSeconds(60));
            UygulamaModuServisi.TestSurumuAyarla(oncekiTestModu);

            Assert.True(tamamlandi);
            Assert.Null(hata);
            Assert.NotNull(baslik);
            Assert.Contains("TEST SÜRÜMÜ", baslik);
            Assert.Contains("6/5 Soru", baslik);
        }

        [Fact]
        public void VeritabaniDiyagramFormu_HatasizOlusturulabilir()
        {
            Exception? hata = null;
            string? baslik = null;

            var isParcacigi = new Thread(() =>
            {
                try
                {
                    using var diyagram = new VeritabaniDiyagramFormu();
                    baslik = diyagram.Text;
                }
                catch (Exception ex)
                {
                    hata = ex;
                }
            })
            {
                IsBackground = true
            };
            isParcacigi.SetApartmentState(ApartmentState.STA);

            isParcacigi.Start();
            bool tamamlandi = isParcacigi.Join(TimeSpan.FromSeconds(60));

            Assert.True(tamamlandi);
            Assert.Null(hata);
            Assert.NotNull(baslik);
            Assert.Contains("ER Diyagramı", baslik);
        }

        [Fact]
        public void Form1_KlavyeKisayoluAltyapisi_Aktif()
        {
            Exception? hata = null;
            bool keyPreview = false;

            var isParcacigi = new Thread(() =>
            {
                try
                {
                    using var form = new Form1();
                    keyPreview = form.KeyPreview;
                }
                catch (Exception ex)
                {
                    hata = ex;
                }
            })
            {
                IsBackground = true
            };
            isParcacigi.SetApartmentState(ApartmentState.STA);

            isParcacigi.Start();
            isParcacigi.Join(TimeSpan.FromSeconds(60));

            Assert.Null(hata);
            Assert.True(keyPreview);
        }

        private static IEnumerable<Control> TumKontrolleriGez(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                yield return c;
                foreach (Control alt in TumKontrolleriGez(c))
                    yield return alt;
            }
        }
    }
}
