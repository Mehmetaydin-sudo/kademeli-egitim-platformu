using System;
using KademeliEgitimPlatformu.Models;
using KademeliEgitimPlatformu.Services;
using Xunit;

namespace KademeliEgitimPlatformu.Tests
{
    public class UygulamaModuServisiTests
    {
        [Fact]
        public void StandartSurum_SoruLimitleri_DogruDoner()
        {
            Assert.Equal(15, UygulamaModuServisi.SinavSoruLimiti(SinavTuru.Normal, testSurumu: false));
            Assert.Equal(10, UygulamaModuServisi.SinavSoruLimiti(SinavTuru.AraSinav, testSurumu: false));
            Assert.Equal(10, UygulamaModuServisi.SinavSoruLimiti(SinavTuru.KolayOrtaGecisSinavi, testSurumu: false));
            Assert.Equal(10, UygulamaModuServisi.SinavSoruLimiti(SinavTuru.OrtaZorGecisSinavi, testSurumu: false));
        }

        [Fact]
        public void TestSurumu_SoruLimitleri_BesAltiAraligindaDoner()
        {
            UygulamaModuServisi.TestLimitleriniAyarla(
                UygulamaModuServisi.TestNormalSoruLimiti,
                UygulamaModuServisi.TestAraSinavSoruLimiti);

            int normal = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.Normal, testSurumu: true);
            int araSinav = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.AraSinav, testSurumu: true);
            int kolayOrta = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.KolayOrtaGecisSinavi, testSurumu: true);
            int ortaZor = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.OrtaZorGecisSinavi, testSurumu: true);

            Assert.InRange(normal, 5, 6);
            Assert.InRange(araSinav, 5, 6);
            Assert.Equal(6, normal);
            Assert.Equal(5, araSinav);
            Assert.Equal(5, kolayOrta);
            Assert.Equal(5, ortaZor);
        }

        [Fact]
        public void TestSurumu_KomutSatiriParametresiyle_AcilipKapanabilir()
        {
            bool onceki = UygulamaModuServisi.TestSurumuAktif;
            try
            {
                Assert.True(UygulamaModuServisi.BaslangicAyariniYukle(new[] { "--test" }));
                Assert.True(UygulamaModuServisi.TestSurumuAktif);

                Assert.False(UygulamaModuServisi.BaslangicAyariniYukle(new[] { "--normal" }));
                Assert.False(UygulamaModuServisi.TestSurumuAktif);

                Assert.True(UygulamaModuServisi.BaslangicAyariniYukle(new[] { "--test-surumu" }));
                Assert.True(UygulamaModuServisi.TestSurumuAktif);
            }
            finally
            {
                UygulamaModuServisi.TestSurumuAyarla(onceki);
            }
        }

        [Fact]
        public void TestSurumu_HazirSoruHavuzundanTamBesAltiSoruSecer()
        {
            var tumSorular = HazirSoruHavuzuServisi.TumHazirSorulariGetir();
            int normalLimit = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.Normal, testSurumu: true);
            int araLimit = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.AraSinav, testSurumu: true);

            var normalOturum = HazirSoruHavuzuServisi.OturumSorulariniSec(tumSorular, normalLimit, disiplinDengeli: true, new Random(42));
            var araOturum = HazirSoruHavuzuServisi.OturumSorulariniSec(tumSorular, araLimit, disiplinDengeli: false, new Random(42));

            Assert.Equal(6, normalOturum.Count);
            Assert.Equal(5, araOturum.Count);
        }
    }
}
