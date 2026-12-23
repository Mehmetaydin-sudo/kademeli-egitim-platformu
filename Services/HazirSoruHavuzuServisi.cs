using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using KademeliEgitimPlatformu.Models;
using KademeliEgitimPlatformu.Services.SoruHavuzu;

namespace KademeliEgitimPlatformu.Services
{
    /// <summary>
    /// Hazır soru havuzu dosyalarını (Görsel Programlama 200 + Veri Tabanları 200 + Siber Güvenlik 200 soru)
    /// platformun <see cref="Soru"/> modeline dönüştürür ve "Neden Yanlış?" pedagojik
    /// açıklama eşleme/normalleştirme kurallarını merkezi olarak yönetir.
    /// </summary>
    public static class HazirSoruHavuzuServisi
    {
        private const string AraSinavEtiketi = "AraSinav";
        private const string YanlisSecenekOneki = "Yanlış Seçenek Açıklaması ";

        private static readonly Regex SikHarfOnekiDeseni =
            new(@"^\s*[A-Da-d]\s*[\)\.\-:]\s*", RegexOptions.Compiled);

        private static readonly Regex NedenYanlisHarfDeseni =
            new(@"^\s*Neden\s+Yanlış\s*\(\s*[A-Da-d]\s*\)\s*:\s*", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// Görsel Programlama (200), Veri Tabanları (200) ve Siber Güvenlik (200) hazır soru havuzlarının tamamını
        /// doğrulanmış <see cref="Soru"/> listesi olarak döndürür.
        /// </summary>
        public static IReadOnlyList<Soru> TumHazirSorulariGetir()
        {
            var sonuc = new List<Soru>(600);
            sonuc.AddRange(GorselProgramlamaSorulariniGetir());
            sonuc.AddRange(VeriTabaniSorulariniGetir());
            sonuc.AddRange(SiberGuvenlikSorulariniGetir());
            return sonuc;
        }

        /// <summary>Görsel Programlama hazır soru havuzunu (Kolay, Orta, Zor, Ara Sınav — 200 soru) döndürür.</summary>
        public static IReadOnlyList<Soru> GorselProgramlamaSorulariniGetir()
        {
            var hamKayitlar = new List<HavuzSoruKaydi>(200);
            hamKayitlar.AddRange(KolaySorular.TumSorulariGetir());
            hamKayitlar.AddRange(OrtaSorular.TumSorulariGetir());
            hamKayitlar.AddRange(ZorSorular.TumSorulariGetir());
            hamKayitlar.AddRange(AraSinavSorulari.TumSorulariGetir());
            return DonusturHepsi(hamKayitlar);
        }

        /// <summary>Veri Tabanları hazır soru havuzunu (Kolay, Orta, Zor, Ara Sınav — 200 soru) döndürür.</summary>
        public static IReadOnlyList<Soru> VeriTabaniSorulariniGetir()
        {
            var hamKayitlar = new List<HavuzSoruKaydi>(200);
            hamKayitlar.AddRange(VeriTabaniKolaySorular.TumSorulariGetir());
            hamKayitlar.AddRange(VeriTabaniOrtaSorular.TumSorulariGetir());
            hamKayitlar.AddRange(VeriTabaniZorSorular.TumSorulariGetir());
            hamKayitlar.AddRange(VeriTabaniAraSinavSorulari.TumSorulariGetir());
            return DonusturHepsi(hamKayitlar);
        }

        /// <summary>Siber Güvenlik hazır soru havuzunu (Kolay, Orta, Zor, Ara Sınav — 200 soru) döndürür.</summary>
        public static IReadOnlyList<Soru> SiberGuvenlikSorulariniGetir()
        {
            var hamKayitlar = new List<HavuzSoruKaydi>(200);
            hamKayitlar.AddRange(SiberGuvenlikKolaySorular.TumSorulariGetir());
            hamKayitlar.AddRange(SiberGuvenlikOrtaSorular.TumSorulariGetir());
            hamKayitlar.AddRange(SiberGuvenlikZorSorular.TumSorulariGetir());
            hamKayitlar.AddRange(SiberGuvenlikAraSinavSorulari.TumSorulariGetir());
            return DonusturHepsi(hamKayitlar);
        }

        /// <summary>Belirtilen disipline ait hazır soruları döndürür.</summary>
        public static IReadOnlyList<Soru> DisiplineGoreGetir(DisiplinTuru disiplin) => disiplin switch
        {
            DisiplinTuru.GorselProgramlama => GorselProgramlamaSorulariniGetir(),
            DisiplinTuru.VeriTabanlari => VeriTabaniSorulariniGetir(),
            DisiplinTuru.SiberGuvenlik => SiberGuvenlikSorulariniGetir(),
            _ => Array.Empty<Soru>()
        };

        /// <summary>
        /// Tek bir <see cref="HavuzSoruKaydi"/> kaydını platformun <see cref="Soru"/> modeline dönüştürür;
        /// şıkları harf öneki olmadan (karıştırmaya uygun) ve yanlış şık açıklamalarını doğru indekslerle eşler.
        /// </summary>
        public static Soru Donustur(HavuzSoruKaydi kayit)
        {
            ArgumentNullException.ThrowIfNull(kayit);

            DisiplinTuru disiplin = DisiplinCoz(kayit.Disiplin);
            (ZorlukSeviyesi zorluk, string? etiket) = ZorlukVeEtiketCoz(kayit.Zorluk);

            var secenekler = new List<string>
            {
                SecenekMetniniAl(kayit.SikA, kayit.Secenekler, 0),
                SecenekMetniniAl(kayit.SikB, kayit.Secenekler, 1),
                SecenekMetniniAl(kayit.SikC, kayit.Secenekler, 2),
                SecenekMetniniAl(kayit.SikD, kayit.Secenekler, 3)
            };

            int dogruIndex = DogruIndeksiCoz(kayit.DogruIndeks, kayit.DogruHarf);
            Dictionary<int, string> aciklamalar = YanlisAciklamalariEsle(
                kayit.YanlisSecenekAciklamalari,
                dogruIndex);

            return new Soru
            {
                Disiplin = disiplin,
                Zorluk = zorluk,
                Etiket = etiket,
                Baslik = (kayit.SoruMetni ?? string.Empty).Trim(),
                KodBlogu = null,
                Secenekler = secenekler,
                DogruSecenekIndex = dogruIndex,
                YanlisCevapAciklamalari = aciklamalar
            };
        }

        /// <summary>
        /// Hazır soru havuzundaki "Neden Yanlış (A): ..." veya "Yanlış Seçenek Açıklaması (X): ..."
        /// biçimli açıklamaları şık karıştırma sonrasında da tutarlı ve okunaklı kalacak biçime çevirir.
        /// </summary>
        public static string PedagojikAciklamaNormallestir(string? hamAciklama)
        {
            if (string.IsNullOrWhiteSpace(hamAciklama))
                return string.Empty;

            string temiz = hamAciklama.Trim();

            // Şıklar karıştırıldığında "Neden Yanlış (A):" harf referansı geçersizleşeceği için öneki temizle.
            if (NedenYanlisHarfDeseni.IsMatch(temiz))
                return NedenYanlisHarfDeseni.Replace(temiz, string.Empty).Trim();

            // "Yanlış Seçenek Açıklaması (Konu): Metin" biçimini iç içe parantezleri koruyarak "Konu: Metin" yap.
            if (temiz.StartsWith(YanlisSecenekOneki, StringComparison.OrdinalIgnoreCase))
            {
                int acilis = YanlisSecenekOneki.Length;
                if (acilis < temiz.Length && temiz[acilis] == '(')
                {
                    int derinlik = 0;
                    int kapanis = -1;
                    for (int i = acilis; i < temiz.Length; i++)
                    {
                        if (temiz[i] == '(')
                            derinlik++;
                        else if (temiz[i] == ')')
                        {
                            derinlik--;
                            if (derinlik == 0)
                            {
                                kapanis = i;
                                break;
                            }
                        }
                    }

                    if (kapanis > acilis)
                    {
                        int sonrasindaki = kapanis + 1;
                        while (sonrasindaki < temiz.Length && char.IsWhiteSpace(temiz[sonrasindaki]))
                            sonrasindaki++;

                        if (sonrasindaki < temiz.Length && temiz[sonrasindaki] == ':')
                        {
                            string etiket = temiz.Substring(acilis + 1, kapanis - acilis - 1).Trim();
                            string govde = temiz.Substring(sonrasindaki + 1).Trim();
                            if (!string.IsNullOrWhiteSpace(govde))
                                return string.IsNullOrWhiteSpace(etiket) ? govde : $"{etiket}: {govde}";
                        }
                    }
                }
            }

            return temiz;
        }

        /// <summary>
        /// Sınav ekranında yanlış cevap verildiğinde gösterilecek pedagojik "Neden Yanlış?" metnini üretir.
        /// </summary>
        public static string PedagojikGeriBildirimMetni(SoruGorunumu gorunum, int secilenIndex)
        {
            ArgumentNullException.ThrowIfNull(gorunum);

            string? ozelAciklama = gorunum.Aciklama(secilenIndex);
            if (!string.IsNullOrWhiteSpace(ozelAciklama))
                return PedagojikAciklamaNormallestir(ozelAciklama);

            return $"Seçtiğiniz seçenek bu soru için uygun değildir. Doğru cevap: \"{gorunum.DogruCevap}\".";
        }

        /// <summary>
        /// Geniş soru havuzundan (400+ soru) bir sınav oturumu için dengeli ve rastgele
        /// alt küme seçer. Karma sınavlarda tüm disiplinlerden dengeli soru gelmesini sağlar.
        /// </summary>
        public static List<Soru> OturumSorulariniSec(
            IReadOnlyList<Soru> havuz,
            int maksimumAdet,
            bool disiplinDengeli,
            Random? rastgele = null)
        {
            ArgumentNullException.ThrowIfNull(havuz);
            if (havuz.Count == 0 || maksimumAdet <= 0)
                return new List<Soru>();

            rastgele ??= Random.Shared;

            if (havuz.Count <= maksimumAdet)
            {
                var kopya = new List<Soru>(havuz);
                Karistir(kopya, rastgele);
                return kopya;
            }

            if (!disiplinDengeli)
            {
                var kopya = new List<Soru>(havuz);
                Karistir(kopya, rastgele);
                return kopya.GetRange(0, maksimumAdet);
            }

            // Disiplin bazlı grupları ayrı ayrı karıştır ve round-robin sırayla dengeli seç.
            var gruplar = havuz
                .GroupBy(s => s.Disiplin)
                .Select(g =>
                {
                    var liste = g.ToList();
                    Karistir(liste, rastgele);
                    return new Queue<Soru>(liste);
                })
                .ToList();
            Karistir(gruplar, rastgele);

            var secilenler = new List<Soru>(maksimumAdet);
            while (secilenler.Count < maksimumAdet && gruplar.Count > 0)
            {
                for (int i = gruplar.Count - 1; i >= 0 && secilenler.Count < maksimumAdet; i--)
                {
                    if (gruplar[i].Count == 0)
                    {
                        gruplar.RemoveAt(i);
                        continue;
                    }

                    secilenler.Add(gruplar[i].Dequeue());
                }
            }

            Karistir(secilenler, rastgele);
            return secilenler;
        }

        private static List<Soru> DonusturHepsi(IEnumerable<HavuzSoruKaydi> hamKayitlar)
        {
            var sonuc = new List<Soru>();
            foreach (HavuzSoruKaydi kayit in hamKayitlar)
            {
                Soru donusturulen = Donustur(kayit);
                if (SoruDogrulayici.GecerliMi(donusturulen))
                    sonuc.Add(donusturulen);
            }
            return sonuc;
        }

        private static DisiplinTuru DisiplinCoz(string? disiplinMetni)
        {
            string temiz = (disiplinMetni ?? string.Empty).Trim();
            if (Enum.TryParse(temiz, ignoreCase: true, out DisiplinTuru parsed))
                return parsed;

            if (temiz.Contains("Veri", StringComparison.OrdinalIgnoreCase))
                return DisiplinTuru.VeriTabanlari;
            if (temiz.Contains("Siber", StringComparison.OrdinalIgnoreCase))
                return DisiplinTuru.SiberGuvenlik;

            return DisiplinTuru.GorselProgramlama;
        }

        private static (ZorlukSeviyesi Zorluk, string? Etiket) ZorlukVeEtiketCoz(string? zorlukMetni)
        {
            string temiz = (zorlukMetni ?? string.Empty).Trim();
            if (temiz.Equals("Kolay", StringComparison.OrdinalIgnoreCase))
                return (ZorlukSeviyesi.Kolay, null);
            if (temiz.Equals("Orta", StringComparison.OrdinalIgnoreCase))
                return (ZorlukSeviyesi.Orta, null);
            if (temiz.Equals("Zor", StringComparison.OrdinalIgnoreCase))
                return (ZorlukSeviyesi.Zor, null);
            if (temiz.Contains("Ara", StringComparison.OrdinalIgnoreCase))
                return (ZorlukSeviyesi.Orta, AraSinavEtiketi);

            return (ZorlukSeviyesi.Orta, null);
        }

        private static string SecenekMetniniAl(string? sik, string[]? secenekDizisi, int index)
        {
            if (!string.IsNullOrWhiteSpace(sik))
                return sik.Trim();

            if (secenekDizisi != null && index < secenekDizisi.Length && !string.IsNullOrWhiteSpace(secenekDizisi[index]))
                return SikHarfOnekiDeseni.Replace(secenekDizisi[index], string.Empty).Trim();

            return string.Empty;
        }

        private static int DogruIndeksiCoz(int dogruIndeks, string? dogruHarf)
        {
            if (dogruIndeks is >= 0 and <= 3)
                return dogruIndeks;

            return (dogruHarf ?? string.Empty).Trim().ToUpperInvariant() switch
            {
                "A" => 0,
                "B" => 1,
                "C" => 2,
                "D" => 3,
                _ => 0
            };
        }

        private static Dictionary<int, string> YanlisAciklamalariEsle(string[]? hamAciklamalar, int dogruIndex)
        {
            var sonuc = new Dictionary<int, string>();
            if (hamAciklamalar == null || hamAciklamalar.Length == 0)
                return sonuc;

            int[] yanlisIndeksler = Enumerable.Range(0, 4)
                .Where(i => i != dogruIndex)
                .ToArray();

            int eslesenAdet = Math.Min(yanlisIndeksler.Length, hamAciklamalar.Length);
            for (int i = 0; i < eslesenAdet; i++)
            {
                string temiz = PedagojikAciklamaNormallestir(hamAciklamalar[i]);
                if (!string.IsNullOrWhiteSpace(temiz))
                    sonuc[yanlisIndeksler[i]] = temiz;
            }

            return sonuc;
        }

        private static void Karistir<T>(IList<T> liste, Random rastgele)
        {
            for (int i = liste.Count - 1; i > 0; i--)
            {
                int j = rastgele.Next(i + 1);
                (liste[i], liste[j]) = (liste[j], liste[i]);
            }
        }
    }
}
