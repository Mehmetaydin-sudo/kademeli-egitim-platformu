# 🗄️ İlişkisel Veritabanı ER Diyagramı (`kademeli_egitim`)

Kademeli Eğitim Platformu, yerel **PostgreSQL 18** üzerinde klasik bağımsız tablolar yerine **3. Normal Form (3NF)** ilkelerine uygun, birincil anahtar (**PK**) ve yabancı anahtar (**FK**) bütünlüğü ile birbirine bağlı **9 ilişkisel tablodan** oluşan ER diyagramı mimarisini kullanır.

Uygulama içinden de sol menüdeki **🗄️ Veritabanı Diyagramı** (veya ana sayfadaki **ER Diyagram**) butonuna tıklayarak bu diyagramı canlı PostgreSQL kayıt sayıları ve interaktif tablo detaylarıyla inceleyebilirsiniz.

---

## 📐 Varlık-İlişki (ER) Diyagramı

```mermaid
erDiagram
    disiplinler {
        SMALLINT id PK
        VARCHAR kod UK
        VARCHAR ad
        TEXT aciklama
    }

    zorluk_seviyeleri {
        SMALLINT id PK
        VARCHAR kod UK
        VARCHAR ad
        INTEGER gecis_baraji
    }

    kullanicilar {
        SERIAL id PK
        VARCHAR kullanici_adi UK
        VARCHAR ad_soyad
        VARCHAR sifre_hash
        VARCHAR rol
        BOOLEAN aktif_mi
        TIMESTAMPTZ olusturma_tarihi
        TIMESTAMPTZ son_giris_tarihi
    }

    sorular {
        SERIAL id PK
        SMALLINT disiplin FK
        SMALLINT zorluk FK
        VARCHAR etiket
        TEXT baslik UK
        TEXT kod_blogu
        TEXT secenek_a
        TEXT secenek_b
        TEXT secenek_c
        TEXT secenek_d
        SMALLINT dogru_secenek_index
        TEXT aciklama_a
        TEXT aciklama_b
        TEXT aciklama_c
        TEXT aciklama_d
        TIMESTAMPTZ olusturma_tarihi
        TIMESTAMPTZ guncelleme_tarihi
    }

    kullanici_ilerleme {
        SERIAL id PK
        INTEGER kullanici_id FK "UNIQUE"
        INTEGER gorsel_basari
        INTEGER veritabani_basari
        INTEGER siber_basari
        INTEGER ipucu_jetonu
        BOOLEAN hata_avcisi_kazanildi
        BOOLEAN gorsel_ara_sinav_gecti
        BOOLEAN veritabani_ara_sinav_gecti
        BOOLEAN siber_ara_sinav_gecti
        BOOLEAN kolay_orta_ara_sinav_gecti
        BOOLEAN orta_zor_ara_sinav_gecti
        BOOLEAN orta_mod_gecti
        SMALLINT aktif_kademe FK
        TIMESTAMPTZ son_guncelleme
    }

    seviye_gecis_sinavlari {
        SERIAL id PK
        INTEGER kullanici_id FK
        VARCHAR gecis_turu
        SMALLINT disiplin FK
        SMALLINT hedef_zorluk FK
        INTEGER toplam_soru
        INTEGER dogru_sayisi
        INTEGER basari_yuzdesi
        INTEGER baraj_yuzdesi
        BOOLEAN basarili_mi
        INTEGER gecen_sure_saniye
        TIMESTAMPTZ sinav_tarihi
    }

    yanlis_cevaplar {
        SERIAL id PK
        INTEGER kullanici_id FK
        INTEGER soru_id FK
        TIMESTAMPTZ tarih
        SMALLINT disiplin FK
        SMALLINT zorluk FK
        TEXT baslik
        TEXT secilen_cevap
        TEXT dogru_cevap
        TEXT aciklama
    }

    meta {
        VARCHAR anahtar PK
        TEXT deger
    }

    ilerleme {
        VARCHAR anahtar PK
        INTEGER deger
    }

    disiplinler ||--o{ sorular : "fk_sorular_disiplin"
    zorluk_seviyeleri ||--o{ sorular : "fk_sorular_zorluk"

    kullanicilar ||--o| kullanici_ilerleme : "fk_kullanici_ilerleme_kullanici"
    zorluk_seviyeleri ||--o{ kullanici_ilerleme : "fk_kullanici_ilerleme_kademe"

    kullanicilar ||--o{ seviye_gecis_sinavlari : "fk_seviye_gecis_kullanici"
    disiplinler ||--o{ seviye_gecis_sinavlari : "fk_seviye_gecis_disiplin"
    zorluk_seviyeleri ||--o{ seviye_gecis_sinavlari : "fk_seviye_gecis_zorluk"

    kullanicilar ||--o{ yanlis_cevaplar : "fk_yanlis_cevaplar_kullanici"
    sorular ||--o{ yanlis_cevaplar : "fk_yanlis_cevaplar_soru"
    disiplinler ||--o{ yanlis_cevaplar : "fk_yanlis_cevaplar_disiplin"
    zorluk_seviyeleri ||--o{ yanlis_cevaplar : "fk_yanlis_cevaplar_zorluk"
```

---

## 🔗 Tablo ve İlişki Özeti

| # | Tablo Adı | Katman | Rolü | Yabancı Anahtarlar (FK) |
|---|---|---|---|---|
| 1 | `disiplinler` | Referans | Ders modülleri (Görsel Programlama, Veri Tabanları, Siber Güvenlik) | — |
| 2 | `zorluk_seviyeleri` | Referans | Kademeler ve geçiş barajları (Kolay %0, Orta %70, Zor %75) | — |
| 3 | `kullanicilar` | Çekirdek | BCrypt tuzlu parola özetli kullanıcı hesapları | — |
| 4 | `sorular` | Çekirdek | Çoktan seçmeli soru havuzu ve "Neden Yanlış?" açıklamaları | `disiplin -> disiplinler(id)`, `zorluk -> zorluk_seviyeleri(id)` |
| 5 | `kullanici_ilerleme` | İlişkisel İşlem | Kullanıcının ders başarıları, ara sınav ve aktif kademe durumu | `kullanici_id -> kullanicilar(id)`, `aktif_kademe -> zorluk_seviyeleri(id)` |
| 6 | `seviye_gecis_sinavlari` | İlişkisel İşlem | Modül ara sınavları ve Kolay→Orta / Orta→Zor geçiş sınavı geçmişi | `kullanici_id -> kullanicilar(id)`, `disiplin -> disiplinler(id)`, `hedef_zorluk -> zorluk_seviyeleri(id)` |
| 7 | `yanlis_cevaplar` | İlişkisel İşlem | Hata karnesi ve pedagojik geri bildirim geçmişi | `kullanici_id -> kullanicilar(id)`, `soru_id -> sorular(id)`, `disiplin -> disiplinler(id)`, `zorluk -> zorluk_seviyeleri(id)` |
| 8 | `meta` | Sistem | Şema sürümü (`semaSurumu=4`), soru havuzu sürümü ve tema/profil ayarları | — |
| 9 | `ilerleme` | Sistem / Uyumluluk | Test profilleri ve geriye dönük anahtar-değer önbellek tablosu | — |

---

## 🛡️ Veri Bütünlüğü Kuralları

- **Silme Politikaları (`ON DELETE`):**
  - Referans tabloları (`disiplinler`, `zorluk_seviyeleri`) altında bağlı soru/sınav varken silinemez (`ON DELETE RESTRICT`).
  - Bir kullanıcı silinirse ilerleme ve hata karnesi temizlenir (`ON DELETE CASCADE`); sınav geçmişi istatistiksel tutarlılık için `NULL` bırakılır (`ON DELETE SET NULL`).
  - Bir soru havuzdan silinirse geçmişteki hata karnesi kaydı korunur, yalnızca `soru_id` alanı `NULL` yapılır (`ON DELETE SET NULL`).
- **Otomatik Güvenli Migrasyon (`v3 -> v4`):** `VeritabaniBaglantisi.TablolariHazirla()` eski kurulumları algıladığında `database/schema.sql` dosyasını çalıştırarak mevcut kullanıcı verilerini kaybetmeden tüm FK kısıtlarını tamamlar.
