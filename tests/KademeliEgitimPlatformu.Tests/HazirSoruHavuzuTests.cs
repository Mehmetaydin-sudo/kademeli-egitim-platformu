using System;
using System.Collections.Generic;
using System.Linq;
using KademeliEgitimPlatformu.Models;
using KademeliEgitimPlatformu.Services;
using Xunit;

namespace KademeliEgitimPlatformu.Tests
{
    public class HazirSoruHavuzuTests
    {
        [Fact]
        public void GorselProgramlamaHavuzu_IkiYuzGecerliSoruVePedagojikAciklamaIcerir()
        {
            IReadOnlyList<Soru> sorular = HazirSoruHavuzuServisi.GorselProgramlamaSorulariniGetir();

            Assert.Equal(200, sorular.Count);
            Assert.All(sorular, s =>
            {
                Assert.Equal(DisiplinTuru.GorselProgramlama, s.Disiplin);
                Assert.True(SoruDogrulayici.GecerliMi(s));
                Assert.Equal(3, s.YanlisCevapAciklamalari.Count);
                Assert.False(s.YanlisCevapAciklamalari.ContainsKey(s.DogruSecenekIndex));
                Assert.DoesNotContain(s.Secenekler, sec => sec.StartsWith("A) ") || sec.StartsWith("B) "));
                Assert.DoesNotContain(s.Secenekler, sec => sec.Contains("Page ", StringComparison.OrdinalIgnoreCase));
            });

            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Kolay));
            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Orta));
            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Zor));
            Assert.Equal(50, sorular.Count(s => s.Etiket == "AraSinav"));
        }

        [Fact]
        public void VeriTabaniHavuzu_IkiYuzGecerliSoruVePedagojikAciklamaIcerir()
        {
            IReadOnlyList<Soru> sorular = HazirSoruHavuzuServisi.VeriTabaniSorulariniGetir();

            Assert.Equal(200, sorular.Count);
            Assert.All(sorular, s =>
            {
                Assert.Equal(DisiplinTuru.VeriTabanlari, s.Disiplin);
                Assert.True(SoruDogrulayici.GecerliMi(s));
                Assert.Equal(3, s.YanlisCevapAciklamalari.Count);
                Assert.False(s.YanlisCevapAciklamalari.ContainsKey(s.DogruSecenekIndex));
                Assert.DoesNotContain(s.Secenekler, sec => sec.StartsWith("A) ") || sec.StartsWith("B) "));
                Assert.DoesNotContain(s.Secenekler, sec => sec.Contains("Page ", StringComparison.OrdinalIgnoreCase));
            });

            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Kolay));
            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Orta));
            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Zor));
            Assert.Equal(50, sorular.Count(s => s.Etiket == "AraSinav"));
        }

        [Fact]
        public void SiberGuvenlikHavuzu_IkiYuzGecerliSoruVePedagojikAciklamaIcerir()
        {
            IReadOnlyList<Soru> sorular = HazirSoruHavuzuServisi.SiberGuvenlikSorulariniGetir();

            Assert.Equal(200, sorular.Count);
            Assert.Equal(200, HazirSoruHavuzuServisi.DisiplineGoreGetir(DisiplinTuru.SiberGuvenlik).Count);
            Assert.Equal(200, sorular.Select(s => s.Baslik.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.All(sorular, s =>
            {
                Assert.Equal(DisiplinTuru.SiberGuvenlik, s.Disiplin);
                Assert.True(SoruDogrulayici.GecerliMi(s));
                Assert.Equal(3, s.YanlisCevapAciklamalari.Count);
                Assert.False(s.YanlisCevapAciklamalari.ContainsKey(s.DogruSecenekIndex));
                Assert.DoesNotContain(s.Secenekler, sec => sec.StartsWith("A) ") || sec.StartsWith("B) "));

                for (int i = 0; i < 4; i++)
                {
                    if (i == s.DogruSecenekIndex)
                        continue;

                    // Her yanlış şıkkın açıklaması kendi şık metniyle eşleşmelidir (indeks kayması olmamalı).
                    string aciklama = s.YanlisCevapAciklamalari[i];
                    Assert.StartsWith(s.Secenekler[i] + ":", aciklama, StringComparison.Ordinal);
                }
            });

            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Kolay));
            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Orta));
            Assert.Equal(50, sorular.Count(s => s.Etiket == null && s.Zorluk == ZorlukSeviyesi.Zor));
            Assert.Equal(50, sorular.Count(s => s.Etiket == "AraSinav"));
        }

        [Theory]
        [InlineData("Neden Yanlış (A): DataGridView yalnızca sunum katmanıdır.", "DataGridView yalnızca sunum katmanıdır.")]
        [InlineData("Yanlış Seçenek Açıklaması (int): 4 byte yer kaplar.", "int: 4 byte yer kaplar.")]
        [InlineData("Yanlış Seçenek Açıklaması (SUM()): Sayısal toplamı hesaplar.", "SUM(): Sayısal toplamı hesaplar.")]
        [InlineData("Yanlış Seçenek Açıklaması ((int)): Açık tür dönüşümü derleme hatası verir.", "(int): Açık tür dönüşümü derleme hatası verir.")]
        [InlineData("Yanlış Seçenek Açıklaması (Üst Sorgu (Outer Query)): İç sorguyu kapsar.", "Üst Sorgu (Outer Query): İç sorguyu kapsar.")]
        public void PedagojikAciklamaNormallestir_TumBicimleriTemizler(string ham, string beklenen)
        {
            Assert.Equal(beklenen, HazirSoruHavuzuServisi.PedagojikAciklamaNormallestir(ham));
        }

        [Fact]
        public void OturumSorulariniSec_KarmaSinavdaDisiplinleriDengeliSecer()
        {
            IReadOnlyList<Soru> havuz = SoruServisi.VarsayilanSoruHavuzu();

            List<Soru> oturum = HazirSoruHavuzuServisi.OturumSorulariniSec(
                havuz,
                maksimumAdet: 15,
                disiplinDengeli: true,
                rastgele: new Random(42));

            Assert.Equal(15, oturum.Count);
            Assert.Contains(oturum, s => s.Disiplin == DisiplinTuru.GorselProgramlama);
            Assert.Contains(oturum, s => s.Disiplin == DisiplinTuru.VeriTabanlari);
            Assert.Contains(oturum, s => s.Disiplin == DisiplinTuru.SiberGuvenlik);
        }

        [Fact]
        public void SoruGorunumu_KaristirmaSonrasiPedagojikAciklamaDogruSiktaKalir()
        {
            Soru ornek = HazirSoruHavuzuServisi.VeriTabaniSorulariniGetir()[0];
            SoruGorunumu gorunum = SoruGorunumu.Olustur(ornek, karistir: true, rastgele: new Random(7));

            for (int i = 0; i < 4; i++)
            {
                if (i == gorunum.DogruSecenekIndex)
                {
                    Assert.Null(gorunum.Aciklama(i));
                }
                else
                {
                    string geriBildirim = HazirSoruHavuzuServisi.PedagojikGeriBildirimMetni(gorunum, i);
                    Assert.False(string.IsNullOrWhiteSpace(geriBildirim));
                    Assert.DoesNotContain("Neden Yanlış (", geriBildirim);
                }
            }
        }

        [Fact]
        public void PostgreSql_Tohumlama_HazirSoruHavuzununTamaminiYukler()
        {
            var servis = new SoruServisi();

            Assert.True(servis.SoruSayisi() >= 623);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.GorselProgramlama, ZorlukSeviyesi.Kolay).Count >= 50);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.GorselProgramlama, ZorlukSeviyesi.Zor).Count >= 50);
            Assert.True(servis.AraSinavSorulariniGetir(DisiplinTuru.GorselProgramlama).Count >= 55);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.VeriTabanlari, ZorlukSeviyesi.Kolay).Count >= 50);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.VeriTabanlari, ZorlukSeviyesi.Zor).Count >= 50);
            Assert.True(servis.AraSinavSorulariniGetir(DisiplinTuru.VeriTabanlari).Count >= 55);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.SiberGuvenlik, ZorlukSeviyesi.Kolay).Count >= 50);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.SiberGuvenlik, ZorlukSeviyesi.Orta).Count >= 50);
            Assert.True(servis.SorulariFiltrele(DisiplinTuru.SiberGuvenlik, ZorlukSeviyesi.Zor).Count >= 50);
            Assert.True(servis.AraSinavSorulariniGetir(DisiplinTuru.SiberGuvenlik).Count >= 55);
        }
    }
}
