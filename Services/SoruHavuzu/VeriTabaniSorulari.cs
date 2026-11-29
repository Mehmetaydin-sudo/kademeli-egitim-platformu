using System;
using System.Collections.Generic;
using KademeliEgitimPlatformu.Models;

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class VeriTabaniKolaySorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "İlişkili tablolar kullanmanın temel faydalarından biri aşağıdakilerden hangisidir?",
                    SikA = "Veri tekrarını önlemek",
                    SikB = "Tüm verileri tek tabloda toplamak",
                    SikC = "SQL sorgularını tamamen ortadan kaldırmak",
                    SikD = "Sabit disk kullanımını artırmak",
                    Secenekler = new[] { "A) Veri tekrarını önlemek", "B) Tüm verileri tek tabloda toplamak", "C) SQL sorgularını tamamen ortadan kaldırmak", "D) Sabit disk kullanımını artırmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm verileri tek tabloda toplamak): İlişkisel tasarım verileri tek tabloda toplamak yerine mantıksal parçalara böler.", "Yanlış Seçenek Açıklaması (SQL sorgularını tamamen ortadan kaldırmak): İlişkili tabloları birleştirmek için JOIN gibi SQL sorguları kullanılır.", "Yanlış Seçenek Açıklaması (Sabit disk kullanımını artırmak): Veri tekrarını önlediği için disk kullanımını azaltır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL Server’da sadece 0 ile 255 arasında tam sayı değerlerini tutabilen 1 byte uzunluğundaki veri tipi hangisidir?",
                    SikA = "int",
                    SikB = "smallint",
                    SikC = "tinyint",
                    SikD = "bigint",
                    Secenekler = new[] { "A) int", "B) smallint", "C) tinyint", "D) bigint" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int): 4 byte yer kaplar ve -2 milyardan +2 milyara kadar tam sayı tutar.", "Yanlış Seçenek Açıklaması (smallint): 2 byte yer kaplar ve -32.768 ile 32.767 arasında değer tutar.", "Yanlış Seçenek Açıklaması (bigint): 8 byte yer kaplar ve çok büyük tam sayılar için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablodaki her bir satırı benzersiz olarak tanımlayan ve boş (NULL) geçilemeyen anahtar türü nedir?",
                    SikA = "Foreign Key",
                    SikB = "Primary Key",
                    SikC = "Unique Key",
                    SikD = "Identity Key",
                    Secenekler = new[] { "A) Foreign Key", "B) Primary Key", "C) Unique Key", "D) Identity Key" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Foreign Key): Başka bir tablonun birincil anahtarına referans veren yabancı anahtardır ve NULL alabilir.", "Yanlış Seçenek Açıklaması (Unique Key): Benzersizlik sağlar ancak bir adet NULL değere izin verebilir.", "Yanlış Seçenek Açıklaması (Identity Key): SQL'de bu isimde bir anahtar kısıtlaması yoktur; IDENTITY otomatik artış özelliğidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "İki tabloyu birleştirirken yalnızca her iki tabloda da ortak olarak eşleşen kayıtları getiren JOIN türü hangisidir?",
                    SikA = "LEFT JOIN",
                    SikB = "RIGHT JOIN",
                    SikC = "INNER JOIN",
                    SikD = "FULL OUTER JOIN",
                    Secenekler = new[] { "A) LEFT JOIN", "B) RIGHT JOIN", "C) INNER JOIN", "D) FULL OUTER JOIN" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (LEFT JOIN): Soldaki tablonun tüm kayıtlarını, sağdakinin yalnızca eşleşenlerini getirir.", "Yanlış Seçenek Açıklaması (RIGHT JOIN): Sağdaki tablonun tüm kayıtlarını, soldakinin yalnızca eşleşenlerini getirir.", "Yanlış Seçenek Açıklaması (FULL OUTER JOIN): Her iki tablodaki eşleşen ve eşleşmeyen tüm kayıtları getirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablodaki tüm kayıtları ve sütunları seçmek için kullanılan SQL komutu hangisidir?",
                    SikA = "SELECT ALL FROM tablo",
                    SikB = "SELECT * FROM tablo",
                    SikC = "GET * FROM tablo",
                    SikD = "SHOW * FROM tablo",
                    Secenekler = new[] { "A) SELECT ALL FROM tablo", "B) SELECT * FROM tablo", "C) GET * FROM tablo", "D) SHOW * FROM tablo" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SELECT ALL FROM tablo): Tüm sütunları seçmek için ALL değil * joker karakteri kullanılır.", "Yanlış Seçenek Açıklaması (GET * FROM tablo): SQL'de GET adında bir veri sorgulama komutu bulunmaz.", "Yanlış Seçenek Açıklaması (SHOW * FROM tablo): SQL Server'da tablo verilerini çekmek için SHOW komutu kullanılmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Yeni bir veritabanı oluşturmak için kullanılan DDL komutu aşağıdakilerden hangisidir?",
                    SikA = "ADD DATABASE",
                    SikB = "NEW DATABASE",
                    SikC = "CREATE DATABASE",
                    SikD = "MAKE DATABASE",
                    Secenekler = new[] { "A) ADD DATABASE", "B) NEW DATABASE", "C) CREATE DATABASE", "D) MAKE DATABASE" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ADD DATABASE): SQL'de nesne oluşturma komutu ADD değil CREATE'dir.", "Yanlış Seçenek Açıklaması (NEW DATABASE): Geçerli bir T-SQL komutu değildir.", "Yanlış Seçenek Açıklaması (MAKE DATABASE): Geçerli bir SQL DDL komutu değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablodaki mevcut verileri güncellemek için kullanılan DML komutu hangisidir?",
                    SikA = "ALTER",
                    SikB = "MODIFY",
                    SikC = "CHANGE",
                    SikD = "UPDATE",
                    Secenekler = new[] { "A) ALTER", "B) MODIFY", "C) CHANGE", "D) UPDATE" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ALTER): Veriyi değil tablo veya veritabanı yapısını (şemasını) değiştiren DDL komutudur.", "Yanlış Seçenek Açıklaması (MODIFY): SQL Server'da kayıt güncellemek için tek başına kullanılan bir DML komutu değildir.", "Yanlış Seçenek Açıklaması (CHANGE): SQL Server'da veri güncelleme komutu olarak kullanılmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablodaki belirli bir koşula uyan satırları silmek için hangi komut kullanılır?",
                    SikA = "DROP",
                    SikB = "DELETE",
                    SikC = "TRUNCATE",
                    SikD = "REMOVE",
                    Secenekler = new[] { "A) DROP", "B) DELETE", "C) TRUNCATE", "D) REMOVE" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DROP): Satırları değil tablonun veya nesnenin kendisini veritabanından tamamen kaldırır.", "Yanlış Seçenek Açıklaması (TRUNCATE): WHERE koşulu almaz, tablodaki tüm satırları topluca sıfırlar.", "Yanlış Seçenek Açıklaması (REMOVE): SQL'de kayıt silme komutu olarak yer almaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL Server’da tablo veya sütun adını değiştirmek için kullanılan sistem saklı yordamı (stored procedure) hangisidir?",
                    SikA = "sp_rename",
                    SikB = "sp_change",
                    SikC = "sp_alter",
                    SikD = "sp_modify",
                    Secenekler = new[] { "A) sp_rename", "B) sp_change", "C) sp_alter", "D) sp_modify" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (sp_change): SQL Server'da nesne yeniden adlandırma için böyle bir yordam yoktur.", "Yanlış Seçenek Açıklaması (sp_alter): Geçerli bir sistem saklı yordamı değildir.", "Yanlış Seçenek Açıklaması (sp_modify): Geçerli bir sistem saklı yordamı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "İlişkisel veritabanlarında \"bir tablonun birincil anahtarının başka bir tabloda yer alması\" ile oluşan kısıtlama hangisidir?",
                    SikA = "Check Constraint",
                    SikB = "Default Constraint",
                    SikC = "Foreign Key",
                    SikD = "Primary Key",
                    Secenekler = new[] { "A) Check Constraint", "B) Default Constraint", "C) Foreign Key", "D) Primary Key" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Check Constraint): Sütuna girilecek değerlerin belirli bir mantıksal koşula uymasını denetler.", "Yanlış Seçenek Açıklaması (Default Constraint): Değer girilmediğinde sütuna varsayılan değer atar.", "Yanlış Seçenek Açıklaması (Primary Key): Tablonun kendi satırlarını benzersiz tanımlayan birincil anahtardır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SELECT ogrAd FROM tblOgrenciler WHERE ogrAd LIKE 'A%' sorgusu neyi listeler?",
                    SikA = "Adı 'A' ile biten öğrencileri",
                    SikB = "Adının içinde 'A' geçen öğrencileri",
                    SikC = "Adı 'A' harfi ile başlayan öğrencileri",
                    SikD = "Adı sadece 'A' olan öğrencileri",
                    Secenekler = new[] { "A) Adı 'A' ile biten öğrencileri", "B) Adının içinde 'A' geçen öğrencileri", "C) Adı 'A' harfi ile başlayan öğrencileri", "D) Adı sadece 'A' olan öğrencileri" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Adı 'A' ile biten öğrencileri): Bunun için desen '%A' şeklinde yazılmalıdır.", "Yanlış Seçenek Açıklaması (Adının içinde 'A' geçen öğrencileri): Bunun için desen '%A%' şeklinde yazılmalıdır.", "Yanlış Seçenek Açıklaması (Adı sadece 'A' olan öğrencileri): % joker karakteri sıfır veya daha fazla karakteri temsil eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Sorgu sonucunda tekrar eden kayıtların yalnızca bir kez listelenmesini sağlayan anahtar kelime hangisidir?",
                    SikA = "UNIQUE",
                    SikB = "SINGLE",
                    SikC = "DISTINCT",
                    SikD = "GROUP",
                    Secenekler = new[] { "A) UNIQUE", "B) SINGLE", "C) DISTINCT", "D) GROUP" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (UNIQUE): Tablo tanımında sütuna benzersizlik kısıtlaması eklemek için kullanılır.", "Yanlış Seçenek Açıklaması (SINGLE): SELECT sorgularında tekrarı önleyen bir anahtar kelime değildir.", "Yanlış Seçenek Açıklaması (GROUP): Tek başına değil GROUP BY ifadesiyle gruplama yapmak için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablodaki toplam kayıt sayısını döndüren kümeleme (aggregate) fonksiyonu hangisidir?",
                    SikA = "SUM()",
                    SikB = "TOTAL()",
                    SikC = "COUNT()",
                    SikD = "MAX()",
                    Secenekler = new[] { "A) SUM()", "B) TOTAL()", "C) COUNT()", "D) MAX()" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SUM()): Kayıt sayısını değil sayısal sütundaki değerlerin toplamını hesaplar.", "Yanlış Seçenek Açıklaması (TOTAL()): SQL Server'da standart bir kümeleme fonksiyonu değildir.", "Yanlış Seçenek Açıklaması (MAX()): Sütundaki en büyük değeri döndürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL Server’da hem metinsel verileri tutan hem de Unicode karakter setini (Türkçe karakterler vb.) destekleyen değişken uzunluklu veri tipi hangisidir?",
                    SikA = "char",
                    SikB = "varchar",
                    SikC = "nvarchar",
                    SikD = "binary",
                    Secenekler = new[] { "A) char", "B) varchar", "C) nvarchar", "D) binary" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (char): Sabit uzunlukludur ve Unicode (N öneki) desteği yoktur.", "Yanlış Seçenek Açıklaması (varchar): Değişken uzunlukludur ancak Unicode karakterleri (2 byte) desteklemez.", "Yanlış Seçenek Açıklaması (binary): Metinsel verileri değil ikilik (ham byte) verileri saklar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Evet/Hayır veya Doğru/Yanlış gibi mantıksal (1 ve 0) değerleri saklamak için kullanılan veri tipi hangisidir?",
                    SikA = "bit",
                    SikB = "byte",
                    SikC = "tiny",
                    SikD = "flag",
                    Secenekler = new[] { "A) bit", "B) byte", "C) tiny", "D) flag" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (byte): SQL Server'da byte adında bir veri tipi yoktur (bunun yerine tinyint vardır).", "Yanlış Seçenek Açıklaması (tiny): SQL Server'da geçerli bir veri tipi adı değildir.", "Yanlış Seçenek Açıklaması (flag): SQL Server veri tipleri arasında yer almaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Tabloya yeni bir kayıt (satır) eklemek için kullanılan SQL komutu hangisidir?",
                    SikA = "ADD INTO",
                    SikB = "INSERT INTO",
                    SikC = "PUT INTO",
                    SikD = "APPEND INTO",
                    Secenekler = new[] { "A) ADD INTO", "B) INSERT INTO", "C) PUT INTO", "D) APPEND INTO" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ADD INTO): SQL'de kayıt ekleme komutu ADD INTO değildir.", "Yanlış Seçenek Açıklaması (PUT INTO): Geçerli bir SQL DML komutu değildir.", "Yanlış Seçenek Açıklaması (APPEND INTO): Geçerli bir SQL komutu değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablonun yapısını (sütunlarını, veri tiplerini) veritabanından tamamen silip yok eden komut hangisidir?",
                    SikA = "DELETE TABLE",
                    SikB = "TRUNCATE TABLE",
                    SikC = "DROP TABLE",
                    SikD = "CLEAR TABLE",
                    Secenekler = new[] { "A) DELETE TABLE", "B) TRUNCATE TABLE", "C) DROP TABLE", "D) CLEAR TABLE" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DELETE TABLE): Sözdizimi hatalıdır ve DELETE tablo yapısını değil satırları siler.", "Yanlış Seçenek Açıklaması (TRUNCATE TABLE): Tablonun içindeki verileri boşaltır ancak tablo yapısını korur.", "Yanlış Seçenek Açıklaması (CLEAR TABLE): SQL'de böyle bir komut bulunmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sütunun boş bırakılmasını (NULL değer almasını) engelleyen kısıtlama hangisidir?",
                    SikA = "NOT NULL",
                    SikB = "NO EMPTY",
                    SikC = "REQUIRED",
                    SikD = "CHECK NULL",
                    Secenekler = new[] { "A) NOT NULL", "B) NO EMPTY", "C) REQUIRED", "D) CHECK NULL" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (NO EMPTY): SQL'de geçerli bir kısıtlama anahtar kelimesi değildir.", "Yanlış Seçenek Açıklaması (REQUIRED): Veri modeli arayüzlerinde kullanılsa da T-SQL kısıtlama adı değildir.", "Yanlış Seçenek Açıklaması (CHECK NULL): SQL'de böyle bir hazır kısıtlama türü yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "İki farklı SELECT sorgusunun sonuçlarını alt alta birleştirerek tek bir sonuç kümesi haline getiren operatör hangisidir?",
                    SikA = "JOIN",
                    SikB = "MERGE",
                    SikC = "UNION",
                    SikD = "COMBINE",
                    Secenekler = new[] { "A) JOIN", "B) MERGE", "C) UNION", "D) COMBINE" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (JOIN): Tabloları ortak sütunlar üzerinden yan yana birleştirir.", "Yanlış Seçenek Açıklaması (MERGE): Kaynak ve hedef tablo arasında koşullu INSERT/UPDATE/DELETE senkronizasyonu yapar.", "Yanlış Seçenek Açıklaması (COMBINE): SQL'de bir küme birleştirme operatörü değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL Server’da sadece tarih bilgisini YYYY-AA-GG formatında saklayan veri tipi hangisidir?",
                    SikA = "time",
                    SikB = "date",
                    SikC = "smalldatetime",
                    SikD = "timestamp",
                    Secenekler = new[] { "A) time", "B) date", "C) smalldatetime", "D) timestamp" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (time): Sadece saat, dakika ve saniye bilgisini saklar.", "Yanlış Seçenek Açıklaması (smalldatetime): Tarihle birlikte saat ve dakika bilgisini de tutar.", "Yanlış Seçenek Açıklaması (timestamp): Tarih değil satır sürüm numarası (rowversion) üreten ikilik veri tipidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sorguda birden fazla koşulun aynı anda sağlanmasını zorunlu kılan mantıksal operatör hangisidir?",
                    SikA = "OR",
                    SikB = "NOT",
                    SikC = "AND",
                    SikD = "IN",
                    Secenekler = new[] { "A) OR", "B) NOT", "C) AND", "D) IN" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (OR): Koşullardan en az birinin sağlanmasını yeterli görür.", "Yanlış Seçenek Açıklaması (NOT): Koşulun mantıksal tersini (değilini) alır.", "Yanlış Seçenek Açıklaması (IN): Bir değerin verilen liste elemanlarından herhangi birine eşit olup olmadığını kontrol eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Sütuna girilecek verilerin belirli bir kurala (örneğin Yas >= 18) uymasını zorunlu kılan kısıtlama hangisidir?",
                    SikA = "UNIQUE",
                    SikB = "CHECK",
                    SikC = "DEFAULT",
                    SikD = "FOREIGN KEY",
                    Secenekler = new[] { "A) UNIQUE", "B) CHECK", "C) DEFAULT", "D) FOREIGN KEY" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (UNIQUE): Değerlerin birbirinden farklı olmasını sağlar, aralık koşulu denetlemez.", "Yanlış Seçenek Açıklaması (DEFAULT): Kural denetimi yapmaz, boş geçilen alana varsayılan değer yazar.", "Yanlış Seçenek Açıklaması (FOREIGN KEY): Başka bir tablodaki anahtarla referans bütünlüğü kurar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Sütundaki değerlerin birbirinden farklı olmasını sağlayan, ancak Primary Key olmayan kısıtlama hangisidir?",
                    SikA = "IDENTITY",
                    SikB = "CHECK",
                    SikC = "UNIQUE",
                    SikD = "INDEX",
                    Secenekler = new[] { "A) IDENTITY", "B) CHECK", "C) UNIQUE", "D) INDEX" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (IDENTITY): Otomatik artan sayı üretme özelliğidir, tek başına kısıtlama değildir.", "Yanlış Seçenek Açıklaması (CHECK): Mantıksal ifade kontrolü yapar.", "Yanlış Seçenek Açıklaması (INDEX): Sorgu hızlandırma yapısıdır, UNIQUE tanımlanmadıkça benzersizlik zorlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Var olan bir tabloya sonradan yeni bir sütun eklemek için kullanılan komut hangisidir?",
                    SikA = "UPDATE TABLE ... ADD",
                    SikB = "ALTER TABLE ... ADD",
                    SikC = "CREATE COLUMN",
                    SikD = "INSERT COLUMN",
                    Secenekler = new[] { "A) UPDATE TABLE ... ADD", "B) ALTER TABLE ... ADD", "C) CREATE COLUMN", "D) INSERT COLUMN" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (UPDATE TABLE ... ADD): UPDATE tablo şemasını değil satır verilerini günceller.", "Yanlış Seçenek Açıklaması (CREATE COLUMN): SQL'de tek başına sütun oluşturan böyle bir komut yoktur.", "Yanlış Seçenek Açıklaması (INSERT COLUMN): INSERT kayıt ekler, sütun eklemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sütundaki sayısal değerlerin en büyüğünü bulan SQL fonksiyonu hangisidir?",
                    SikA = "TOP()",
                    SikB = "HIGH()",
                    SikC = "MAX()",
                    SikD = "UPPER()",
                    Secenekler = new[] { "A) TOP()", "B) HIGH()", "C) MAX()", "D) UPPER()" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (TOP()): Fonksiyon değildir; sorgudan dönecek ilk N satırı sınırlar.", "Yanlış Seçenek Açıklaması (HIGH()): SQL'de böyle bir kümeleme fonksiyonu yoktur.", "Yanlış Seçenek Açıklaması (UPPER()): En büyük sayıyı bulmaz, metni büyük harfe çevirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sütundaki sayısal değerlerin aritmetik ortalamasını hesaplayan fonksiyon hangisidir?",
                    SikA = "MEAN()",
                    SikB = "AVG()",
                    SikC = "MEDIAN()",
                    SikD = "CALC()",
                    Secenekler = new[] { "A) MEAN()", "B) AVG()", "C) MEDIAN()", "D) CALC()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (MEAN()): SQL Server'da ortalama almak için MEAN fonksiyonu bulunmaz.", "Yanlış Seçenek Açıklaması (MEDIAN()): Ortanca değeri ifade eder, SQL Server'da standart aggregate fonksiyon değildir.", "Yanlış Seçenek Açıklaması (CALC()): SQL'de geçerli bir fonksiyon değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL’de başka bir sorgunun (SELECT, WHERE vb.) içerisinde yer alan iç sorgulara ne ad verilir?",
                    SikA = "Alt Sorgu (Subquery)",
                    SikB = "Üst Sorgu (Outer Query)",
                    SikC = "Bağlı Sorgu (Linked Query)",
                    SikD = "Çapraz Sorgu (Cross Query)",
                    Secenekler = new[] { "A) Alt Sorgu (Subquery)", "B) Üst Sorgu (Outer Query)", "C) Bağlı Sorgu (Linked Query)", "D) Çapraz Sorgu (Cross Query)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Üst Sorgu (Outer Query)): İç sorguyu kapsayan ana sorguya verilen addır.", "Yanlış Seçenek Açıklaması (Bağlı Sorgu (Linked Query)): İç içe sorguların genel adı değildir.", "Yanlış Seçenek Açıklaması (Çapraz Sorgu (Cross Query)): SQL'de iç sorgular için kullanılan bir terim değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SSMS (SQL Server Management Studio) arayüzünde tablolar arasındaki ilişkilerin görsel olarak çizildiği ve yönetildiği bölüm hangisidir?",
                    SikA = "System Databases",
                    SikB = "Database Diagrams",
                    SikC = "Security",
                    SikD = "Server Objects",
                    Secenekler = new[] { "A) System Databases", "B) Database Diagrams", "C) Security", "D) Server Objects" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (System Databases): master, model, msdb ve tempdb sistem veritabanlarını barındırır.", "Yanlış Seçenek Açıklaması (Security): Kullanıcı oturumları, roller ve izinlerin yönetildiği bölümdür.", "Yanlış Seçenek Açıklaması (Server Objects): Linked Server, Backup Devices gibi sunucu nesnelerini içerir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sütunun değerinin otomatik olarak 1’den başlayıp 1’er 1’er artmasını sağlayan SQL Server özelliği hangisidir?",
                    SikA = "AUTO_INCREMENT",
                    SikB = "SEQUENCE(1,1)",
                    SikC = "IDENTITY(1,1)",
                    SikD = "SERIAL(1,1)",
                    Secenekler = new[] { "A) AUTO_INCREMENT", "B) SEQUENCE(1,1)", "C) IDENTITY(1,1)", "D) SERIAL(1,1)" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AUTO_INCREMENT): SQL Server'da değil MySQL'de kullanılan anahtar kelimedir.", "Yanlış Seçenek Açıklaması (SEQUENCE(1,1)): Sütun içi özellik olarak bu sözdizimiyle tanımlanmaz.", "Yanlış Seçenek Açıklaması (SERIAL(1,1)): PostgreSQL'de kullanılan otomatik artış tipidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "WHERE BolumID IN (101, 102, 103) ifadesinin görevi nedir?",
                    SikA = "BolumID değeri 101 ile 103 arasında olmayanları getirir.",
                    SikB = "BolumID değeri 101, 102 veya 103’ten herhangi biri olanları getirir.",
                    SikC = "BolumID değeri 101'den büyük olanları getirir.",
                    SikD = "Sadece 101 numaralı bölümü getirir.",
                    Secenekler = new[] { "A) BolumID değeri 101 ile 103 arasında olmayanları getirir.", "B) BolumID değeri 101, 102 veya 103’ten herhangi biri olanları getirir.", "C) BolumID değeri 101'den büyük olanları getirir.", "D) Sadece 101 numaralı bölümü getirir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (BolumID değeri 101 ile 103 arasında olmayanları getirir.): Bunun için NOT IN veya NOT BETWEEN kullanılır.", "Yanlış Seçenek Açıklaması (BolumID değeri 101'den büyük olanları getirir.): Bunun için > 101 operatörü kullanılır.", "Yanlış Seçenek Açıklaması (Sadece 101 numaralı bölümü getirir.): Parantez içindeki tüm değerler OR mantığıyla kontrol edilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL Server’da coğrafi koordinat ve GPS verilerini tutmak için kullanılan veri tipi hangisidir?",
                    SikA = "geometry",
                    SikB = "geography",
                    SikC = "hierarchyid",
                    SikD = "xml",
                    Secenekler = new[] { "A) geometry", "B) geography", "C) hierarchyid", "D) xml" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (geometry): Dünya küresi koordinatlarını değil düzlemsel (Öklid) koordinat verilerini tutar.", "Yanlış Seçenek Açıklaması (hierarchyid): Ağaç ve hiyerarşik konum verilerini modellemek için kullanılır.", "Yanlış Seçenek Açıklaması (xml): Yapılandırılmış XML belgelerini saklar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "C# Windows Forms uygulamalarında çok sütunlu ve çok satırlı verileri tablo görünümünde sunan kontrol hangisidir?",
                    SikA = "ListBox",
                    SikB = "ComboBox",
                    SikC = "DataGridView",
                    SikD = "CheckedListBox",
                    Secenekler = new[] { "A) ListBox", "B) ComboBox", "C) DataGridView", "D) CheckedListBox" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ListBox): Verileri tablo/ızgara düzeninde değil tek sütunlu liste halinde gösterir.", "Yanlış Seçenek Açıklaması (ComboBox): Açılır liste kutusudur, çok sütunlu tablo görünümü sunmaz.", "Yanlış Seçenek Açıklaması (CheckedListBox): Onay kutulu tek boyutlu liste kontrolüdür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView kontrolünün isimlendirilmesinde standart olarak hangi önek (prefix) kullanılır?",
                    SikA = "txt",
                    SikB = "lst",
                    SikC = "dgv",
                    SikD = "grd",
                    Secenekler = new[] { "A) txt", "B) lst", "C) dgv", "D) grd" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (txt): TextBox kontrolleri için kullanılan standart önektir.", "Yanlış Seçenek Açıklaması (lst): ListBox kontrolleri için kullanılan standart önektir.", "Yanlış Seçenek Açıklaması (grd): DataGridView için yaygın standart önek dgv'dir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de kullanıcının hücrelere veri yazmasını tamamen kapatıp kontrolü salt okunur yapmak için hangi özellik true yapılır?",
                    SikA = "Enabled",
                    SikB = "ReadOnly",
                    SikC = "Locked",
                    SikD = "Visible",
                    Secenekler = new[] { "A) Enabled", "B) ReadOnly", "C) Locked", "D) Visible" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Enabled): true olması kontrolü etkinleştirir; false yapılırsa kaydırma ve seçim de tamamen kilitlenir.", "Yanlış Seçenek Açıklaması (Locked): Çalışma zamanı veri düzenlemeyi değil form tasarımcısında kontrolün taşınmasını kilitler.", "Yanlış Seçenek Açıklaması (Visible): Kontrolün ekranda görünüp görünmeyeceğini belirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’in en altında otomatik olarak beliren yıldızlı (*) yeni satır ekleme alanını gizlemek için hangi özellik false yapılır?",
                    SikA = "AllowUserToDeleteRows",
                    SikB = "AllowUserToAddRows",
                    SikC = "AllowUserToOrderColumns",
                    SikD = "RowHeadersVisible",
                    Secenekler = new[] { "A) AllowUserToDeleteRows", "B) AllowUserToAddRows", "C) AllowUserToOrderColumns", "D) RowHeadersVisible" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AllowUserToDeleteRows): Kullanıcının Delete tuşuyla satır silme yetkisini kontrol eder.", "Yanlış Seçenek Açıklaması (AllowUserToOrderColumns): Kullanıcının sütunları sürükleyerek yer değiştirmesini ayarlar.", "Yanlış Seçenek Açıklaması (RowHeadersVisible): En soldaki satır başlığı sütununu gizler, yeni satır ekleme satırını kaldırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de bir satıra tıklandığında sadece tek bir hücrenin değil, satırın tamamının seçilmesini sağlayan SelectionMode değeri hangisidir?",
                    SikA = "CellSelect",
                    SikB = "FullColumnSelect",
                    SikC = "FullRowSelect",
                    SikD = "RowHeaderSelect",
                    Secenekler = new[] { "A) CellSelect", "B) FullColumnSelect", "C) FullRowSelect", "D) RowHeaderSelect" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellSelect): Yalnızca tıklanan tekil hücrenin seçilmesini sağlar.", "Yanlış Seçenek Açıklaması (FullColumnSelect): Satırı değil tıklanan sütunun tamamını seçer.", "Yanlış Seçenek Açıklaması (RowHeaderSelect): Yalnızca en soldaki satır başlığına tıklandığında satırın tamamını seçer." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de onay kutusu (CheckBox) göstermek için kullanılan sütun türü hangisidir?",
                    SikA = "DataGridViewTextBoxColumn",
                    SikB = "DataGridViewCheckBoxColumn",
                    SikC = "DataGridViewComboBoxColumn",
                    SikD = "DataGridViewButtonColumn",
                    Secenekler = new[] { "A) DataGridViewTextBoxColumn", "B) DataGridViewCheckBoxColumn", "C) DataGridViewComboBoxColumn", "D) DataGridViewButtonColumn" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DataGridViewTextBoxColumn): Metin ve sayı girişi için kullanılan standart metin kutusu sütunudur.", "Yanlış Seçenek Açıklaması (DataGridViewComboBoxColumn): Hücre içinde açılır liste göstermek için kullanılır.", "Yanlış Seçenek Açıklaması (DataGridViewButtonColumn): Hücre içinde tıklanabilir düğme gösterir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de bir sütunu kullanıcıya göstermemek ancak arka planda ID gibi değerlerini tutmak için sütunun hangi özelliği false yapılır?",
                    SikA = "ReadOnly",
                    SikB = "Frozen",
                    SikC = "Visible",
                    SikD = "Resizable",
                    Secenekler = new[] { "A) ReadOnly", "B) Frozen", "C) Visible", "D) Resizable" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ReadOnly): Sütunu gizlemez, yalnızca düzenlenmesini engeller.", "Yanlış Seçenek Açıklaması (Frozen): Sütunu gizlemez, yatay kaydırmada ekranda sabitler.", "Yanlış Seçenek Açıklaması (Resizable): Sütun genişliğinin kullanıcı tarafından değiştirilip değiştirilemeyeceğini belirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’deki tüm satırları silmek (sütun başlıklarını koruyarak) için hangi metot çağrılır?",
                    SikA = "dgv.Rows.DeleteAll()",
                    SikB = "dgv.Rows.Clear()",
                    SikC = "dgv.Columns.Clear()",
                    SikD = "dgv.Reset()",
                    Secenekler = new[] { "A) dgv.Rows.DeleteAll()", "B) dgv.Rows.Clear()", "C) dgv.Columns.Clear()", "D) dgv.Reset()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (dgv.Rows.DeleteAll()): DataGridViewRowCollection sınıfında böyle bir metot yoktur.", "Yanlış Seçenek Açıklaması (dgv.Columns.Clear()): Satırlarla birlikte sütun başlıklarını da tamamen siler.", "Yanlış Seçenek Açıklaması (dgv.Reset()): Kontrolün görsel ayarlarını ve özelliklerini varsayılana sıfırlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de her bir satıra arka planda bir nesne (örneğin Cihaz veya Ogrenci nesnesi) iliştirmek için satırın hangi özelliği kullanılır?",
                    SikA = "DataBoundItem",
                    SikB = "Tag",
                    SikC = "Value",
                    SikD = "Name",
                    Secenekler = new[] { "A) DataBoundItem", "B) Tag", "C) Value", "D) Name" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DataBoundItem): Salt okunurdur ve yalnızca DataSource ile bağlanmış veri öğesini döndürür, elle nesne atanmaz.", "Yanlış Seçenek Açıklaması (Value): Satırın değil tekil hücrenin (DataGridViewCell) özelliğidir.", "Yanlış Seçenek Açıklaması (Name): Satır nesnesinde özel veri iliştirme özelliği değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de sütun başlıklarının kullanıcıya ekranda görünen metnini belirleyen özellik hangisidir?",
                    SikA = "Name",
                    SikB = "DataPropertyName",
                    SikC = "HeaderText",
                    SikD = "Text",
                    Secenekler = new[] { "A) Name", "B) DataPropertyName", "C) HeaderText", "D) Text" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Name): Sütunun kod tarafındaki programatik adını belirler.", "Yanlış Seçenek Açıklaması (DataPropertyName): Sütunun veri kaynağındaki (DataTable/nesne) hangi alanla eşleşeceğini belirtir.", "Yanlış Seçenek Açıklaması (Text): Sütun başlığı metni için HeaderText özelliği kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de sütunların ızgara genişliğine orantılı olarak yayılıp boşluk bırakmamasını sağlayan AutoSizeColumnsMode değeri hangisidir?",
                    SikA = "None",
                    SikB = "AllCells",
                    SikC = "Fill",
                    SikD = "DisplayedCells",
                    Secenekler = new[] { "A) None", "B) AllCells", "C) Fill", "D) DisplayedCells" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (None): Otomatik genişlik ayarını kapatır.", "Yanlış Seçenek Açıklaması (AllCells): Sütunları ızgara genişliğine yaymaz, içlerindeki en uzun hücre metnine göre daraltır/genişletir.", "Yanlış Seçenek Açıklaması (DisplayedCells): Yalnızca ekranda görünen satırların içeriğine göre sütun genişliğini ayarlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de hücreye çift tıklandığında tetiklenen olay (event) hangisidir?",
                    SikA = "CellClick",
                    SikB = "CellDoubleClick",
                    SikC = "CellContentClick",
                    SikD = "CellBeginEdit",
                    Secenekler = new[] { "A) CellClick", "B) CellDoubleClick", "C) CellContentClick", "D) CellBeginEdit" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellClick): Hücreye tek tıklandığında tetiklenir.", "Yanlış Seçenek Açıklaması (CellContentClick): Hücre içindeki içeriğe tek tıklandığında çalışır.", "Yanlış Seçenek Açıklaması (CellBeginEdit): Hücre düzenleme moduna geçtiğinde tetiklenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "dbKutuphane veritabanı örneğinde tblKitaplar tablosu ile tblYazarlar tablosu hangi ortak sütun üzerinden ilişkilendirilmiştir?",
                    SikA = "KitapID",
                    SikB = "KategoriID",
                    SikC = "YazarID",
                    SikD = "YayimYili",
                    Secenekler = new[] { "A) KitapID", "B) KategoriID", "C) YazarID", "D) YayimYili" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (KitapID): tblKitaplar tablosunun birincil anahtarıdır, tblYazarlar tablosunda yer almaz.", "Yanlış Seçenek Açıklaması (KategoriID): tblKitaplar ile tblKategoriler tablolarını birbirine bağlar.", "Yanlış Seçenek Açıklaması (YayimYili): Kitabın basım yılını tutan niteliktir, ilişki anahtarı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL Server’da parasal değerleri 8 byte boyutunda ve 4 basamak ondalık hassasiyetle tutan veri tipi hangisidir?",
                    SikA = "decimal",
                    SikB = "float",
                    SikC = "money",
                    SikD = "numeric",
                    Secenekler = new[] { "A) decimal", "B) float", "C) money", "D) numeric" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (decimal): Boyutu basamak sayısına göre 5 ile 17 byte arasında değişen genel ondalık tiptir.", "Yanlış Seçenek Açıklaması (float): Kayan noktalı yaklaşık sayısal değerler içindir, sabit 4 ondalıklı para tipi değildir.", "Yanlış Seçenek Açıklaması (numeric): İşlevsel olarak decimal ile aynıdır, doğrudan 8 byte para tipi değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SELECT TOP 1 * FROM tblNotlar ORDER BY ortalama DESC sorgusu ne döndürür?",
                    SikA = "Ortalaması en düşük 1 kaydı",
                    SikB = "Ortalaması en yüksek 1 kaydı",
                    SikC = "İlk eklenen 1 kaydı",
                    SikD = "Ortalaması 1 olan kayıtları",
                    Secenekler = new[] { "A) Ortalaması en düşük 1 kaydı", "B) Ortalaması en yüksek 1 kaydı", "C) İlk eklenen 1 kaydı", "D) Ortalaması 1 olan kayıtları" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ortalaması en düşük 1 kaydı): En düşük kayıt için DESC yerine ASC sıralaması gerekir.", "Yanlış Seçenek Açıklaması (İlk eklenen 1 kaydı): Kayıtlar ortalama sütununa göre büyükten küçüğe sıralanmıştır.", "Yanlış Seçenek Açıklaması (Ortalaması 1 olan kayıtları): TOP 1 filtreleme değil döndürülecek satır adedini belirtir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SQL’de verileri gruplamak için GROUP BY kullanıldığında, gruplanmış sonuçlar üzerinde koşul (filtreleme) uygulamak için hangi ifade kullanılır?",
                    SikA = "WHERE",
                    SikB = "ORDER BY",
                    SikC = "HAVING",
                    SikD = "DISTINCT",
                    Secenekler = new[] { "A) WHERE", "B) ORDER BY", "C) HAVING", "D) DISTINCT" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (WHERE): Gruplama öncesinde tekil satırları filtreler, kümeleme fonksiyonlarıyla kullanılamaz.", "Yanlış Seçenek Açıklaması (ORDER BY): Filtreleme yapmaz, sonuçları sıralar.", "Yanlış Seçenek Açıklaması (DISTINCT): Koşul belirtmez, tekrar eden satırları tekilleştirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir tablodaki verilerin tamamını WHERE şartı olmadan çok hızlı bir şekilde silen ve IDENTITY sayacını sıfırlayan DDL komutu hangisidir?",
                    SikA = "DELETE",
                    SikB = "DROP",
                    SikC = "TRUNCATE",
                    SikD = "ERASE",
                    Secenekler = new[] { "A) DELETE", "B) DROP", "C) TRUNCATE", "D) ERASE" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DELETE): DML komutudur, satırları tek tek günlüğe yazarak siler ve IDENTITY sayacını sıfırlamaz.", "Yanlış Seçenek Açıklaması (DROP): Verilerle birlikte tablonun kendisini de siler.", "Yanlış Seçenek Açıklaması (ERASE): SQL'de geçerli bir komut değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView’de klavyenin aktif olarak üzerinde bulunduğu ve noktalı çerçeveyle gösterilen tekil hücreye ne ad verilir?",
                    SikA = "SelectedCell",
                    SikB = "ActiveCell",
                    SikC = "CurrentCell",
                    SikD = "FocusedCell",
                    Secenekler = new[] { "A) SelectedCell", "B) ActiveCell", "C) CurrentCell", "D) FocusedCell" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SelectedCell): DataGridView'de tekil özellik olarak SelectedCells koleksiyonu vardır, odak hücresi CurrentCell'dir.", "Yanlış Seçenek Açıklaması (ActiveCell): Excel VBA terminolojisidir, WinForms DataGridView özelliği değildir.", "Yanlış Seçenek Açıklaması (FocusedCell): DataGridView sınıfında böyle bir özellik bulunmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Kolay",
                    SoruMetni = "SELECT * FROM tblOgrenciler WHERE ogrKulup IS NULL sorgusu hangi kayıtları getirir?",
                    SikA = "Kulübü 'NULL' yazılı olanları",
                    SikB = "Herhangi bir kulübe atanmamış (boş) olan öğrencileri",
                    SikC = "Tüm kulüplere üye olan öğrencileri",
                    SikD = "Kulüp numarası 0 olan öğrencileri",
                    Secenekler = new[] { "A) Kulübü 'NULL' yazılı olanları", "B) Herhangi bir kulübe atanmamış (boş) olan öğrencileri", "C) Tüm kulüplere üye olan öğrencileri", "D) Kulüp numarası 0 olan öğrencileri" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kulübü 'NULL' yazılı olanları): Metin olarak 'NULL' aramak için = 'NULL' yazılması gerekirdi.", "Yanlış Seçenek Açıklaması (Tüm kulüplere üye olan öğrencileri): Kulübü olanları getirmek için IS NOT NULL kullanılır.", "Yanlış Seçenek Açıklaması (Kulüp numarası 0 olan öğrencileri): NULL değeri 0 sayısına eşit değildir, tanımsız/boş değeri ifade eder." }
                }
            };
        }
    }
}

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class VeriTabaniOrtaSorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "LEFT JOIN ile RIGHT JOIN arasındaki temel fark nedir?",
                    SikA = "LEFT JOIN sadece eşleşen kayıtları getirirken RIGHT JOIN eşleşmeyenleri de getirir.",
                    SikB = "LEFT JOIN soldaki tablonun tamamını ve sağdaki tablonun eşleşenlerini getirirken; RIGHT JOIN sağdaki tablonun tamamını ve soldaki tablonun eşleşenlerini getirir.",
                    SikC = "LEFT JOIN yalnızca birincil anahtarlar üzerinde çalışır, RIGHT JOIN yabancı anahtarlarda çalışır.",
                    SikD = "LEFT JOIN NULL değer üretmez, RIGHT JOIN NULL değer üretir.",
                    Secenekler = new[] { "A) LEFT JOIN sadece eşleşen kayıtları getirirken RIGHT JOIN eşleşmeyenleri de getirir.", "B) LEFT JOIN soldaki tablonun tamamını ve sağdaki tablonun eşleşenlerini getirirken; RIGHT JOIN sağdaki tablonun tamamını ve soldaki tablonun eşleşenlerini getirir.", "C) LEFT JOIN yalnızca birincil anahtarlar üzerinde çalışır, RIGHT JOIN yabancı anahtarlarda çalışır.", "D) LEFT JOIN NULL değer üretmez, RIGHT JOIN NULL değer üretir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (LEFT JOIN sadece eşleşen kayıtları getirirken RIGHT JOIN eşleşmeyenleri de getirir.): Sadece eşleşen kayıtları getiren JOIN türü INNER JOIN'dir.", "Yanlış Seçenek Açıklaması (LEFT JOIN yalnızca birincil anahtarlar üzerinde çalışır, RIGHT JOIN yabancı anahtarlarda çalışır.): Her iki JOIN türü de herhangi bir ortak sütun veya anahtar üzerinde çalışabilir.", "Yanlış Seçenek Açıklaması (LEFT JOIN NULL değer üretmez, RIGHT JOIN NULL değer üretir.): Eşleşmeyen sağ tablo satırları için LEFT JOIN de NULL değer üretir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "İlişkisel veritabanlarında \"Güncelleme, Silme ve Ekleme Anomalileri\" (Anomalies) neden ortaya çıkar?",
                    SikA = "Tablolar arasında çok fazla Foreign Key tanımlandığında",
                    SikB = "Birbiriyle ilişkili tüm veriler normalizasyon yapılmadan tek bir tabloda tutulduğunda",
                    SikC = "Primary Key olarak INT yerine NVARCHAR kullanıldığında",
                    SikD = "Sorgularda Alias (takma ad) kullanılmadığında",
                    Secenekler = new[] { "A) Tablolar arasında çok fazla Foreign Key tanımlandığında", "B) Birbiriyle ilişkili tüm veriler normalizasyon yapılmadan tek bir tabloda tutulduğunda", "C) Primary Key olarak INT yerine NVARCHAR kullanıldığında", "D) Sorgularda Alias (takma ad) kullanılmadığında" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tablolar arasında çok fazla Foreign Key tanımlandığında): Foreign Key kullanmak anomalilere yol açmaz, aksine veri bütünlüğünü korur.", "Yanlış Seçenek Açıklaması (Primary Key olarak INT yerine NVARCHAR kullanıldığında): Veri tipi seçimi performansla ilgilidir, normalizasyon anomalisi doğurmaz.", "Yanlış Seçenek Açıklaması (Sorgularda Alias (takma ad) kullanılmadığında): Takma ad yalnızca sorgu okunabilirliğiyle ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DELETE ve TRUNCATE komutları karşılaştırıldığında aşağıdakilerden hangisi doğrudur?",
                    SikA = "DELETE bir DDL komutudur, TRUNCATE bir DML komutudur.",
                    SikB = "DELETE işleminde IDENTITY sayacı sıfırlanır, TRUNCATE işleminde sıfırlanmaz.",
                    SikC = "TRUNCATE komutunda WHERE şartı kullanılamaz ve IDENTITY sayacı sıfırlanır; DELETE komutunda WHERE kullanılabilir ve sayaç kaldığı yerden devam eder.",
                    SikD = "Her iki komut da tablonun yapısını (şemasını) veritabanından siler.",
                    Secenekler = new[] { "A) DELETE bir DDL komutudur, TRUNCATE bir DML komutudur.", "B) DELETE işleminde IDENTITY sayacı sıfırlanır, TRUNCATE işleminde sıfırlanmaz.", "C) TRUNCATE komutunda WHERE şartı kullanılamaz ve IDENTITY sayacı sıfırlanır; DELETE komutunda WHERE kullanılabilir ve sayaç kaldığı yerden devam eder.", "D) Her iki komut da tablonun yapısını (şemasını) veritabanından siler." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DELETE bir DDL komutudur, TRUNCATE bir DML komutudur.): Tam tersine DELETE bir DML, TRUNCATE ise DDL komutudur.", "Yanlış Seçenek Açıklaması (DELETE işleminde IDENTITY sayacı sıfırlanır, TRUNCATE işleminde sıfırlanmaz.): Sayaç sıfırlama işlemi DELETE'te değil TRUNCATE komutunda gerçekleşir.", "Yanlış Seçenek Açıklaması (Her iki komut da tablonun yapısını (şemasını) veritabanından siler.): Tablo yapısını silen komut DROP TABLE'dır; DELETE ve TRUNCATE tablo yapısını korur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SQL’de CROSS JOIN işlemi sonucunda kaç satır elde edilir?",
                    SikA = "İki tablodaki eşleşen satır sayısı kadar",
                    SikB = "Soldaki tablonun satır sayısı kadar",
                    SikC = "Birinci tablodaki satır sayısı ile ikinci tablodaki satır sayısının çarpımı kadar (Kartezyen çarpım)",
                    SikD = "İki tablodaki satır sayılarının toplamı kadar",
                    Secenekler = new[] { "A) İki tablodaki eşleşen satır sayısı kadar", "B) Soldaki tablonun satır sayısı kadar", "C) Birinci tablodaki satır sayısı ile ikinci tablodaki satır sayısının çarpımı kadar (Kartezyen çarpım)", "D) İki tablodaki satır sayılarının toplamı kadar" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İki tablodaki eşleşen satır sayısı kadar): Bu durum INNER JOIN sonucunu ifade eder.", "Yanlış Seçenek Açıklaması (Soldaki tablonun satır sayısı kadar): Bire-bir eşleşmeli LEFT JOIN durumuna benzer, CROSS JOIN her satırı tüm satırlarla eşler.", "Yanlış Seçenek Açıklaması (İki tablodaki satır sayılarının toplamı kadar): Alt alta birleştiren UNION ALL işlemine benzer, çarpım değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELF JOIN (Kendi kendine birleştirme) hangi senaryoda kullanılır?",
                    SikA = "İki farklı veritabanındaki aynı isimli tabloları birleştirmek için",
                    SikB = "Aynı tablo içinde hiyerarşik bir ilişki (örneğin PersonelID ve YoneticiID aynı tabloda) bulunduğunda tablonun kendi kendisiyle birleştirilmesi için",
                    SikC = "Tablodaki tekrar eden satırları silmek için",
                    SikD = "Yabancı anahtarı olmayan tabloları birbirine bağlamak için",
                    Secenekler = new[] { "A) İki farklı veritabanındaki aynı isimli tabloları birleştirmek için", "B) Aynı tablo içinde hiyerarşik bir ilişki (örneğin PersonelID ve YoneticiID aynı tabloda) bulunduğunda tablonun kendi kendisiyle birleştirilmesi için", "C) Tablodaki tekrar eden satırları silmek için", "D) Yabancı anahtarı olmayan tabloları birbirine bağlamak için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İki farklı veritabanındaki aynı isimli tabloları birleştirmek için): Farklı veritabanları arası sorgularda normal JOIN kullanılır.", "Yanlış Seçenek Açıklaması (Tablodaki tekrar eden satırları silmek için): Tekrarlı satırlar CTE/ROW_NUMBER veya DISTINCT ile yönetilir.", "Yanlış Seçenek Açıklaması (Yabancı anahtarı olmayan tabloları birbirine bağlamak için): Yabancı anahtarsız iki ayrı tabloyu birleştirmek standart JOIN işlemidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "EXISTS operatörü alt sorgularda nasıl çalışır?",
                    SikA = "Alt sorgudan dönen sayısal değerlerin toplamını kontrol eder.",
                    SikB = "Alt sorgu en az bir satır döndürüyorsa TRUE, hiç satır döndürmüyorsa FALSE sonucu üreterek varlık kontrolü yapar.",
                    SikC = "Alt sorgudan dönen tüm değerlerin ana sorgudaki değere eşit olmasını ister.",
                    SikD = "Yalnızca NULL değerlerin varlığını test eder.",
                    Secenekler = new[] { "A) Alt sorgudan dönen sayısal değerlerin toplamını kontrol eder.", "B) Alt sorgu en az bir satır döndürüyorsa TRUE, hiç satır döndürmüyorsa FALSE sonucu üreterek varlık kontrolü yapar.", "C) Alt sorgudan dönen tüm değerlerin ana sorgudaki değere eşit olmasını ister.", "D) Yalnızca NULL değerlerin varlığını test eder." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Alt sorgudan dönen sayısal değerlerin toplamını kontrol eder.): EXISTS sayısal toplama yapmaz, yalnızca satır varlığını sınar.", "Yanlış Seçenek Açıklaması (Alt sorgudan dönen tüm değerlerin ana sorgudaki değere eşit olmasını ister.): Tüm değerlerle karşılaştırma ALL operatörünün görevidir.", "Yanlış Seçenek Açıklaması (Yalnızca NULL değerlerin varlığını test eder.): NULL kontrolü IS NULL operatörüyle yapılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELECT OgrenciAdi FROM tblOgrenciler WHERE BolumID = (SELECT BolumID FROM tblBolumler WHERE BolumAdi = 'Bilgisayar') sorgusunda alt sorgu birden fazla satır döndürürse ne olur?",
                    SikA = "İlk satırı alır ve sorguyu çalıştırır.",
                    SikB = "Son satırı alır ve sorguyu çalıştırır.",
                    SikC = "= operatörü tek değer beklediği için SQL Server çalışma zamanı hatası verir (IN kullanılmalıdır).",
                    SikD = "Tüm sonuçları otomatik olarak birleştirir.",
                    Secenekler = new[] { "A) İlk satırı alır ve sorguyu çalıştırır.", "B) Son satırı alır ve sorguyu çalıştırır.", "C) = operatörü tek değer beklediği için SQL Server çalışma zamanı hatası verir (IN kullanılmalıdır).", "D) Tüm sonuçları otomatik olarak birleştirir." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İlk satırı alır ve sorguyu çalıştırır.): TOP 1 belirtilmedikçe SQL Server otomatik olarak ilk satırı seçmez.", "Yanlış Seçenek Açıklaması (Son satırı alır ve sorguyu çalıştırır.): SQL Server çok satırlı alt sorguda son satırı seçip devam etmez.", "Yanlış Seçenek Açıklaması (Tüm sonuçları otomatik olarak birleştirir.): = operatörü skaler (tek) değer bekler, çoklu satırda hata fırlatır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SQL Server’da char(20) ile varchar(20) veri tipleri arasındaki bellek kullanımı farkı nedir?",
                    SikA = "char(20) içine 5 karakter yazıldığında 5 byte yer kaplar; varchar(20) 20 byte yer kaplar.",
                    SikB = "char(20) içine 5 karakter yazıldığında bile 20 karakterlik yer kaplar; varchar(20) ise girilen karakter boyutu kadar (5 karakter) yer kaplar.",
                    SikC = "char(20) Unicode destekler, varchar(20) desteklemez.",
                    SikD = "Aralarında hiçbir fark yoktur.",
                    Secenekler = new[] { "A) char(20) içine 5 karakter yazıldığında 5 byte yer kaplar; varchar(20) 20 byte yer kaplar.", "B) char(20) içine 5 karakter yazıldığında bile 20 karakterlik yer kaplar; varchar(20) ise girilen karakter boyutu kadar (5 karakter) yer kaplar.", "C) char(20) Unicode destekler, varchar(20) desteklemez.", "D) Aralarında hiçbir fark yoktur." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (char(20) içine 5 karakter yazıldığında 5 byte yer kaplar; varchar(20) 20 byte yer kaplar.): Sabit ve değişken uzunluk tanımları ters verilmiştir.", "Yanlış Seçenek Açıklaması (char(20) Unicode destekler, varchar(20) desteklemez.): Her ikisi de ASCII/tek bayt karakter seti kullanır; Unicode için nchar ve nvarchar gerekir.", "Yanlış Seçenek Açıklaması (Aralarında hiçbir fark yoktur.): Sabit uzunluk ve değişken uzunluk depolama açısından temel farkları vardır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELECT YazarAdi FROM tblYazarlar Y LEFT JOIN tblKitaplar K ON Y.YazarID = K.YazarID WHERE K.KitapID IS NULL sorgusu neyi bulur?",
                    SikA = "Tüm kitapları ve yazarlarını",
                    SikB = "Kitap sayısı en fazla olan yazarları",
                    SikC = "Sistemde kayıtlı olup hiç kitabı bulunmayan yazarları",
                    SikD = "Yazarı belli olmayan kitapları",
                    Secenekler = new[] { "A) Tüm kitapları ve yazarlarını", "B) Kitap sayısı en fazla olan yazarları", "C) Sistemde kayıtlı olup hiç kitabı bulunmayan yazarları", "D) Yazarı belli olmayan kitapları" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm kitapları ve yazarlarını): WHERE K.KitapID IS NULL şartı kitabı olan kayıtları eler.", "Yanlış Seçenek Açıklaması (Kitap sayısı en fazla olan yazarları): Sorguda sayma (COUNT) veya sıralama (ORDER BY) yoktur.", "Yanlış Seçenek Açıklaması (Yazarı belli olmayan kitapları): Ana tablo (sol) tblYazarlar olduğu için eşleşmeyen kayıtlar kitabı olmayan yazarlardır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "Çoklu tablo birleştirmelerinde (Multi-JOIN) SELECT Ad FROM Ogrenciler INNER JOIN Bolumler ON ... yazıldığında her iki tabloda da Ad sütunu varsa SQL Server nasıl tepki verir?",
                    SikA = "İlk tablodaki Ad sütununu otomatik seçer.",
                    SikB = "İki sütunu birleştirerek gösterir.",
                    SikC = "Sütun adı belirsizliği (Ambiguous column name) hatası verir; tablo adı veya Alias (O.Ad) belirtilmelidir.",
                    SikD = "Sorguyu çalıştırır ancak sütunu boş (NULL) döndürür.",
                    Secenekler = new[] { "A) İlk tablodaki Ad sütununu otomatik seçer.", "B) İki sütunu birleştirerek gösterir.", "C) Sütun adı belirsizliği (Ambiguous column name) hatası verir; tablo adı veya Alias (O.Ad) belirtilmelidir.", "D) Sorguyu çalıştırır ancak sütunu boş (NULL) döndürür." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İlk tablodaki Ad sütununu otomatik seçer.): SQL Server hangi tablodaki sütunun istendiğini tahmin etmez.", "Yanlış Seçenek Açıklaması (İki sütunu birleştirerek gösterir.): Aynı isimli sütunlar otomatik birleştirilmez.", "Yanlış Seçenek Açıklaması (Sorguyu çalıştırır ancak sütunu boş (NULL) döndürür.): Sorgu derleme/bağlama aşamasında hata vererek durdurulur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "ALTER TABLE Ogrenciler ALTER COLUMN Ad NVARCHAR(100) komutunun görevi nedir?",
                    SikA = "Ogrenciler tablosuna Ad adında yeni bir sütun ekler.",
                    SikB = "Ad sütununun adını NVARCHAR olarak değiştirir.",
                    SikC = "Mevcut Ad sütununun veri tipini/uzunluğunu NVARCHAR(100) olarak günceller.",
                    SikD = "Ad sütununu tablodan siler.",
                    Secenekler = new[] { "A) Ogrenciler tablosuna Ad adında yeni bir sütun ekler.", "B) Ad sütununun adını NVARCHAR olarak değiştirir.", "C) Mevcut Ad sütununun veri tipini/uzunluğunu NVARCHAR(100) olarak günceller.", "D) Ad sütununu tablodan siler." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ogrenciler tablosuna Ad adında yeni bir sütun ekler.): Yeni sütun eklemek için ALTER COLUMN yerine ADD kullanılır.", "Yanlış Seçenek Açıklaması (Ad sütununun adını NVARCHAR olarak değiştirir.): Sütun adı değiştirmek için sp_rename kullanılır.", "Yanlış Seçenek Açıklaması (Ad sütununu tablodan siler.): Sütun silmek için DROP COLUMN kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "CREATE TABLE Notlar (OgrenciID INT, DersID INT, NotDegeri INT, CONSTRAINT PK_Not PRIMARY KEY (OgrenciID, DersID)) tanımı ne sağlar?",
                    SikA = "Bir öğrencinin sadece bir dersten not alabilmesini",
                    SikB = "Bir derse sadece bir öğrencinin kayıt olabilmesini",
                    SikC = "Bir öğrencinin aynı dersten ikinci kez not kaydı almasını engelleyen bileşik birincil anahtar (Composite Primary Key) oluşturur.",
                    SikD = "OgrenciID ve DersID sütunlarının otomatik artan olmasını",
                    Secenekler = new[] { "A) Bir öğrencinin sadece bir dersten not alabilmesini", "B) Bir derse sadece bir öğrencinin kayıt olabilmesini", "C) Bir öğrencinin aynı dersten ikinci kez not kaydı almasını engelleyen bileşik birincil anahtar (Composite Primary Key) oluşturur.", "D) OgrenciID ve DersID sütunlarının otomatik artan olmasını" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bir öğrencinin sadece bir dersten not alabilmesini): Öğrenci farklı DersID değerleriyle birden fazla dersten not alabilir.", "Yanlış Seçenek Açıklaması (Bir derse sadece bir öğrencinin kayıt olabilmesini): Aynı derse farklı OgrenciID değerleriyle kayıt girilebilir.", "Yanlış Seçenek Açıklaması (OgrenciID ve DersID sütunlarının otomatik artan olmasını): PRIMARY KEY tanımı sütunlara IDENTITY özelliği kazandırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "FROM ifadesinin içinde kullanılan alt sorgulara (Derived Table) neden mutlaka bir takma ad (AS TakmaAd) verilmelidir?",
                    SikA = "Performansı artırmak için",
                    SikB = "Ana sorgunun bu geçici sanal tabloya referans verebilmesi ve SQL sözdizimi kuralı gereği",
                    SikC = "Alt sorgudaki verileri kalıcı tabloya dönüştürmek için",
                    SikD = "Sadece ORDER BY kullanabilmek için",
                    Secenekler = new[] { "A) Performansı artırmak için", "B) Ana sorgunun bu geçici sanal tabloya referans verebilmesi ve SQL sözdizimi kuralı gereği", "C) Alt sorgudaki verileri kalıcı tabloya dönüştürmek için", "D) Sadece ORDER BY kullanabilmek için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Performansı artırmak için): Takma ad zorunluluğu hız optimizasyonu değil sözdizimi gerekliliğidir.", "Yanlış Seçenek Açıklaması (Alt sorgudaki verileri kalıcı tabloya dönüştürmek için): Türetilmiş tablolar yalnızca sorgu süresince bellekte geçici olarak var olur.", "Yanlış Seçenek Açıklaması (Sadece ORDER BY kullanabilmek için): Sorguda ORDER BY olmasa bile SQL Server takma ad olmadan sözdizimi hatası verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELECT KategoriAdi, COUNT(tblKitaplar.KitapID) FROM tblKategoriler LEFT JOIN tblKitaplar ON tblKategoriler.KategoriID = tblKitaplar.KategoriID GROUP BY KategoriAdi sorgusunda neden COUNT(*) yerine COUNT(tblKitaplar.KitapID) kullanılmıştır?",
                    SikA = "COUNT(*) sözdizimi hatası verdiği için",
                    SikB = "Hiç kitabı olmayan kategorilerin COUNT(*) ile yanlışlıkla 1 sayılmasını önleyip 0 olarak doğru sayılmasını sağlamak için",
                    SikC = "KitapID metinsel bir alan olduğu için",
                    SikD = "Sadece en yüksek ID'li kitabı saymak için",
                    Secenekler = new[] { "A) COUNT(*) sözdizimi hatası verdiği için", "B) Hiç kitabı olmayan kategorilerin COUNT(*) ile yanlışlıkla 1 sayılmasını önleyip 0 olarak doğru sayılmasını sağlamak için", "C) KitapID metinsel bir alan olduğu için", "D) Sadece en yüksek ID'li kitabı saymak için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (COUNT(*) sözdizimi hatası verdiği için): COUNT(*) geçerlidir ancak NULL içeren satırları da sayar.", "Yanlış Seçenek Açıklaması (KitapID metinsel bir alan olduğu için): COUNT fonksiyonu veri tipinden bağımsız olarak NULL olmayan değerleri sayar.", "Yanlış Seçenek Açıklaması (Sadece en yüksek ID'li kitabı saymak için): En büyük değeri MAX() bulur, COUNT() adet sayar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SSMS (SQL Server Management Studio) üzerinde oluşturulmuş bir tabloda veri tipi değişikliği yaparken \"Saving changes is not permitted\" uyarısı alınıyorsa hangi ayar kapatılmalıdır?",
                    SikA = "Auto generate change scripts",
                    SikB = "Warn on null primary keys",
                    SikC = "Prevent saving changes that require table re-creation",
                    SikD = "Warn about difference detection",
                    Secenekler = new[] { "A) Auto generate change scripts", "B) Warn on null primary keys", "C) Prevent saving changes that require table re-creation", "D) Warn about difference detection" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Auto generate change scripts): Değişiklik betiklerinin otomatik oluşturulmasını ayarlar, kaydı engellemez.", "Yanlış Seçenek Açıklaması (Warn on null primary keys): Birincil anahtar uyarısıyla ilgilidir.", "Yanlış Seçenek Açıklaması (Warn about difference detection): Şema farkı algılama uyarısıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "update tblNotlar set ortalama = (sinav1+sinav2+sinav3)/3 where ders = 1 sorgusu çalıştırıldığında sinav2 değeri NULL olan bir satırda ortalama sütunu hangi değeri alır?",
                    SikA = "(sinav1 + sinav3) / 2",
                    SikB = "(sinav1 + sinav3) / 3",
                    SikC = "NULL (SQL'de NULL ile yapılan aritmetik işlemler NULL döndürür)",
                    SikD = "0",
                    Secenekler = new[] { "A) (sinav1 + sinav3) / 2", "B) (sinav1 + sinav3) / 3", "C) NULL (SQL'de NULL ile yapılan aritmetik işlemler NULL döndürür)", "D) 0" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması ((sinav1 + sinav3) / 2): + operatörü NULL değerleri otomatik atlayıp böleni 2 yapmaz.", "Yanlış Seçenek Açıklaması ((sinav1 + sinav3) / 3): ISNULL(sinav2, 0) kullanılmadıkça NULL değeri 0 kabul edilmez.", "Yanlış Seçenek Açıklaması (0): Aritmetik ifadede herhangi bir terim NULL ise sonuç 0 değil NULL olur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SQL Server’da datetime ile datetime2 arasındaki temel fark nedir?",
                    SikA = "datetime sadece tarihi tutar, datetime2 saati de tutar.",
                    SikB = "datetime2 1 Ocak 0001 – 31 Aralık 9999 aralığını destekler ve salise hassasiyeti datetime'a göre daha yüksektir.",
                    SikC = "datetime2 daha fazla disk alanı kaplar ve 1753 yılından öncesini desteklemez.",
                    SikD = "datetime2 yalnızca saat dilimi farklarını tutar.",
                    Secenekler = new[] { "A) datetime sadece tarihi tutar, datetime2 saati de tutar.", "B) datetime2 1 Ocak 0001 – 31 Aralık 9999 aralığını destekler ve salise hassasiyeti datetime'a göre daha yüksektir.", "C) datetime2 daha fazla disk alanı kaplar ve 1753 yılından öncesini desteklemez.", "D) datetime2 yalnızca saat dilimi farklarını tutar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (datetime sadece tarihi tutar, datetime2 saati de tutar.): Her iki veri tipi de hem tarih hem saat bilgisini saklar.", "Yanlış Seçenek Açıklaması (datetime2 daha fazla disk alanı kaplar ve 1753 yılından öncesini desteklemez.): 1753 yılı sınırı klasik datetime tipine aittir, datetime2 0001 yılına kadar iner.", "Yanlış Seçenek Açıklaması (datetime2 yalnızca saat dilimi farklarını tutar.): Saat dilimi farkını saklayan veri tipi datetimeoffset'tir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "uniqueidentifier veri tipi hangi amaçla kullanılır ve kaç byte yer kaplar?",
                    SikA = "4 byte uzunluğunda otomatik artan tam sayılar için",
                    SikB = "16 byte uzunluğunda dünya genelinde benzersiz GUID değerleri saklamak için",
                    SikC = "8 byte uzunluğunda parasal işlemler için",
                    SikD = "2 GB'a kadar XML verileri saklamak için",
                    Secenekler = new[] { "A) 4 byte uzunluğunda otomatik artan tam sayılar için", "B) 16 byte uzunluğunda dünya genelinde benzersiz GUID değerleri saklamak için", "C) 8 byte uzunluğunda parasal işlemler için", "D) 2 GB'a kadar XML verileri saklamak için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (4 byte uzunluğunda otomatik artan tam sayılar için): Bu tanım int veri tipine aittir.", "Yanlış Seçenek Açıklaması (8 byte uzunluğunda parasal işlemler için): Bu tanım money veri tipine aittir.", "Yanlış Seçenek Açıklaması (2 GB'a kadar XML verileri saklamak için): Bu tanım xml veri tipine aittir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de bir hücrenin Value ve FormattedValue özellikleri arasındaki fark nedir?",
                    SikA = "Value ekranda görünen metni, FormattedValue ise arka plandaki gerçek veri tipini tutar.",
                    SikB = "Value hücrede saklanan gerçek nesneyi/değeri (ör. DateTime veya decimal), FormattedValue ise biçimlendirilip ekranda kullanıcıya gösterilen halini (string) tutar.",
                    SikC = "İkisi her zaman birebir aynı değeri döndürür.",
                    SikD = "FormattedValue yalnızca ReadOnly sütunlarda bulunur.",
                    Secenekler = new[] { "A) Value ekranda görünen metni, FormattedValue ise arka plandaki gerçek veri tipini tutar.", "B) Value hücrede saklanan gerçek nesneyi/değeri (ör. DateTime veya decimal), FormattedValue ise biçimlendirilip ekranda kullanıcıya gösterilen halini (string) tutar.", "C) İkisi her zaman birebir aynı değeri döndürür.", "D) FormattedValue yalnızca ReadOnly sütunlarda bulunur." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Value ekranda görünen metni, FormattedValue ise arka plandaki gerçek veri tipini tutar.): Özelliklerin görevleri tam tersi şekilde açıklanmıştır.", "Yanlış Seçenek Açıklaması (İkisi her zaman birebir aynı değeri döndürür.): Format, NullValue veya ComboBox DisplayMember kullanıldığında farklı değerler döner.", "Yanlış Seçenek Açıklaması (FormattedValue yalnızca ReadOnly sütunlarda bulunur.): Tüm hücre türlerinde mevcuttur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de CellClick yerine CellContentClick olayının tercih edilme sebebi nedir?",
                    SikA = "CellContentClick başlık satırına tıklandığında da çalışır.",
                    SikB = "Düğme, onay kutusu veya bağlantı sütunlarında kullanıcının hücrenin kenarındaki boşluğa değil, doğrudan içeriğin (düğmenin/kutunun) üzerine tıkladığından emin olmak için",
                    SikC = "CellClick olayı yalnızca çift tıklamada tetiklendiği için",
                    SikD = "CellContentClick olayında e.RowIndex parametresi bulunmadığı için",
                    Secenekler = new[] { "A) CellContentClick başlık satırına tıklandığında da çalışır.", "B) Düğme, onay kutusu veya bağlantı sütunlarında kullanıcının hücrenin kenarındaki boşluğa değil, doğrudan içeriğin (düğmenin/kutunun) üzerine tıkladığından emin olmak için", "C) CellClick olayı yalnızca çift tıklamada tetiklendiği için", "D) CellContentClick olayında e.RowIndex parametresi bulunmadığı için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellContentClick başlık satırına tıklandığında da çalışır.): Başlık satırında (RowIndex = -1) her ikisi için de indeks kontrolü gerekir.", "Yanlış Seçenek Açıklaması (CellClick olayı yalnızca çift tıklamada tetiklendiği için): CellClick tek tıklamada çalışır, çift tıklama olayı CellDoubleClick'tir.", "Yanlış Seçenek Açıklaması (CellContentClick olayında e.RowIndex parametresi bulunmadığı için): DataGridViewCellEventArgs içinde e.RowIndex ve e.ColumnIndex mevcuttur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de hücre olaylarının (CellClick, CellContentClick vb.) başında if (e.RowIndex < 0) return; kontrolü yapılmazsa kullanıcı sütun başlığına tıkladığında hangi hata oluşur?",
                    SikA = "NullReferenceException",
                    SikB = "InvalidCastException",
                    SikC = "ArgumentOutOfRangeException (Rows[-1] erişimi nedeniyle)",
                    SikD = "FormatException",
                    Secenekler = new[] { "A) NullReferenceException", "B) InvalidCastException", "C) ArgumentOutOfRangeException (Rows[-1] erişimi nedeniyle)", "D) FormatException" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (NullReferenceException): Hata nesne null olduğu için değil koleksiyon indeksinin -1 olmasından kaynaklanır.", "Yanlış Seçenek Açıklaması (InvalidCastException): Tür dönüşümü hatası değildir.", "Yanlış Seçenek Açıklaması (FormatException): Metin biçimlendirme hatası değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de bir onay kutusu (DataGridViewCheckBoxColumn) veya açılır liste (DataGridViewComboBoxColumn) işaretlendiği anda hücreden çıkılmadan CellValueChanged olayının hemen tetiklenmesi için hangi olayda CommitEdit çağrılmalıdır?",
                    SikA = "CellBeginEdit",
                    SikB = "CurrentCellDirtyStateChanged",
                    SikC = "SelectionChanged",
                    SikD = "CellFormatting",
                    Secenekler = new[] { "A) CellBeginEdit", "B) CurrentCellDirtyStateChanged", "C) SelectionChanged", "D) CellFormatting" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellBeginEdit): Düzenleme henüz başlarken çalışır, değişiklik işareti henüz oluşmamıştır.", "Yanlış Seçenek Açıklaması (SelectionChanged): Seçili hücre veya satır değiştiğinde tetiklenir.", "Yanlış Seçenek Açıklaması (CellFormatting): Hücre ekranda çizilirken görsel biçimlendirme için çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de DataGridViewComboBoxColumn kullanırken DisplayMember ve ValueMember özellikleri ne işe yarar?",
                    SikA = "DisplayMember veritabanına kaydedilecek ID'yi, ValueMember ekranda görünecek metni belirler.",
                    SikB = "DisplayMember açılır listede ve hücrede kullanıcıya görünen metni, ValueMember ise hücrenin arka planda tutacağı gerçek değeri (Value) belirler.",
                    SikC = "Her ikisi de sütunun genişliğini ayarlar.",
                    SikD = "DisplayMember sıralama yönünü, ValueMember filtreleme kuralını belirler.",
                    Secenekler = new[] { "A) DisplayMember veritabanına kaydedilecek ID'yi, ValueMember ekranda görünecek metni belirler.", "B) DisplayMember açılır listede ve hücrede kullanıcıya görünen metni, ValueMember ise hücrenin arka planda tutacağı gerçek değeri (Value) belirler.", "C) Her ikisi de sütunun genişliğini ayarlar.", "D) DisplayMember sıralama yönünü, ValueMember filtreleme kuralını belirler." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DisplayMember veritabanına kaydedilecek ID'yi, ValueMember ekranda görünecek metni belirler.): İki özelliğin işlevleri ters çevrilmiştir.", "Yanlış Seçenek Açıklaması (Her ikisi de sütunun genişliğini ayarlar.): Genişlik ayarı Width ve AutoSizeMode ile yapılır.", "Yanlış Seçenek Açıklaması (DisplayMember sıralama yönünü, ValueMember filtreleme kuralını belirler.): Veri bağlama alan adlarını tanımlar, sıralama veya filtreleme kuralı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de kullanıcının metin hücresine girdiği \"85\" değerini doğrudan (int)hucre.Value şeklinde dönüştürmeye çalışmak neden InvalidCastException hatası verir?",
                    SikA = "Hücre değeri null olduğu için",
                    SikB = "Kullanıcının hücreye klavyeden yazdığı değer arka planda string olarak saklandığı ve doğrudan unboxing yapılamadığı için (int.TryParse gerekir)",
                    SikC = "int veri tipi 85 değerini alamadığı için",
                    SikD = "Hücre ReadOnly olduğu için",
                    Secenekler = new[] { "A) Hücre değeri null olduğu için", "B) Kullanıcının hücreye klavyeden yazdığı değer arka planda string olarak saklandığı ve doğrudan unboxing yapılamadığı için (int.TryParse gerekir)", "C) int veri tipi 85 değerini alamadığı için", "D) Hücre ReadOnly olduğu için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hücre değeri null olduğu için): Değer null olsaydı NullReferenceException oluşurdu, burada değer string \"85\"tir.", "Yanlış Seçenek Açıklaması (int veri tipi 85 değerini alamadığı için): int veri tipi 85 değerini rahatlıkla tutabilir.", "Yanlış Seçenek Açıklaması (Hücre ReadOnly olduğu için): ReadOnly true olsaydı kullanıcı zaten hücreye \"85\" yazamazdı." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de hücreye girilen hatalı bir veriyi kullanıcıyı kilitlemeden hücre içinde kırmızı ünlem ikonu ve açıklama metniyle göstermek için hangi özellik kullanılır?",
                    SikA = "hucre.ToolTipText",
                    SikB = "hucre.ErrorText",
                    SikC = "hucre.WarningMessage",
                    SikD = "dgv.ShowCellErrors = false",
                    Secenekler = new[] { "A) hucre.ToolTipText", "B) hucre.ErrorText", "C) hucre.WarningMessage", "D) dgv.ShowCellErrors = false" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (hucre.ToolTipText): Sadece ipucu metni gösterir, kırmızı hata ünlemi simgesi çıkarmaz.", "Yanlış Seçenek Açıklaması (hucre.WarningMessage): DataGridViewCell sınıfında böyle bir özellik yoktur.", "Yanlış Seçenek Açıklaması (dgv.ShowCellErrors = false): Hata simgelerini göstermek yerine tamamen gizler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de SelectionMode = DataGridViewSelectionMode.CellSelect iken seçili satıra ulaşmak için dgv.SelectedRows[0] kullanılırsa ne olur?",
                    SikA = "Geçerli hücrenin bulunduğu satır döner.",
                    SikB = "İlk satır döner.",
                    SikC = "SelectedRows.Count 0 olacağı için ArgumentOutOfRangeException hatası oluşur (CurrentRow kullanılmalıdır).",
                    SikD = "null döner ve hata vermez.",
                    Secenekler = new[] { "A) Geçerli hücrenin bulunduğu satır döner.", "B) İlk satır döner.", "C) SelectedRows.Count 0 olacağı için ArgumentOutOfRangeException hatası oluşur (CurrentRow kullanılmalıdır).", "D) null döner ve hata vermez." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Geçerli hücrenin bulunduğu satır döner.): Bunu dgv.CurrentRow sağlar, SelectedRows yalnızca tam satır seçildiğinde dolar.", "Yanlış Seçenek Açıklaması (İlk satır döner.): SelectedRows boş olduğu için [0] indeksine erişilemez.", "Yanlış Seçenek Açıklaması (null döner ve hata vermez.): Koleksiyon indeksleyici sınır aşımında null döndürmez, istisna fırlatır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de çoklu seçili satırları silerken foreach (DataGridViewRow satir in dgv.SelectedRows) { dgv.Rows.Remove(satir); } kodu neden hata verir?",
                    SikA = "Rows.Remove metodu parametre olarak satır nesnesi almaz.",
                    SikB = "foreach ile üzerinde dönülen koleksiyonun eleman sayısı döngü sırasında değiştirilemeyeceği için koleksiyon bozulma hatası oluşur.",
                    SikC = "SelectedRows salt okunur değildir.",
                    SikD = "Sadece son satır silinir.",
                    Secenekler = new[] { "A) Rows.Remove metodu parametre olarak satır nesnesi almaz.", "B) foreach ile üzerinde dönülen koleksiyonun eleman sayısı döngü sırasında değiştirilemeyeceği için koleksiyon bozulma hatası oluşur.", "C) SelectedRows salt okunur değildir.", "D) Sadece son satır silinir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Rows.Remove metodu parametre olarak satır nesnesi almaz.): Rows.Remove(DataGridViewRow) geçerli bir aşırı yüklemedir.", "Yanlış Seçenek Açıklaması (SelectedRows salt okunur değildir.): Asıl sorun döngü devam ederken numaralandırılan koleksiyonun değişmesidir.", "Yanlış Seçenek Açıklaması (Sadece son satır silinir.): İlk silme adımından sonra enumerator InvalidOperationException fırlatır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de hücre görünümü (stil) katmanlarının öncelik sırası en güçlüden en zayıfa doğru hangisidir?",
                    SikA = "dgv.DefaultCellStyle > satir.DefaultCellStyle > hucre.Style",
                    SikB = "hucre.Style > satir.DefaultCellStyle > sutun.DefaultCellStyle > dgv.DefaultCellStyle",
                    SikC = "sutun.DefaultCellStyle > hucre.Style > satir.DefaultCellStyle",
                    SikD = "dgv.RowsDefaultCellStyle > hucre.Style > satir.DefaultCellStyle",
                    Secenekler = new[] { "A) dgv.DefaultCellStyle > satir.DefaultCellStyle > hucre.Style", "B) hucre.Style > satir.DefaultCellStyle > sutun.DefaultCellStyle > dgv.DefaultCellStyle", "C) sutun.DefaultCellStyle > hucre.Style > satir.DefaultCellStyle", "D) dgv.RowsDefaultCellStyle > hucre.Style > satir.DefaultCellStyle" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (dgv.DefaultCellStyle > satir.DefaultCellStyle > hucre.Style): Öncelik sırası genelden özele değil özelden (hücreden) genele (ızgaraya) doğrudur.", "Yanlış Seçenek Açıklaması (sutun.DefaultCellStyle > hucre.Style > satir.DefaultCellStyle): Hücreye özel verilen stil hem satır hem sütun stilini ezer.", "Yanlış Seçenek Açıklaması (dgv.RowsDefaultCellStyle > hucre.Style > satir.DefaultCellStyle): Izgara geneli satır stili tekil hücre stilinden daha zayıftır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de bir satıra daha önce verilmiş olan BackColor rengini iptal edip varsayılan alt katman rengine döndürmek için hangi değer atanır?",
                    SikA = "Color.Transparent",
                    SikB = "Color.White",
                    SikC = "Color.Empty",
                    SikD = "null",
                    Secenekler = new[] { "A) Color.Transparent", "B) Color.White", "C) Color.Empty", "D) null" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Color.Transparent): DataGridView hücre stilleri saydam renkleri doğrudan desteklemez.", "Yanlış Seçenek Açıklaması (Color.White): Rengi sıfırlamaz, üzerine sabit beyaz renk atar (alternatif satır rengini ezer).", "Yanlış Seçenek Açıklaması (null): System.Drawing.Color bir değer tipidir (struct), doğrudan null atanamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "Bağlı (DataSource atanmış) bir DataGridView’de tasarımcıda elle oluşturulan sütunlara ek olarak veri kaynağındaki tüm sütunların da otomatik eklenmesini önlemek için hangi özellik DataSource atamasından önce false yapılmalıdır?",
                    SikA = "AllowUserToAddRows",
                    SikB = "AutoGenerateColumns",
                    SikC = "EnableHeadersVisualStyles",
                    SikD = "AutoSizeColumnsMode",
                    Secenekler = new[] { "A) AllowUserToAddRows", "B) AutoGenerateColumns", "C) EnableHeadersVisualStyles", "D) AutoSizeColumnsMode" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AllowUserToAddRows): Kullanıcının en alttan yeni satır eklemesini kontrol eder.", "Yanlış Seçenek Açıklaması (EnableHeadersVisualStyles): Sütun başlıklarının Windows görsel temasını kullanıp kullanmayacağını belirler.", "Yanlış Seçenek Açıklaması (AutoSizeColumnsMode): Sütun genişliklerinin otomatik hesaplanma modudur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "Bir DataTable nesnesine bağlı BindingSource üzerinde bs.Filter = \"Konum = 'Lab-1'\" ifadesi yazıldığında ne gerçekleşir?",
                    SikA = "DataTable içindeki diğer kayıtlar bellekten kalıcı olarak silinir.",
                    SikB = "DataTable verisi bozulmaz; yalnızca DataGridView görünümünde Konum sütunu 'Lab-1' olan satırlar gösterilir.",
                    SikC = "Veritabanına otomatik DELETE sorgusu gönderilir.",
                    SikD = "DataGridView salt okunur hale gelir.",
                    Secenekler = new[] { "A) DataTable içindeki diğer kayıtlar bellekten kalıcı olarak silinir.", "B) DataTable verisi bozulmaz; yalnızca DataGridView görünümünde Konum sütunu 'Lab-1' olan satırlar gösterilir.", "C) Veritabanına otomatik DELETE sorgusu gönderilir.", "D) DataGridView salt okunur hale gelir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DataTable içindeki diğer kayıtlar bellekten kalıcı olarak silinir.): Filter yalnızca görünüm katmanını (DataView) süzer, veriyi silmez.", "Yanlış Seçenek Açıklaması (Veritabanına otomatik DELETE sorgusu gönderilir.): BindingSource istemci belleğinde çalışır, veritabanına sorgu göndermez.", "Yanlış Seçenek Açıklaması (DataGridView salt okunur hale gelir.): Filtreleme ReadOnly özelliğini değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataTable üzerinde tablo.Rows.Remove(satir) ile satir.Delete() arasındaki fark nedir?",
                    SikA = "İkisi de satırı bellekten anında yok eder.",
                    SikB = "Remove satırı tablodan hemen çıkarır; Delete ise satırı \"silinecek\" (Deleted) olarak işaretler ve AcceptChanges() çağrılana kadar tabloda tutar.",
                    SikC = "Delete sadece birincil anahtarı olmayan tablolarda çalışır.",
                    SikD = "Remove veritabanından doğrudan silme yapar.",
                    Secenekler = new[] { "A) İkisi de satırı bellekten anında yok eder.", "B) Remove satırı tablodan hemen çıkarır; Delete ise satırı \"silinecek\" (Deleted) olarak işaretler ve AcceptChanges() çağrılana kadar tabloda tutar.", "C) Delete sadece birincil anahtarı olmayan tablolarda çalışır.", "D) Remove veritabanından doğrudan silme yapar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İkisi de satırı bellekten anında yok eder.): Delete() metodu RowState durumunu Deleted yaparak kaydı korur.", "Yanlış Seçenek Açıklaması (Delete sadece birincil anahtarı olmayan tablolarda çalışır.): Delete() PrimaryKey şartı aramaz.", "Yanlış Seçenek Açıklaması (Remove veritabanından doğrudan silme yapar.): Her iki metot da yalnızca bellek içi DataTable üzerinde çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataTable nesnesinde birincil anahtar (PrimaryKey) tanımlandıktan sonra belirli bir anahtar değere sahip satırı en hızlı şekilde bulmak için hangi metot kullanılır?",
                    SikA = "tablo.Rows.Search()",
                    SikB = "tablo.Rows.Find()",
                    SikC = "tablo.Select()",
                    SikD = "tablo.Columns.IndexOf()",
                    Secenekler = new[] { "A) tablo.Rows.Search()", "B) tablo.Rows.Find()", "C) tablo.Select()", "D) tablo.Columns.IndexOf()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (tablo.Rows.Search()): DataRowCollection sınıfında Search adında bir metot yoktur.", "Yanlış Seçenek Açıklaması (tablo.Select()): PrimaryKey indeksini doğrudan kullanmak yerine filtre ifadesi ayrıştırıp dizi döndürür.", "Yanlış Seçenek Açıklaması (tablo.Columns.IndexOf()): Satır aramaz, sütunun indeks numarasını verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de satır eklerken dgv.Rows.Add(\"PC-001\", \"Dell\") şeklinde sabit sıra kullanıldığında, sütunların sırası değiştirilirse veya araya gizli sütun eklenirse ne olur?",
                    SikA = "DataGridView sütun adlarına göre otomatik eşleştirme yapar.",
                    SikB = "Değerler Columns koleksiyonundaki sıraya göre yerleştirildiği için veriler yanlış sütunlara kayar.",
                    SikC = "Derleme zamanı hatası oluşur.",
                    SikD = "Gizli sütunlar otomatik olarak atlanır.",
                    Secenekler = new[] { "A) DataGridView sütun adlarına göre otomatik eşleştirme yapar.", "B) Değerler Columns koleksiyonundaki sıraya göre yerleştirildiği için veriler yanlış sütunlara kayar.", "C) Derleme zamanı hatası oluşur.", "D) Gizli sütunlar otomatik olarak atlanır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DataGridView sütun adlarına göre otomatik eşleştirme yapar.): Parametre dizisi indeks sırasına göre atanır.", "Yanlış Seçenek Açıklaması (Derleme zamanı hatası oluşur.): Rows.Add(params object[]) tüm nesneleri kabul ettiği için derleme hatası vermez.", "Yanlış Seçenek Açıklaması (Gizli sütunlar otomatik olarak atlanır.): Visible = false olsa bile sütun koleksiyonda yer alır ve değer o hücreye yazılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de ColumnHeadersDefaultCellStyle.BackColor özelliğine atanan arka plan renginin ekranda görünmesi için hangi özelliğin false yapılması gerekir?",
                    SikA = "EnableHeadersVisualStyles",
                    SikB = "RowHeadersVisible",
                    SikC = "AllowUserToResizeColumns",
                    SikD = "ShowCellErrors",
                    Secenekler = new[] { "A) EnableHeadersVisualStyles", "B) RowHeadersVisible", "C) AllowUserToResizeColumns", "D) ShowCellErrors" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (RowHeadersVisible): Sol taraftaki satır başlığı alanını gösterip gizler.", "Yanlış Seçenek Açıklaması (AllowUserToResizeColumns): Kullanıcının sütun genişliğini sürükleyerek değiştirmesini kontrol eder.", "Yanlış Seçenek Açıklaması (ShowCellErrors): Hücre hata simgelerinin görünürlüğünü belirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de yatay kaydırma çubuğu sağa kaydırıldığında belirli bir sütunun (örneğin Seri No) ekranda sabit kalması için sütunun hangi özelliği true yapılır?",
                    SikA = "Locked",
                    SikB = "Pinned",
                    SikC = "Frozen",
                    SikD = "ReadOnly",
                    Secenekler = new[] { "A) Locked", "B) Pinned", "C) Frozen", "D) ReadOnly" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Locked): DataGridViewColumn sınıfında böyle bir kaydırma kilidi özelliği yoktur.", "Yanlış Seçenek Açıklaması (Pinned): WinForms DataGridView sütunlarında bu isimde bir özellik bulunmaz.", "Yanlış Seçenek Açıklaması (ReadOnly): Sütunu ekranda dondurmaz, yalnızca hücre düzenlemesini kapatır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "dbFilmArsivi veritabanında tblFilmler ile tblOyuncular arasında çoka- çok (N-M) ilişki kurmak için hangi ara (köprü) tablo oluşturulmuştur?",
                    SikA = "tblYonetmenler",
                    SikB = "tblTurler",
                    SikC = "tblFilmOyuncular",
                    SikD = "tblKategoriler",
                    Secenekler = new[] { "A) tblYonetmenler", "B) tblTurler", "C) tblFilmOyuncular", "D) tblKategoriler" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (tblYonetmenler): Yönetmen bilgilerini tutan ana tablodur.", "Yanlış Seçenek Açıklaması (tblTurler): Film türlerini tutan referans tablosudur.", "Yanlış Seçenek Açıklaması (tblKategoriler): Kategori bilgilerini tutar, film-oyuncu ilişkisini kurmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELECT o.Ad, d.DersAdi FROM Ogrenciler o FULL OUTER JOIN Kayitlar k ON o.OgrenciID = k.OgrenciID FULL OUTER JOIN Dersler d ON k.DersID = d.DersID sorgusu hangi kayıtları listeler?",
                    SikA = "Sadece en az bir ders alan öğrencileri",
                    SikB = "Sadece öğrencisi olan dersleri",
                    SikC = "Hem hiç ders almayan öğrencileri hem de hiç alınmayan dersleri, eşleşenlerle birlikte (eşleşmeyen yerleri NULL doldurarak) getirir.",
                    SikD = "Öğrenci ve derslerin tüm olası ikili kombinasyonlarını getirir.",
                    Secenekler = new[] { "A) Sadece en az bir ders alan öğrencileri", "B) Sadece öğrencisi olan dersleri", "C) Hem hiç ders almayan öğrencileri hem de hiç alınmayan dersleri, eşleşenlerle birlikte (eşleşmeyen yerleri NULL doldurarak) getirir.", "D) Öğrenci ve derslerin tüm olası ikili kombinasyonlarını getirir." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece en az bir ders alan öğrencileri): Bu sonuç INNER JOIN ile elde edilir.", "Yanlış Seçenek Açıklaması (Sadece öğrencisi olan dersleri): Boş dersler FULL OUTER JOIN sayesinde NULL öğrenci adıyla listeye dahil edilir.", "Yanlış Seçenek Açıklaması (Öğrenci ve derslerin tüm olası ikili kombinasyonlarını getirir.): Tüm kombinasyonları üreten işlem CROSS JOIN'dir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SQL Server’da geniş bir veri tipinden dar bir veri tipine dönüşüm yapılırken (örneğin ALTER TABLE ... ALTER COLUMN Kolon INT ile NVARCHAR(100) olan bir sütunu INT yapmaya çalışırken) içeride metinsel veriler varsa ne olur?",
                    SikA = "Metinler otomatik olarak 0'a dönüştürülür.",
                    SikB = "Tür dönüşüm hatası oluşur ve işlem başarısız olur / veri kaybı riski doğar.",
                    SikC = "Sütun otomatik olarak silinir.",
                    SikD = "SQL Server sütunu VARCHAR olarak bırakır.",
                    Secenekler = new[] { "A) Metinler otomatik olarak 0'a dönüştürülür.", "B) Tür dönüşüm hatası oluşur ve işlem başarısız olur / veri kaybı riski doğar.", "C) Sütun otomatik olarak silinir.", "D) SQL Server sütunu VARCHAR olarak bırakır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Metinler otomatik olarak 0'a dönüştürülür.): SQL Server sayıya çevrilemeyen metinleri sessizce 0 yapmaz.", "Yanlış Seçenek Açıklaması (Sütun otomatik olarak silinir.): Başarısız ALTER COLUMN işlemi sütunu silmez, işlemi geri alır.", "Yanlış Seçenek Açıklaması (SQL Server sütunu VARCHAR olarak bırakır.): Komut hata mesajıyla reddedilir, tip değiştirilmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "UNION operatörü ile iki SELECT sorgusu birleştirilirken uyulması gereken temel kural nedir?",
                    SikA = "İki tablonun adları aynı olmalıdır.",
                    SikB = "Her iki SELECT sorgusundaki sütun sayıları eşit olmalı ve karşılık gelen sütunların veri tipleri birbirleriyle uyumlu olmalıdır.",
                    SikC = "İki tabloda da mutlaka Primary Key bulunmalıdır.",
                    SikD = "Sadece aynı tablodan çekilen veriler birleştirilebilir.",
                    Secenekler = new[] { "A) İki tablonun adları aynı olmalıdır.", "B) Her iki SELECT sorgusundaki sütun sayıları eşit olmalı ve karşılık gelen sütunların veri tipleri birbirleriyle uyumlu olmalıdır.", "C) İki tabloda da mutlaka Primary Key bulunmalıdır.", "D) Sadece aynı tablodan çekilen veriler birleştirilebilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İki tablonun adları aynı olmalıdır.): Farklı isimdeki tablolardan çekilen sonuçlar UNION ile birleştirilebilir.", "Yanlış Seçenek Açıklaması (İki tabloda da mutlaka Primary Key bulunmalıdır.): UNION küme operatörüdür, Primary Key zorunluluğu aramaz.", "Yanlış Seçenek Açıklaması (Sadece aynı tablodan çekilen veriler birleştirilebilir.): Farklı tablolar veya görünümlerden gelen sonuçlar birleştirilebilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELECT Ad FROM Sehitler WHERE MONTH(SehadetTarihi) = 6 AND YEAR(SehadetTarihi) = 1915 sorgusu neyi listeler?",
                    SikA = "1915 yılındaki tüm şehitleri",
                    SikB = "Herhangi bir yılın Haziran ayında şehit olanları",
                    SikC = "1915 yılının Haziran ayında şehit olanların adlarını",
                    SikD = "6 Haziran 1915 tarihinde şehit olanları",
                    Secenekler = new[] { "A) 1915 yılındaki tüm şehitleri", "B) Herhangi bir yılın Haziran ayında şehit olanları", "C) 1915 yılının Haziran ayında şehit olanların adlarını", "D) 6 Haziran 1915 tarihinde şehit olanları" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (1915 yılındaki tüm şehitleri): MONTH(SehadetTarihi) = 6 koşulu yalnızca 6. ayı (Haziran) filtreler.", "Yanlış Seçenek Açıklaması (Herhangi bir yılın Haziran ayında şehit olanları): YEAR(SehadetTarihi) = 1915 koşulu yılı 1915 ile sınırlar.", "Yanlış Seçenek Açıklaması (6 Haziran 1915 tarihinde şehit olanları): Sorguda DAY(SehadetTarihi) = 6 koşulu bulunmamaktadır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de bir hücrenin NullValue stiline \"-\" atandığında, hücre değeri null ise hucre.Value ve hucre.FormattedValue değerleri sırasıyla ne olur?",
                    SikA = "\"-\" ve \"-\"",
                    SikB = "null ve \"-\"",
                    SikC = "null ve null",
                    SikD = "\"\" ve \"-\"",
                    Secenekler = new[] { "A) \"-\" ve \"-\"", "B) null ve \"-\"", "C) null ve null", "D) \"\" ve \"-\"" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (\"-\" ve \"-\"): NullValue hücrenin arka plandaki gerçek Value değerini değiştirmez, yalnızca gösterimi biçimlendirir.", "Yanlış Seçenek Açıklaması (null ve null): FormattedValue özelliği NullValue ayarından dolayı \"-\" döndürür.", "Yanlış Seçenek Açıklaması (\"\" ve \"-\"): Hücrenin gerçek değeri boş string değil null olarak kalır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de DataError olayı hangi durumda tetiklenir?",
                    SikA = "Kullanıcı boş bir hücreye çift tıkladığında",
                    SikB = "Açılır liste (ComboBoxColumn) hücresine listede olmayan bir değer atandığında veya ValueType ile uyuşmayan bir veri girilip çevrilemediğinde",
                    SikC = "Rows.Clear() metodu çağrıldığında",
                    SikD = "Hücrenin arka plan rengi değiştirildiğinde",
                    Secenekler = new[] { "A) Kullanıcı boş bir hücreye çift tıkladığında", "B) Açılır liste (ComboBoxColumn) hücresine listede olmayan bir değer atandığında veya ValueType ile uyuşmayan bir veri girilip çevrilemediğinde", "C) Rows.Clear() metodu çağrıldığında", "D) Hücrenin arka plan rengi değiştirildiğinde" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcı boş bir hücreye çift tıkladığında): Bu işlem CellDoubleClick ve CellBeginEdit olaylarını tetikler, hata üretmez.", "Yanlış Seçenek Açıklaması (Rows.Clear() metodu çağrıldığında): Satırların temizlenmesi veri dönüştürme hatası oluşturmaz.", "Yanlış Seçenek Açıklaması (Hücrenin arka plan rengi değiştirildiğinde): Stil değişiklikleri DataError olayını tetiklemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de DataError olayı içinde MessageBox.Show(...) kullanmak neden sakıncalıdır?",
                    SikA = "DataError içinde MessageBox derleme hatası verir.",
                    SikB = "Hücre her yeniden çizildiğinde gösterim hatası tekrarlandığı için kullanıcı mesaj kutusunu kapattıkça pencere sonsuz döngü gibi tekrar tekrar açılır.",
                    SikC = "DataError olayı yalnızca form kapanırken çalışır.",
                    SikD = "e.ThrowException özelliğini sıfırlar.",
                    Secenekler = new[] { "A) DataError içinde MessageBox derleme hatası verir.", "B) Hücre her yeniden çizildiğinde gösterim hatası tekrarlandığı için kullanıcı mesaj kutusunu kapattıkça pencere sonsuz döngü gibi tekrar tekrar açılır.", "C) DataError olayı yalnızca form kapanırken çalışır.", "D) e.ThrowException özelliğini sıfırlar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DataError içinde MessageBox derleme hatası verir.): Kod derlenir ancak çalışma zamanında arayüzü kilitler.", "Yanlış Seçenek Açıklaması (DataError olayı yalnızca form kapanırken çalışır.): Veri dönüştürme veya çizim hatası oluşan her anda tetiklenir.", "Yanlış Seçenek Açıklaması (e.ThrowException özelliğini sıfırlar.): Varsayılan olarak e.ThrowException zaten false'tur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "Bağsız (unbound) bir DataGridView’de tarih bilgisini DateTime nesnesi yerine \"05.10.2026\" şeklinde string olarak saklarsak sütun başlığına tıklandığında nasıl bir sıralama yapılır?",
                    SikA = "Kronolojik (tarih sırasına göre)",
                    SikB = "Alfabetik (metin sırasına göre; örneğin \"01.11.2026\", \"05.10.2026\"'dan önce gelir)",
                    SikC = "Sayısal büyüklüğe göre",
                    SikD = "Eklenme sırasına göre",
                    Secenekler = new[] { "A) Kronolojik (tarih sırasına göre)", "B) Alfabetik (metin sırasına göre; örneğin \"01.11.2026\", \"05.10.2026\"'dan önce gelir)", "C) Sayısal büyüklüğe göre", "D) Eklenme sırasına göre" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kronolojik (tarih sırasına göre)): Kronolojik sıralama için hücre değerlerinin gerçek DateTime nesnesi olması gerekir.", "Yanlış Seçenek Açıklaması (Sayısal büyüklüğe göre): Noktalı tarih metni sayı değil string olarak karşılaştırılır.", "Yanlış Seçenek Açıklaması (Eklenme sırasına göre): Sütun başlığına tıklandığında ızgara alfabetik sıralama uygular." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de ClipboardCopyMode özelliğinin varsayılan değeri olan EnableWithAutoHeaderText ne yapar?",
                    SikA = "Kopyalamayı tamamen devre dışı bırakır.",
                    SikB = "Seçim tam satırlardan oluşuyorsa sütun başlıklarını da panoya dahil eder; sadece hücreler seçiliyse başlıksız kopyalar.",
                    SikC = "Her durumda sütun başlıklarını kopyalar.",
                    SikD = "Sadece görünmeyen (gizli) sütunları kopyalar.",
                    Secenekler = new[] { "A) Kopyalamayı tamamen devre dışı bırakır.", "B) Seçim tam satırlardan oluşuyorsa sütun başlıklarını da panoya dahil eder; sadece hücreler seçiliyse başlıksız kopyalar.", "C) Her durumda sütun başlıklarını kopyalar.", "D) Sadece görünmeyen (gizli) sütunları kopyalar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kopyalamayı tamamen devre dışı bırakır.): Kopyalamayı kapatan değer Disable'dır.", "Yanlış Seçenek Açıklaması (Her durumda sütun başlıklarını kopyalar.): Her durumda başlık ekleyen mod EnableAlwaysIncludeHeaderText'tir.", "Yanlış Seçenek Açıklaması (Sadece görünmeyen (gizli) sütunları kopyalar.): Gizli sütunlar panoya kopyalanmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "CREATE TABLE komutunda bir sütuna DEFAULT 0 kısıtlaması eklenmesinin işlevi nedir?",
                    SikA = "Sütuna 0 girilmesini yasaklar.",
                    SikB = "INSERT sırasında bu sütuna herhangi bir değer belirtilmezse otomatik olarak 0 değerinin atanmasını sağlar.",
                    SikC = "Sütundaki tüm NULL değerleri siler.",
                    SikD = "Sütunu birincil anahtar yapar.",
                    Secenekler = new[] { "A) Sütuna 0 girilmesini yasaklar.", "B) INSERT sırasında bu sütuna herhangi bir değer belirtilmezse otomatik olarak 0 değerinin atanmasını sağlar.", "C) Sütundaki tüm NULL değerleri siler.", "D) Sütunu birincil anahtar yapar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sütuna 0 girilmesini yasaklar.): Değer kısıtlaması CHECK ile yapılır, DEFAULT varsayılan değer atar.", "Yanlış Seçenek Açıklaması (Sütundaki tüm NULL değerleri siler.): Mevcut kayıtları silmez, yeni eklenen kayıtlarda değer verilmezse 0 yazar.", "Yanlış Seçenek Açıklaması (Sütunu birincil anahtar yapar.): Birincil anahtar PRIMARY KEY ile tanımlanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "SELECT * FROM tblNotlar WHERE ders = (SELECT dersId FROM tblDersler WHERE dersAd = 'Matematik') sorgusunun INNER JOIN ile yazılmış eşdeğeri aşağıdakilerden hangisidir?",
                    SikA = "SELECT tblNotlar.* FROM tblNotlar INNER JOIN tblDersler ON tblNotlar.ders = tblDersler.dersId WHERE tblDersler.dersAd = 'Matematik'",
                    SikB = "SELECT * FROM tblNotlar INNER JOIN tblDersler ON tblNotlar.notId = tblDersler.dersId",
                    SikC = "SELECT * FROM tblDersler LEFT JOIN tblNotlar ON tblDersler.dersAd = 'Matematik'",
                    SikD = "SELECT * FROM tblNotlar CROSS JOIN tblDersler WHERE dersAd = 'Matematik'",
                    Secenekler = new[] { "A) SELECT tblNotlar.* FROM tblNotlar INNER JOIN tblDersler ON tblNotlar.ders = tblDersler.dersId WHERE tblDersler.dersAd = 'Matematik'", "B) SELECT * FROM tblNotlar INNER JOIN tblDersler ON tblNotlar.notId = tblDersler.dersId", "C) SELECT * FROM tblDersler LEFT JOIN tblNotlar ON tblDersler.dersAd = 'Matematik'", "D) SELECT * FROM tblNotlar CROSS JOIN tblDersler WHERE dersAd = 'Matematik'" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SELECT * FROM tblNotlar INNER JOIN tblDersler ON tblNotlar.notId = tblDersler.dersId): Yanlış anahtar sütunları (notId ile dersId) eşleştirilmiştir ve ders adı filtresi eksiktir.", "Yanlış Seçenek Açıklaması (SELECT * FROM tblDersler LEFT JOIN tblNotlar ON tblDersler.dersAd = 'Matematik'): İlişki sütunları eşleştirilmemiştir ve notu olmayan dersler de gelir.", "Yanlış Seçenek Açıklaması (SELECT * FROM tblNotlar CROSS JOIN tblDersler WHERE dersAd = 'Matematik'): Tablolar yabancı anahtar üzerinden eşleştirilmediği için tüm notlar Matematik dersiyle çarpılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView’de EditMode özelliği EditOnEnter olarak ayarlanırsa kullanıcı deneyimi nasıl değişir?",
                    SikA = "Kullanıcı yalnızca F2 tuşuna bastığında hücreyi düzenleyebilir.",
                    SikB = "Hücreye tıklandığı veya ok tuşlarıyla girildiği anda (tek tıkla) düzenleme modu otomatik başlar.",
                    SikC = "Düzenleme sadece kodla BeginEdit() çağrıldığında başlar.",
                    SikD = "Hücreler salt okunur hale gelir.",
                    Secenekler = new[] { "A) Kullanıcı yalnızca F2 tuşuna bastığında hücreyi düzenleyebilir.", "B) Hücreye tıklandığı veya ok tuşlarıyla girildiği anda (tek tıkla) düzenleme modu otomatik başlar.", "C) Düzenleme sadece kodla BeginEdit() çağrıldığında başlar.", "D) Hücreler salt okunur hale gelir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcı yalnızca F2 tuşuna bastığında hücreyi düzenleyebilir.): Bu davranış EditOnF2 değerine aittir.", "Yanlış Seçenek Açıklaması (Düzenleme sadece kodla BeginEdit() çağrıldığında başlar.): Bu davranış EditProgrammatically değerine aittir.", "Yanlış Seçenek Açıklaması (Hücreler salt okunur hale gelir.): EditOnEnter düzenlemeyi kapatmaz, aksine tek tıkla doğrudan açar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Orta",
                    SoruMetni = "DataTable nesnesinin içeriğini basit kalıcılık sağlamak amacıyla bir XML dosyasına kaydetmek için kullanılan metot ve ön şartı nedir?",
                    SikA = "tablo.SaveXml(yol) — Tabloda en az 10 satır olmalıdır.",
                    SikB = "tablo.WriteXml(yol) — DataTable oluşturulurken mutlaka bir tablo adı (new DataTable(\"Ad\")) verilmiş olmalıdır.",
                    SikC = "tablo.ExportXml(yol) — Primary Key tanımlı olmalıdır.",
                    SikD = "bs.WriteXml(yol) — BindingSource filtreli olmalıdır.",
                    Secenekler = new[] { "A) tablo.SaveXml(yol) — Tabloda en az 10 satır olmalıdır.", "B) tablo.WriteXml(yol) — DataTable oluşturulurken mutlaka bir tablo adı (new DataTable(\"Ad\")) verilmiş olmalıdır.", "C) tablo.ExportXml(yol) — Primary Key tanımlı olmalıdır.", "D) bs.WriteXml(yol) — BindingSource filtreli olmalıdır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (tablo.SaveXml(yol) — Tabloda en az 10 satır olmalıdır.): DataTable sınıfında SaveXml adında bir metot yoktur.", "Yanlış Seçenek Açıklaması (tablo.ExportXml(yol) — Primary Key tanımlı olmalıdır.): DataTable sınıfında ExportXml adında bir metot yoktur.", "Yanlış Seçenek Açıklaması (bs.WriteXml(yol) — BindingSource filtreli olmalıdır.): WriteXml metodu BindingSource'ta değil DataTable/DataSet sınıfındadır." }
                }
            };
        }
    }
}



namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class VeriTabaniZorSorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "LEFT JOIN ile iki tablo birleştirilirken sağ tablonun bir sütununa ait filtre koşulu ON yan tümcesi yerine WHERE yan tümcesine yazılırsa (örneğin FROM Ogrenciler O LEFT JOIN Bolumler B ON O.BolumID = B.BolumID WHERE B.BolumAdi = 'Bilgisayar') sorgunun davranışı nasıl değişir?",
                    SikA = "Hiçbir değişiklik olmaz, aynı sonuç döner.",
                    SikB = "WHERE filtresi JOIN işleminden sonra çalıştığı ve sağ tabloda eşleşmeyen NULL satırları elediği için sorgu fiilen bir INNER JOIN gibi davranır.",
                    SikC = "Sol tablodaki tüm kayıtlar korunur, sadece sağ tablodaki eşleşenlerin adı gizlenir.",
                    SikD = "SQL Server sözdizimi hatası verir.",
                    Secenekler = new[] { "A) Hiçbir değişiklik olmaz, aynı sonuç döner.", "B) WHERE filtresi JOIN işleminden sonra çalıştığı ve sağ tabloda eşleşmeyen NULL satırları elediği için sorgu fiilen bir INNER JOIN gibi davranır.", "C) Sol tablodaki tüm kayıtlar korunur, sadece sağ tablodaki eşleşenlerin adı gizlenir.", "D) SQL Server sözdizimi hatası verir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hiçbir değişiklik olmaz, aynı sonuç döner.): WHERE koşulu sağ tablodaki NULL satırları elediği için sonuç kümesi daralır ve LEFT JOIN özelliği kaybolur.", "Yanlış Seçenek Açıklaması (Sol tablodaki tüm kayıtlar korunur, sadece sağ tablodaki eşleşenlerin adı gizlenir.): Sağ tablodaki eşleşmeyen satırlar gizlenmez, tamamen sonuç kümesinden çıkarılır.", "Yanlış Seçenek Açıklaması (SQL Server sözdizimi hatası verir.): Sorgu sözdizimi açısından geçerlidir, hata vermez ancak mantıksal olarak INNER JOIN'e dönüşür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "İlişkili alt sorgu (Correlated Subquery) nasıl çalışır? Örnek: SELECT KitapAdi FROM tblKitaplar K1 WHERE YayimYili > (SELECT AVG(YayimYili) FROM tblKitaplar K2 WHERE K2.KategoriID = K1.KategoriID)",
                    SikA = "İç sorgu yalnızca bir kez çalışır ve tüm kitapların genel ortalamasını bulur.",
                    SikB = "İç sorgu, dış sorgunun değerlendirdiği her bir satır için dış sorgudaki K1.KategoriID değerini kullanarak tekrar tekrar çalışır ve her kitabın kendi kategorisindeki ortalamayla kıyaslanmasını sağlar.",
                    SikC = "K1 ve K2 aynı tablo olduğu için sonsuz döngüye girer.",
                    SikD = "Yalnızca GROUP BY ile birlikte kullanıldığında çalışır.",
                    Secenekler = new[] { "A) İç sorgu yalnızca bir kez çalışır ve tüm kitapların genel ortalamasını bulur.", "B) İç sorgu, dış sorgunun değerlendirdiği her bir satır için dış sorgudaki K1.KategoriID değerini kullanarak tekrar tekrar çalışır ve her kitabın kendi kategorisindeki ortalamayla kıyaslanmasını sağlar.", "C) K1 ve K2 aynı tablo olduğu için sonsuz döngüye girer.", "D) Yalnızca GROUP BY ile birlikte kullanıldığında çalışır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İç sorgu yalnızca bir kez çalışır ve tüm kitapların genel ortalamasını bulur.): Bu davranış ilişkisiz (non-correlated) alt sorgulara aittir; burada iç sorgu K1.KategoriID'ye bağlıdır.", "Yanlış Seçenek Açıklaması (K1 ve K2 aynı tablo olduğu için sonsuz döngüye girer.): Tablo takma adları (K1, K2) ayrıldığı için sonsuz döngü oluşmaz.", "Yanlış Seçenek Açıklaması (Yalnızca GROUP BY ile birlikte kullanıldığında çalışır.): WHERE veya SELECT içinde de ilişkili alt sorgu kullanılabilir, GROUP BY zorunlu değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "\"Yazdığı tüm kitaplar 2010 yılından sonra yayımlanmış yazarları listeleyiniz\" (hiç kitabı olmayan yazarlar hariç) sorusunu doğru çözen SQL mantığı hangisidir?",
                    SikA = "WHERE YayimYili > 2010 koşuluyla INNER JOIN yapmak (2010 öncesi kitabı olsa bile 2010 sonrası 1 kitabı olanı da getirir, yanlıştır).",
                    SikB = "Yazar bazında gruplayıp HAVING MIN(YayimYili) > 2010 koşulunu kullanmak (veya 2010 ve öncesi kitabı olmayanları NOT EXISTS ile filtrelemek).",
                    SikC = "WHERE YayimYili >= 2010 ile LEFT JOIN yapmak.",
                    SikD = "SELECT DISTINCT YazarAdi ... WHERE YayimYili > 2010 kullanmak.",
                    Secenekler = new[] { "A) WHERE YayimYili > 2010 koşuluyla INNER JOIN yapmak (2010 öncesi kitabı olsa bile 2010 sonrası 1 kitabı olanı da getirir, yanlıştır).", "B) Yazar bazında gruplayıp HAVING MIN(YayimYili) > 2010 koşulunu kullanmak (veya 2010 ve öncesi kitabı olmayanları NOT EXISTS ile filtrelemek).", "C) WHERE YayimYili >= 2010 ile LEFT JOIN yapmak.", "D) SELECT DISTINCT YazarAdi ... WHERE YayimYili > 2010 kullanmak." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (WHERE YayimYili > 2010 koşuluyla INNER JOIN yapmak (2010 öncesi kitabı olsa bile 2010 sonrası 1 kitabı olanı da getirir, yanlıştır).): WHERE YayimYili > 2010 satır bazlı filtreleme yaptığı için 2010 öncesi kitabı olan yazarları eleyemez.", "Yanlış Seçenek Açıklaması (WHERE YayimYili >= 2010 ile LEFT JOIN yapmak.): LEFT JOIN ve satır bazlı tarih filtresi tüm kitapların 2010 sonrası olma şartını sağlamaz.", "Yanlış Seçenek Açıklaması (SELECT DISTINCT YazarAdi ... WHERE YayimYili > 2010 kullanmak.): En az bir kitabı 2010 sonrası olan yazarları da getirir, tüm kitapları koşulunu denetlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "\"Aynı anda birden fazla dersi 90 üzeri ortalamayla geçen öğrencilerin ad ve soyadını listeleyiniz\" sorgusunda doğru gruplama ve filtreleme sıralaması nasıl olmalıdır?",
                    SikA = "GROUP BY ogrAd, ogrSoyad -> HAVING ortalama > 90 AND COUNT(*) > 1",
                    SikB = "WHERE ortalama > 90 -> GROUP BY ogrId, ogrAd, ogrSoyad -> HAVING COUNT(ders) > 1",
                    SikC = "HAVING ortalama > 90 -> WHERE COUNT(*) > 1 -> GROUP BY ogrId",
                    SikD = "WHERE COUNT(ders) > 1 -> GROUP BY ogrAd -> HAVING AVG(ortalama) > 90",
                    Secenekler = new[] { "A) GROUP BY ogrAd, ogrSoyad -> HAVING ortalama > 90 AND COUNT(*) > 1", "B) WHERE ortalama > 90 -> GROUP BY ogrId, ogrAd, ogrSoyad -> HAVING COUNT(ders) > 1", "C) HAVING ortalama > 90 -> WHERE COUNT(*) > 1 -> GROUP BY ogrId", "D) WHERE COUNT(ders) > 1 -> GROUP BY ogrAd -> HAVING AVG(ortalama) > 90" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (GROUP BY ogrAd, ogrSoyad -> HAVING ortalama > 90 AND COUNT(*) > 1): Sadece ada ve soyada göre gruplama adaş öğrencileri birleştirir ve HAVING içinde tekil sütun kontrolü yapılamaz.", "Yanlış Seçenek Açıklaması (HAVING ortalama > 90 -> WHERE COUNT(*) > 1 -> GROUP BY ogrId): WHERE ve HAVING yerleri ters yazılmıştır; SQL yürütme sırasına aykırıdır.", "Yanlış Seçenek Açıklaması (WHERE COUNT(ders) > 1 -> GROUP BY ogrAd -> HAVING AVG(ortalama) > 90): AVG(ortalama) > 90 tüm derslerin ortalamasını alır, her dersin ayrı ayrı 90 üstü olmasını denetlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT YazarAdi FROM tblYazarlar Y WHERE NOT EXISTS (SELECT 1 FROM tblKitaplar K WHERE K.YazarID = Y.YazarID AND K.KategoriID = (SELECT KategoriID FROM tblKategoriler WHERE KategoriAdi = 'Polisiye')) sorgusu ne döndürür?",
                    SikA = "Sadece Polisiye türünde kitabı olan yazarları",
                    SikB = "Hiç kitabı olmayan ve sadece Polisiye yazan yazarları",
                    SikC = "Polisiye kategorisinde hiç kitabı bulunmayan tüm yazarları (diğer türlerde kitabı olanlar ve hiç kitabı olmayanlar dahil)",
                    SikD = "En az iki kategoride kitabı olan yazarları",
                    Secenekler = new[] { "A) Sadece Polisiye türünde kitabı olan yazarları", "B) Hiç kitabı olmayan ve sadece Polisiye yazan yazarları", "C) Polisiye kategorisinde hiç kitabı bulunmayan tüm yazarları (diğer türlerde kitabı olanlar ve hiç kitabı olmayanlar dahil)", "D) En az iki kategoride kitabı olan yazarları" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece Polisiye türünde kitabı olan yazarları): NOT EXISTS olduğu için Polisiye kitabı olanlar sonuçtan çıkarılır.", "Yanlış Seçenek Açıklaması (Hiç kitabı olmayan ve sadece Polisiye yazan yazarları): Sadece Polisiye yazanlar değil, Polisiye dışındaki türlerde yazanlar da listeye dahildir.", "Yanlış Seçenek Açıklaması (En az iki kategoride kitabı olan yazarları): Kategori sayısı değil, Polisiye kategorisinde kaydının bulunmaması şartı aranmaktadır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "\"Birden fazla kitabı aynı kategoride bulunan yazarları listeleyiniz\" problemini çözmek için GROUP BY hangi sütunlara uygulanmalıdır?",
                    SikA = "Sadece YazarID",
                    SikB = "Sadece KategoriID",
                    SikC = "Hem YazarID (ve YazarAdi) hem de KategoriID birlikte gruplanıp HAVING COUNT(KitapID) > 1 yazılmalıdır.",
                    SikD = "KitapID ve YayimYili",
                    Secenekler = new[] { "A) Sadece YazarID", "B) Sadece KategoriID", "C) Hem YazarID (ve YazarAdi) hem de KategoriID birlikte gruplanıp HAVING COUNT(KitapID) > 1 yazılmalıdır.", "D) KitapID ve YayimYili" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece YazarID): Yalnızca YazarID gruplanırsa farklı kategorilerdeki kitaplar da aynı grupta sayılır.", "Yanlış Seçenek Açıklaması (Sadece KategoriID): Yalnızca KategoriID gruplanırsa yazar ayrımı yapılamaz.", "Yanlış Seçenek Açıklaması (KitapID ve YayimYili): KitapID ve YayimYili gruplaması kitapları tekilleştirir, yazar-kategori tekrarını sayamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "Veriye bağlı (bound) bir DataGridView’de satir.Visible = false yaparak arama/filtreleme yapmaya çalışmak neden InvalidOperationException hatasına yol açabilir?",
                    SikA = "Bağlı ızgarada Visible özelliği salt okunurdur.",
                    SikB = "O anki geçerli hücre (CurrentCell) gizlenmeye çalışılan satırın üzerindeyse, bağlı ızgarada geçerli satır gizlenemez; bunun yerine BindingSource.Filter kullanılmalıdır.",
                    SikC = "DataTable içinde Visible sütunu bulunmadığı için.",
                    SikD = "AutoGenerateColumns false olduğu için.",
                    Secenekler = new[] { "A) Bağlı ızgarada Visible özelliği salt okunurdur.", "B) O anki geçerli hücre (CurrentCell) gizlenmeye çalışılan satırın üzerindeyse, bağlı ızgarada geçerli satır gizlenemez; bunun yerine BindingSource.Filter kullanılmalıdır.", "C) DataTable içinde Visible sütunu bulunmadığı için.", "D) AutoGenerateColumns false olduğu için." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bağlı ızgarada Visible özelliği salt okunurdur.): Visible özelliği yazılabilir bir özelliktir, ancak aktif odak hücresini barındıran satır gizlenemez.", "Yanlış Seçenek Açıklaması (DataTable içinde Visible sütunu bulunmadığı için.): DataGridViewRow.Visible özelliği DataTable sütunlarına bağlı değildir.", "Yanlış Seçenek Açıklaması (AutoGenerateColumns false olduğu için.): AutoGenerateColumns sütun üretimiyle ilgilidir, satır gizleme hatasına yol açmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de CellValueChanged olayı içinde başka bir hücrenin değerini (örneğin satir.Cells[colTutar.Index].Value = miktar * fiyat;) güncellerken olayın başında sütun kontrolü (if (e.ColumnIndex != colMiktar.Index && e.ColumnIndex != colFiyat.Index) return;) yapılmazsa ne meydana gelir?",
                    SikA = "Değer güncellenmez ve hücre boş kalır.",
                    SikB = "Kodla yapılan her değer ataması CellValueChanged olayını yeniden tetikleyeceği için sonsuz özyineleme (StackOverflowException) oluşur.",
                    SikC = "Yalnızca ilk satır güncellenir.",
                    SikD = "DataError olayı tetiklenir.",
                    Secenekler = new[] { "A) Değer güncellenmez ve hücre boş kalır.", "B) Kodla yapılan her değer ataması CellValueChanged olayını yeniden tetikleyeceği için sonsuz özyineleme (StackOverflowException) oluşur.", "C) Yalnızca ilk satır güncellenir.", "D) DataError olayı tetiklenir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Değer güncellenmez ve hücre boş kalır.): Atama gerçekleşir ancak olay kendini tekrar tekrar çağırır.", "Yanlış Seçenek Açıklaması (Yalnızca ilk satır güncellenir.): İlk satırın tutar hücresi güncellendiği anda olay döngüye girer.", "Yanlış Seçenek Açıklaması (DataError olayı tetiklenir.): DataError veri türü dönüştürme hatalarında tetiklenir, özyinelemede değil." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "Veriye bağlı ve BindingSource üzerinden sıralanmış (bs.Sort = \"Vlan DESC\") veya filtrelenmiş bir DataGridView’de seçili satırın DataTable içindeki gerçek DataRow nesnesine ulaşmak için tablo.Rows[dgv.CurrentRow.Index] yazmak neden hatalıdır?",
                    SikA = "CurrentRow.Index her zaman -1 döner.",
                    SikB = "Sıralama ve filtreleme yalnızca görünümü değiştirir, DataTable içindeki satır sırasını değiştirmez; bu nedenle dgv.CurrentRow.Index ile tablo.Rows[...] farklı kayıtlara işaret eder (bs.Current as DataRowView kullanılmalıdır).",
                    SikC = "DataTable satırlarına indeks numarasıyla erişilemez.",
                    SikD = "BindingSource verileri kopyalayıp orijinal tabloyu boşaltır.",
                    Secenekler = new[] { "A) CurrentRow.Index her zaman -1 döner.", "B) Sıralama ve filtreleme yalnızca görünümü değiştirir, DataTable içindeki satır sırasını değiştirmez; bu nedenle dgv.CurrentRow.Index ile tablo.Rows[...] farklı kayıtlara işaret eder (bs.Current as DataRowView kullanılmalıdır).", "C) DataTable satırlarına indeks numarasıyla erişilemez.", "D) BindingSource verileri kopyalayıp orijinal tabloyu boşaltır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CurrentRow.Index her zaman -1 döner.): Seçili bir satır varken CurrentRow.Index geçerli bir görünüm indeksi döndürür.", "Yanlış Seçenek Açıklaması (DataTable satırlarına indeks numarasıyla erişilemez.): DataTable.Rows koleksiyonuna indeksle erişilebilir ancak sıralama/filtreleme sonrası görünüm indeksiyle uyuşmaz.", "Yanlış Seçenek Açıklaması (BindingSource verileri kopyalayıp orijinal tabloyu boşaltır.): BindingSource veriyi kopyalamaz, orijinal DataTable üzerinde bir görünüm (DataView) sunar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "Bağlı (bound) bir DataGridView’de satır eklenirken satir.DefaultCellStyle.BackColor = Color.MistyRose ile verilen koşul renklendirmesi, kullanıcı sütun başlığına tıklayıp sıralama yaptığında neden kaybolur ve nasıl çözülmelidir?",
                    SikA = "Sıralama sonrası DataGridViewRow nesneleri yeniden oluşturulduğu için tek seferlik atanan stiller sıfırlanır; çözüm olarak her hücre çiziminde çalışan CellFormatting olayı kullanılmalıdır.",
                    SikB = "EnableHeadersVisualStyles true kaldığı için renkler silinir.",
                    SikC = "Sıralama BackColor özelliğini Color.White yapar; SelectionBackColor kullanılmalıdır.",
                    SikD = "Bağlı ızgaralarda satır renklendirmesi yapılamaz.",
                    Secenekler = new[] { "A) Sıralama sonrası DataGridViewRow nesneleri yeniden oluşturulduğu için tek seferlik atanan stiller sıfırlanır; çözüm olarak her hücre çiziminde çalışan CellFormatting olayı kullanılmalıdır.", "B) EnableHeadersVisualStyles true kaldığı için renkler silinir.", "C) Sıralama BackColor özelliğini Color.White yapar; SelectionBackColor kullanılmalıdır.", "D) Bağlı ızgaralarda satır renklendirmesi yapılamaz." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (EnableHeadersVisualStyles true kaldığı için renkler silinir.): EnableHeadersVisualStyles yalnızca sütun başlıklarının görsel temasını etkiler.", "Yanlış Seçenek Açıklaması (Sıralama BackColor özelliğini Color.White yapar; SelectionBackColor kullanılmalıdır.): Sıralama satır nesnelerini yeniden bağlar, varsayılan satır stilleri sıfırlanır.", "Yanlış Seçenek Açıklaması (Bağlı ızgaralarda satır renklendirmesi yapılamaz.): CellFormatting veya RowPrePaint olaylarıyla bağlı ızgaralarda dinamik renklendirme yapılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "Bağsız (unbound) bir DataGridView’de IP adreslerini (10.10.20.9 ve 10.10.20.21) alfabetik (\"10.10.20.21\" < \"10.10.20.9\") yerine sayısal değerine göre doğru sıralamak için hangi olay kullanılır ve özel karşılaştırmanın yapıldığı ızgaraya nasıl bildirilir?",
                    SikA = "ColumnHeaderMouseClick olayı içinde e.Cancel = true yapılarak",
                    SikB = "SortCompare olayı içinde e.SortResult değeri hesaplanıp e.Handled = true atanarak",
                    SikC = "CellFormatting olayı içinde e.FormattingApplied = true atanarak",
                    SikD = "BindingSource.Sort özelliğine IP formatı yazılarak",
                    Secenekler = new[] { "A) ColumnHeaderMouseClick olayı içinde e.Cancel = true yapılarak", "B) SortCompare olayı içinde e.SortResult değeri hesaplanıp e.Handled = true atanarak", "C) CellFormatting olayı içinde e.FormattingApplied = true atanarak", "D) BindingSource.Sort özelliğine IP formatı yazılarak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ColumnHeaderMouseClick olayı içinde e.Cancel = true yapılarak): ColumnHeaderMouseClick özel sıralama karşılaştırması sağlamaz.", "Yanlış Seçenek Açıklaması (CellFormatting olayı içinde e.FormattingApplied = true atanarak): CellFormatting hücrenin ekrandaki metin görünümünü biçimlendirir, sıralama algoritmasını değiştirmez.", "Yanlış Seçenek Açıklaması (BindingSource.Sort özelliğine IP formatı yazılarak): BindingSource.Sort IP oktetlerini sayısal olarak ayrıştıran özel bir format desteklemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "BindingSource.Filter özelliğine kullanıcıdan alınan Ali'nin PC metni doğrudan $\"CihazAdi LIKE '%{arama}%'\" şeklinde eklenirse neden çalışma zamanı hatası oluşur ve nasıl önlenir?",
                    SikA = "Türkçe karakter içerdiği için hata verir; İngilizceye çevrilmelidir.",
                    SikB = "Metin içindeki tek tırnak (') filtre dizesini erken sonlandırarak sözdizimini bozar (SQL enjeksiyonuna benzer risk); tek tırnaklar çift tek tırnak (''), % ve * karakterleri köşeli parantez ([%], [*]) ile kaçırılmalıdır.",
                    SikC = "LIKE operatörü BindingSource.Filter içinde desteklenmez.",
                    SikD = "Boşluk karakteri yasaktır.",
                    Secenekler = new[] { "A) Türkçe karakter içerdiği için hata verir; İngilizceye çevrilmelidir.", "B) Metin içindeki tek tırnak (') filtre dizesini erken sonlandırarak sözdizimini bozar (SQL enjeksiyonuna benzer risk); tek tırnaklar çift tek tırnak (''), % ve * karakterleri köşeli parantez ([%], [*]) ile kaçırılmalıdır.", "C) LIKE operatörü BindingSource.Filter içinde desteklenmez.", "D) Boşluk karakteri yasaktır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Türkçe karakter içerdiği için hata verir; İngilizceye çevrilmelidir.): Türkçe karakterler BindingSource.Filter içinde hata oluşturmaz.", "Yanlış Seçenek Açıklaması (LIKE operatörü BindingSource.Filter içinde desteklenmez.): LIKE operatörü BindingSource.Filter sözdiziminde desteklenmektedir.", "Yanlış Seçenek Açıklaması (Boşluk karakteri yasaktır.): Boşluk karakteri tek tırnak içinde sorunsuz kullanılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT O.Ad, B.BolumAdi FROM Ogrenciler O LEFT JOIN Bolumler B ON O.BolumID = B.BolumID AND B.BolumAdi = 'Bilgisayar' sorgusu ile WHERE B.BolumAdi = 'Bilgisayar' arasındaki kritik fark nedir?",
                    SikA = "İkisi de sadece Bilgisayar öğrencilerini getirir.",
                    SikB = "AND B.BolumAdi = 'Bilgisayar' koşulu ON içinde yer aldığında sol tablodaki (Ogrenciler) tüm öğrenciler korunur; bölümü Bilgisayar olanların bölüm adı yazılır, diğerlerinin bölüm adı NULL gelir.",
                    SikC = "ON içinde AND kullanılamaz.",
                    SikD = "Sağ tablodaki tüm bölümler listelenir.",
                    Secenekler = new[] { "A) İkisi de sadece Bilgisayar öğrencilerini getirir.", "B) AND B.BolumAdi = 'Bilgisayar' koşulu ON içinde yer aldığında sol tablodaki (Ogrenciler) tüm öğrenciler korunur; bölümü Bilgisayar olanların bölüm adı yazılır, diğerlerinin bölüm adı NULL gelir.", "C) ON içinde AND kullanılamaz.", "D) Sağ tablodaki tüm bölümler listelenir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İkisi de sadece Bilgisayar öğrencilerini getirir.): WHERE koşulu Bilgisayar dışındaki öğrencileri elerken, ON koşulu sol tablodaki tüm öğrencileri korur.", "Yanlış Seçenek Açıklaması (ON içinde AND kullanılamaz.): JOIN ifadelerinin ON yan tümcesinde AND ile ek filtre koşulları yazılabilir.", "Yanlış Seçenek Açıklaması (Sağ tablodaki tüm bölümler listelenir.): Sol tablo Ogrenciler olduğu için tüm öğrenciler gelir, eşleşmeyen bölümler listelenmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "List<T> koleksiyonu doğrudan dgv.DataSource = liste; şeklinde DataGridView’e bağlandığında karşılaşılan iki temel kısıtlama nedir?",
                    SikA = "AutoGenerateColumns çalışmaz ve DataBoundItem null döner.",
                    SikB = "List<T> listeye yeni eleman eklendiğinde/silindiğinde ızgaraya bildirim göndermez (yeniden bağlamak gerekir) ve sütun başlığına tıklandığında otomatik sıralamayı desteklemez.",
                    SikC = "Sadece string türündeki özellikleri gösterebilir.",
                    SikD = "ReadOnly özelliği değiştirilemez.",
                    Secenekler = new[] { "A) AutoGenerateColumns çalışmaz ve DataBoundItem null döner.", "B) List<T> listeye yeni eleman eklendiğinde/silindiğinde ızgaraya bildirim göndermez (yeniden bağlamak gerekir) ve sütun başlığına tıklandığında otomatik sıralamayı desteklemez.", "C) Sadece string türündeki özellikleri gösterebilir.", "D) ReadOnly özelliği değiştirilemez." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AutoGenerateColumns çalışmaz ve DataBoundItem null döner.): AutoGenerateColumns ve DataBoundItem List<T> bağlandığında normal şekilde çalışır.", "Yanlış Seçenek Açıklaması (Sadece string türündeki özellikleri gösterebilir.): int, decimal, DateTime ve bool gibi tüm genel özellik türleri sütun olarak gösterilebilir.", "Yanlış Seçenek Açıklaması (ReadOnly özelliği değiştirilemez.): ReadOnly özelliği istenildiği gibi ayarlanabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de hem dgv.ReadOnly = false, hem colVize.ReadOnly = false, hem dgv.Rows[1].ReadOnly = false, ancak dgv.Rows[1].Cells[colVize.Index].ReadOnly = true ise ilgili hücre düzenlenebilir mi?",
                    SikA = "Evet, ızgara genelinde ReadOnly = false olduğu için düzenlenir.",
                    SikB = "Evet, satır ReadOnly = false olduğu için düzenlenir.",
                    SikC = "Hayır, 4 düzeydeki (Izgara, Sütun, Satır, Hücre) ReadOnly özelliklerinden herhangi biri true ise o hücre düzenlenemez.",
                    SikD = "Yalnızca F2 tuşuna basıldığında düzenlenir.",
                    Secenekler = new[] { "A) Evet, ızgara genelinde ReadOnly = false olduğu için düzenlenir.", "B) Evet, satır ReadOnly = false olduğu için düzenlenir.", "C) Hayır, 4 düzeydeki (Izgara, Sütun, Satır, Hücre) ReadOnly özelliklerinden herhangi biri true ise o hücre düzenlenemez.", "D) Yalnızca F2 tuşuna basıldığında düzenlenir." },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Evet, ızgara genelinde ReadOnly = false olduğu için düzenlenir.): En alt düzeydeki hücrenin ReadOnly = true olması üst düzey ayarları geçersiz kılar.", "Yanlış Seçenek Açıklaması (Evet, satır ReadOnly = false olduğu için düzenlenir.): Hücre düzeyindeki kısıtlama satır düzeyindeki false ayarını ezer.", "Yanlış Seçenek Açıklaması (Yalnızca F2 tuşuna basıldığında düzenlenir.): F2 tuşu salt okunur hücreyi düzenleme moduna açamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT TOP 1 WITH TIES Y.YazarAdi, COUNT(K.KitapID) AS Sayi FROM tblYazarlar Y JOIN tblKitaplar K ON Y.YazarID = K.YazarID GROUP BY Y.YazarAdi ORDER BY Sayi DESC sorgusunda WITH TIES ifadesinin işlevi nedir?",
                    SikA = "Sadece ilk kaydı getirir, eşitlikleri yok sayar.",
                    SikB = "En yüksek kitap sayısına sahip yazarla aynı kitap sayısına (eşitliğe) sahip diğer yazarlar varsa onları da sonuç kümesine dahil eder.",
                    SikC = "Kitabı olmayan yazarları da listeye ekler.",
                    SikD = "Sonuçları alfabetik sıralar.",
                    Secenekler = new[] { "A) Sadece ilk kaydı getirir, eşitlikleri yok sayar.", "B) En yüksek kitap sayısına sahip yazarla aynı kitap sayısına (eşitliğe) sahip diğer yazarlar varsa onları da sonuç kümesine dahil eder.", "C) Kitabı olmayan yazarları da listeye ekler.", "D) Sonuçları alfabetik sıralar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece ilk kaydı getirir, eşitlikleri yok sayar.): Eşitlikleri yok sayan davranış WITH TIES olmadan kullanılan düz TOP 1'e aittir.", "Yanlış Seçenek Açıklaması (Kitabı olmayan yazarları da listeye ekler.): INNER JOIN kullanıldığı için hiç kitabı olmayan yazarlar sorguya dahil edilmez.", "Yanlış Seçenek Açıklaması (Sonuçları alfabetik sıralar.): ORDER BY Sayi DESC sıralaması kitap sayısına göre azalan düzendedir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT BolumAdi FROM tblBolumler B WHERE NOT EXISTS (SELECT 1 FROM tblOgrenciler O WHERE O.BolumID = B.BolumID) sorgusu hangi JOIN sorgusuyla birebir aynı sonucu üretir?",
                    SikA = "SELECT B.BolumAdi FROM tblBolumler B INNER JOIN tblOgrenciler O ON B.BolumID = O.BolumID",
                    SikB = "SELECT B.BolumAdi FROM tblBolumler B LEFT JOIN tblOgrenciler O ON B.BolumID = O.BolumID WHERE O.OgrenciID IS NULL",
                    SikC = "SELECT B.BolumAdi FROM tblBolumler B RIGHT JOIN tblOgrenciler O ON B.BolumID = O.BolumID WHERE B.BolumID IS NULL",
                    SikD = "SELECT B.BolumAdi FROM tblBolumler B FULL OUTER JOIN tblOgrenciler O ON B.BolumID = O.BolumID",
                    Secenekler = new[] { "A) SELECT B.BolumAdi FROM tblBolumler B INNER JOIN tblOgrenciler O ON B.BolumID = O.BolumID", "B) SELECT B.BolumAdi FROM tblBolumler B LEFT JOIN tblOgrenciler O ON B.BolumID = O.BolumID WHERE O.OgrenciID IS NULL", "C) SELECT B.BolumAdi FROM tblBolumler B RIGHT JOIN tblOgrenciler O ON B.BolumID = O.BolumID WHERE B.BolumID IS NULL", "D) SELECT B.BolumAdi FROM tblBolumler B FULL OUTER JOIN tblOgrenciler O ON B.BolumID = O.BolumID" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SELECT B.BolumAdi FROM tblBolumler B INNER JOIN tblOgrenciler O ON B.BolumID = O.BolumID): INNER JOIN yalnızca öğrencisi olan bölümleri getirir.", "Yanlış Seçenek Açıklaması (SELECT B.BolumAdi FROM tblBolumler B RIGHT JOIN tblOgrenciler O ON B.BolumID = O.BolumID WHERE B.BolumID IS NULL): RIGHT JOIN ve B.BolumID IS NULL bölümü olmayan öğrencileri arar.", "Yanlış Seçenek Açıklaması (SELECT B.BolumAdi FROM tblBolumler B FULL OUTER JOIN tblOgrenciler O ON B.BolumID = O.BolumID): FULL OUTER JOIN tüm bölümleri ve tüm öğrencileri filtrelemeden getirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SQL Server’da timestamp (veya rowversion) veri tipi ile datetime veri tipi arasındaki en büyük fark nedir?",
                    SikA = "timestamp saat dilimi bilgisini saklar, datetime saklamaz.",
                    SikB = "timestamp gerçek bir tarih veya saat bilgisi tutmaz; tabloya kayıt eklendiğinde veya güncellendiğinde veritabanı içinde otomatik artan benzersiz bir ikilik (binary) sürüm numarası üretir.",
                    SikC = "timestamp 3 byte, datetime 16 byte yer kaplar.",
                    SikD = "timestamp yalnızca metinsel tarihleri saklar.",
                    Secenekler = new[] { "A) timestamp saat dilimi bilgisini saklar, datetime saklamaz.", "B) timestamp gerçek bir tarih veya saat bilgisi tutmaz; tabloya kayıt eklendiğinde veya güncellendiğinde veritabanı içinde otomatik artan benzersiz bir ikilik (binary) sürüm numarası üretir.", "C) timestamp 3 byte, datetime 16 byte yer kaplar.", "D) timestamp yalnızca metinsel tarihleri saklar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (timestamp saat dilimi bilgisini saklar, datetime saklamaz.): Saat dilimi bilgisini tutan veri tipi datetimeoffset'tir.", "Yanlış Seçenek Açıklaması (timestamp 3 byte, datetime 16 byte yer kaplar.): rowversion 8 byte sabit boyutludur.", "Yanlış Seçenek Açıklaması (timestamp yalnızca metinsel tarihleri saklar.): Metinsel tarih değil, otomatik üretilen ikilik (varbinary(8) eşdeğeri) sayaç tutar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "sql_variant veri tipi hangi durumda kullanılır ve kısıtı nedir?",
                    SikA = "Sadece resim ve ses dosyalarını saklamak için kullanılır.",
                    SikB = "Aynı sütunda farklı satırlarda hem int, hem varchar, hem date gibi farklı veri tiplerini depolamak gerektiğinde kullanılır (ancak text, ntext, image, xml, varchar(max) gibi büyük tipleri saklayamaz).",
                    SikC = "Maksimum 255 karakterlik sabit metinler için kullanılır.",
                    SikD = "Yalnızca Primary Key sütunlarında kullanılabilir.",
                    Secenekler = new[] { "A) Sadece resim ve ses dosyalarını saklamak için kullanılır.", "B) Aynı sütunda farklı satırlarda hem int, hem varchar, hem date gibi farklı veri tiplerini depolamak gerektiğinde kullanılır (ancak text, ntext, image, xml, varchar(max) gibi büyük tipleri saklayamaz).", "C) Maksimum 255 karakterlik sabit metinler için kullanılır.", "D) Yalnızca Primary Key sütunlarında kullanılabilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece resim ve ses dosyalarını saklamak için kullanılır.): Büyük ikilik veya metin nesneleri için varbinary(max) veya nvarchar(max) kullanılır.", "Yanlış Seçenek Açıklaması (Maksimum 255 karakterlik sabit metinler için kullanılır.): Maksimum 255 karakter sınırı değil, 8000 byte veri sınırı vardır.", "Yanlış Seçenek Açıklaması (Yalnızca Primary Key sütunlarında kullanılabilir.): sql_variant Primary Key veya Foreign Key sütunlarında kullanılamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de FillWeight özelliği nasıl çalışır? Üç sütunun FillWeight değerleri sırasıyla 25, 50, 25 olarak ayarlanmış ve AutoSizeColumnsMode = Fill yapılmışsa ne olur?",
                    SikA = "Toplamları 100 olduğu için hata verir.",
                    SikB = "Ortadaki sütun toplam genişliğin %50'sini, diğer iki sütun ise %25'erlik kısmını kaplar (ortadaki sütun diğerlerinin iki katı genişlikte olur).",
                    SikC = "Sütunlar 25 piksel, 50 piksel ve 25 piksel sabit genişlikte kalır.",
                    SikD = "Sadece ortadaki sütun görünür.",
                    Secenekler = new[] { "A) Toplamları 100 olduğu için hata verir.", "B) Ortadaki sütun toplam genişliğin %50'sini, diğer iki sütun ise %25'erlik kısmını kaplar (ortadaki sütun diğerlerinin iki katı genişlikte olur).", "C) Sütunlar 25 piksel, 50 piksel ve 25 piksel sabit genişlikte kalır.", "D) Sadece ortadaki sütun görünür." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Toplamları 100 olduğu için hata verir.): FillWeight oransal ağırlık değeridir, toplamının 100 olması gerekmez ve hata vermez.", "Yanlış Seçenek Açıklaması (Sütunlar 25 piksel, 50 piksel ve 25 piksel sabit genişlikte kalır.): Fill modunda değerler sabit piksel genişliği değil orantısal pay olarak hesaplanır.", "Yanlış Seçenek Açıklaması (Sadece ortadaki sütun görünür.): Ağırlığı 0'dan büyük tüm görünür sütunlar orantılı olarak ekranda yer alır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "\"2010 ve sonrasında çekilen, Bilim Kurgu türündeki filmleri ve bu filmlerde oynayan oyuncuları listeleyiniz\" sorgusunda kaç tablo birleştirilmelidir (dbFilmArsivi şemasına göre)?",
                    SikA = "2 tablo (tblFilmler, tblOyuncular)",
                    SikB = "3 tablo (tblFilmler, tblTurler, tblOyuncular)",
                    SikC = "4 tablo (tblFilmler, tblTurler, tblFilmOyuncular, tblOyuncular)",
                    SikD = "5 tablo (tblYonetmenler dahil)",
                    Secenekler = new[] { "A) 2 tablo (tblFilmler, tblOyuncular)", "B) 3 tablo (tblFilmler, tblTurler, tblOyuncular)", "C) 4 tablo (tblFilmler, tblTurler, tblFilmOyuncular, tblOyuncular)", "D) 5 tablo (tblYonetmenler dahil)" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (2 tablo (tblFilmler, tblOyuncular)): Tür bilgisi ve çoka-çok oyuncu ilişkisi için ara tablolar eksiktir.", "Yanlış Seçenek Açıklaması (3 tablo (tblFilmler, tblTurler, tblOyuncular)): Filmler ile oyuncular arasındaki çoka-çok ilişki için tblFilmOyuncular ara tablosu şarttır.", "Yanlış Seçenek Açıklaması (5 tablo (tblYonetmenler dahil)): Sorguda yönetmen bilgisi istenmediği için tblYonetmenler tablosuna gerek yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT o.Ad, COUNT(k.DersID) AS DersSayisi FROM Ogrenciler o LEFT JOIN Kayitlar k ON o.OgrenciID = k.OgrenciID GROUP BY o.OgrenciID, o.Ad sorgusunda GROUP BY içine o.Ad yanında neden o.OgrenciID de eklenmelidir?",
                    SikA = "SQL Server COUNT fonksiyonu için ID zorunlu tuttuğu için",
                    SikB = "Aynı ada sahip farklı iki öğrencinin (örneğin iki farklı \"Ahmet\") tek bir kişi gibi birleştirilip ders sayılarının toplanmasını önlemek için",
                    SikC = "LEFT JOIN performansını artırmak için",
                    SikD = "Ad sütunu birincil anahtar olduğu için",
                    Secenekler = new[] { "A) SQL Server COUNT fonksiyonu için ID zorunlu tuttuğu için", "B) Aynı ada sahip farklı iki öğrencinin (örneğin iki farklı \"Ahmet\") tek bir kişi gibi birleştirilip ders sayılarının toplanmasını önlemek için", "C) LEFT JOIN performansını artırmak için", "D) Ad sütunu birincil anahtar olduğu için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL Server COUNT fonksiyonu için ID zorunlu tuttuğu için): SQL Server böyle bir zorunluluk koymaz, mantıksal veri doğruluğu için gereklidir.", "Yanlış Seçenek Açıklaması (LEFT JOIN performansını artırmak için): JOIN performansı için değil, benzersiz kayıt gruplaması için gereklidir.", "Yanlış Seçenek Açıklaması (Ad sütunu birincil anahtar olduğu için): Ad sütunu benzersiz olmayan metinsel bir alandır, birincil anahtar değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de bir düğme sütunu (DataGridViewButtonColumn) eklendiğinde her satırdaki düğmenin üzerinde sabit olarak \"Sil\" yazması için hangi özellik true yapılmalıdır?",
                    SikA = "UseColumnTextForButtonValue",
                    SikB = "AutoSizeMode",
                    SikC = "ThreeState",
                    SikD = "FormattingApplied",
                    Secenekler = new[] { "A) UseColumnTextForButtonValue", "B) AutoSizeMode", "C) ThreeState", "D) FormattingApplied" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AutoSizeMode): AutoSizeMode sütun genişliği davranışını belirler.", "Yanlış Seçenek Açıklaması (ThreeState): ThreeState onay kutusu sütunlarının (CheckBoxColumn) belirsiz durum özelliğidir.", "Yanlış Seçenek Açıklaması (FormattingApplied): FormattingApplied CellFormatting olay argümanının özelliğidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de CellFormatting olayı içinde e.Value = ((decimal)e.Value).ToString(\"N2\") + \" ₺\"; yazıldıktan sonra e.FormattingApplied = true; satırı unutulursa ne olur?",
                    SikA = "Hücre değeri kalıcı olarak string tipine dönüşür.",
                    SikB = "DataGridView kendi varsayılan biçimlendirmesini de uygulamaya çalışabilir veya biçimlendirme atlanabilir; e.FormattingApplied = true ızgaraya \"biçimlendirmeyi ben tamamladım, sen dokunma\" bilgisini verir.",
                    SikC = "StackOverflowException oluşur.",
                    SikD = "Hücrenin arka plan rengi sıfırlanır.",
                    Secenekler = new[] { "A) Hücre değeri kalıcı olarak string tipine dönüşür.", "B) DataGridView kendi varsayılan biçimlendirmesini de uygulamaya çalışabilir veya biçimlendirme atlanabilir; e.FormattingApplied = true ızgaraya \"biçimlendirmeyi ben tamamladım, sen dokunma\" bilgisini verir.", "C) StackOverflowException oluşur.", "D) Hücrenin arka plan rengi sıfırlanır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hücre değeri kalıcı olarak string tipine dönüşür.): CellFormatting yalnızca ekrandaki gösterimi biçimlendirir, hücrenin arka plandaki gerçek Value değerini değiştirmez.", "Yanlış Seçenek Açıklaması (StackOverflowException oluşur.): CellFormatting içinde e.Value ataması CellValueChanged olayını tetiklemez.", "Yanlış Seçenek Açıklaması (Hücrenin arka plan rengi sıfırlanır.): Arka plan rengi e.CellStyle.BackColor ile yönetilir, etkilenmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT KitapAdi, (SELECT YazarAdi FROM tblYazarlar WHERE tblYazarlar.YazarID = tblKitaplar.YazarID) AS YazarAdi FROM tblKitaplar sorgusunda SELECT listesi içinde kullanılan alt sorgunun (Scalar Subquery) çalışabilmesi için temel şart nedir?",
                    SikA = "Alt sorgu en az 2 sütun döndürmelidir.",
                    SikB = "Alt sorgu dış sorgunun her bir satırı için en fazla tek bir satır ve tek bir sütun (skaler değer) döndürmelidir; birden fazla satır dönerse hata verir.",
                    SikC = "Alt sorguda ORDER BY bulunmalıdır.",
                    SikD = "Dış sorguda GROUP BY bulunmalıdır.",
                    Secenekler = new[] { "A) Alt sorgu en az 2 sütun döndürmelidir.", "B) Alt sorgu dış sorgunun her bir satırı için en fazla tek bir satır ve tek bir sütun (skaler değer) döndürmelidir; birden fazla satır dönerse hata verir.", "C) Alt sorguda ORDER BY bulunmalıdır.", "D) Dış sorguda GROUP BY bulunmalıdır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Alt sorgu en az 2 sütun döndürmelidir.): Skaler alt sorgu birden fazla sütun döndürürse SQL Server hata verir.", "Yanlış Seçenek Açıklaması (Alt sorguda ORDER BY bulunmalıdır.): Tek satır döndüren skaler alt sorgularda ORDER BY zorunlu değildir.", "Yanlış Seçenek Açıklaması (Dış sorguda GROUP BY bulunmalıdır.): Dış sorguda GROUP BY olmadan da SELECT listesinde skaler alt sorgu kullanılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SQL’de FOREIGN KEY kısıtlaması olan bir ana tabloda (örneğin Cepheler), alt tabloda (Komutanlar) karşılığı bulunan bir kaydı DELETE FROM Cepheler WHERE CepheID = 1 ile silmeye çalışırsanız varsayılan olarak ne olur?",
                    SikA = "Cepheler tablosundaki kayıt silinir, Komutanlar tablosundaki ilgili kayıtlar otomatik silinir.",
                    SikB = "Referans bütünlüğü (Referential Integrity) ihlali nedeniyle SQL Server silme işlemini engeller ve hata verir.",
                    SikC = "Komutanlar tablosundaki CepheID alanı otomatik olarak 0 yapılır.",
                    SikD = "Cepheler tablosu tamamen silinir.",
                    Secenekler = new[] { "A) Cepheler tablosundaki kayıt silinir, Komutanlar tablosundaki ilgili kayıtlar otomatik silinir.", "B) Referans bütünlüğü (Referential Integrity) ihlali nedeniyle SQL Server silme işlemini engeller ve hata verir.", "C) Komutanlar tablosundaki CepheID alanı otomatik olarak 0 yapılır.", "D) Cepheler tablosu tamamen silinir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Cepheler tablosundaki kayıt silinir, Komutanlar tablosundaki ilgili kayıtlar otomatik silinir.): ON DELETE CASCADE açıkça tanımlanmadıkça alt kayıtlar otomatik silinmez.", "Yanlış Seçenek Açıklaması (Komutanlar tablosundaki CepheID alanı otomatik olarak 0 yapılır.): ON DELETE SET DEFAULT tanımlanmadıkça değerler 0 yapılmaz.", "Yanlış Seçenek Açıklaması (Cepheler tablosu tamamen silinir.): DELETE satır silme komutudur, tablo yapısını silmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de kodla sütun eklerken dgv.Columns.Add(\"colSaat\", \"Saat\"); kullanıldığında, form sınıfında tasarımcı tarafından oluşturulmuş bir colSaat alanı (field) bulunmaz. Bu sütunun indeksine kodda en güvenli nasıl ulaşılır?",
                    SikA = "colSaat.Index",
                    SikB = "dgv.Columns[\"colSaat\"].Index",
                    SikC = "dgv.Columns[0].Index",
                    SikD = "dgv.CurrentCell.ColumnIndex",
                    Secenekler = new[] { "A) colSaat.Index", "B) dgv.Columns[\"colSaat\"].Index", "C) dgv.Columns[0].Index", "D) dgv.CurrentCell.ColumnIndex" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (colSaat.Index): Tasarımcıda oluşturulmadığı için doğrudan colSaat değişken adıyla erişim derleme hatası verir.", "Yanlış Seçenek Açıklaması (dgv.Columns[0].Index): Sütun sırası değiştiğinde sabit 0 indeksi yanlış sütuna işaret eder.", "Yanlış Seçenek Açıklaması (dgv.CurrentCell.ColumnIndex): CurrentCell o an seçili hücrenin indeksini verir, hedeflenen sütunu garanti etmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT ogrAd, dersAd FROM tblNotlar N INNER JOIN tblOgrenciler O ON N.ogrenci = O.ogrId INNER JOIN tblDersler D ON N.ders = D.dersId WHERE sinav1 > 80 AND sinav2 > 80 sorgusu ile WHERE sinav1 > 80 OR sinav2 > 80 arasındaki fark nedir?",
                    SikA = "İlk sorgu iki sınavdan en az birinde 80 üstü alanları, ikinci sorgu her ikisinde de 80 üstü alanları getirir.",
                    SikB = "İlk sorgu aynı dersten hem sınav1 hem de sınav2 notu 80'in üzerinde olan öğrencileri; ikinci sorgu ise sınav1 veya sınav2'den herhangi biri 80'in üzerinde olanları getirir.",
                    SikC = "İlk sorgu öğrencinin tüm derslerinin ortalamasını kontrol eder.",
                    SikD = "Her iki sorgu da aynı sonucu döndürür.",
                    Secenekler = new[] { "A) İlk sorgu iki sınavdan en az birinde 80 üstü alanları, ikinci sorgu her ikisinde de 80 üstü alanları getirir.", "B) İlk sorgu aynı dersten hem sınav1 hem de sınav2 notu 80'in üzerinde olan öğrencileri; ikinci sorgu ise sınav1 veya sınav2'den herhangi biri 80'in üzerinde olanları getirir.", "C) İlk sorgu öğrencinin tüm derslerinin ortalamasını kontrol eder.", "D) Her iki sorgu da aynı sonucu döndürür." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İlk sorgu iki sınavdan en az birinde 80 üstü alanları, ikinci sorgu her ikisinde de 80 üstü alanları getirir.): AND ve OR operatörlerinin mantığı ters açıklanmıştır.", "Yanlış Seçenek Açıklaması (İlk sorgu öğrencinin tüm derslerinin ortalamasını kontrol eder.): Sorguda AVG veya grup fonksiyonu yoktur, tekil sınav notları karşılaştırılır.", "Yanlış Seçenek Açıklaması (Her iki sorgu da aynı sonucu döndürür.): AND her iki şartı birden ararken OR tek şartı yeterli gördüğü için farklı sonuçlar döner." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de AllowUserToAddRows = true iken foreach (DataGridViewRow satir in dgv.Rows) döngüsüyle sayısal bir sütunun toplamını hesaplarken if (satir.IsNewRow) continue; yazılmazsa ne olur?",
                    SikA = "En alttaki * (yeni satır) satırının hücre değeri null olduğu için tür dönüşümü sırasında NullReferenceException veya InvalidCastException hatası oluşur.",
                    SikB = "* satırı otomatik olarak 0 kabul edilir ve sorunsuz çalışır.",
                    SikC = "Döngü * satırına hiç uğramaz.",
                    SikD = "Program son satırı siler.",
                    Secenekler = new[] { "A) En alttaki * (yeni satır) satırının hücre değeri null olduğu için tür dönüşümü sırasında NullReferenceException veya InvalidCastException hatası oluşur.", "B) * satırı otomatik olarak 0 kabul edilir ve sorunsuz çalışır.", "C) Döngü * satırına hiç uğramaz.", "D) Program son satırı siler." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (* satırı otomatik olarak 0 kabul edilir ve sorunsuz çalışır.): Yeni satır şablonunun hücreleri null olduğu için dönüşüm hatası fırlatır.", "Yanlış Seçenek Açıklaması (Döngü * satırına hiç uğramaz.): AllowUserToAddRows true iken Rows koleksiyonu yeni satırı da içerir.", "Yanlış Seçenek Açıklaması (Program son satırı siler.): Döngü silme işlemi yapmaz, veri okuma sırasında istisna oluşur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataTable içine XML dosyasından veri okumak için tablo.ReadXml(dosyaYolu) çağrılmadan önce hangi hazırlığın yapılmış olması gerekir?",
                    SikA = "DataTable nesnesinin sütunlarının (Columns.Add) önceden tanımlanmış olması gerekir.",
                    SikB = "DataTable içindeki tüm satırların AcceptChanges() ile onaylanmış olması gerekir.",
                    SikC = "DataGridView kontrolünün ReadOnly = true olması gerekir.",
                    SikD = "BindingSource filtresinin aktif olması gerekir.",
                    Secenekler = new[] { "A) DataTable nesnesinin sütunlarının (Columns.Add) önceden tanımlanmış olması gerekir.", "B) DataTable içindeki tüm satırların AcceptChanges() ile onaylanmış olması gerekir.", "C) DataGridView kontrolünün ReadOnly = true olması gerekir.", "D) BindingSource filtresinin aktif olması gerekir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DataTable içindeki tüm satırların AcceptChanges() ile onaylanmış olması gerekir.): AcceptChanges() mevcut satırların durumunu onaylar, XML şeması oluşturmaz.", "Yanlış Seçenek Açıklaması (DataGridView kontrolünün ReadOnly = true olması gerekir.): DataGridView ayarları bağımsız DataTable'ın XML okuma işlemini etkilemez.", "Yanlış Seçenek Açıklaması (BindingSource filtresinin aktif olması gerekir.): BindingSource filtresi XML okuma ön şartı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT K1.KitapAdi, K1.YayimYili, K1.KategoriID FROM tblKitaplar K1 WHERE K1.YayimYili = (SELECT MAX(K2.YayimYili) FROM tblKitaplar K2 WHERE K2.KategoriID = K1.KategoriID) sorgusu neyi listeler?",
                    SikA = "Tüm kütüphanedeki en yeni tek kitabı",
                    SikB = "Her kategorideki en eski kitabı",
                    SikC = "Her kategorinin kendi içindeki en yeni (yayım yılı en büyük) kitabını/kitaplarını",
                    SikD = "Yayım yılı ortalamanın üstünde olan kitapları",
                    Secenekler = new[] { "A) Tüm kütüphanedeki en yeni tek kitabı", "B) Her kategorideki en eski kitabı", "C) Her kategorinin kendi içindeki en yeni (yayım yılı en büyük) kitabını/kitaplarını", "D) Yayım yılı ortalamanın üstünde olan kitapları" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm kütüphanedeki en yeni tek kitabı): K1.KategoriID = K2.KategoriID bağlantısı nedeniyle genel en yeni değil, kategori bazlı en yeni kitaplar bulunur.", "Yanlış Seçenek Açıklaması (Her kategorideki en eski kitabı): MIN yerine MAX kullanıldığı için en eski değil en yeni kitaplar seçilir.", "Yanlış Seçenek Açıklaması (Yayım yılı ortalamanın üstünde olan kitapları): AVG yerine MAX kullanıldığı için ortalamayla kıyaslama yapılmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SQL Server’da datetimeoffset veri tipinin datetime2 veri tipinden temel farkı nedir?",
                    SikA = "datetimeoffset sadece tarihi tutar.",
                    SikB = "datetimeoffset tarih ve saate ek olarak UTC’ye göre saat dilimi farkını (time zone offset) da hesaplayıp saklar.",
                    SikC = "datetimeoffset 1753 yılından öncesini desteklemez.",
                    SikD = "datetimeoffset sadece Türkiye saatini saklar.",
                    Secenekler = new[] { "A) datetimeoffset sadece tarihi tutar.", "B) datetimeoffset tarih ve saate ek olarak UTC’ye göre saat dilimi farkını (time zone offset) da hesaplayıp saklar.", "C) datetimeoffset 1753 yılından öncesini desteklemez.", "D) datetimeoffset sadece Türkiye saatini saklar." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (datetimeoffset sadece tarihi tutar.): datetimeoffset tarih, saat ve saat dilimi farkını birlikte saklar.", "Yanlış Seçenek Açıklaması (datetimeoffset 1753 yılından öncesini desteklemez.): datetime2 gibi 0001-01-01 ile 9999-12-31 tarih aralığını destekler.", "Yanlış Seçenek Açıklaması (datetimeoffset sadece Türkiye saatini saklar.): Sabit bir bölgeye bağlı değildir, -14:00 ile +14:00 arasındaki tüm UTC farklarını tutar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de bir hücrenin üzerine fare getirildiğinde hücre içindeki hatayı görmek için hucre.ErrorText = \"Hata\"; atandığında simge görünmüyorsa hangi özelliğin kapatılmış (false) olma ihtimali yüksektir?",
                    SikA = "dgv.ShowCellErrors",
                    SikB = "dgv.RowHeadersVisible",
                    SikC = "dgv.EnableHeadersVisualStyles",
                    SikD = "dgv.MultiSelect",
                    Secenekler = new[] { "A) dgv.ShowCellErrors", "B) dgv.RowHeadersVisible", "C) dgv.EnableHeadersVisualStyles", "D) dgv.MultiSelect" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (dgv.RowHeadersVisible): RowHeadersVisible satır başlıklarını gizler, hücre içi hata simgesini etkilemez.", "Yanlış Seçenek Açıklaması (dgv.EnableHeadersVisualStyles): EnableHeadersVisualStyles sütun başlığı görsel temasını belirler.", "Yanlış Seçenek Açıklaması (dgv.MultiSelect): MultiSelect çoklu satır/hücre seçimiyle ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT AdSoyad FROM Komutanlar WHERE CepheID IN (SELECT CepheID FROM Cepheler WHERE Aciklama LIKE '%Anzak%') sorgusu hangi işlemi gerçekleştirir?",
                    SikA = "Açıklamasında 'Anzak' kelimesi geçmeyen cephelerdeki komutanları listeler.",
                    SikB = "Açıklamasında 'Anzak' kelimesi geçen cephelerde görev yapan komutanların ad ve soyadlarını alt sorgu kullanarak listeler.",
                    SikC = "Tüm komutanları ve cephe açıklamalarını birleştirir.",
                    SikD = "Sadece 1 numaralı cephedeki komutanları listeler.",
                    Secenekler = new[] { "A) Açıklamasında 'Anzak' kelimesi geçmeyen cephelerdeki komutanları listeler.", "B) Açıklamasında 'Anzak' kelimesi geçen cephelerde görev yapan komutanların ad ve soyadlarını alt sorgu kullanarak listeler.", "C) Tüm komutanları ve cephe açıklamalarını birleştirir.", "D) Sadece 1 numaralı cephedeki komutanları listeler." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Açıklamasında 'Anzak' kelimesi geçmeyen cephelerdeki komutanları listeler.): NOT LIKE yerine LIKE kullanıldığı için 'Anzak' geçen cepheler seçilir.", "Yanlış Seçenek Açıklaması (Tüm komutanları ve cephe açıklamalarını birleştirir.): JOIN kullanılmadığı için cephe açıklamaları sonuç sütunlarında yer almaz.", "Yanlış Seçenek Açıklaması (Sadece 1 numaralı cephedeki komutanları listeler.): Alt sorgu koşula uyan tüm CepheID değerlerini döndürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de satırları gizlemeden (Visible = false) önce dgv.CurrentCell = null; yapmanın temel amacı nedir?",
                    SikA = "Tüm satırların seçimini kalıcı olarak silmek",
                    SikB = "Geçerli hücrenin (CurrentCell) gizlenecek satır üzerinde kalıp hata (InvalidOperationException veya görünmeyen aktif hücre) üretmesini engellemek",
                    SikC = "DataTable içindeki veriyi temizlemek",
                    SikD = "Sütun başlıklarını gizlemek",
                    Secenekler = new[] { "A) Tüm satırların seçimini kalıcı olarak silmek", "B) Geçerli hücrenin (CurrentCell) gizlenecek satır üzerinde kalıp hata (InvalidOperationException veya görünmeyen aktif hücre) üretmesini engellemek", "C) DataTable içindeki veriyi temizlemek", "D) Sütun başlıklarını gizlemek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm satırların seçimini kalıcı olarak silmek): CurrentCell = null aktif odak hücresini kaldırır, kayıtları silmez.", "Yanlış Seçenek Açıklaması (DataTable içindeki veriyi temizlemek): DataTable verisine dokunulmaz.", "Yanlış Seçenek Açıklaması (Sütun başlıklarını gizlemek): Sütun başlıklarını gizleyen özellik ColumnHeadersVisible'dır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT TOP 1 KategoriAdi FROM tblKategoriler K LEFT JOIN tblKitaplar B ON K.KategoriID = B.KategoriID GROUP BY KategoriAdi ORDER BY COUNT(B.KitapID) ASC sorgusu neyi bulur?",
                    SikA = "En çok kitaba sahip kategoriyi",
                    SikB = "En az kitaba sahip (hiç kitabı olmayanlar dahil 0 kitapla en başta gelecek şekilde) kategorinin adını",
                    SikC = "Kitap sayısı en az 1 olan en eski kategoriyi",
                    SikD = "Tüm kategorilerin kitap ortalamasını",
                    Secenekler = new[] { "A) En çok kitaba sahip kategoriyi", "B) En az kitaba sahip (hiç kitabı olmayanlar dahil 0 kitapla en başta gelecek şekilde) kategorinin adını", "C) Kitap sayısı en az 1 olan en eski kategoriyi", "D) Tüm kategorilerin kitap ortalamasını" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (En çok kitaba sahip kategoriyi): ORDER BY COUNT(B.KitapID) ASC küçükten büyüğe sıraladığı için en çok değil en az kitabı olanı getirir.", "Yanlış Seçenek Açıklaması (Kitap sayısı en az 1 olan en eski kategoriyi): LEFT JOIN ve COUNT(B.KitapID) kullanıldığı için 0 kitabı olan kategoriler en üstte yer alır.", "Yanlış Seçenek Açıklaması (Tüm kategorilerin kitap ortalamasını): Sorguda AVG fonksiyonu bulunmamaktadır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de UserDeletingRow olayı hangi durumda tetiklenir ve silme işlemi kullanıcı onay vermezse nasıl iptal edilir?",
                    SikA = "Kodla Rows.Remove() çağrıldığında tetiklenir; return; ile iptal edilir.",
                    SikB = "AllowUserToDeleteRows = true iken kullanıcı klavyeden Delete tuşuna basıp satır silmek üzereyken tetiklenir; e.Cancel = true; atanarak iptal edilir.",
                    SikC = "Rows.Clear() çağrıldığında tetiklenir; CancelEdit() ile iptal edilir.",
                    SikD = "Hücre içeriği silindiğinde tetiklenir; e.ThrowException = false; ile iptal edilir.",
                    Secenekler = new[] { "A) Kodla Rows.Remove() çağrıldığında tetiklenir; return; ile iptal edilir.", "B) AllowUserToDeleteRows = true iken kullanıcı klavyeden Delete tuşuna basıp satır silmek üzereyken tetiklenir; e.Cancel = true; atanarak iptal edilir.", "C) Rows.Clear() çağrıldığında tetiklenir; CancelEdit() ile iptal edilir.", "D) Hücre içeriği silindiğinde tetiklenir; e.ThrowException = false; ile iptal edilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kodla Rows.Remove() çağrıldığında tetiklenir; return; ile iptal edilir.): Kodla yapılan silmelerde UserDeletingRow tetiklenmez, bu olay kullanıcı arayüzü etkileşimine özeldir.", "Yanlış Seçenek Açıklaması (Rows.Clear() çağrıldığında tetiklenir; CancelEdit() ile iptal edilir.): Rows.Clear() kullanıcı silme olayını tetiklemez.", "Yanlış Seçenek Açıklaması (Hücre içeriği silindiğinde tetiklenir; e.ThrowException = false; ile iptal edilir.): UserDeletingRow iptali e.Cancel = true ile yapılır, e.ThrowException DataError olayına aittir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SQL’de INNER JOIN ile WHERE tablo1.id = tablo2.id şeklindeki eski tarz birleştirme karşılaştırıldığında neden açıkça INNER JOIN ... ON ... sözdizimi tercih edilir?",
                    SikA = "Eski tarz birleştirme SQL Server'da çalışmaz.",
                    SikB = "INNER JOIN ... ON birleştirme koşulu ile filtreleme (WHERE) koşulunu birbirinden ayırarak okunabilirliği artırır ve ON koşulunun unutulup yanlışlıkla CROSS JOIN (Kartezyen patlama) oluşmasını önler.",
                    SikC = "INNER JOIN daha az bellek kullanır.",
                    SikD = "WHERE ile yapılan birleştirmelerde GROUP BY kullanılamaz.",
                    Secenekler = new[] { "A) Eski tarz birleştirme SQL Server'da çalışmaz.", "B) INNER JOIN ... ON birleştirme koşulu ile filtreleme (WHERE) koşulunu birbirinden ayırarak okunabilirliği artırır ve ON koşulunun unutulup yanlışlıkla CROSS JOIN (Kartezyen patlama) oluşmasını önler.", "C) INNER JOIN daha az bellek kullanır.", "D) WHERE ile yapılan birleştirmelerde GROUP BY kullanılamaz." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Eski tarz birleştirme SQL Server'da çalışmaz.): Eski tarz virgüllü birleştirme sözdizimi SQL Server'da çalışır ancak önerilmez.", "Yanlış Seçenek Açıklaması (INNER JOIN daha az bellek kullanır.): Sorgu planlayıcısı her iki yazımı da benzer şekilde optimize eder, temel fark güvenlik ve okunabilirliktir.", "Yanlış Seçenek Açıklaması (WHERE ile yapılan birleştirmelerde GROUP BY kullanılamaz.): WHERE ile yapılan birleştirmelerde de GROUP BY kullanılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT Y.YazarAdi FROM tblYazarlar Y INNER JOIN tblKitaplar K ON Y.YazarID = K.YazarID GROUP BY Y.YazarID, Y.YazarAdi HAVING COUNT(DISTINCT K.KategoriID) > 1 sorgusu neyi listeler?",
                    SikA = "Sadece tek bir kategoride birden fazla kitabı olan yazarları",
                    SikB = "Birden fazla farklı kategoride kitabı bulunan yazarların adlarını",
                    SikC = "Toplam kitap sayısı 1'den fazla olan tüm yazarları",
                    SikD = "Hiç kitabı olmayan yazarları",
                    Secenekler = new[] { "A) Sadece tek bir kategoride birden fazla kitabı olan yazarları", "B) Birden fazla farklı kategoride kitabı bulunan yazarların adlarını", "C) Toplam kitap sayısı 1'den fazla olan tüm yazarları", "D) Hiç kitabı olmayan yazarları" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece tek bir kategoride birden fazla kitabı olan yazarları): DISTINCT K.KategoriID kullanıldığı için aynı kategorideki birden fazla kitap tek kategori olarak sayılır.", "Yanlış Seçenek Açıklaması (Toplam kitap sayısı 1'den fazla olan tüm yazarları): COUNT(K.KitapID) yerine COUNT(DISTINCT K.KategoriID) yazıldığı için farklı kategori sayısı kontrol edilir.", "Yanlış Seçenek Açıklaması (Hiç kitabı olmayan yazarları): INNER JOIN kullanıldığı için kitabı olmayan yazarlar sonuçta yer almaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de bir sütunun ValueType özelliği typeof(int) olarak ayarlandığında, kullanıcı hücreye \"abc\" yazıp Enter’a basarsa olay akışı nasıl gerçekleşir?",
                    SikA = "CellEndEdit normal şekilde çalışır ve hücreye \"abc\" yazılır.",
                    SikB = "Izgara değeri int'e çeviremediği için DataError olayı tetiklenir ve geçerli bir değer girilmeden veya Esc ile iptal edilmeden kullanıcı hücreden çıkamaz.",
                    SikC = "Değer otomatik olarak 0 yapılır.",
                    SikD = "Program doğrudan kapanır.",
                    Secenekler = new[] { "A) CellEndEdit normal şekilde çalışır ve hücreye \"abc\" yazılır.", "B) Izgara değeri int'e çeviremediği için DataError olayı tetiklenir ve geçerli bir değer girilmeden veya Esc ile iptal edilmeden kullanıcı hücreden çıkamaz.", "C) Değer otomatik olarak 0 yapılır.", "D) Program doğrudan kapanır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellEndEdit normal şekilde çalışır ve hücreye \"abc\" yazılır.): ValueType typeof(int) olduğu için metin değeri doğrudan kabul edilmez.", "Yanlış Seçenek Açıklaması (Değer otomatik olarak 0 yapılır.): SQL veya DataGridView geçersiz metni otomatik olarak 0'a dönüştürmez, DataError tetikler.", "Yanlış Seçenek Açıklaması (Program doğrudan kapanır.): DataError olayı işlenmezse varsayılan hata iletişim kutusu gösterilir, uygulama doğrudan kapanmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT o.Ad, o.Soyad, AVG((k.Vize + k.Final) / 2.0) AS GenelOrtalama FROM Ogrenciler o INNER JOIN Kayitlar k ON o.OgrenciID = k.OgrenciID GROUP BY o.OgrenciID, o.Ad, o.Soyad HAVING AVG((k.Vize + k.Final) / 2.0) > 60 sorgusunda neden 2 yerine 2.0 kullanılmıştır?",
                    SikA = "2 yazılırsa sözdizimi hatası oluşur.",
                    SikB = "Vize ve Final INT türünde olduğu için 2'ye bölündüğünde SQL Server tam sayı bölmesi (integer division) yapıp ondalık kısmı atar; 2.0 ise sonucu ondalıklı (numeric/float) olarak doğru hesaplar.",
                    SikC = "AVG fonksiyonu sadece ondalıklı sayılarla çalışır.",
                    SikD = "HAVING içinde tam sayı kullanılamaz.",
                    Secenekler = new[] { "A) 2 yazılırsa sözdizimi hatası oluşur.", "B) Vize ve Final INT türünde olduğu için 2'ye bölündüğünde SQL Server tam sayı bölmesi (integer division) yapıp ondalık kısmı atar; 2.0 ise sonucu ondalıklı (numeric/float) olarak doğru hesaplar.", "C) AVG fonksiyonu sadece ondalıklı sayılarla çalışır.", "D) HAVING içinde tam sayı kullanılamaz." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (2 yazılırsa sözdizimi hatası oluşur.): 2 yazılması sözdizimi hatası vermez ancak küsuratlı ortalamaları aşağı yuvarlar.", "Yanlış Seçenek Açıklaması (AVG fonksiyonu sadece ondalıklı sayılarla çalışır.): AVG fonksiyonu tam sayılarla da çalışır fakat tam sayı girişlerde tam sayı sonuç döndürür.", "Yanlış Seçenek Açıklaması (HAVING içinde tam sayı kullanılamaz.): HAVING yan tümcesinde tam sayılar sorunsuz kullanılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de \"Renk takılı kalıyor\" hatası (koşul sağlandığında satır kırmızı oluyor ama koşul düzeldiğinde kırmızı kalmaya devam ediyor) neden oluşur ve nasıl çözülür?",
                    SikA = "CellFormatting kullanıldığı için oluşur; Rows.Add içinde renk verilmelidir.",
                    SikB = "Koşulun yalnızca if (true) dalında renk atanıp else (false) dalında Color.Empty ile eski stil geri alınmadığı için oluşur; koşulun iki dalında da atama yapılmalıdır.",
                    SikC = "SelectionBackColor ayarlanmadığı için oluşur.",
                    SikD = "ReadOnly true olduğu için renk değişmez.",
                    Secenekler = new[] { "A) CellFormatting kullanıldığı için oluşur; Rows.Add içinde renk verilmelidir.", "B) Koşulun yalnızca if (true) dalında renk atanıp else (false) dalında Color.Empty ile eski stil geri alınmadığı için oluşur; koşulun iki dalında da atama yapılmalıdır.", "C) SelectionBackColor ayarlanmadığı için oluşur.", "D) ReadOnly true olduğu için renk değişmez." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellFormatting kullanıldığı için oluşur; Rows.Add içinde renk verilmelidir.): CellFormatting zaten önerilen çözümdür; sorun else dalında rengin sıfırlanmamasından kaynaklanır.", "Yanlış Seçenek Açıklaması (SelectionBackColor ayarlanmadığı için oluşur.): SelectionBackColor seçili satır rengidir, koşul kalktığında normal arka plan rengini sıfırlamaz.", "Yanlış Seçenek Açıklaması (ReadOnly true olduğu için renk değişmez.): ReadOnly özelliği hücre stilinin değiştirilmesini engellemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "ALTER TABLE Ogrenciler DROP COLUMN Telefon komutu çalıştırılmadan önce Telefon sütunu üzerinde bir DEFAULT veya CHECK kısıtlaması varsa SQL Server nasıl davranır?",
                    SikA = "Kısıtlamayı otomatik siler ve sütunu kaldırır.",
                    SikB = "Sütuna bağlı nesne/kısıtlama olduğu için hata verir; önce ALTER TABLE Ogrenciler DROP CONSTRAINT KısıtlamaAdi ile kısıtlamanın kaldırılması gerekir.",
                    SikC = "Sütunun içindeki verileri siler ama sütunu bırakır.",
                    SikD = "Kısıtlamayı başka bir sütuna aktarır.",
                    Secenekler = new[] { "A) Kısıtlamayı otomatik siler ve sütunu kaldırır.", "B) Sütuna bağlı nesne/kısıtlama olduğu için hata verir; önce ALTER TABLE Ogrenciler DROP CONSTRAINT KısıtlamaAdi ile kısıtlamanın kaldırılması gerekir.", "C) Sütunun içindeki verileri siler ama sütunu bırakır.", "D) Kısıtlamayı başka bir sütuna aktarır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kısıtlamayı otomatik siler ve sütunu kaldırır.): SQL Server bağımlı kısıtlamaları otomatik olarak silmez, önce açıkça kaldırılmasını ister.", "Yanlış Seçenek Açıklaması (Sütunun içindeki verileri siler ama sütunu bırakır.): Hata oluştuğu için işlem geri alınır, veriler silinmez.", "Yanlış Seçenek Açıklaması (Kısıtlamayı başka bir sütuna aktarır.): Kısıtlamalar başka sütuna aktarılmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de tüm tabloyu tek bir düğmeyle panoya kopyalamak (SelectAll + GetClipboardContent) isterken ızgaranın MultiSelect özelliği false ise ne yapılmalıdır?",
                    SikA = "SelectAll() tek başına yeterlidir, MultiSelect önemli değildir.",
                    SikB = "SelectAll() çoklu seçim gerektirdiği için kopyalama öncesinde dgv.MultiSelect = true; yapılıp GetClipboardContent() alındıktan sonra tekrar dgv.MultiSelect = false; yapılmalıdır.",
                    SikC = "SelectionMode CellSelect yapılmalıdır.",
                    SikD = "Panoya kopyalama sadece Ctrl+C ile çalışır, kodla yapılamaz.",
                    Secenekler = new[] { "A) SelectAll() tek başına yeterlidir, MultiSelect önemli değildir.", "B) SelectAll() çoklu seçim gerektirdiği için kopyalama öncesinde dgv.MultiSelect = true; yapılıp GetClipboardContent() alındıktan sonra tekrar dgv.MultiSelect = false; yapılmalıdır.", "C) SelectionMode CellSelect yapılmalıdır.", "D) Panoya kopyalama sadece Ctrl+C ile çalışır, kodla yapılamaz." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SelectAll() tek başına yeterlidir, MultiSelect önemli değildir.): MultiSelect = false iken SelectAll() tüm satırları seçemez.", "Yanlış Seçenek Açıklaması (SelectionMode CellSelect yapılmalıdır.): SelectionMode ayarı MultiSelect = false kısıtlamasını ortadan kaldırmaz.", "Yanlış Seçenek Açıklaması (Panoya kopyalama sadece Ctrl+C ile çalışır, kodla yapılamaz.): SelectAll() ve GetClipboardContent() metotlarıyla kod üzerinden panoya kopyalama yapılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT Y.YazarAdi FROM tblYazarlar Y INNER JOIN tblKitaplar K ON Y.YazarID = K.YazarID GROUP BY Y.YazarID, Y.YazarAdi HAVING COUNT(K.KitapID) = 1 sorgusu ile LEFT JOIN kullanılarak yazılan aynı sorgu arasındaki fark nedir?",
                    SikA = "İkisi de tamamen aynı sonucu verir.",
                    SikB = "INNER JOIN ve COUNT(K.KitapID) = 1 yalnızca tam olarak 1 kitabı olan yazarları getirir; LEFT JOIN kullanıldığında da COUNT(K.KitapID) kitabı olmayanları 0 sayacağı için yine 1 kitabı olanları getirir (ancak COUNT(*) kullanılırsa kitabı olmayanlar da yanlışlıkla 1 sayılıp listeye girer).",
                    SikC = "LEFT JOIN ile HAVING kullanılamaz.",
                    SikD = "INNER JOIN 1'den fazla kitabı olanları da getirir.",
                    Secenekler = new[] { "A) İkisi de tamamen aynı sonucu verir.", "B) INNER JOIN ve COUNT(K.KitapID) = 1 yalnızca tam olarak 1 kitabı olan yazarları getirir; LEFT JOIN kullanıldığında da COUNT(K.KitapID) kitabı olmayanları 0 sayacağı için yine 1 kitabı olanları getirir (ancak COUNT(*) kullanılırsa kitabı olmayanlar da yanlışlıkla 1 sayılıp listeye girer).", "C) LEFT JOIN ile HAVING kullanılamaz.", "D) INNER JOIN 1'den fazla kitabı olanları da getirir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İkisi de tamamen aynı sonucu verir.): COUNT(*) kullanılırsa LEFT JOIN sonucundaki NULL satırlar da 1 sayılarak farklı sonuç çıkar.", "Yanlış Seçenek Açıklaması (LEFT JOIN ile HAVING kullanılamaz.): LEFT JOIN ile GROUP BY ve HAVING birlikte kullanılabilir.", "Yanlış Seçenek Açıklaması (INNER JOIN 1'den fazla kitabı olanları da getirir.): HAVING COUNT(K.KitapID) = 1 şartı yalnızca tam 1 kitabı olanları filtreler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView’de DataGridViewTextBoxColumn dışında kalan CheckBox, Button, ComboBox gibi sütun türlerinin varsayılan SortMode değeri nedir?",
                    SikA = "Automatic",
                    SikB = "NotSortable",
                    SikC = "Programmatic",
                    SikD = "Descending",
                    Secenekler = new[] { "A) Automatic", "B) NotSortable", "C) Programmatic", "D) Descending" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Automatic): Automatic varsayılanı yalnızca DataGridViewTextBoxColumn için geçerlidir.", "Yanlış Seçenek Açıklaması (Programmatic): Programmatic sıralama kodla Sort() çağrıldığında kullanılır, bu sütunların varsayılanı NotSortable'dır.", "Yanlış Seçenek Açıklaması (Descending): Descending bir sıralama yönüdür (SortOrder), SortMode değeri değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "Bir veritabanında hierarchyid veri tipi hangi tür verileri modellemek için tasarlanmıştır?",
                    SikA = "İki nokta arasındaki coğrafi mesafeleri",
                    SikB = "Şirket organizasyon şeması, kategori-alt kategori veya klasör yapısı gibi ağaç (hiyerarşik) veri modellerini",
                    SikC = "Büyük boyutlu resim ve video dosyalarını",
                    SikD = "Çok dilli metinleri",
                    Secenekler = new[] { "A) İki nokta arasındaki coğrafi mesafeleri", "B) Şirket organizasyon şeması, kategori-alt kategori veya klasör yapısı gibi ağaç (hiyerarşik) veri modellerini", "C) Büyük boyutlu resim ve video dosyalarını", "D) Çok dilli metinleri" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İki nokta arasındaki coğrafi mesafeleri): Coğrafi koordinat ve mesafe hesaplamaları için geography veri tipi kullanılır.", "Yanlış Seçenek Açıklaması (Büyük boyutlu resim ve video dosyalarını): Büyük ikilik dosyalar için varbinary(max) kullanılır.", "Yanlış Seçenek Açıklaması (Çok dilli metinleri): Çok dilli metinler için nvarchar veri tipi kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "SELECT D.dersAd, AVG(N.sinav1) AS OrtSinav1 FROM tblDersler D LEFT JOIN tblNotlar N ON D.dersId = N.ders GROUP BY D.dersId, D.dersAd sorgusunda henüz hiç sınav notu girilmemiş bir ders için OrtSinav1 sütunu hangi değeri döndürür?",
                    SikA = "0",
                    SikB = "NULL (AVG fonksiyonu boş kümede veya tüm değerler NULL ise NULL döndürür)",
                    SikC = "Hata verir",
                    SikD = "-1",
                    Secenekler = new[] { "A) 0", "B) NULL (AVG fonksiyonu boş kümede veya tüm değerler NULL ise NULL döndürür)", "C) Hata verir", "D) -1" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (0): SQL kümeleme fonksiyonları boş/NULL kümeyi 0 olarak değil NULL olarak değerlendirir.", "Yanlış Seçenek Açıklaması (Hata verir): NULL değerler kümeleme fonksiyonları tarafından yok sayılır, hata üretmez.", "Yanlış Seçenek Açıklaması (-1): Sorgu -1 döndürmez, eşleşen not yoksa NULL döndürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "Bağlı bir DataGridView’de BindingSource.Find(\"IpAdresi\", \"10.10.20.9\") metodu aranan değeri bulamadığında hangi değeri döndürür ve bulduğunda döndürdüğü indeks neyi ifade eder?",
                    SikA = "Bulamazsa 0 döner; bulursa DataTable içindeki sırayı döner.",
                    SikB = "Bulamazsa -1 döner; bulursa mevcut filtre ve sıralama uygulanmış görünüm (BindingSource) içindeki satır sırasını (Position) döner.",
                    SikC = "Bulamazsa null döner; bulursa DataRow nesnesini döner.",
                    SikD = "Bulamazsa hata fırlatır.",
                    Secenekler = new[] { "A) Bulamazsa 0 döner; bulursa DataTable içindeki sırayı döner.", "B) Bulamazsa -1 döner; bulursa mevcut filtre ve sıralama uygulanmış görünüm (BindingSource) içindeki satır sırasını (Position) döner.", "C) Bulamazsa null döner; bulursa DataRow nesnesini döner.", "D) Bulamazsa hata fırlatır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bulamazsa 0 döner; bulursa DataTable içindeki sırayı döner.): Bulamadığında 0 değil -1 döner; 0 geçerli ilk satır indeksidir.", "Yanlış Seçenek Açıklaması (Bulamazsa null döner; bulursa DataRow nesnesini döner.): Find metodu nesne değil tam sayı (int) indeks değeri döndürür.", "Yanlış Seçenek Açıklaması (Bulamazsa hata fırlatır.): Kayıt bulunamadığında istisna fırlatılmaz, -1 döndürülür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Zor",
                    SoruMetni = "İlişkisel veritabanı tasarımında indeksleme (Indexing) ve veri tipi uyumu açısından JOIN performansı için en kritik kural hangisidir?",
                    SikA = "JOIN yapılan tablolarda mutlaka SELECT * kullanılmalıdır.",
                    SikB = "Birleştirme yapılan ortak alanların (Primary Key / Foreign Key) veri tipleri birebir aynı olmalı ve bu alanlar üzerinde indeks bulunmalıdır.",
                    SikC = "Tüm sütunlar NVARCHAR(MAX) olarak tanımlanmalıdır.",
                    SikD = "INNER JOIN yerine her zaman FULL OUTER JOIN tercih edilmelidir.",
                    Secenekler = new[] { "A) JOIN yapılan tablolarda mutlaka SELECT * kullanılmalıdır.", "B) Birleştirme yapılan ortak alanların (Primary Key / Foreign Key) veri tipleri birebir aynı olmalı ve bu alanlar üzerinde indeks bulunmalıdır.", "C) Tüm sütunlar NVARCHAR(MAX) olarak tanımlanmalıdır.", "D) INNER JOIN yerine her zaman FULL OUTER JOIN tercih edilmelidir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (JOIN yapılan tablolarda mutlaka SELECT * kullanılmalıdır.): SELECT * gereksiz sütunları taşıyarak performansı düşürür, kural değildir.", "Yanlış Seçenek Açıklaması (Tüm sütunlar NVARCHAR(MAX) olarak tanımlanmalıdır.): Tüm sütunları NVARCHAR(MAX) yapmak indekslemeyi ve bellek kullanımını olumsuz etkiler.", "Yanlış Seçenek Açıklaması (INNER JOIN yerine her zaman FULL OUTER JOIN tercih edilmelidir.): FULL OUTER JOIN tüm kayıtları taradığı için genellikle INNER JOIN'den daha maliyetlidir." }
                }
            };
        }
    }
}
namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class VeriTabaniAraSinavSorulari
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "İlişkisel bir veritabanı tasarlanırken tekrar eden verilerin ayrı tablolara bölünüp Primary Key ve Foreign Key ile ilişkilendirilmesinin (normalizasyon) temel amacı nedir?",
                    SikA = "Sorgu yazımını tamamen ortadan kaldırmak",
                    SikB = "Veri bütünlüğünü korumak, gereksiz veri tekrarını ve ekleme-güncelleme-silme anomalilerini önlemek",
                    SikC = "Tüm sütunları NVARCHAR(MAX) tipinde saklamak",
                    SikD = "Tablolara indeks ekleme ihtiyacını kaldırmak",
                    Secenekler = new[] { "A) Sorgu yazımını tamamen ortadan kaldırmak", "B) Veri bütünlüğünü korumak, gereksiz veri tekrarını ve ekleme-güncelleme-silme anomalilerini önlemek", "C) Tüm sütunları NVARCHAR(MAX) tipinde saklamak", "D) Tablolara indeks ekleme ihtiyacını kaldırmak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sorgu yazımını tamamen ortadan kaldırmak): Normalizasyon sorgu ihtiyacını kaldırmaz, aksine JOIN ile ilişkili sorgulamayı düzenli hale getirir.", "Yanlış Seçenek Açıklaması (Tüm sütunları NVARCHAR(MAX) tipinde saklamak): Veri tipi seçimi normalizasyonun değil fiziksel alan optimizasyonunun konusudur.", "Yanlış Seçenek Açıklaması (Tablolara indeks ekleme ihtiyacını kaldırmak): İlişkisel tablolarda Foreign Key sütunlarının indekslenmesi sorgu performansı için önemini korur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL Server'da CREATE TABLE Siparisler (SiparisID INT IDENTITY(100, 5) PRIMARY KEY) komutuyla oluşturulan tabloya ilk üç kayıt eklendiğinde SiparisID değerleri sırasıyla ne olur?",
                    SikA = "1, 2, 3",
                    SikB = "100, 105, 110",
                    SikC = "105, 110, 115",
                    SikD = "100, 101, 102",
                    Secenekler = new[] { "A) 1, 2, 3", "B) 100, 105, 110", "C) 105, 110, 115", "D) 100, 101, 102" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (1, 2, 3): IDENTITY(100, 5) başlangıç değerini 1 değil 100 olarak belirler.", "Yanlış Seçenek Açıklaması (105, 110, 115): İlk kayıt başlangıç değeri olan 100 ile eklenir, artış miktarı ikinci kayıttan itibaren uygulanır.", "Yanlış Seçenek Açıklaması (100, 101, 102): Artış adımı 1 değil 5 olarak tanımlandığı için değerler beşer beşer artar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de SELECT, FROM, WHERE, GROUP BY, HAVING ve ORDER BY ifadelerinin mantıksal yürütme sırası hangi seçenekte doğru verilmiştir?",
                    SikA = "SELECT -> FROM -> WHERE -> GROUP BY -> HAVING -> ORDER BY",
                    SikB = "FROM -> WHERE -> GROUP BY -> HAVING -> SELECT -> ORDER BY",
                    SikC = "FROM -> GROUP BY -> WHERE -> SELECT -> HAVING -> ORDER BY",
                    SikD = "WHERE -> FROM -> SELECT -> GROUP BY -> ORDER BY -> HAVING",
                    Secenekler = new[] { "A) SELECT -> FROM -> WHERE -> GROUP BY -> HAVING -> ORDER BY", "B) FROM -> WHERE -> GROUP BY -> HAVING -> SELECT -> ORDER BY", "C) FROM -> GROUP BY -> WHERE -> SELECT -> HAVING -> ORDER BY", "D) WHERE -> FROM -> SELECT -> GROUP BY -> ORDER BY -> HAVING" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SELECT -> FROM -> WHERE -> GROUP BY -> HAVING -> ORDER BY): SELECT ifadesi yazım olarak en başta olsa da mantıksal olarak FROM, WHERE, GROUP BY ve HAVING adımlarından sonra değerlendirilir.", "Yanlış Seçenek Açıklaması (FROM -> GROUP BY -> WHERE -> SELECT -> HAVING -> ORDER BY): WHERE filtresi satırları gruplamadan önce süzer, bu nedenle GROUP BY adımından önce çalışır.", "Yanlış Seçenek Açıklaması (WHERE -> FROM -> SELECT -> GROUP BY -> ORDER BY -> HAVING): Veri kaynağı belirlenmeden (FROM) satır filtrelemesi (WHERE) yapılamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir öğrencinin aldığı tüm derslerin genel not ortalamasını hesaplamak isteyen bir geliştirici, SELECT OgrenciID, AVG(NotDegeri) FROM Notlar sorgusunu çalıştırdığında SQL Server neden hata verir?",
                    SikA = "AVG fonksiyonu INT veri tipinde çalışmadığı için",
                    SikB = "SELECT listesinde kümeleme fonksiyonu (AVG) yanında yer alan OgrenciID sütunu GROUP BY yan tümcesine eklenmediği için",
                    SikC = "Notlar tablosunda ORDER BY kullanılmadığı için",
                    SikD = "AVG yerine SUM kullanılması zorunlu olduğu için",
                    Secenekler = new[] { "A) AVG fonksiyonu INT veri tipinde çalışmadığı için", "B) SELECT listesinde kümeleme fonksiyonu (AVG) yanında yer alan OgrenciID sütunu GROUP BY yan tümcesine eklenmediği için", "C) Notlar tablosunda ORDER BY kullanılmadığı için", "D) AVG yerine SUM kullanılması zorunlu olduğu için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AVG fonksiyonu INT veri tipinde çalışmadığı için): AVG fonksiyonu tam sayı sütunlarda çalışır ve tam sayı ortalama döndürür.", "Yanlış Seçenek Açıklaması (Notlar tablosunda ORDER BY kullanılmadığı için): Kümeleme sorgularında ORDER BY kullanımı isteğe bağlıdır, zorunluluk değildir.", "Yanlış Seçenek Açıklaması (AVG yerine SUM kullanılması zorunlu olduğu için): Ortalama hesaplamak için AVG standart kümeleme fonksiyonudur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "WHERE yan tümcesi ile HAVING yan tümcesi arasındaki temel fark nedir?",
                    SikA = "WHERE sadece metin sütunlarında, HAVING sadece sayısal sütunlarda çalışır.",
                    SikB = "WHERE gruplama öncesinde tekil satırları filtrelerken, HAVING GROUP BY ile oluşturulan grupları ve kümeleme fonksiyonu sonuçlarını filtreler.",
                    SikC = "HAVING komutu DELETE ve UPDATE sorgularında da kullanılabilir.",
                    SikD = "Aralarında hiçbir işlevsel fark yoktur, birbirinin yerine kullanılabilir.",
                    Secenekler = new[] { "A) WHERE sadece metin sütunlarında, HAVING sadece sayısal sütunlarda çalışır.", "B) WHERE gruplama öncesinde tekil satırları filtrelerken, HAVING GROUP BY ile oluşturulan grupları ve kümeleme fonksiyonu sonuçlarını filtreler.", "C) HAVING komutu DELETE ve UPDATE sorgularında da kullanılabilir.", "D) Aralarında hiçbir işlevsel fark yoktur, birbirinin yerine kullanılabilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (WHERE sadece metin sütunlarında, HAVING sadece sayısal sütunlarda çalışır.): Her iki yan tümce de hem metinsel hem sayısal ifadeleri değerlendirebilir.", "Yanlış Seçenek Açıklaması (HAVING komutu DELETE ve UPDATE sorgularında da kullanılabilir.): HAVING yalnızca GROUP BY veya kümeleme içeren SELECT sorgularında geçerlidir.", "Yanlış Seçenek Açıklaması (Aralarında hiçbir işlevsel fark yoktur, birbirinin yerine kullanılabilir.): Satır düzeyinde filtreleme ile grup düzeyinde filtreleme farklı yürütme aşamalarında gerçekleşir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SELECT YazarAdi FROM tblYazarlar Y LEFT JOIN tblKitaplar K ON Y.YazarID = K.YazarID WHERE K.KitapID IS NULL sorgusu ile NOT IN (SELECT YazarID FROM tblKitaplar) alt sorgusu karşılaştırıldığında kritik fark nedir?",
                    SikA = "LEFT JOIN sorgusu sadece kitabı olan yazarları getirir.",
                    SikB = "tblKitaplar.YazarID sütununda tek bir NULL değer bile varsa NOT IN alt sorgusu tüm satırlar için UNKNOWN döndürerek boş sonuç üretir; LEFT JOIN ... IS NULL ise güvenli çalışır.",
                    SikC = "NOT IN alt sorgusu çok daha hızlı çalışır ve NULL değerlerden etkilenmez.",
                    SikD = "LEFT JOIN sorgusu sözdizimi hatası verir.",
                    Secenekler = new[] { "A) LEFT JOIN sorgusu sadece kitabı olan yazarları getirir.", "B) tblKitaplar.YazarID sütununda tek bir NULL değer bile varsa NOT IN alt sorgusu tüm satırlar için UNKNOWN döndürerek boş sonuç üretir; LEFT JOIN ... IS NULL ise güvenli çalışır.", "C) NOT IN alt sorgusu çok daha hızlı çalışır ve NULL değerlerden etkilenmez.", "D) LEFT JOIN sorgusu sözdizimi hatası verir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (LEFT JOIN sorgusu sadece kitabı olan yazarları getirir.): WHERE K.KitapID IS NULL şartı kitabı olan yazarları eleyip yalnızca kitabı olmayanları getirir.", "Yanlış Seçenek Açıklaması (NOT IN alt sorgusu çok daha hızlı çalışır ve NULL değerlerden etkilenmez.): SQL üç değerli mantığında (TRUE, FALSE, UNKNOWN) x NOT IN (1, NULL) ifadesi daima UNKNOWN üretir.", "Yanlış Seçenek Açıklaması (LEFT JOIN sorgusu sözdizimi hatası verir.): Sorgu standart SQL sözdizimine tamamen uygundur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DELETE FROM tblOgrenciler WHERE BolumID = 3 komutu ile TRUNCATE TABLE tblOgrenciler komutu arasındaki farklardan hangisi doğrudur?",
                    SikA = "DELETE tablo yapısını siler, TRUNCATE sadece satırları siler.",
                    SikB = "DELETE işleminde WHERE ile koşullu silme yapılabilir ve IDENTITY sayacı korunurken; TRUNCATE tüm satırları siler, WHERE almaz ve IDENTITY sayacını sıfırlar.",
                    SikC = "TRUNCATE bir DML komutudur ve satır bazlı tetikleyicileri (Trigger) çalıştırır.",
                    SikD = "DELETE komutu yalnızca Primary Key sütunu olmayan tablolarda çalışır.",
                    Secenekler = new[] { "A) DELETE tablo yapısını siler, TRUNCATE sadece satırları siler.", "B) DELETE işleminde WHERE ile koşullu silme yapılabilir ve IDENTITY sayacı korunurken; TRUNCATE tüm satırları siler, WHERE almaz ve IDENTITY sayacını sıfırlar.", "C) TRUNCATE bir DML komutudur ve satır bazlı tetikleyicileri (Trigger) çalıştırır.", "D) DELETE komutu yalnızca Primary Key sütunu olmayan tablolarda çalışır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DELETE tablo yapısını siler, TRUNCATE sadece satırları siler.): Tablo şemasını veritabanından kaldıran komut DROP TABLE'dır.", "Yanlış Seçenek Açıklaması (TRUNCATE bir DML komutudur ve satır bazlı tetikleyicileri (Trigger) çalıştırır.): TRUNCATE bir DDL komutudur ve satır bazlı DELETE tetikleyicilerini ateşlemez.", "Yanlış Seçenek Açıklaması (DELETE komutu yalnızca Primary Key sütunu olmayan tablolarda çalışır.): DELETE Primary Key olsun veya olmasın tüm tablolarda çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL Server'da Türkçe karakter içeren ad ve soyad bilgilerini (örneğin 'Şükrü Çağlar') veri kaybı olmadan saklamak için hangi veri tipi tercih edilmelidir?",
                    SikA = "varchar(50)",
                    SikB = "nvarchar(50)",
                    SikC = "char(50)",
                    SikD = "varbinary(50)",
                    Secenekler = new[] { "A) varchar(50)", "B) nvarchar(50)", "C) char(50)", "D) varbinary(50)" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (varchar(50)): varchar Unicode olmayan karakter seti kullanır ve farklı collation ayarlarında Türkçe karakter bozulmasına yol açabilir.", "Yanlış Seçenek Açıklaması (char(50)): char hem Unicode değildir hem de kısa metinlerde sabit 50 bayt yer kaplayarak bellek israfı oluşturur.", "Yanlış Seçenek Açıklaması (varbinary(50)): varbinary metin değil ikilik (binary) ham veri saklamak içindir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "İki tablo arasında INNER JOIN ile FULL OUTER JOIN arasındaki temel fark nedir?",
                    SikA = "INNER JOIN yalnızca iki tabloda da eşleşen kayıtları döndürürken; FULL OUTER JOIN eşleşenlerin yanında hem sol hem sağ tablodaki eşleşmeyen tüm kayıtları (karşılıklarını NULL doldurarak) döndürür.",
                    SikB = "INNER JOIN yalnızca bire-bir ilişkilerde, FULL OUTER JOIN çoka-çok ilişkilerde çalışır.",
                    SikC = "FULL OUTER JOIN iki tablonun Kartezyen çarpımını üretir.",
                    SikD = "INNER JOIN NULL değerleri eşleştirir, FULL OUTER JOIN eşleştirmez.",
                    Secenekler = new[] { "A) INNER JOIN yalnızca iki tabloda da eşleşen kayıtları döndürürken; FULL OUTER JOIN eşleşenlerin yanında hem sol hem sağ tablodaki eşleşmeyen tüm kayıtları (karşılıklarını NULL doldurarak) döndürür.", "B) INNER JOIN yalnızca bire-bir ilişkilerde, FULL OUTER JOIN çoka-çok ilişkilerde çalışır.", "C) FULL OUTER JOIN iki tablonun Kartezyen çarpımını üretir.", "D) INNER JOIN NULL değerleri eşleştirir, FULL OUTER JOIN eşleştirmez." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (INNER JOIN yalnızca bire-bir ilişkilerde, FULL OUTER JOIN çoka-çok ilişkilerde çalışır.): Her iki birleştirme türü de ilişki kardinalitesinden bağımsız olarak ortak koşul üzerinde çalışır.", "Yanlış Seçenek Açıklaması (FULL OUTER JOIN iki tablonun Kartezyen çarpımını üretir.): Kartezyen çarpımı üreten birleştirme türü CROSS JOIN'dir.", "Yanlış Seçenek Açıklaması (INNER JOIN NULL değerleri eşleştirir, FULL OUTER JOIN eşleştirmez.): SQL'de eşitlik (=) operatörü ile yapılan JOIN işlemlerinde NULL değerler birbiriyle eşleşmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SELECT BolumID, COUNT(*) AS OgrenciSayisi FROM Ogrenciler GROUP BY BolumID HAVING COUNT(*) >= 5 ORDER BY OgrenciSayisi DESC sorgusu neyi listeler?",
                    SikA = "Öğrenci sayısı 5'ten az olan bölümleri artan sırada",
                    SikB = "En az 5 öğrencisi bulunan bölümleri, öğrenci sayısına göre çoktan aza doğru sıralı şekilde",
                    SikC = "Sistemdeki ilk 5 bölümü öğrenci numarasına göre",
                    SikD = "Hiç öğrencisi olmayan bölümleri",
                    Secenekler = new[] { "A) Öğrenci sayısı 5'ten az olan bölümleri artan sırada", "B) En az 5 öğrencisi bulunan bölümleri, öğrenci sayısına göre çoktan aza doğru sıralı şekilde", "C) Sistemdeki ilk 5 bölümü öğrenci numarasına göre", "D) Hiç öğrencisi olmayan bölümleri" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Öğrenci sayısı 5'ten az olan bölümleri artan sırada): HAVING COUNT(*) >= 5 koşulu 5 ve üzeri öğrenciyi seçer, ORDER BY ... DESC ise azalan sıralama yapar.", "Yanlış Seçenek Açıklaması (Sistemdeki ilk 5 bölümü öğrenci numarasına göre): Sorguda TOP 5 ifadesi yoktur, öğrenci sayısı eşiğini geçen tüm bölümler gelir.", "Yanlış Seçenek Açıklaması (Hiç öğrencisi olmayan bölümleri): COUNT(*) en az 5 şartına bağlı olduğu için 0 öğrencili bölümler elenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Windows Forms DataGridView kontrolünde AllowUserToAddRows = true iken kullanıcıya gösterilen en alttaki boş (*) satırı programatik olarak ayırt etmek için hangi özellik kontrol edilir?",
                    SikA = "satir.Selected",
                    SikB = "satir.IsNewRow",
                    SikC = "satir.ReadOnly",
                    SikD = "satir.Frozen",
                    Secenekler = new[] { "A) satir.Selected", "B) satir.IsNewRow", "C) satir.ReadOnly", "D) satir.Frozen" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (satir.Selected): Selected yalnızca satırın o an seçili olup olmadığını belirtir.", "Yanlış Seçenek Açıklaması (satir.ReadOnly): ReadOnly satırın düzenlemeye kapalı olup olmadığını belirler.", "Yanlış Seçenek Açıklaması (satir.Frozen): Frozen kaydırma sırasında satırın sabitlenip sabitlenmediğini kontrol eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView üzerinde CellClick olayında kullanıcı sütun başlığına tıkladığında e.RowIndex hangi değeri alır ve bu durum kontrol edilmezse ne olur?",
                    SikA = "0 değerini alır ve ilk satır seçilir.",
                    SikB = "-1 değerini alır ve dgv.Rows[e.RowIndex] erişiminde ArgumentOutOfRangeException hatası oluşur.",
                    SikC = "null değerini alır ve NullReferenceException oluşur.",
                    SikD = "Toplam satır sayısını alır ve son satır seçilir.",
                    Secenekler = new[] { "A) 0 değerini alır ve ilk satır seçilir.", "B) -1 değerini alır ve dgv.Rows[e.RowIndex] erişiminde ArgumentOutOfRangeException hatası oluşur.", "C) null değerini alır ve NullReferenceException oluşur.", "D) Toplam satır sayısını alır ve son satır seçilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (0 değerini alır ve ilk satır seçilir.): 0 indeksi başlık satırına değil ilk veri satırına aittir.", "Yanlış Seçenek Açıklaması (null değerini alır ve NullReferenceException oluşur.): e.RowIndex int değer tipidir, null olamaz; sütun başlığı tıklamasında -1 döner.", "Yanlış Seçenek Açıklaması (Toplam satır sayısını alır ve son satır seçilir.): Son veri satırının indeksi Rows.Count - 1'dir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de hücre düzenlemesi bittikten hemen sonra girilen yeni değeri doğrulamak veya yan sütundaki toplamı güncellemek için hangi olay kullanılır?",
                    SikA = "CellMouseEnter",
                    SikB = "CellValueChanged veya CellEndEdit",
                    SikC = "ColumnAdded",
                    SikD = "RowsRemoved",
                    Secenekler = new[] { "A) CellMouseEnter", "B) CellValueChanged veya CellEndEdit", "C) ColumnAdded", "D) RowsRemoved" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CellMouseEnter): CellMouseEnter yalnızca fare imleci hücre sınırına girdiğinde tetiklenir.", "Yanlış Seçenek Açıklaması (ColumnAdded): ColumnAdded ızgaraya yeni sütun eklendiğinde çalışır.", "Yanlış Seçenek Açıklaması (RowsRemoved): RowsRemoved ızgaradan satır silindiğinde tetiklenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView kontrolüne bir DataTable bağlamak için kullanılan BindingSource bileşeninin (dgv.DataSource = bs; bs.DataSource = tablo;) en önemli avantajı nedir?",
                    SikA = "Veritabanı sunucusunu otomatik olarak kurması",
                    SikB = "Alttaki DataTable verisini bozmadan Filter ile anlık arama/filtreleme, Sort ile sıralama ve Current ile aktif kayda güvenli erişim sağlaması",
                    SikC = "Tüm sütunları otomatik olarak gizlemesi",
                    SikD = "Sadece tek satırlık verileri gösterebilmesi",
                    Secenekler = new[] { "A) Veritabanı sunucusunu otomatik olarak kurması", "B) Alttaki DataTable verisini bozmadan Filter ile anlık arama/filtreleme, Sort ile sıralama ve Current ile aktif kayda güvenli erişim sağlaması", "C) Tüm sütunları otomatik olarak gizlemesi", "D) Sadece tek satırlık verileri gösterebilmesi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Veritabanı sunucusunu otomatik olarak kurması): BindingSource istemci tarafı veri bağlama aracıdır, sunucu kurulumu yapmaz.", "Yanlış Seçenek Açıklaması (Tüm sütunları otomatik olarak gizlemesi): Sütunlar varsayılan olarak görünür kalır.", "Yanlış Seçenek Açıklaması (Sadece tek satırlık verileri gösterebilmesi): BindingSource binlerce satırlık veri kümelerini yönetebilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de bir hücrenin arka plandaki gerçek nesne değeri ile ekranda kullanıcıya biçimlendirilmiş olarak görünen metni arasındaki ayrımı hangi iki özellik temsil eder?",
                    SikA = "Tag ve Name",
                    SikB = "Value ve FormattedValue",
                    SikC = "HeaderText ve DataPropertyName",
                    SikD = "Width ve FillWeight",
                    Secenekler = new[] { "A) Tag ve Name", "B) Value ve FormattedValue", "C) HeaderText ve DataPropertyName", "D) Width ve FillWeight" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tag ve Name): Tag özel nesne saklamak, Name bileşen adını tutmak için kullanılır.", "Yanlış Seçenek Açıklaması (HeaderText ve DataPropertyName): HeaderText sütun başlık metnini, DataPropertyName veri kaynağı alan adını belirler.", "Yanlış Seçenek Açıklaması (Width ve FillWeight): Width ve FillWeight sütun genişlik ayarlarıyla ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de BETWEEN operatörü nasıl çalışır? Örneğin WHERE Fiyat BETWEEN 100 AND 200 koşulu hangi kayıtları kapsar?",
                    SikA = "100'den büyük ve 200'den küçük kayıtları (sınırlar hariç)",
                    SikB = "100 ve 200 değerleri dahil olmak üzere bu aralıktaki tüm kayıtları (Fiyat >= 100 AND Fiyat <= 200)",
                    SikC = "Sadece 100 ve 200 değerine eşit olan kayıtları",
                    SikD = "100'den küçük veya 200'den büyük kayıtları",
                    Secenekler = new[] { "A) 100'den büyük ve 200'den küçük kayıtları (sınırlar hariç)", "B) 100 ve 200 değerleri dahil olmak üzere bu aralıktaki tüm kayıtları (Fiyat >= 100 AND Fiyat <= 200)", "C) Sadece 100 ve 200 değerine eşit olan kayıtları", "D) 100'den küçük veya 200'den büyük kayıtları" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (100'den büyük ve 200'den küçük kayıtları (sınırlar hariç)): SQL'de BETWEEN operatörü sınır değerlerini dışlamaz, her iki ucu da dahil eder.", "Yanlış Seçenek Açıklaması (Sadece 100 ve 200 değerine eşit olan kayıtları): Yalnızca uç değerleri almak için IN (100, 200) kullanılır.", "Yanlış Seçenek Açıklaması (100'den küçük veya 200'den büyük kayıtları): Aralık dışını almak için NOT BETWEEN 100 AND 200 yazılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SELECT DISTINCT Sehir FROM Musteriler sorgusunun işlevi nedir?",
                    SikA = "Musteriler tablosundaki Sehir sütununu siler.",
                    SikB = "Sehir sütunundaki tekrar eden değerleri tekilleştirerek her şehri sonuç listesinde yalnızca bir kez gösterir.",
                    SikC = "Şehir adlarını harf sayısına göre sıralar.",
                    SikD = "Sadece NULL olan şehir kayıtlarını listeler.",
                    Secenekler = new[] { "A) Musteriler tablosundaki Sehir sütununu siler.", "B) Sehir sütunundaki tekrar eden değerleri tekilleştirerek her şehri sonuç listesinde yalnızca bir kez gösterir.", "C) Şehir adlarını harf sayısına göre sıralar.", "D) Sadece NULL olan şehir kayıtlarını listeler." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Musteriler tablosundaki Sehir sütununu siler.): SELECT sorgusu veri okumaya yöneliktir, tablo yapısını değiştirmez.", "Yanlış Seçenek Açıklaması (Şehir adlarını harf sayısına göre sıralar.): DISTINCT sıralama yapmaz, sıralama için ORDER BY gerekir.", "Yanlış Seçenek Açıklaması (Sadece NULL olan şehir kayıtlarını listeler.): NULL değerleri bulmak için WHERE Sehir IS NULL kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir tabloda bir sütunun boş geçilmesini engellemek ve aynı zamanda her satırda benzersiz değerler almasını sağlamak (ancak tablonun birincil anahtarı olmamak) için hangi iki kısıtlama birlikte kullanılır?",
                    SikA = "DEFAULT ve CHECK",
                    SikB = "NOT NULL ve UNIQUE",
                    SikC = "FOREIGN KEY ve IDENTITY",
                    SikD = "INDEX ve VIEW",
                    Secenekler = new[] { "A) DEFAULT ve CHECK", "B) NOT NULL ve UNIQUE", "C) FOREIGN KEY ve IDENTITY", "D) INDEX ve VIEW" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DEFAULT ve CHECK): DEFAULT varsayılan değer atar, CHECK değer aralığı veya koşulu denetler.", "Yanlış Seçenek Açıklaması (FOREIGN KEY ve IDENTITY): FOREIGN KEY başka tabloya referans verir, IDENTITY otomatik sayı üretir.", "Yanlış Seçenek Açıklaması (INDEX ve VIEW): INDEX ve VIEW sütun kısıtlaması (constraint) değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de LIKE '%yazılım_' kalıbı hangi metinlerle eşleşir?",
                    SikA = "'yazılım' ile başlayan herhangi bir metinle",
                    SikB = "İçinde 'yazılım' geçen ve 'yazılım' kelimesinden sonra tam olarak 1 karakter daha bulunan metinlerle (örneğin 'Ağ yazılımı')",
                    SikC = "Sadece 'yazılım_' metniyle",
                    SikD = "İçinde hiç 'yazılım' geçmeyen metinlerle",
                    Secenekler = new[] { "A) 'yazılım' ile başlayan herhangi bir metinle", "B) İçinde 'yazılım' geçen ve 'yazılım' kelimesinden sonra tam olarak 1 karakter daha bulunan metinlerle (örneğin 'Ağ yazılımı')", "C) Sadece 'yazılım_' metniyle", "D) İçinde hiç 'yazılım' geçmeyen metinlerle" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması ('yazılım' ile başlayan herhangi bir metinle): % joker karakteri başta olduğu için öncesinde sıfır veya daha fazla karakter olabilir.", "Yanlış Seçenek Açıklaması (Sadece 'yazılım_' metniyle): SQL LIKE sözdiziminde _ (alt tire) sabit bir karakter değil, tam 1 karakterlik jokerdir.", "Yanlış Seçenek Açıklaması (İçinde hiç 'yazılım' geçmeyen metinlerle): Olumsuz eşleşme için NOT LIKE kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de SelectionMode = DataGridViewSelectionMode.FullRowSelect olarak ayarlandığında kullanıcı herhangi bir hücreye tıkladığında ne olur?",
                    SikA = "Sadece tıklanan tek hücre seçilir.",
                    SikB = "Tıklanan hücrenin bulunduğu satırın tamamı seçili hale gelir ve dgv.SelectedRows koleksiyonu dolar.",
                    SikC = "Tüm tablo seçilir.",
                    SikD = "Sütunun tamamı seçilir.",
                    Secenekler = new[] { "A) Sadece tıklanan tek hücre seçilir.", "B) Tıklanan hücrenin bulunduğu satırın tamamı seçili hale gelir ve dgv.SelectedRows koleksiyonu dolar.", "C) Tüm tablo seçilir.", "D) Sütunun tamamı seçilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece tıklanan tek hücre seçilir.): Tek hücre seçimi varsayılan mod olan CellSelect davranışına aittir.", "Yanlış Seçenek Açıklaması (Tüm tablo seçilir.): Tüm tabloyu seçmek için SelectAll() veya sol üst köşe hücresi kullanılır.", "Yanlış Seçenek Açıklaması (Sütunun tamamı seçilir.): Tam sütun seçimi FullColumnSelect moduyla sağlanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de sütunların ızgara genişliğini boşluk kalmayacak şekilde otomatik doldurması için hangi özellik kullanılır?",
                    SikA = "AutoSizeRowsMode = AllCells",
                    SikB = "AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill",
                    SikC = "ScrollBars = ScrollBars.None",
                    SikD = "RowHeadersVisible = false",
                    Secenekler = new[] { "A) AutoSizeRowsMode = AllCells", "B) AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill", "C) ScrollBars = ScrollBars.None", "D) RowHeadersVisible = false" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AutoSizeRowsMode = AllCells): AutoSizeRowsMode satır yüksekliklerini ayarlar, sütun genişliklerini etkilemez.", "Yanlış Seçenek Açıklaması (ScrollBars = ScrollBars.None): ScrollBars kaydırma çubuklarının görünürlüğünü kontrol eder.", "Yanlış Seçenek Açıklaması (RowHeadersVisible = false): RowHeadersVisible sol taraftaki satır başlığı sütununu gizler ancak veri sütunlarını genişletmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de COALESCE(Telefon, Eposta, 'İletişim Yok') ifadesi nasıl bir sonuç üretir?",
                    SikA = "Üç sütunu aralarına boşluk koyarak birleştirir.",
                    SikB = "Soldan sağa doğru kontrol ederek NULL olmayan ilk değeri döndürür; hem Telefon hem Eposta NULL ise 'İletişim Yok' yazar.",
                    SikC = "Telefon ve Eposta sütunlarının karakter uzunluklarını toplar.",
                    SikD = "Sadece üç sütunun da dolu olduğu satırları filtreler.",
                    Secenekler = new[] { "A) Üç sütunu aralarına boşluk koyarak birleştirir.", "B) Soldan sağa doğru kontrol ederek NULL olmayan ilk değeri döndürür; hem Telefon hem Eposta NULL ise 'İletişim Yok' yazar.", "C) Telefon ve Eposta sütunlarının karakter uzunluklarını toplar.", "D) Sadece üç sütunun da dolu olduğu satırları filtreler." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Üç sütunu aralarına boşluk koyarak birleştirir.): Metin birleştirme işlemi CONCAT veya + operatörüyle yapılır.", "Yanlış Seçenek Açıklaması (Telefon ve Eposta sütunlarının karakter uzunluklarını toplar.): Karakter uzunluğu LEN() fonksiyonuyla bulunur.", "Yanlış Seçenek Açıklaması (Sadece üç sütunun da dolu olduğu satırları filtreler.): COALESCE bir filtreleme koşulu değil, değer döndüren skaler bir fonksiyondur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "İlişkisel veritabanlarında çoka-çok (N-M) bir ilişkiyi (örneğin Öğrenciler ve Dersler) fiziksel olarak modellemek için ne yapılmalıdır?",
                    SikA = "Öğrenciler tablosuna DersID sütunu eklenmelidir.",
                    SikB = "Her iki ana tablonun birincil anahtarlarını Foreign Key olarak barındıran üçüncü bir ara (köprü) tablo oluşturulmalıdır.",
                    SikC = "Dersler tablosuna 10 adet OgrenciID sütunu açılmalıdır.",
                    SikD = "İki tablo arasında CROSS JOIN tanımlanmalıdır.",
                    Secenekler = new[] { "A) Öğrenciler tablosuna DersID sütunu eklenmelidir.", "B) Her iki ana tablonun birincil anahtarlarını Foreign Key olarak barındıran üçüncü bir ara (köprü) tablo oluşturulmalıdır.", "C) Dersler tablosuna 10 adet OgrenciID sütunu açılmalıdır.", "D) İki tablo arasında CROSS JOIN tanımlanmalıdır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Öğrenciler tablosuna DersID sütunu eklenmelidir.): Tek bir DersID sütunu yalnızca bire-çok (1-N) ilişkiyi destekler.", "Yanlış Seçenek Açıklaması (Dersler tablosuna 10 adet OgrenciID sütunu açılmalıdır.): Tekrarlayan sütunlar açmak 1. Normal Form (1NF) kuralını ihlal eder.", "Yanlış Seçenek Açıklaması (İki tablo arasında CROSS JOIN tanımlanmalıdır.): CROSS JOIN şema tasarımı değil sorgu zamanı birleştirme işlemidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de çoklu seçili satırları silerken sondan başa doğru (for (int i = dgv.SelectedRows.Count - 1; i >= 0; i--)) döngü kurmanın sebebi nedir?",
                    SikA = "Sadece son satırı silmek için",
                    SikB = "Baştan sona silme yapıldığında her silinen satırdan sonra kalan satırların indeksleri kayacağı için koleksiyon bozulmasını ve satır atlanmasını önlemek",
                    SikC = "C# dilinde for döngüsü yalnızca azalan sırada çalıştığı için",
                    SikD = "Veritabanındaki Primary Key sırasını korumak için",
                    Secenekler = new[] { "A) Sadece son satırı silmek için", "B) Baştan sona silme yapıldığında her silinen satırdan sonra kalan satırların indeksleri kayacağı için koleksiyon bozulmasını ve satır atlanmasını önlemek", "C) C# dilinde for döngüsü yalnızca azalan sırada çalıştığı için", "D) Veritabanındaki Primary Key sırasını korumak için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece son satırı silmek için): Döngü seçili tüm satırları eksiksiz silmek amacıyla kurulur.", "Yanlış Seçenek Açıklaması (C# dilinde for döngüsü yalnızca azalan sırada çalıştığı için): C# dilinde for döngüsü hem artan hem azalan yönde çalışabilir.", "Yanlış Seçenek Açıklaması (Veritabanındaki Primary Key sırasını korumak için): Bu işlem arayüzdeki satır koleksiyonunun indeks kaymasını önlemeye yöneliktir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de CheckBox veya ComboBox sütunlarında kullanıcı seçimini değiştirdiği anda hücreden çıkmadan anında tepki vermek için CurrentCellDirtyStateChanged olayında hangi metot çağrılır?",
                    SikA = "dgv.EndEdit()",
                    SikB = "dgv.CommitEdit(DataGridViewDataErrorContexts.Commit)",
                    SikC = "dgv.CancelEdit()",
                    SikD = "dgv.Refresh()",
                    Secenekler = new[] { "A) dgv.EndEdit()", "B) dgv.CommitEdit(DataGridViewDataErrorContexts.Commit)", "C) dgv.CancelEdit()", "D) dgv.Refresh()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (dgv.EndEdit()): EndEdit düzenleme modunu tamamen kapatır, CommitEdit ise düzenlemeyi açık tutarak değeri onaylar.", "Yanlış Seçenek Açıklaması (dgv.CancelEdit()): CancelEdit kullanıcının yaptığı değişikliği iptal edip eski değere döner.", "Yanlış Seçenek Açıklaması (dgv.Refresh()): Refresh yalnızca kontrolün ekranda yeniden çizilmesini sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL Server'da UNION ile UNION ALL operatörleri arasındaki fark nedir?",
                    SikA = "UNION iki tabloyu yatay, UNION ALL dikey birleştirir.",
                    SikB = "UNION birleştirilen sonuçlardaki tekrar eden (duplicate) satırları tekilleştirirken; UNION ALL tekrarları silmeden tüm satırları olduğu gibi döndürür ve daha hızlıdır.",
                    SikC = "UNION ALL sadece sayısal sütunlarda çalışır.",
                    SikD = "UNION operatöründe sütun sayılarının eşit olması gerekmez.",
                    Secenekler = new[] { "A) UNION iki tabloyu yatay, UNION ALL dikey birleştirir.", "B) UNION birleştirilen sonuçlardaki tekrar eden (duplicate) satırları tekilleştirirken; UNION ALL tekrarları silmeden tüm satırları olduğu gibi döndürür ve daha hızlıdır.", "C) UNION ALL sadece sayısal sütunlarda çalışır.", "D) UNION operatöründe sütun sayılarının eşit olması gerekmez." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (UNION iki tabloyu yatay, UNION ALL dikey birleştirir.): Her iki operatör de sorgu sonuçlarını alt alta (dikey) birleştirir.", "Yanlış Seçenek Açıklaması (UNION ALL sadece sayısal sütunlarda çalışır.): UNION ALL veri tipinden bağımsız olarak tüm uyumlu sütunlarda çalışır.", "Yanlış Seçenek Açıklaması (UNION operatöründe sütun sayılarının eşit olması gerekmez.): Hem UNION hem UNION ALL için sorguların sütun sayısı eşit ve veri tipleri uyumlu olmalıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SELECT TOP 3 * FROM Urunler ORDER BY Fiyat DESC sorgusunun amacı nedir?",
                    SikA = "Fiyatı 3 TL olan ürünleri listelemek",
                    SikB = "Fiyatı en yüksek olan ilk 3 ürünü azalan sırada listelemek",
                    SikC = "Fiyatı en düşük olan 3 ürünü listelemek",
                    SikD = "İlk 3 satırı fiyata bakmadan getirip sonra sıralamak",
                    Secenekler = new[] { "A) Fiyatı 3 TL olan ürünleri listelemek", "B) Fiyatı en yüksek olan ilk 3 ürünü azalan sırada listelemek", "C) Fiyatı en düşük olan 3 ürünü listelemek", "D) İlk 3 satırı fiyata bakmadan getirip sonra sıralamak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Fiyatı 3 TL olan ürünleri listelemek): TOP 3 değer filtresi değil satır adedi sınırıdır.", "Yanlış Seçenek Açıklaması (Fiyatı en düşük olan 3 ürünü listelemek): DESC azalan sıralama olduğu için en yüksek fiyatlı kayıtlar en üste gelir.", "Yanlış Seçenek Açıklaması (İlk 3 satırı fiyata bakmadan getirip sonra sıralamak): SQL Server önce ORDER BY sıralamasını uygular, ardından en üstteki 3 kaydı seçer." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView kontrolünde kullanıcıların hücre değerlerini değiştirmesini engellemek ama satır seçip verileri kopyalayabilmelerini sağlamak için hangi ayar yapılmalıdır?",
                    SikA = "dgv.Enabled = false;",
                    SikB = "dgv.ReadOnly = true;",
                    SikC = "dgv.Visible = false;",
                    SikD = "dgv.AllowUserToResizeColumns = false;",
                    Secenekler = new[] { "A) dgv.Enabled = false;", "B) dgv.ReadOnly = true;", "C) dgv.Visible = false;", "D) dgv.AllowUserToResizeColumns = false;" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (dgv.Enabled = false;): Enabled = false kontrolü tamamen devre dışı bırakır; kullanıcı kaydırma, seçme ve kopyalama yapamaz.", "Yanlış Seçenek Açıklaması (dgv.Visible = false;): Visible = false kontrolü ekrandan tamamen gizler.", "Yanlış Seçenek Açıklaması (dgv.AllowUserToResizeColumns = false;): AllowUserToResizeColumns yalnızca sütun genişliği sürüklemesini kapatır, veri düzenlemeyi engellemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de bir tablodaki NULL değerleri saymak veya filtrelemek için neden WHERE Telefon = NULL yerine WHERE Telefon IS NULL yazılır?",
                    SikA = "= NULL yazımı sözdizimi hatası verir.",
                    SikB = "SQL'de NULL bilinmeyen bir değeri temsil ettiği için herhangi bir değerle (kendisi dahil) = operatörüyle karşılaştırıldığında UNKNOWN (yanlış) sonucu döner.",
                    SikC = "IS NULL sadece sayısal sütunlarda çalışır.",
                    SikD = "= NULL sadece DELETE sorgularında geçerlidir.",
                    Secenekler = new[] { "A) = NULL yazımı sözdizimi hatası verir.", "B) SQL'de NULL bilinmeyen bir değeri temsil ettiği için herhangi bir değerle (kendisi dahil) = operatörüyle karşılaştırıldığında UNKNOWN (yanlış) sonucu döner.", "C) IS NULL sadece sayısal sütunlarda çalışır.", "D) = NULL sadece DELETE sorgularında geçerlidir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (= NULL yazımı sözdizimi hatası verir.): = NULL sözdizimi açısından derlenir ancak hiçbir satırla eşleşmeyerek boş sonuç döndürür.", "Yanlış Seçenek Açıklaması (IS NULL sadece sayısal sütunlarda çalışır.): IS NULL tüm veri tiplerindeki (metin, sayı, tarih) sütunlarda geçerlidir.", "Yanlış Seçenek Açıklaması (= NULL sadece DELETE sorgularında geçerlidir.): Hiçbir DML sorgusunda = NULL beklenen eşleşmeyi sağlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de DataError olayı hangi durumda tetiklenir?",
                    SikA = "Izgaraya yeni bir satır eklendiğinde",
                    SikB = "Hücreye atanan veya girilen değer sütunun beklenen veri tipine (ValueType) dönüştürülemediğinde veya ComboBox listesinde bulunmayan bir değer geldiğinde",
                    SikC = "Kullanıcı satır başlığına çift tıkladığında",
                    SikD = "Form küçültülüp büyütüldüğünde",
                    Secenekler = new[] { "A) Izgaraya yeni bir satır eklendiğinde", "B) Hücreye atanan veya girilen değer sütunun beklenen veri tipine (ValueType) dönüştürülemediğinde veya ComboBox listesinde bulunmayan bir değer geldiğinde", "C) Kullanıcı satır başlığına çift tıkladığında", "D) Form küçültülüp büyütüldüğünde" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Izgaraya yeni bir satır eklendiğinde): Normal satır ekleme işlemi RowsAdded olayını tetikler, hata üretmez.", "Yanlış Seçenek Açıklaması (Kullanıcı satır başlığına çift tıkladığında): Satır başlığına tıklama RowHeaderMouseDoubleClick olayını tetikler.", "Yanlış Seçenek Açıklaması (Form küçültülüp büyütüldüğünde): Form boyut değişimi Resize/Layout olaylarıyla ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de CASE WHEN Puan >= 50 THEN 'Geçti' ELSE 'Kaldı' END ifadesi ne işe yarar?",
                    SikA = "Tablodaki başarısız öğrencileri siler.",
                    SikB = "Sorgu sonucu üretilirken koşullu mantık uygulayarak Puan değerine göre dinamik bir metin sütunu oluşturur.",
                    SikC = "Tabloya kalıcı bir sütun ekler.",
                    SikD = "Sadece WHERE yan tümcesi içinde kullanılabilir.",
                    Secenekler = new[] { "A) Tablodaki başarısız öğrencileri siler.", "B) Sorgu sonucu üretilirken koşullu mantık uygulayarak Puan değerine göre dinamik bir metin sütunu oluşturur.", "C) Tabloya kalıcı bir sütun ekler.", "D) Sadece WHERE yan tümcesi içinde kullanılabilir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tablodaki başarısız öğrencileri siler.): CASE ifadesi veri silme veya değiştirme işlemi yapmaz.", "Yanlış Seçenek Açıklaması (Tabloya kalıcı bir sütun ekler.): Kalıcı sütun eklemek için ALTER TABLE ... ADD komutu gerekir.", "Yanlış Seçenek Açıklaması (Sadece WHERE yan tümcesi içinde kullanılabilir.): CASE ifadesi SELECT, WHERE, ORDER BY ve HAVING içinde kullanılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir DataTable içindeki verileri satır durumlarına (Added, Modified, Deleted) göre takip eden ADO.NET mekanizmasında, tüm değişikliklerin onaylanıp satır durumlarının Unchanged yapılması için hangi metot çağrılır?",
                    SikA = "tablo.Clear()",
                    SikB = "tablo.AcceptChanges()",
                    SikC = "tablo.RejectChanges()",
                    SikD = "tablo.Dispose()",
                    Secenekler = new[] { "A) tablo.Clear()", "B) tablo.AcceptChanges()", "C) tablo.RejectChanges()", "D) tablo.Dispose()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (tablo.Clear()): Clear() tablodaki tüm satırları siler.", "Yanlış Seçenek Açıklaması (tablo.RejectChanges()): RejectChanges() yapılan değişiklikleri onaylamak yerine geri alıp eski değerlere döndürür.", "Yanlış Seçenek Açıklaması (tablo.Dispose()): Dispose() nesnenin bellekteki kaynaklarını serbest bırakır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de GETDATE() fonksiyonu ne döndürür ve DATEDIFF(DAY, BaslangicTarihi, GETDATE()) ifadesi neyi hesaplar?",
                    SikA = "Sunucunun IP adresini döndürür.",
                    SikB = "Veritabanı sunucusunun o anki tarih ve saatini döndürür; DATEDIFF ise BaslangicTarihi ile bugün arasında geçen gün sayısını hesaplar.",
                    SikC = "Yalnızca yıl bilgisini döndürür.",
                    SikD = "Tarihleri metinsel olarak yan yana birleştirir.",
                    Secenekler = new[] { "A) Sunucunun IP adresini döndürür.", "B) Veritabanı sunucusunun o anki tarih ve saatini döndürür; DATEDIFF ise BaslangicTarihi ile bugün arasında geçen gün sayısını hesaplar.", "C) Yalnızca yıl bilgisini döndürür.", "D) Tarihleri metinsel olarak yan yana birleştirir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sunucunun IP adresini döndürür.): Sunucu bilgisi için @@SERVERNAME veya SERVERPROPERTY kullanılır.", "Yanlış Seçenek Açıklaması (Yalnızca yıl bilgisini döndürür.): GETDATE() tarih ile birlikte saat, dakika ve saniye bilgisini de içerir.", "Yanlış Seçenek Açıklaması (Tarihleri metinsel olarak yan yana birleştirir.): DATEDIFF iki tarih arasındaki farkı belirtilen birim (DAY, MONTH, YEAR) cinsinden tam sayı olarak verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de tasarımcıda elle tanımlanan sütunların veri kaynağındaki (DataTable veya List<T>) ilgili alanlarla eşleşmesi için her sütunun hangi özelliği ayarlanmalıdır?",
                    SikA = "ToolTipText",
                    SikB = "DataPropertyName",
                    SikC = "DefaultCellStyle",
                    SikD = "SortMode",
                    Secenekler = new[] { "A) ToolTipText", "B) DataPropertyName", "C) DefaultCellStyle", "D) SortMode" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ToolTipText): ToolTipText fare üzerine gelindiğinde çıkacak ipucu metnini belirler.", "Yanlış Seçenek Açıklaması (DefaultCellStyle): DefaultCellStyle sütunun yazı tipi ve renk gibi görsel stillerini tanımlar.", "Yanlış Seçenek Açıklaması (SortMode): SortMode sütunun sıralama davranışını ayarlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SELECT * FROM tblKitaplar WHERE YazarID IN (SELECT YazarID FROM tblYazarlar WHERE Ulke = 'Türkiye') sorgusunun çalışma mantığı nedir?",
                    SikA = "Türkiye dışındaki yazarların kitaplarını getirir.",
                    SikB = "Önce alt sorgu Türkiye'deki yazarların ID listesini bulur, ardından ana sorgu YazarID değeri bu listede yer alan kitapları getirir.",
                    SikC = "Yazarlar tablosundaki tüm sütunları da sonuçta gösterir.",
                    SikD = "Alt sorgu birden fazla yazar döndürürse hata verir.",
                    Secenekler = new[] { "A) Türkiye dışındaki yazarların kitaplarını getirir.", "B) Önce alt sorgu Türkiye'deki yazarların ID listesini bulur, ardından ana sorgu YazarID değeri bu listede yer alan kitapları getirir.", "C) Yazarlar tablosundaki tüm sütunları da sonuçta gösterir.", "D) Alt sorgu birden fazla yazar döndürürse hata verir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Türkiye dışındaki yazarların kitaplarını getirir.): Dışarıda kalan kayıtları getirmek için NOT IN kullanılmalıdır.", "Yanlış Seçenek Açıklaması (Yazarlar tablosundaki tüm sütunları da sonuçta gösterir.): SELECT * FROM tblKitaplar yalnızca tblKitaplar sütunlarını döndürür.", "Yanlış Seçenek Açıklaması (Alt sorgu birden fazla yazar döndürürse hata verir.): = operatörü tek değer beklerken IN operatörü çok satırlı alt sorgularla çalışmak üzere tasarlanmıştır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de hücreleri koşullu olarak renklendirirken (örneğin stok miktarı 10'un altındaysa kırmızı yap) hangi olayın kullanılması en doğru yaklaşımdır?",
                    SikA = "Form_Load",
                    SikB = "CellFormatting",
                    SikC = "ColumnWidthChanged",
                    SikD = "Scroll",
                    Secenekler = new[] { "A) Form_Load", "B) CellFormatting", "C) ColumnWidthChanged", "D) Scroll" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Form_Load): Form_Load yalnızca form ilk açıldığında bir kez çalışır; veri değiştiğinde veya sıralandığında renkler güncellenmez.", "Yanlış Seçenek Açıklaması (ColumnWidthChanged): ColumnWidthChanged yalnızca sütun genişliği değiştiğinde tetiklenir.", "Yanlış Seçenek Açıklaması (Scroll): Scroll olayı sadece kaydırma çubuğu hareket ettiğinde çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de CHECK (Yas >= 18 AND Yas <= 65) kısıtlaması bir tabloya eklendiğinde ne sağlar?",
                    SikA = "Yas sütununa 18 ile 65 aralığı dışında bir değer girilmeye veya güncellenmeye çalışıldığında işlemin reddedilmesini",
                    SikB = "Yas sütununa değer girilmezse otomatik 18 yazılmasını",
                    SikC = "65 yaşından büyük kayıtların otomatik silinmesini",
                    SikD = "Yas sütununun birincil anahtar olmasını",
                    Secenekler = new[] { "A) Yas sütununa 18 ile 65 aralığı dışında bir değer girilmeye veya güncellenmeye çalışıldığında işlemin reddedilmesini", "B) Yas sütununa değer girilmezse otomatik 18 yazılmasını", "C) 65 yaşından büyük kayıtların otomatik silinmesini", "D) Yas sütununun birincil anahtar olmasını" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yas sütununa değer girilmezse otomatik 18 yazılmasını): Otomatik başlangıç değeri atama görevi DEFAULT kısıtlamasına aittir.", "Yanlış Seçenek Açıklaması (65 yaşından büyük kayıtların otomatik silinmesini): CHECK kısıtlaması mevcut verileri silmez, yeni INSERT ve UPDATE işlemlerini denetler.", "Yanlış Seçenek Açıklaması (Yas sütununun birincil anahtar olmasını): Birincil anahtar tanımı PRIMARY KEY ile yapılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de kullanıcının sütun başlıklarının rengini (BackColor) değiştirebilmesi için hangi özelliğin false yapılması zorunludur?",
                    SikA = "AllowUserToOrderColumns",
                    SikB = "EnableHeadersVisualStyles",
                    SikC = "MultiSelect",
                    SikD = "VirtualMode",
                    Secenekler = new[] { "A) AllowUserToOrderColumns", "B) EnableHeadersVisualStyles", "C) MultiSelect", "D) VirtualMode" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AllowUserToOrderColumns): AllowUserToOrderColumns kullanıcının sütunların yerini sürükleyerek değiştirmesini kontrol eder.", "Yanlış Seçenek Açıklaması (MultiSelect): MultiSelect birden fazla satır veya hücre seçimini belirler.", "Yanlış Seçenek Açıklaması (VirtualMode): VirtualMode büyük veri kümelerinde isteğe bağlı veri yükleme modudur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de UPDATE Ogrenciler SET Sinif = 'Mezun' sorgusunda WHERE koşulu unutulursa ne gerçekleşir?",
                    SikA = "SQL Server güvenlik amacıyla sorguyu çalıştırmaz ve hata verir.",
                    SikB = "Ogrenciler tablosundaki tüm kayıtların Sinif sütunu 'Mezun' olarak güncellenir.",
                    SikC = "Sadece tablodaki ilk satır güncellenir.",
                    SikD = "Hiçbir satır güncellenmez.",
                    Secenekler = new[] { "A) SQL Server güvenlik amacıyla sorguyu çalıştırmaz ve hata verir.", "B) Ogrenciler tablosundaki tüm kayıtların Sinif sütunu 'Mezun' olarak güncellenir.", "C) Sadece tablodaki ilk satır güncellenir.", "D) Hiçbir satır güncellenmez." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL Server güvenlik amacıyla sorguyu çalıştırmaz ve hata verir.): Standart T-SQL'de WHERE koşulu olmadan UPDATE çalıştırmak geçerlidir ve tüm tabloyu etkiler.", "Yanlış Seçenek Açıklaması (Sadece tablodaki ilk satır güncellenir.): TOP 1 belirtilmedikçe güncelleme ilk satırla sınırlı kalmaz.", "Yanlış Seçenek Açıklaması (Hiçbir satır güncellenmez.): Tablo boş değilse tüm satırlar güncellenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de bir satıra bağlı olan nesneye (örneğin List<Ogrenci> bağlandığında ilgili Ogrenci nesnesine veya DataTable bağlandığında DataRowView nesnesine) doğrudan erişmek için hangi özellik kullanılır?",
                    SikA = "satir.DataBoundItem",
                    SikB = "satir.HeaderCell",
                    SikC = "satir.ContextMenuStrip",
                    SikD = "satir.InheritedStyle",
                    Secenekler = new[] { "A) satir.DataBoundItem", "B) satir.HeaderCell", "C) satir.ContextMenuStrip", "D) satir.InheritedStyle" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (satir.HeaderCell): HeaderCell satırın en solundaki başlık hücresini temsil eder.", "Yanlış Seçenek Açıklaması (satir.ContextMenuStrip): ContextMenuStrip satıra sağ tıklandığında açılan bağlam menüsüdür.", "Yanlış Seçenek Açıklaması (satir.InheritedStyle): InheritedStyle satırın devraldığı görsel stil bilgilerini tutar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL Server'da decimal(10, 2) veri tipinin anlamı nedir?",
                    SikA = "10 basamağı ondalık kısımda, 2 basamağı tam kısımda olan sayı",
                    SikB = "Ondalık noktasının sol ve sağ tarafı dahil toplam en fazla 10 basamak saklayabilen ve virgülden sonra 2 basamak hassasiyete sahip kesirli sayı",
                    SikC = "Sadece 10 ile 2 arasındaki tam sayılar",
                    SikD = "10 bayt yer kaplayan metin veri tipi",
                    Secenekler = new[] { "A) 10 basamağı ondalık kısımda, 2 basamağı tam kısımda olan sayı", "B) Ondalık noktasının sol ve sağ tarafı dahil toplam en fazla 10 basamak saklayabilen ve virgülden sonra 2 basamak hassasiyete sahip kesirli sayı", "C) Sadece 10 ile 2 arasındaki tam sayılar", "D) 10 bayt yer kaplayan metin veri tipi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (10 basamağı ondalık kısımda, 2 basamağı tam kısımda olan sayı): İlk parametre toplam basamak sayısını (precision), ikinci parametre virgülden sonraki basamak sayısını (scale) belirtir.", "Yanlış Seçenek Açıklaması (Sadece 10 ile 2 arasındaki tam sayılar): decimal kesirli sayıları tam hassasiyetle tutar, aralık kısıtlaması değildir.", "Yanlış Seçenek Açıklaması (10 bayt yer kaplayan metin veri tipi): Metinsel veriler için char, varchar veya nvarchar kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "İki tablo birleştirilirken SELECT * FROM TabloA CROSS JOIN TabloB sorgusu çalıştırıldığında TabloA'da 12 satır, TabloB'de 10 satır varsa sonuç kümesinde kaç satır oluşur?",
                    SikA = "12",
                    SikB = "120",
                    SikC = "22",
                    SikD = "10",
                    Secenekler = new[] { "A) 12", "B) 120", "C) 22", "D) 10" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (12): 12 satır yalnızca LEFT JOIN ile bire-bir eşleşmede elde edilebilir.", "Yanlış Seçenek Açıklaması (22): 22 satır iki tablonun satır sayılarının toplamıdır (UNION ALL sonucu gibi), çarpımı değildir.", "Yanlış Seçenek Açıklaması (10): 10 satır sağ tablonun satır sayısıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de bir hücreye girilen metnin sayıya dönüştürülüp dönüştürülemeyeceğini programın çökmesine (FormatException) yol açmadan kontrol etmek için en güvenli C# yöntemi nedir?",
                    SikA = "Convert.ToInt32(hucre.Value)",
                    SikB = "int.TryParse(hucre.Value?.ToString(), out int sayi)",
                    SikC = "(int)hucre.Value",
                    SikD = "int.Parse(hucre.Value.ToString())",
                    Secenekler = new[] { "A) Convert.ToInt32(hucre.Value)", "B) int.TryParse(hucre.Value?.ToString(), out int sayi)", "C) (int)hucre.Value", "D) int.Parse(hucre.Value.ToString())" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Convert.ToInt32(hucre.Value)): Convert.ToInt32 geçersiz metin formatında FormatException fırlatır.", "Yanlış Seçenek Açıklaması ((int)hucre.Value): (int)hucre.Value kutulanmış değer string veya null ise InvalidCastException / NullReferenceException verir.", "Yanlış Seçenek Açıklaması (int.Parse(hucre.Value.ToString())): int.Parse geçersiz girişte istisna fırlatır ve null değerde ArgumentNullException oluşturur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de GROUP BY ile gruplanmış bir sorguda SELECT listesinde aşağıdakilerden hangisinin bulunması geçerlidir?",
                    SikA = "Tablodaki herhangi bir sütun doğrudan yazılabilir.",
                    SikB = "Yalnızca GROUP BY yan tümcesinde yer alan sütunlar ve SUM, COUNT, AVG, MIN, MAX gibi kümeleme (aggregate) fonksiyonları",
                    SikC = "Yalnızca Primary Key sütunları",
                    SikD = "Yalnızca metinsel sütunlar",
                    Secenekler = new[] { "A) Tablodaki herhangi bir sütun doğrudan yazılabilir.", "B) Yalnızca GROUP BY yan tümcesinde yer alan sütunlar ve SUM, COUNT, AVG, MIN, MAX gibi kümeleme (aggregate) fonksiyonları", "C) Yalnızca Primary Key sütunları", "D) Yalnızca metinsel sütunlar" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tablodaki herhangi bir sütun doğrudan yazılabilir.): Gruplanmamış tekil bir sütun hangi satırın değerini alacağı belirsiz olduğu için SQL Server tarafından reddedilir.", "Yanlış Seçenek Açıklaması (Yalnızca Primary Key sütunları): Primary Key olmayan ancak GROUP BY içinde belirtilen sütunlar da seçilebilir.", "Yanlış Seçenek Açıklaması (Yalnızca metinsel sütunlar): Veri tipinden bağımsız olarak gruplanan tüm sütunlar ve kümeleme sonuçları seçilebilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de kullanıcının satır silmesini tamamen engellemek için hangi özellik false yapılmalıdır?",
                    SikA = "AllowUserToAddRows",
                    SikB = "AllowUserToDeleteRows",
                    SikC = "AllowUserToResizeRows",
                    SikD = "RowHeadersVisible",
                    Secenekler = new[] { "A) AllowUserToAddRows", "B) AllowUserToDeleteRows", "C) AllowUserToResizeRows", "D) RowHeadersVisible" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AllowUserToAddRows): AllowUserToAddRows yeni satır eklemeyi kontrol eder.", "Yanlış Seçenek Açıklaması (AllowUserToResizeRows): AllowUserToResizeRows satır yüksekliğinin fareyle değiştirilmesini kontrol eder.", "Yanlış Seçenek Açıklaması (RowHeadersVisible): RowHeadersVisible satır başlığı alanını gizler ancak satır seçilip Delete tuşuna basılmasını engellemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de bir tablodaki kayıtları önce BolumAdi sütununa göre A'dan Z'ye, aynı bölümdeki öğrencileri ise Ortalama sütununa göre büyükten küçüğe sıralamak için doğru yazım hangisidir?",
                    SikA = "ORDER BY BolumAdi DESC, Ortalama ASC",
                    SikB = "ORDER BY BolumAdi ASC, Ortalama DESC",
                    SikC = "GROUP BY BolumAdi ASC, Ortalama DESC",
                    SikD = "SORT BY BolumAdi, Ortalama DESC",
                    Secenekler = new[] { "A) ORDER BY BolumAdi DESC, Ortalama ASC", "B) ORDER BY BolumAdi ASC, Ortalama DESC", "C) GROUP BY BolumAdi ASC, Ortalama DESC", "D) SORT BY BolumAdi, Ortalama DESC" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ORDER BY BolumAdi DESC, Ortalama ASC): BolumAdi DESC bölümü Z'den A'ya sıralar.", "Yanlış Seçenek Açıklaması (GROUP BY BolumAdi ASC, Ortalama DESC): GROUP BY sıralama değil gruplama komutudur.", "Yanlış Seçenek Açıklaması (SORT BY BolumAdi, Ortalama DESC): T-SQL'de sıralama için SORT BY değil ORDER BY kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView'de CurrentCellDirtyStateChanged ve CellValueChanged olayları arasındaki temel fark nedir?",
                    SikA = "İkisi her zaman aynı milisaniyede tetiklenir.",
                    SikB = "CurrentCellDirtyStateChanged kullanıcı hücrede değişiklik yaptığı anda (henüz hücreden çıkmadan) tetiklenirken; CellValueChanged değişiklik onaylanıp hücre değerine işlendiğinde tetiklenir.",
                    SikC = "CellValueChanged yalnızca kodla atama yapıldığında çalışır.",
                    SikD = "CurrentCellDirtyStateChanged yalnızca ReadOnly hücrelerde çalışır.",
                    Secenekler = new[] { "A) İkisi her zaman aynı milisaniyede tetiklenir.", "B) CurrentCellDirtyStateChanged kullanıcı hücrede değişiklik yaptığı anda (henüz hücreden çıkmadan) tetiklenirken; CellValueChanged değişiklik onaylanıp hücre değerine işlendiğinde tetiklenir.", "C) CellValueChanged yalnızca kodla atama yapıldığında çalışır.", "D) CurrentCellDirtyStateChanged yalnızca ReadOnly hücrelerde çalışır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İkisi her zaman aynı milisaniyede tetiklenir.): Metin hücrelerinde kullanıcı yazarken kirli durum (dirty) oluşur, ancak değer Enter veya başka hücreye geçişte onaylanır.", "Yanlış Seçenek Açıklaması (CellValueChanged yalnızca kodla atama yapıldığında çalışır.): CellValueChanged hem kullanıcı girişi onaylandığında hem de kodla Value değiştiğinde tetiklenir.", "Yanlış Seçenek Açıklaması (CurrentCellDirtyStateChanged yalnızca ReadOnly hücrelerde çalışır.): ReadOnly hücrelerde kullanıcı değişiklik yapamadığı için kirli durum oluşmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "SQL'de alt sorgu (Subquery) ile JOIN kullanımı karşılaştırıldığında hangi ifade doğrudur?",
                    SikA = "Alt sorgular yalnızca DELETE içinde, JOIN yalnızca SELECT içinde kullanılır.",
                    SikB = "İlişkili tablolardan birden fazla sütun listelemek gerektiğinde JOIN tercih edilirken; varlık kontrolü (EXISTS) veya tek sütunlu üyelik (IN) filtrelerinde alt sorgular pratik bir çözüm sunar.",
                    SikC = "JOIN işlemi alt sorgulara göre her zaman daha az satır döndürür.",
                    SikD = "Alt sorgularda WHERE koşulu kullanılamaz.",
                    Secenekler = new[] { "A) Alt sorgular yalnızca DELETE içinde, JOIN yalnızca SELECT içinde kullanılır.", "B) İlişkili tablolardan birden fazla sütun listelemek gerektiğinde JOIN tercih edilirken; varlık kontrolü (EXISTS) veya tek sütunlu üyelik (IN) filtrelerinde alt sorgular pratik bir çözüm sunar.", "C) JOIN işlemi alt sorgulara göre her zaman daha az satır döndürür.", "D) Alt sorgularda WHERE koşulu kullanılamaz." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Alt sorgular yalnızca DELETE içinde, JOIN yalnızca SELECT içinde kullanılır.): Alt sorgular SELECT, INSERT, UPDATE ve DELETE içinde; JOIN ise UPDATE ve DELETE sorgularında da kullanılabilir.", "Yanlış Seçenek Açıklaması (JOIN işlemi alt sorgulara göre her zaman daha az satır döndürür.): Aynı mantığı kuran JOIN ve alt sorgu özdeş sonuç kümesi üretir.", "Yanlış Seçenek Açıklaması (Alt sorgularda WHERE koşulu kullanılamaz.): Alt sorguların içinde kendi WHERE, GROUP BY ve HAVING yan tümceleri bulunabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Windows Forms uygulamasında DataTable üzerinde tablo.Select(\"Stok < 5\") metodu çağrıldığında geriye hangi türde değer döner?",
                    SikA = "int (eşleşen satır sayısı)",
                    SikB = "DataRow[] (koşula uyan satırları içeren DataRow dizisi)",
                    SikC = "bool (kayıt var mı yok mu)",
                    SikD = "BindingSource nesnesi",
                    Secenekler = new[] { "A) int (eşleşen satır sayısı)", "B) DataRow[] (koşula uyan satırları içeren DataRow dizisi)", "C) bool (kayıt var mı yok mu)", "D) BindingSource nesnesi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int (eşleşen satır sayısı)): Satır sayısını almak için dönen dizinin .Length özelliğine bakılır.", "Yanlış Seçenek Açıklaması (bool (kayıt var mı yok mu)): Varlık kontrolü için dizinin uzunluğunun 0'dan büyük olup olmadığı sınanır.", "Yanlış Seçenek Açıklaması (BindingSource nesnesi): DataTable.Select doğrudan DataRow[] dizisi döndürür, BindingSource üretmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "VeriTabanlari",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Veritabanı destekli bir Windows Forms uygulamasında SQL sorgularını birleştirirken kullanıcının TextBox'a yazdığı metni doğrudan string birleştirme (\"... WHERE Ad = '\" + txtAd.Text + \"'\") yerine parametreli sorgu (@Ad) ile göndermenin en kritik güvenlik sebebi nedir?",
                    SikA = "Formun açılış hızını artırmak",
                    SikB = "SQL Injection (SQL Enjeksiyonu) saldırılarını önlemek ve özel karakterlerin (tek tırnak vb.) sorgu yapısını bozmasını engellemek",
                    SikC = "DataGridView sütun genişliklerini otomatik ayarlamak",
                    SikD = "Veritabanı dosya boyutunu küçültmek",
                    Secenekler = new[] { "A) Formun açılış hızını artırmak", "B) SQL Injection (SQL Enjeksiyonu) saldırılarını önlemek ve özel karakterlerin (tek tırnak vb.) sorgu yapısını bozmasını engellemek", "C) DataGridView sütun genişliklerini otomatik ayarlamak", "D) Veritabanı dosya boyutunu küçültmek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Formun açılış hızını artırmak): Parametreli sorgular arayüz açılış hızıyla değil veri güvenliği ve sorgu planı önbelleklemesiyle ilgilidir.", "Yanlış Seçenek Açıklaması (DataGridView sütun genişliklerini otomatik ayarlamak): Sütun genişlikleri arayüz kontrolü özellikleriyle yönetilir.", "Yanlış Seçenek Açıklaması (Veritabanı dosya boyutunu küçültmek): Parametre kullanımı veritabanı disk dosyasını küçültmez." }
                }
            };
        }
    }
}