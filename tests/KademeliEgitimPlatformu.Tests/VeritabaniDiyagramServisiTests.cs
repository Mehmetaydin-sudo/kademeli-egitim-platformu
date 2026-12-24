using System;
using System.Linq;
using KademeliEgitimPlatformu.Models;
using KademeliEgitimPlatformu.Services;
using Npgsql;
using Xunit;

namespace KademeliEgitimPlatformu.Tests
{
    public class VeritabaniDiyagramServisiTests
    {
        [Fact]
        public void VarsayilanDiyagram_TumZorunluTablolariVeIliskileriIcerir()
        {
            var tablolar = VeritabaniDiyagramServisi.VarsayilanTablolariAl();
            var iliskiler = VeritabaniDiyagramServisi.VarsayilanIliskileriAl();

            Assert.Equal(VeritabaniBaglantisi.ZorunluTablolar.Count, tablolar.Count);
            foreach (string zorunlu in VeritabaniBaglantisi.ZorunluTablolar)
            {
                Assert.Contains(tablolar, t => t.Ad.Equals(zorunlu, StringComparison.OrdinalIgnoreCase));
            }

            Assert.Equal(11, iliskiler.Count);
            Assert.All(iliskiler, r =>
            {
                Assert.Contains(tablolar, t => t.Ad == r.KaynakTablo);
                Assert.Contains(tablolar, t => t.Ad == r.HedefTablo);
            });
        }

        [Fact]
        public void MermaidMetni_GecerliErDiyagramiUretir()
        {
            string mermaid = VeritabaniDiyagramServisi.MermaidMetniUret();

            Assert.StartsWith("erDiagram", mermaid);
            Assert.Contains("disiplinler ||--o{ sorular : \"fk_sorular_disiplin\"", mermaid);
            Assert.Contains("zorluk_seviyeleri ||--o{ sorular : \"fk_sorular_zorluk\"", mermaid);
            Assert.Contains("sorular ||--o{ yanlis_cevaplar : \"fk_yanlis_cevaplar_soru\"", mermaid);
            Assert.Contains("kullanicilar ||--o| kullanici_ilerleme : \"fk_kullanici_ilerleme_kullanici\"", mermaid);
        }

        [Fact]
        public void CanliVeritabani_TumIliskiselTabloVeForeignKeyleriDogrular()
        {
            VeritabaniDiyagramModeli model = VeritabaniDiyagramServisi.Yukle();

            Assert.True(model.VeritabaniBagli, model.DurumMesaji);
            Assert.Equal(9, model.Tablolar.Count);
            Assert.All(model.Tablolar, t => Assert.NotNull(t.CanliKayitSayisi));
            Assert.All(model.Iliskiler, r => Assert.True(r.CanliDogrulandi, $"FK doğrulanamadı: {r.KisitAdi}"));

            // Referans tablolarının tohumlandığını doğrula
            Assert.Equal(3, model.Tablolar.First(t => t.Ad == "disiplinler").CanliKayitSayisi);
            Assert.Equal(3, model.Tablolar.First(t => t.Ad == "zorluk_seviyeleri").CanliKayitSayisi);
        }

        [Fact]
        public void KarneServisi_SoruIdVeKullaniciIdYabanciAnahtariIleKayitVeCascadeCalisir()
        {
            var soruServisi = new SoruServisi();
            Soru ornekSoru = soruServisi.TumSorulariGetir().First();
            Assert.True(ornekSoru.Id > 0);

            var kullaniciServisi = new KullaniciServisi();
            string geciciAd = "fk_test_" + Guid.NewGuid().ToString("N")[..12];
            Kullanici kullanici = kullaniciServisi.KayitOl(geciciAd, "TestSifre123!", "FK Test Kullanıcısı");

            try
            {
                var karne = new KarneServisi(kullaniciId: kullanici.Id);
                var yeniKayit = new YanlisKaydi(
                    DateTime.Now,
                    ornekSoru.Disiplin,
                    ornekSoru.Zorluk,
                    "[TEST-FK] " + ornekSoru.Baslik,
                    ornekSoru.Secenekler[0],
                    ornekSoru.Secenekler[ornekSoru.DogruSecenekIndex],
                    "FK ilişki doğrulama kaydı",
                    ornekSoru.Id);

                karne.Kaydet(new[] { yeniKayit });
                var son = karne.SonKayitlar(5);
                var bulunan = son.FirstOrDefault(y => y.Baslik == yeniKayit.Baslik);
                Assert.NotNull(bulunan);
                Assert.Equal(ornekSoru.Id, bulunan!.SoruId);
            }
            finally
            {
                // Kullanıcı silinince fk_yanlis_cevaplar_kullanici (ON DELETE CASCADE) kaydı da temizler.
                using var baglanti = VeritabaniBaglantisi.Ac();
                using var temizle = new NpgsqlCommand("DELETE FROM kullanicilar WHERE id = @id;", baglanti);
                temizle.Parameters.AddWithValue("@id", kullanici.Id);
                temizle.ExecuteNonQuery();
            }
        }
    }
}
