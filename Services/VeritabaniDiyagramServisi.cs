using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Npgsql;

namespace KademeliEgitimPlatformu.Services
{
    public enum DiyagramTabloKatmani
    {
        Referans = 0,
        Cekirdek = 1,
        Islem = 2,
        Sistem = 3
    }

    public sealed record DiyagramSutun(
        string Ad,
        string VeriTipi,
        bool BirincilAnahtar = false,
        bool YabanciAnahtar = false,
        bool Benzersiz = false,
        bool NullOlabilir = false,
        string? ReferansHedef = null);

    public sealed record DiyagramTablo(
        string Ad,
        string GorunenAd,
        string Aciklama,
        DiyagramTabloKatmani Katman,
        PointF VarsayilanKonum,
        IReadOnlyList<DiyagramSutun> Sutunlar,
        long? CanliKayitSayisi = null);

    public sealed record DiyagramIliski(
        string KisitAdi,
        string KaynakTablo,
        string KaynakSutun,
        string HedefTablo,
        string HedefSutun,
        string Kardinalite,
        string SilmeKurali,
        bool CanliDogrulandi = false);

    public sealed record VeritabaniDiyagramModeli(
        bool VeritabaniBagli,
        string DurumMesaji,
        IReadOnlyList<DiyagramTablo> Tablolar,
        IReadOnlyList<DiyagramIliski> Iliskiler);

    /// <summary>
    /// PostgreSQL 18 (kademeli_egitim) ilişkisel veritabanının ER diyagram modelini oluşturur.
    /// Bağlantı mevcutsa pg_constraint ve gerçek tablolardan canlı kayıt sayılarını ve
    /// aktif Foreign Key (FK) ilişkilerini okur; bağlantı yoksa şema modelini döndürür.
    /// </summary>
    public static class VeritabaniDiyagramServisi
    {
        /// <summary>
        /// İlişkisel ER diyagram modelini canlı PostgreSQL 18 istatistikleriyle birlikte yükler.
        /// </summary>
        public static VeritabaniDiyagramModeli Yukle(string? ozelBaglantiDizesi = null)
        {
            IReadOnlyList<DiyagramTablo> sablonTablolar = VarsayilanTablolariAl();
            IReadOnlyList<DiyagramIliski> sablonIliskiler = VarsayilanIliskileriAl();

            try
            {
                VeritabaniBaglantisi.TablolariHazirla(ozelBaglantiDizesi);
                using var baglanti = VeritabaniBaglantisi.Ac(ozelBaglantiDizesi);

                var satirSayilari = CanliSatirSayilariniOku(baglanti, sablonTablolar);
                var canliFkler = CanliYabanciAnahtarlariOku(baglanti);

                var guncelTablolar = sablonTablolar
                    .Select(t => t with
                    {
                        CanliKayitSayisi = satirSayilari.TryGetValue(t.Ad, out long adet) ? adet : null
                    })
                    .ToList();

                var guncelIliskiler = sablonIliskiler
                    .Select(r => r with
                    {
                        CanliDogrulandi = canliFkler.Contains(FkAnahtari(r.KaynakTablo, r.KaynakSutun, r.HedefTablo))
                    })
                    .ToList();

                int dogrulananFk = guncelIliskiler.Count(r => r.CanliDogrulandi);
                long toplamKayit = guncelTablolar.Sum(t => t.CanliKayitSayisi ?? 0);

                return new VeritabaniDiyagramModeli(
                    VeritabaniBagli: true,
                    DurumMesaji: $"PostgreSQL 18 Canlı • {guncelTablolar.Count} İlişkisel Tablo • {dogrulananFk}/{guncelIliskiler.Count} Aktif FK İlişkisi • {toplamKayit} Toplam Kayıt",
                    Tablolar: guncelTablolar,
                    Iliskiler: guncelIliskiler);
            }
            catch (Exception ex)
            {
                return new VeritabaniDiyagramModeli(
                    VeritabaniBagli: false,
                    DurumMesaji: $"Şema Önizleme Modu (Veritabanına bağlanılamadı: {ex.Message})",
                    Tablolar: sablonTablolar,
                    Iliskiler: sablonIliskiler);
            }
        }

        /// <summary>Tüm tablolar ve PK/FK ilişkileri için geçerli Mermaid erDiagram metni üretir.</summary>
        public static string MermaidMetniUret(VeritabaniDiyagramModeli? model = null)
        {
            IReadOnlyList<DiyagramTablo> tablolar = model?.Tablolar ?? VarsayilanTablolariAl();
            IReadOnlyList<DiyagramIliski> iliskiler = model?.Iliskiler ?? VarsayilanIliskileriAl();

            var sb = new StringBuilder();
            sb.AppendLine("erDiagram");

            foreach (DiyagramTablo tablo in tablolar)
            {
                sb.AppendLine($"    {tablo.Ad} {{");
                foreach (DiyagramSutun sutun in tablo.Sutunlar)
                {
                    var etiketler = new List<string>();
                    if (sutun.BirincilAnahtar) etiketler.Add("PK");
                    if (sutun.YabanciAnahtar) etiketler.Add("FK");
                    if (sutun.Benzersiz) etiketler.Add("UK");

                    string anahtarEk = etiketler.Count > 0 ? " " + string.Join(",", etiketler) : string.Empty;
                    sb.AppendLine($"        {sutun.VeriTipi} {sutun.Ad}{anahtarEk}");
                }
                sb.AppendLine("    }");
            }

            sb.AppendLine();
            foreach (DiyagramIliski iliski in iliskiler)
            {
                string baglac = iliski.Kardinalite == "1 : 0..1" ? "||--o|" : "||--o{";
                sb.AppendLine($"    {iliski.HedefTablo} {baglac} {iliski.KaynakTablo} : \"{iliski.KisitAdi}\"");
            }

            return sb.ToString().TrimEnd();
        }

        public static IReadOnlyList<DiyagramTablo> VarsayilanTablolariAl() => new List<DiyagramTablo>
        {
            new(
                "disiplinler",
                "Disiplinler (Referans)",
                "Platformdaki ders modüllerinin (Görsel Programlama, Veri Tabanları, Siber Güvenlik) ana referans tablosu.",
                DiyagramTabloKatmani.Referans,
                new PointF(40, 36),
                new[]
                {
                    new DiyagramSutun("id", "SMALLINT", BirincilAnahtar: true),
                    new DiyagramSutun("kod", "VARCHAR(40)", Benzersiz: true),
                    new DiyagramSutun("ad", "VARCHAR(80)"),
                    new DiyagramSutun("aciklama", "TEXT")
                }),

            new(
                "zorluk_seviyeleri",
                "Zorluk Seviyeleri (Referans)",
                "Kolay (%0), Orta (%70) ve Zor (%75) kademelerinin ve geçiş barajlarının referans tablosu.",
                DiyagramTabloKatmani.Referans,
                new PointF(430, 36),
                new[]
                {
                    new DiyagramSutun("id", "SMALLINT", BirincilAnahtar: true),
                    new DiyagramSutun("kod", "VARCHAR(20)", Benzersiz: true),
                    new DiyagramSutun("ad", "VARCHAR(40)"),
                    new DiyagramSutun("gecis_baraji", "INTEGER")
                }),

            new(
                "kullanicilar",
                "Kullanıcılar (BCrypt)",
                "BCrypt.Net-Next tuzlu parola özetleme ile korunan öğrenci, eğitmen ve yönetici hesapları.",
                DiyagramTabloKatmani.Cekirdek,
                new PointF(820, 36),
                new[]
                {
                    new DiyagramSutun("id", "SERIAL", BirincilAnahtar: true),
                    new DiyagramSutun("kullanici_adi", "VARCHAR(50)", Benzersiz: true),
                    new DiyagramSutun("ad_soyad", "VARCHAR(100)"),
                    new DiyagramSutun("sifre_hash", "VARCHAR(72)"),
                    new DiyagramSutun("rol", "VARCHAR(20)"),
                    new DiyagramSutun("aktif_mi", "BOOLEAN"),
                    new DiyagramSutun("son_giris_tarihi", "TIMESTAMPTZ", NullOlabilir: true)
                }),

            new(
                "sorular",
                "Sorular (Soru Havuzu)",
                "Tüm modüllere, zorluk kademelerine ve ara sınav etiketlerine ait çoktan seçmeli soru havuzu.",
                DiyagramTabloKatmani.Cekirdek,
                new PointF(40, 290),
                new[]
                {
                    new DiyagramSutun("id", "SERIAL", BirincilAnahtar: true),
                    new DiyagramSutun("disiplin", "SMALLINT", YabanciAnahtar: true, ReferansHedef: "disiplinler.id"),
                    new DiyagramSutun("zorluk", "SMALLINT", YabanciAnahtar: true, ReferansHedef: "zorluk_seviyeleri.id"),
                    new DiyagramSutun("etiket", "VARCHAR(50)", NullOlabilir: true),
                    new DiyagramSutun("baslik", "TEXT", Benzersiz: true),
                    new DiyagramSutun("kod_blogu", "TEXT", NullOlabilir: true),
                    new DiyagramSutun("secenek_a..d", "TEXT"),
                    new DiyagramSutun("dogru_secenek_index", "SMALLINT"),
                    new DiyagramSutun("aciklama_a..d", "TEXT", NullOlabilir: true)
                }),

            new(
                "seviye_gecis_sinavlari",
                "Seviye Geçiş ve Ara Sınavlar",
                "Modül ara sınavları ile Kolay→Orta ve Orta→Zor seviye geçiş sınavlarının tarihsel sonuçları.",
                DiyagramTabloKatmani.Islem,
                new PointF(430, 290),
                new[]
                {
                    new DiyagramSutun("id", "SERIAL", BirincilAnahtar: true),
                    new DiyagramSutun("kullanici_id", "INTEGER", YabanciAnahtar: true, NullOlabilir: true, ReferansHedef: "kullanicilar.id"),
                    new DiyagramSutun("gecis_turu", "VARCHAR(30)"),
                    new DiyagramSutun("disiplin", "SMALLINT", YabanciAnahtar: true, NullOlabilir: true, ReferansHedef: "disiplinler.id"),
                    new DiyagramSutun("hedef_zorluk", "SMALLINT", YabanciAnahtar: true, ReferansHedef: "zorluk_seviyeleri.id"),
                    new DiyagramSutun("toplam_soru", "INTEGER"),
                    new DiyagramSutun("dogru_sayisi", "INTEGER"),
                    new DiyagramSutun("basari_yuzdesi", "INTEGER"),
                    new DiyagramSutun("baraj_yuzdesi", "INTEGER"),
                    new DiyagramSutun("basarili_mi", "BOOLEAN"),
                    new DiyagramSutun("sinav_tarihi", "TIMESTAMPTZ")
                }),

            new(
                "kullanici_ilerleme",
                "Kullanıcı İlerleme Durumu",
                "Kullanıcının modül başarı yüzdeleri, ipucu jetonları, ara sınav kilitleri ve aktif kademesi.",
                DiyagramTabloKatmani.Islem,
                new PointF(820, 290),
                new[]
                {
                    new DiyagramSutun("id", "SERIAL", BirincilAnahtar: true),
                    new DiyagramSutun("kullanici_id", "INTEGER", YabanciAnahtar: true, Benzersiz: true, NullOlabilir: true, ReferansHedef: "kullanicilar.id"),
                    new DiyagramSutun("gorsel_basari", "INTEGER"),
                    new DiyagramSutun("veritabani_basari", "INTEGER"),
                    new DiyagramSutun("siber_basari", "INTEGER"),
                    new DiyagramSutun("ipucu_jetonu", "INTEGER"),
                    new DiyagramSutun("ara_sinav_bayraklari", "BOOLEAN"),
                    new DiyagramSutun("aktif_kademe", "SMALLINT", YabanciAnahtar: true, ReferansHedef: "zorluk_seviyeleri.id"),
                    new DiyagramSutun("son_guncelleme", "TIMESTAMPTZ")
                }),

            new(
                "yanlis_cevaplar",
                "Yanlış Cevaplar (Hata Karnesi)",
                "Öğrencinin yanlış cevapladığı sorular, seçtiği şık, doğru cevap ve pedagojik 'Neden Yanlış?' kaydı.",
                DiyagramTabloKatmani.Islem,
                new PointF(40, 620),
                new[]
                {
                    new DiyagramSutun("id", "SERIAL", BirincilAnahtar: true),
                    new DiyagramSutun("kullanici_id", "INTEGER", YabanciAnahtar: true, NullOlabilir: true, ReferansHedef: "kullanicilar.id"),
                    new DiyagramSutun("soru_id", "INTEGER", YabanciAnahtar: true, NullOlabilir: true, ReferansHedef: "sorular.id"),
                    new DiyagramSutun("disiplin", "SMALLINT", YabanciAnahtar: true, ReferansHedef: "disiplinler.id"),
                    new DiyagramSutun("zorluk", "SMALLINT", YabanciAnahtar: true, ReferansHedef: "zorluk_seviyeleri.id"),
                    new DiyagramSutun("baslik", "TEXT"),
                    new DiyagramSutun("secilen_cevap", "TEXT"),
                    new DiyagramSutun("dogru_cevap", "TEXT"),
                    new DiyagramSutun("tarih", "TIMESTAMPTZ")
                }),

            new(
                "meta",
                "Uygulama Meta Verileri",
                "Şema sürümü, soru havuzu sürümü ve kullanıcı tema/profil tercihlerinin saklandığı sistem tablosu.",
                DiyagramTabloKatmani.Sistem,
                new PointF(430, 650),
                new[]
                {
                    new DiyagramSutun("anahtar", "VARCHAR(100)", BirincilAnahtar: true),
                    new DiyagramSutun("deger", "TEXT")
                }),

            new(
                "ilerleme",
                "İlerleme (Test & Uyumluluk)",
                "Test Sürümü önekli izole oturumlar ve geriye dönük anahtar-değer eşleme deposu.",
                DiyagramTabloKatmani.Sistem,
                new PointF(820, 650),
                new[]
                {
                    new DiyagramSutun("anahtar", "VARCHAR(100)", BirincilAnahtar: true),
                    new DiyagramSutun("deger", "INTEGER")
                })
        };

        public static IReadOnlyList<DiyagramIliski> VarsayilanIliskileriAl() => new List<DiyagramIliski>
        {
            new("fk_sorular_disiplin", "sorular", "disiplin", "disiplinler", "id", "1 : N", "RESTRICT"),
            new("fk_sorular_zorluk", "sorular", "zorluk", "zorluk_seviyeleri", "id", "1 : N", "RESTRICT"),
            new("fk_kullanici_ilerleme_kullanici", "kullanici_ilerleme", "kullanici_id", "kullanicilar", "id", "1 : 0..1", "CASCADE"),
            new("fk_kullanici_ilerleme_kademe", "kullanici_ilerleme", "aktif_kademe", "zorluk_seviyeleri", "id", "1 : N", "RESTRICT"),
            new("fk_seviye_gecis_kullanici", "seviye_gecis_sinavlari", "kullanici_id", "kullanicilar", "id", "1 : N", "SET NULL"),
            new("fk_seviye_gecis_disiplin", "seviye_gecis_sinavlari", "disiplin", "disiplinler", "id", "1 : N", "RESTRICT"),
            new("fk_seviye_gecis_zorluk", "seviye_gecis_sinavlari", "hedef_zorluk", "zorluk_seviyeleri", "id", "1 : N", "RESTRICT"),
            new("fk_yanlis_cevaplar_kullanici", "yanlis_cevaplar", "kullanici_id", "kullanicilar", "id", "1 : N", "CASCADE"),
            new("fk_yanlis_cevaplar_soru", "yanlis_cevaplar", "soru_id", "sorular", "id", "1 : N", "SET NULL"),
            new("fk_yanlis_cevaplar_disiplin", "yanlis_cevaplar", "disiplin", "disiplinler", "id", "1 : N", "RESTRICT"),
            new("fk_yanlis_cevaplar_zorluk", "yanlis_cevaplar", "zorluk", "zorluk_seviyeleri", "id", "1 : N", "RESTRICT")
        };

        private static Dictionary<string, long> CanliSatirSayilariniOku(
            NpgsqlConnection baglanti,
            IReadOnlyList<DiyagramTablo> tablolar)
        {
            var sonuc = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

            // Yalnızca beyaz listedeki güvenli tablo adları sorgulanır.
            foreach (DiyagramTablo tablo in tablolar)
            {
                if (!VeritabaniBaglantisi.ZorunluTablolar.Contains(tablo.Ad, StringComparer.OrdinalIgnoreCase))
                    continue;

                try
                {
                    using var komut = new NpgsqlCommand($"SELECT COUNT(*) FROM \"{tablo.Ad}\";", baglanti);
                    object? deger = komut.ExecuteScalar();
                    sonuc[tablo.Ad] = deger == null ? 0 : Convert.ToInt64(deger);
                }
                catch
                {
                    // Tablo henüz yoksa atla.
                }
            }

            return sonuc;
        }

        private static HashSet<string> CanliYabanciAnahtarlariOku(NpgsqlConnection baglanti)
        {
            var sonuc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            const string sql = @"
                SELECT
                    src.relname AS kaynak_tablo,
                    src_att.attname AS kaynak_sutun,
                    tgt.relname AS hedef_tablo
                FROM pg_constraint con
                JOIN pg_class src ON src.oid = con.conrelid
                JOIN pg_namespace ns ON ns.oid = src.relnamespace
                JOIN pg_class tgt ON tgt.oid = con.confrelid
                JOIN LATERAL unnest(con.conkey) WITH ORDINALITY AS u(attnum, ord) ON TRUE
                JOIN pg_attribute src_att ON src_att.attrelid = con.conrelid AND src_att.attnum = u.attnum
                WHERE con.contype = 'f'
                  AND ns.nspname = 'public';";

            using var komut = new NpgsqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                string kaynakTablo = okuyucu.GetString(0);
                string kaynakSutun = okuyucu.GetString(1);
                string hedefTablo = okuyucu.GetString(2);
                sonuc.Add(FkAnahtari(kaynakTablo, kaynakSutun, hedefTablo));
            }

            return sonuc;
        }

        private static string FkAnahtari(string kaynakTablo, string kaynakSutun, string hedefTablo) =>
            $"{kaynakTablo}.{kaynakSutun}->{hedefTablo}";
    }
}
