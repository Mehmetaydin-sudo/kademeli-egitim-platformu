-- =============================================================================
-- Kademeli Bilişim ve Siber Güvenlik Eğitim Platformu
-- PostgreSQL 18 İlişkisel Veritabanı Şeması ve ER Diyagram Yapısı (kademeli_egitim)
-- =============================================================================
-- Kurulum:
--   1) psql -U postgres -c "CREATE DATABASE kademeli_egitim ENCODING 'UTF8';"
--   2) psql -U postgres -d kademeli_egitim -f database/schema.sql
--
-- İlişkisel ER Diyagramı (database/VERITABANI_DIYAGRAMI.md):
--   disiplinler (1) --------< (N) sorular >-------- (1) zorluk_seviyeleri
--   disiplinler (1) --------< (N) seviye_gecis_sinavlari >-- (1) zorluk_seviyeleri
--   disiplinler (1) --------< (N) yanlis_cevaplar >-- (1) zorluk_seviyeleri
--   sorular     (1) --------< (N) yanlis_cevaplar
--   kullanicilar (1) ------- (0..1) kullanici_ilerleme >-- (1) zorluk_seviyeleri
--   kullanicilar (1) -------< (N) seviye_gecis_sinavlari
--   kullanicilar (1) -------< (N) yanlis_cevaplar
-- =============================================================================

SET client_encoding = 'UTF8';

-- -----------------------------------------------------------------------------
-- 1. DİSİPLİNLER (DERS MODÜLLERİ) REFERANS TABLOSU
-- -----------------------------------------------------------------------------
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

-- -----------------------------------------------------------------------------
-- 2. ZORLUK SEVİYELERİ (KADEMELER) REFERANS TABLOSU
-- -----------------------------------------------------------------------------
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

-- -----------------------------------------------------------------------------
-- 3. KULLANICILAR TABLOSU (BCrypt.Net-Next ile tuzlu parola özetleme)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS kullanicilar (
    id               SERIAL PRIMARY KEY,
    kullanici_adi    VARCHAR(50)  NOT NULL UNIQUE,
    ad_soyad         VARCHAR(100) NOT NULL DEFAULT '',
    sifre_hash       VARCHAR(72)  NOT NULL, -- BCrypt.Net-Next ($2a$ / $2b$) tuzlu özet
    rol              VARCHAR(20)  NOT NULL DEFAULT 'Ogrenci'
                     CHECK (rol IN ('Ogrenci', 'Egitmen', 'Yonetici')),
    aktif_mi         BOOLEAN      NOT NULL DEFAULT TRUE,
    olusturma_tarihi TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    son_giris_tarihi TIMESTAMPTZ  NULL
);

CREATE INDEX IF NOT EXISTS ix_kullanicilar_kullanici_adi
    ON kullanicilar (kullanici_adi);

-- -----------------------------------------------------------------------------
-- 4. SORULAR TABLOSU (disiplinler ve zorluk_seviyeleri ile FK ilişkili)
-- Etiket: NULL (Normal Sınav), 'AraSinav', 'KolayOrtaAraSinav', 'OrtaZorAraSinav'
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS sorular (
    id                      SERIAL PRIMARY KEY,
    disiplin                SMALLINT     NOT NULL,
    zorluk                  SMALLINT     NOT NULL,
    etiket                  VARCHAR(50)  NULL,
    baslik                  TEXT         NOT NULL UNIQUE,
    kod_blogu               TEXT         NULL,
    secenek_a               TEXT         NOT NULL,
    secenek_b               TEXT         NOT NULL,
    secenek_c               TEXT         NOT NULL,
    secenek_d               TEXT         NOT NULL,
    dogru_secenek_index     SMALLINT     NOT NULL CHECK (dogru_secenek_index BETWEEN 0 AND 3),
    aciklama_a              TEXT         NULL,
    aciklama_b              TEXT         NULL,
    aciklama_c              TEXT         NULL,
    aciklama_d              TEXT         NULL,
    olusturma_tarihi        TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    guncelleme_tarihi       TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_sorular_disiplin
        FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_sorular_zorluk
        FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS ix_sorular_disiplin_zorluk
    ON sorular (disiplin, zorluk);

CREATE INDEX IF NOT EXISTS ix_sorular_etiket
    ON sorular (etiket);

-- -----------------------------------------------------------------------------
-- 5. KULLANICI İLERLEME VE SEVİYE GEÇİŞ TABLOSU
-- kullanicilar (1-0..1) ve zorluk_seviyeleri (N-1) ile ilişkili.
-- -----------------------------------------------------------------------------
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

-- Çevrimdışı varsayılan (kullanici_id IS NULL) profil için tekil satır garantisi
CREATE UNIQUE INDEX IF NOT EXISTS uq_kullanici_ilerleme_varsayilan
    ON kullanici_ilerleme ((kullanici_id IS NULL))
    WHERE kullanici_id IS NULL;

-- Anahtar-değer tabanlı geriye dönük IlerlemeServisi uyumluluk tablosu
CREATE TABLE IF NOT EXISTS ilerleme (
    anahtar VARCHAR(100) PRIMARY KEY,
    deger   INTEGER      NOT NULL
);

-- -----------------------------------------------------------------------------
-- 6. SEVİYE GEÇİŞ ARA SINAVI VE SINAV GEÇMİŞİ TABLOSU
-- kullanicilar, disiplinler ve zorluk_seviyeleri ile FK ilişkili.
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS seviye_gecis_sinavlari (
    id                  SERIAL PRIMARY KEY,
    kullanici_id        INTEGER      NULL,
    gecis_turu          VARCHAR(30)  NOT NULL
                        CHECK (gecis_turu IN ('KolaydanOrtaya', 'OrtadanZora', 'ModulAraSinav', 'NormalSinav')),
    disiplin            SMALLINT     NULL,
    hedef_zorluk        SMALLINT     NOT NULL,
    toplam_soru         INTEGER      NOT NULL CHECK (toplam_soru > 0),
    dogru_sayisi        INTEGER      NOT NULL CHECK (dogru_sayisi >= 0 AND dogru_sayisi <= toplam_soru),
    basari_yuzdesi      INTEGER      NOT NULL CHECK (basari_yuzdesi BETWEEN 0 AND 100),
    baraj_yuzdesi       INTEGER      NOT NULL DEFAULT 70 CHECK (baraj_yuzdesi BETWEEN 0 AND 100),
    basarili_mi         BOOLEAN      NOT NULL,
    gecen_sure_saniye   INTEGER      NOT NULL DEFAULT 0 CHECK (gecen_sure_saniye >= 0),
    sinav_tarihi        TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_seviye_gecis_kullanici
        FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE SET NULL,
    CONSTRAINT fk_seviye_gecis_disiplin
        FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_seviye_gecis_zorluk
        FOREIGN KEY (hedef_zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS ix_seviye_gecis_sinavlari_kullanici_tarih
    ON seviye_gecis_sinavlari (kullanici_id, sinav_tarihi DESC);

-- -----------------------------------------------------------------------------
-- 7. YANLIŞ CEVAPLAR (HATA KARNESİ) TABLOSU
-- kullanicilar, sorular, disiplinler ve zorluk_seviyeleri ile FK ilişkili.
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS yanlis_cevaplar (
    id              SERIAL PRIMARY KEY,
    kullanici_id    INTEGER      NULL,
    soru_id         INTEGER      NULL,
    tarih           TIMESTAMPTZ  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    disiplin        SMALLINT     NOT NULL,
    zorluk          SMALLINT     NOT NULL,
    baslik          TEXT         NOT NULL,
    secilen_cevap   TEXT         NOT NULL,
    dogru_cevap     TEXT         NOT NULL,
    aciklama        TEXT         NOT NULL DEFAULT '',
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

-- -----------------------------------------------------------------------------
-- 8. UYGULAMA META VERİLERİ TABLOSU
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS meta (
    anahtar VARCHAR(100) PRIMARY KEY,
    deger   TEXT         NOT NULL
);

-- -----------------------------------------------------------------------------
-- 9. MEVCUT VERİTABANLARI İÇİN GÜVENLİ İLİŞKİSEL MİGRASYON (v3 -> v4)
-- Eski kurulumlarda eksik olan sütun ve FOREIGN KEY bağlantılarını veri kaybetmeden,
-- mükerrer kısıt oluşturmadan (sütun bazlı denetimle) ekler.
-- -----------------------------------------------------------------------------
ALTER TABLE yanlis_cevaplar ADD COLUMN IF NOT EXISTS soru_id INTEGER NULL;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'sorular'::regclass AND a.attname = 'disiplin'
    ) THEN
        ALTER TABLE sorular
            ADD CONSTRAINT fk_sorular_disiplin
            FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'sorular'::regclass AND a.attname = 'zorluk'
    ) THEN
        ALTER TABLE sorular
            ADD CONSTRAINT fk_sorular_zorluk
            FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'kullanici_ilerleme'::regclass AND a.attname = 'aktif_kademe'
    ) THEN
        ALTER TABLE kullanici_ilerleme
            ADD CONSTRAINT fk_kullanici_ilerleme_kademe
            FOREIGN KEY (aktif_kademe) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'seviye_gecis_sinavlari'::regclass AND a.attname = 'disiplin'
    ) THEN
        ALTER TABLE seviye_gecis_sinavlari
            ADD CONSTRAINT fk_seviye_gecis_disiplin
            FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'seviye_gecis_sinavlari'::regclass AND a.attname = 'hedef_zorluk'
    ) THEN
        ALTER TABLE seviye_gecis_sinavlari
            ADD CONSTRAINT fk_seviye_gecis_zorluk
            FOREIGN KEY (hedef_zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'yanlis_cevaplar'::regclass AND a.attname = 'soru_id'
    ) THEN
        ALTER TABLE yanlis_cevaplar
            ADD CONSTRAINT fk_yanlis_cevaplar_soru
            FOREIGN KEY (soru_id) REFERENCES sorular(id) ON DELETE SET NULL;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'yanlis_cevaplar'::regclass AND a.attname = 'disiplin'
    ) THEN
        ALTER TABLE yanlis_cevaplar
            ADD CONSTRAINT fk_yanlis_cevaplar_disiplin
            FOREIGN KEY (disiplin) REFERENCES disiplinler(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
        WHERE c.contype = 'f' AND c.conrelid = 'yanlis_cevaplar'::regclass AND a.attname = 'zorluk'
    ) THEN
        ALTER TABLE yanlis_cevaplar
            ADD CONSTRAINT fk_yanlis_cevaplar_zorluk
            FOREIGN KEY (zorluk) REFERENCES zorluk_seviyeleri(id) ON UPDATE CASCADE ON DELETE RESTRICT;
    END IF;
END $$;

INSERT INTO meta (anahtar, deger)
VALUES ('semaSurumu', '4')
ON CONFLICT (anahtar) DO UPDATE SET deger = EXCLUDED.deger;
