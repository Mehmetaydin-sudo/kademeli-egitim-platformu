using System;
using System.Collections.Generic;
using KademeliEgitimPlatformu.Models;

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class SiberGuvenlikKolaySorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bilgi güvenliğinin temelini oluşturan CIA üçlüsünün (Gizlilik, Bütünlük, Erişilebilirlik) içinde verinin yetkisiz kişilerce okunmasını engellemek hangi ilkeye karşılık gelir?",
                    SikA = "Gizlilik (Confidentiality)",
                    SikB = "Bütünlük (Integrity)",
                    SikC = "Erişilebilirlik (Availability)",
                    SikD = "Taşınabilirlik (Portability)",
                    Secenekler = new[] { "A) Gizlilik (Confidentiality)", "B) Bütünlük (Integrity)", "C) Erişilebilirlik (Availability)", "D) Taşınabilirlik (Portability)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bütünlük (Integrity)): Bütünlük, verinin yetkisiz değiştirilmemesini ve bozulmamasını garanti eder.", "Yanlış Seçenek Açıklaması (Erişilebilirlik (Availability)): Erişilebilirlik, yetkili kullanıcıların sistem ve verilere ihtiyaç duyduklarında kesintisiz ulaşabilmesini ifade eder.", "Yanlış Seçenek Açıklaması (Taşınabilirlik (Portability)): Taşınabilirlik CIA güvenlik üçlüsünün bir bileşeni değil, yazılım uyumluluk özelliğidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir dosyanın aktarım sırasında değiştirilmediğini veya bozulmadığını doğrulamak CIA üçlüsündeki hangi ilkeyi korur?",
                    SikA = "Gizlilik",
                    SikB = "Bütünlük",
                    SikC = "Erişilebilirlik",
                    SikD = "Anonimlik",
                    Secenekler = new[] { "A) Gizlilik", "B) Bütünlük", "C) Erişilebilirlik", "D) Anonimlik" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Gizlilik): Gizlilik verinin izinsiz görüntülenmesini engeller, değiştirilip değiştirilmediğini ölçmez.", "Yanlış Seçenek Açıklaması (Erişilebilirlik): Erişilebilirlik hizmetin ayakta ve ulaşılabilir olmasını hedefler.", "Yanlış Seçenek Açıklaması (Anonimlik): Anonimlik kullanıcı kimliğinin gizlenmesiyle ilgilidir, veri bütünlüğü değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir web sitesine aşırı trafik gönderilerek kullanıcıların siteye ulaşmasının engellenmesi CIA üçlüsünden doğrudan hangisini ihlal eder?",
                    SikA = "Gizlilik",
                    SikB = "Bütünlük",
                    SikC = "Erişilebilirlik",
                    SikD = "İnkâr Edememe",
                    Secenekler = new[] { "A) Gizlilik", "B) Bütünlük", "C) Erişilebilirlik", "D) İnkâr Edememe" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Gizlilik): Trafik yoğunluğu oluşturmak veriyi çalmak veya okumak anlamına gelmez.", "Yanlış Seçenek Açıklaması (Bütünlük): Hizmetin devre dışı kalması doğrudan veritabanı kayıtlarının değiştirilmesi değildir.", "Yanlış Seçenek Açıklaması (İnkâr Edememe): İnkâr edememe, yapılan bir işlemin sahibinin sonradan bunu reddedememesini sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sistemdeki veya yazılımdaki saldırganlar tarafından istismar edilebilecek güvenlik açığına ne ad verilir?",
                    SikA = "Zafiyet (Vulnerability)",
                    SikB = "Yedekleme (Backup)",
                    SikC = "Şifreleme (Encryption)",
                    SikD = "Normalizasyon",
                    Secenekler = new[] { "A) Zafiyet (Vulnerability)", "B) Yedekleme (Backup)", "C) Şifreleme (Encryption)", "D) Normalizasyon" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yedekleme (Backup)): Yedekleme veri kaybına karşı kopya alma işlemidir, güvenlik açığı değildir.", "Yanlış Seçenek Açıklaması (Şifreleme (Encryption)): Şifreleme veriyi korumak için kullanılan savunma yöntemidir.", "Yanlış Seçenek Açıklaması (Normalizasyon): Normalizasyon veritabanı tasarımında veri tekrarını azaltma sürecidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kullanıcının iddia ettiği kişi olduğunu kanıtlaması sürecine (örneğin kullanıcı adı ve parola ile giriş yapma) ne ad verilir?",
                    SikA = "Yetkilendirme (Authorization)",
                    SikB = "Kimlik Doğrulama (Authentication)",
                    SikC = "Şifreleme (Encryption)",
                    SikD = "Sanallaştırma",
                    Secenekler = new[] { "A) Yetkilendirme (Authorization)", "B) Kimlik Doğrulama (Authentication)", "C) Şifreleme (Encryption)", "D) Sanallaştırma" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yetkilendirme (Authorization)): Yetkilendirme, kimliği doğrulanan kullanıcının hangi kaynaklara erişebileceğini belirler.", "Yanlış Seçenek Açıklaması (Şifreleme (Encryption)): Şifreleme veriyi okunamaz hale dönüştürme işlemidir.", "Yanlış Seçenek Açıklaması (Sanallaştırma): Sanallaştırma donanım kaynakları üzerinde sanal makineler çalıştırma teknolojisidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Sisteme giriş yapmış bir kullanıcının yalnızca kendi ders notlarını görebilmesi ancak yönetici panelini açamaması hangi kavramla ilgilidir?",
                    SikA = "Kimlik Doğrulama",
                    SikB = "Veri Sıkıştırma",
                    SikC = "Yetkilendirme (Authorization)",
                    SikD = "Ağ Yönlendirme",
                    Secenekler = new[] { "A) Kimlik Doğrulama", "B) Veri Sıkıştırma", "C) Yetkilendirme (Authorization)", "D) Ağ Yönlendirme" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kimlik Doğrulama): Kimlik doğrulama kullanıcının kim olduğunu tespit eder, izin sınırlarını belirlemez.", "Yanlış Seçenek Açıklaması (Veri Sıkıştırma): Veri sıkıştırma depolama alanını azaltmaya yöneliktir, erişim kontrolü değildir.", "Yanlış Seçenek Açıklaması (Ağ Yönlendirme): Ağ yönlendirme paketlerin hedef ağa iletilmesiyle ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Her kullanıcıya veya programa yalnızca görevini yerine getirebilmesi için gereken minimum erişim hakkının verilmesine hangi güvenlik ilkesi denir?",
                    SikA = "Açık Erişim İlkesi",
                    SikB = "Tam Yetki İlkesi",
                    SikC = "Sınırsız Paylaşım İlkesi",
                    SikD = "En Az Yetki İlkesi (Principle of Least Privilege)",
                    Secenekler = new[] { "A) Açık Erişim İlkesi", "B) Tam Yetki İlkesi", "C) Sınırsız Paylaşım İlkesi", "D) En Az Yetki İlkesi (Principle of Least Privilege)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Açık Erişim İlkesi): Herkesin her kaynağa erişmesi güvenlik açısından saldırı yüzeyini aşırı büyütür.", "Yanlış Seçenek Açıklaması (Tam Yetki İlkesi): Tüm kullanıcılara yönetici yetkisi vermek olası bir ihlalde sistemin tamamen ele geçirilmesine yol açar.", "Yanlış Seçenek Açıklaması (Sınırsız Paylaşım İlkesi): Sınırsız paylaşım veri sızıntısı riskini artırır ve güvenlik ilkesi değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Sistemde hangi kullanıcının ne zaman hangi işlemi yaptığının kayıt altına alınması (loglama) hangi güvenlik kavramını destekler?",
                    SikA = "Hesap Verebilirlik (Accountability)",
                    SikB = "Görsel Tasarım",
                    SikC = "Bellek Yönetimi",
                    SikD = "Önbellekleme",
                    Secenekler = new[] { "A) Hesap Verebilirlik (Accountability)", "B) Görsel Tasarım", "C) Bellek Yönetimi", "D) Önbellekleme" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Görsel Tasarım): Görsel tasarım kullanıcı arayüzü estetiğiyle ilgilidir, denetim kaydı sağlamaz.", "Yanlış Seçenek Açıklaması (Bellek Yönetimi): Bellek yönetimi RAM tahsisi ve serbest bırakma işlemleridir.", "Yanlış Seçenek Açıklaması (Önbellekleme): Önbellekleme performansı artırmak için sık kullanılan verileri geçici olarak saklar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Siber güvenlikte \"Derinlemesine Savunma\" (Defense in Depth) yaklaşımı neyi ifade eder?",
                    SikA = "Sadece güçlü bir antivirüs kurup diğer önlemleri kapatmayı",
                    SikB = "Birden fazla bağımsız güvenlik katmanını birlikte kullanarak tek bir nokta aşılsa bile sistemi korumayı",
                    SikC = "Tüm sunucuların internet bağlantısını kalıcı olarak kesmeyi",
                    SikD = "Yalnızca yönetici parolasını uzun tutmayı",
                    Secenekler = new[] { "A) Sadece güçlü bir antivirüs kurup diğer önlemleri kapatmayı", "B) Birden fazla bağımsız güvenlik katmanını birlikte kullanarak tek bir nokta aşılsa bile sistemi korumayı", "C) Tüm sunucuların internet bağlantısını kalıcı olarak kesmeyi", "D) Yalnızca yönetici parolasını uzun tutmayı" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece güçlü bir antivirüs kurup diğer önlemleri kapatmayı): Tek bir güvenlik kontrolüne güvenmek tek nokta arızasına yol açar.", "Yanlış Seçenek Açıklaması (Tüm sunucuların internet bağlantısını kalıcı olarak kesmeyi): Hava boşluğu özel bir yöntemdir ancak derinlemesine savunma katmanlı koruma demektir.", "Yanlış Seçenek Açıklaması (Yalnızca yönetici parolasını uzun tutmayı): Güçlü parola önemlidir ancak tek başına çok katmanlı savunma oluşturmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Siber güvenlik bağlamında \"Saldırı Yüzeyi\" (Attack Surface) kavramı neyi tanımlar?",
                    SikA = "Sunucunun fiziksel ağırlığını",
                    SikB = "Kullanıcının ekran çözünürlüğünü",
                    SikC = "Bir sistemde saldırganların giriş yapabileceği veya istismar edebileceği tüm açık noktaların toplamını",
                    SikD = "Ağ kablosunun uzunluğunu",
                    Secenekler = new[] { "A) Sunucunun fiziksel ağırlığını", "B) Kullanıcının ekran çözünürlüğünü", "C) Bir sistemde saldırganların giriş yapabileceği veya istismar edebileceği tüm açık noktaların toplamını", "D) Ağ kablosunun uzunluğunu" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sunucunun fiziksel ağırlığını): Saldırı yüzeyi fiziksel ağırlıkla değil yazılımsal ve ağ erişim noktalarıyla ilgilidir.", "Yanlış Seçenek Açıklaması (Kullanıcının ekran çözünürlüğünü): Ekran çözünürlüğü görüntü ayarıdır, güvenlik açıklarının kapsamını belirlemez.", "Yanlış Seçenek Açıklaması (Ağ kablosunun uzunluğunu): Kablo uzunluğu fiziksel ağ katmanı ölçüsüdür, sistemin saldırı yüzeyini tanımlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Güçlü bir parola oluştururken aşağıdaki uygulamalardan hangisi en güvenlisidir?",
                    SikA = "Doğum tarihi ve ad-soyad kullanmak",
                    SikB = "Tüm hesaplarda aynı kolay hatırlanan parolayı kullanmak",
                    SikC = "Klavyede ardışık tuşlardan oluşan 6 karakterli şifre seçmek",
                    SikD = "Her hesap için benzersiz, uzun ve büyük/küçük harf, rakam ile özel karakter içeren parola kullanmak",
                    Secenekler = new[] { "A) Doğum tarihi ve ad-soyad kullanmak", "B) Tüm hesaplarda aynı kolay hatırlanan parolayı kullanmak", "C) Klavyede ardışık tuşlardan oluşan 6 karakterli şifre seçmek", "D) Her hesap için benzersiz, uzun ve büyük/küçük harf, rakam ile özel karakter içeren parola kullanmak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Doğum tarihi ve ad-soyad kullanmak): Kişisel bilgiler sosyal medya veya tahmin yoluyla kolayca elde edilebilir.", "Yanlış Seçenek Açıklaması (Tüm hesaplarda aynı kolay hatırlanan parolayı kullanmak): Bir sitedeki veri sızıntısı diğer tüm hesaplarınızın da ele geçirilmesine neden olur.", "Yanlış Seçenek Açıklaması (Klavyede ardışık tuşlardan oluşan 6 karakterli şifre seçmek): Kısa ve tahmin edilebilir diziler kaba kuvvet saldırılarıyla saniyeler içinde kırılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Çok Faktörlü Kimlik Doğrulama (MFA / 2FA) hesabın güvenliğini nasıl artırır?",
                    SikA = "Parolanın yanında telefon doğrulama kodu veya güvenlik anahtarı gibi ek bir doğrulama katmanı isteyerek",
                    SikB = "Parola gereksinimini tamamen kaldırarak",
                    SikC = "İnternet hızını iki katına çıkararak",
                    SikD = "Kullanıcı adını herkese açık hale getirerek",
                    Secenekler = new[] { "A) Parolanın yanında telefon doğrulama kodu veya güvenlik anahtarı gibi ek bir doğrulama katmanı isteyerek", "B) Parola gereksinimini tamamen kaldırarak", "C) İnternet hızını iki katına çıkararak", "D) Kullanıcı adını herkese açık hale getirerek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Parola gereksinimini tamamen kaldırarak): MFA genellikle bildiğiniz bir şeyin yanına sahip olduğunuz veya biyometrik bir faktör ekler.", "Yanlış Seçenek Açıklaması (İnternet hızını iki katına çıkararak): MFA bağlantı hızıyla değil kimlik doğrulama güvenliğiyle ilgilidir.", "Yanlış Seçenek Açıklaması (Kullanıcı adını herkese açık hale getirerek): MFA bilgileri herkese açmaz, yetkisiz girişi engeller." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Parmak izi veya yüz tanıma ile sisteme giriş yapmak hangi kimlik doğrulama faktörüne örnektir?",
                    SikA = "Bildiğiniz bir şey (Parola/PIN)",
                    SikB = "Olduğunuz bir şey (Biyometrik faktör)",
                    SikC = "Sahip olduğunuz bir şey (Akıllı kart)",
                    SikD = "Bulunduğunuz zaman dilimi",
                    Secenekler = new[] { "A) Bildiğiniz bir şey (Parola/PIN)", "B) Olduğunuz bir şey (Biyometrik faktör)", "C) Sahip olduğunuz bir şey (Akıllı kart)", "D) Bulunduğunuz zaman dilimi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bildiğiniz bir şey (Parola/PIN)): Parola ve güvenlik sorusu bilgi faktörüdür, biyolojik özellik değildir.", "Yanlış Seçenek Açıklaması (Sahip olduğunuz bir şey (Akıllı kart)): Fiziksel donanım anahtarı veya telefon sahiplik faktörüdür.", "Yanlış Seçenek Açıklaması (Bulunduğunuz zaman dilimi): Zaman dilimi temel biyometrik kimlik faktörü değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir saldırganın doğru parolayı bulmak için olası tüm karakter kombinasyonlarını otomatik yazılımla sırayla denemesi hangi saldırı türüdür?",
                    SikA = "Oltalama (Phishing)",
                    SikB = "Sosyal Mühendislik",
                    SikC = "Kaba Kuvvet Saldırısı (Brute Force)",
                    SikD = "Fiziksel Hırsızlık",
                    Secenekler = new[] { "A) Oltalama (Phishing)", "B) Sosyal Mühendislik", "C) Kaba Kuvvet Saldırısı (Brute Force)", "D) Fiziksel Hırsızlık" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Oltalama (Phishing)): Oltalama kullanıcıyı kandırarak bilgisini gönüllü girmesini sağlamaya çalışır.", "Yanlış Seçenek Açıklaması (Sosyal Mühendislik): Sosyal mühendislik teknik kombinasyon denemesi değil insan psikolojisini manipüle etme yöntemidir.", "Yanlış Seçenek Açıklaması (Fiziksel Hırsızlık): Fiziksel hırsızlık cihazın doğrudan çalınmasıdır, otomatik parola denemesi değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Sık kullanılan parolalar ve sözlük kelimelerinden oluşan hazır bir listeyi deneyerek hesap kırmaya çalışan saldırıya ne ad verilir?",
                    SikA = "DDoS Saldırısı",
                    SikB = "SQL Injection",
                    SikC = "ARP Zehirlenmesi",
                    SikD = "Sözlük Saldırısı (Dictionary Attack)",
                    Secenekler = new[] { "A) DDoS Saldırısı", "B) SQL Injection", "C) ARP Zehirlenmesi", "D) Sözlük Saldırısı (Dictionary Attack)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DDoS Saldırısı): DDoS hizmeti erişilemez hale getirmeye yöneliktir, parola kırma tekniği değildir.", "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection veritabanı sorgularını manipüle eden bir web/uygulama zafiyetidir.", "Yanlış Seçenek Açıklaması (ARP Zehirlenmesi): ARP zehirlenmesi yerel ağda trafik yönlendirmesini hedefleyen bir ağ saldırısıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Başka bir web sitesinden sızdırılmış e-posta ve parola çiftlerinin başka platformlarda otomatik olarak denenmesi saldırısına ne ad verilir?",
                    SikA = "Kimlik Bilgisi Doldurma (Credential Stuffing)",
                    SikB = "Port Tarama",
                    SikC = "Kod İnceleme",
                    SikD = "Yük Dengeleme",
                    Secenekler = new[] { "A) Kimlik Bilgisi Doldurma (Credential Stuffing)", "B) Port Tarama", "C) Kod İnceleme", "D) Yük Dengeleme" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Port Tarama): Port tarama bir sunucudaki açık ağ servislerini keşfetmek için yapılır.", "Yanlış Seçenek Açıklaması (Kod İnceleme): Kod inceleme yazılım kalitesini ve güvenliğini artırmak için kaynak kodun gözden geçirilmesidir.", "Yanlış Seçenek Açıklaması (Yük Dengeleme): Yük dengeleme gelen ağ trafiğini birden fazla sunucuya dağıtarak performansı artırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Onlarca farklı hesap için birbirinden farklı ve karmaşık parolaları güvenli biçimde saklamak amacıyla hangi araç önerilir?",
                    SikA = "Masaüstünde düz metin (.txt) dosyası",
                    SikB = "Şifrelenmiş bir Parola Yöneticisi (Password Manager)",
                    SikC = "Monitör kenarına yapıştırılan kâğıt not",
                    SikD = "Herkese açık bulut belge bağlantısı",
                    Secenekler = new[] { "A) Masaüstünde düz metin (.txt) dosyası", "B) Şifrelenmiş bir Parola Yöneticisi (Password Manager)", "C) Monitör kenarına yapıştırılan kâğıt not", "D) Herkese açık bulut belge bağlantısı" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Masaüstünde düz metin (.txt) dosyası): Şifresiz metin dosyaları bilgisayara erişen herkes veya zararlı yazılımlar tarafından kolayca okunabilir.", "Yanlış Seçenek Açıklaması (Monitör kenarına yapıştırılan kâğıt not): Fiziksel ortamda bulunan herkes parolaları doğrudan görebilir.", "Yanlış Seçenek Açıklaması (Herkese açık bulut belge bağlantısı): Bağlantıya sahip herkes parolalarınıza erişebilir ve büyük güvenlik ihlali doğar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Belirli sayıda başarısız giriş denemesinden sonra hesabın geçici olarak kilitlenmesi hangi saldırıya karşı etkili bir önlemdir?",
                    SikA = "Fiziksel güç kesintisi",
                    SikB = "Donanım ısınması",
                    SikC = "Çevrimiçi kaba kuvvet (Brute Force) parola denemeleri",
                    SikD = "Ekran kartı arızası",
                    Secenekler = new[] { "A) Fiziksel güç kesintisi", "B) Donanım ısınması", "C) Çevrimiçi kaba kuvvet (Brute Force) parola denemeleri", "D) Ekran kartı arızası" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Fiziksel güç kesintisi): Hesap kilitleme elektrik kesintisine karşı değil yazılımsal giriş saldırılarına karşı koruma sağlar.", "Yanlış Seçenek Açıklaması (Donanım ısınması): Hesap kilitleme donanım soğutmasıyla ilgili değildir.", "Yanlış Seçenek Açıklaması (Ekran kartı arızası): Hesap kilitleme kimlik doğrulama katmanında çalışır, donanım arızasını önlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Ortak kullanılan bir laboratuvar bilgisayarında işlem bittikten sonra oturumu kapatmamanın (Logout yapmamanın) en büyük riski nedir?",
                    SikA = "Bilgisayarın sesinin kısılması",
                    SikB = "Ekran parlaklığının azalması",
                    SikC = "Sabit diskin kapasitesinin artması",
                    SikD = "Sonraki kullanıcının aktif oturumunuz üzerinden hesabınıza yetkisiz erişmesi",
                    Secenekler = new[] { "A) Bilgisayarın sesinin kısılması", "B) Ekran parlaklığının azalması", "C) Sabit diskin kapasitesinin artması", "D) Sonraki kullanıcının aktif oturumunuz üzerinden hesabınıza yetkisiz erişmesi" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bilgisayarın sesinin kısılması): Açık bırakılan oturum ses ayarlarını değil hesap güvenliğini tehlikeye atar.", "Yanlış Seçenek Açıklaması (Ekran parlaklığının azalması): Ekran parlaklığı donanım/güç ayarıdır, oturum güvenliği riski değildir.", "Yanlış Seçenek Açıklaması (Sabit diskin kapasitesinin artması): Oturumu açık bırakmak disk kapasitesini artırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Yalnızca tek bir giriş oturumunda geçerli olan ve kısa süre içinde süresi dolan doğrulama koduna ne ad verilir?",
                    SikA = "Tek Kullanımlık Parola (OTP — One-Time Password)",
                    SikB = "Statik Parola",
                    SikC = "Varsayılan Parola",
                    SikD = "Açık Anahtar",
                    Secenekler = new[] { "A) Tek Kullanımlık Parola (OTP — One-Time Password)", "B) Statik Parola", "C) Varsayılan Parola", "D) Açık Anahtar" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Statik Parola): Statik parola kullanıcı değiştirene kadar her oturumda aynı kalır.", "Yanlış Seçenek Açıklaması (Varsayılan Parola): Varsayılan parola cihazların fabrika çıkışında gelen ve hemen değiştirilmesi gereken paroladır.", "Yanlış Seçenek Açıklaması (Açık Anahtar): Açık anahtar asimetrik kriptografide şifreleme veya imza doğrulama için paylaşılır, tek kullanımlık giriş kodu değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Güvenilir bir banka veya kurum gibi davranan sahte bir e-posta göndererek kullanıcıdan şifre veya kart bilgisi çalmaya çalışan saldırı türü hangisidir?",
                    SikA = "Veri Madenciliği",
                    SikB = "Oltalama (Phishing)",
                    SikC = "Sürüm Kontrolü",
                    SikD = "Önbellek Temizleme",
                    Secenekler = new[] { "A) Veri Madenciliği", "B) Oltalama (Phishing)", "C) Sürüm Kontrolü", "D) Önbellek Temizleme" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Veri Madenciliği): Veri madenciliği büyük veri kümelerinden anlamlı örüntüler çıkarma yöntemidir.", "Yanlış Seçenek Açıklaması (Sürüm Kontrolü): Sürüm kontrolü kaynak kod değişikliklerini Git gibi araçlarla takip etme sürecidir.", "Yanlış Seçenek Açıklaması (Önbellek Temizleme): Önbellek temizleme geçici dosyaları silme işlemidir, saldırı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kurbanın bilgisayarındaki dosyaları şifreleyerek erişilemez hale getiren ve dosyaları açmak için para talep eden zararlı yazılım türü nedir?",
                    SikA = "Reklam Yazılımı (Adware)",
                    SikB = "Derleyici (Compiler)",
                    SikC = "Fidye Yazılımı (Ransomware)",
                    SikD = "Sürücü Yazılımı (Driver)",
                    Secenekler = new[] { "A) Reklam Yazılımı (Adware)", "B) Derleyici (Compiler)", "C) Fidye Yazılımı (Ransomware)", "D) Sürücü Yazılımı (Driver)" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Reklam Yazılımı (Adware)): Adware istenmeyen reklamlar gösterir, dosyaları fidye için şifrelemez.", "Yanlış Seçenek Açıklaması (Derleyici (Compiler)): Derleyici kaynak kodu makine koduna çeviren geliştirme aracıdır.", "Yanlış Seçenek Açıklaması (Sürücü Yazılımı (Driver)): Sürücü işletim sisteminin donanım ile iletişim kurmasını sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kendisini faydalı veya zararsız bir oyun/program gibi göstererek kullanıcının kurmasını sağlayan, ancak arka planda kötü niyetli işler yapan zararlı yazılım hangisidir?",
                    SikA = "Güvenlik Duvarı",
                    SikB = "Yama (Patch)",
                    SikC = "Ağ Anahtarı",
                    SikD = "Truva Atı (Trojan Horse)",
                    Secenekler = new[] { "A) Güvenlik Duvarı", "B) Yama (Patch)", "C) Ağ Anahtarı", "D) Truva Atı (Trojan Horse)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Güvenlik Duvarı): Güvenlik duvarı ağ trafiğini denetleyen koruma aracıdır.", "Yanlış Seçenek Açıklaması (Yama (Patch)): Yama yazılımdaki hataları ve güvenlik açıklarını kapatmak için yayımlanan güncellemedir.", "Yanlış Seçenek Açıklaması (Ağ Anahtarı): Ağ anahtarı yerel ağ cihazlarını birbirine bağlayan donanımdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kullanıcı etkileşimine veya başka bir programa tutunmaya gerek duymadan ağ üzerinden kendi kendine diğer bilgisayarlara yayılabilen zararlı yazılım türü nedir?",
                    SikA = "Solucan (Worm)",
                    SikB = "Çerez (Cookie)",
                    SikC = "Sertifika",
                    SikD = "Eklenti (Plugin)",
                    Secenekler = new[] { "A) Solucan (Worm)", "B) Çerez (Cookie)", "C) Sertifika", "D) Eklenti (Plugin)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Çerez (Cookie)): Çerez tarayıcıda oturum ve tercih bilgilerini saklayan küçük veri dosyasıdır.", "Yanlış Seçenek Açıklaması (Sertifika): Dijital sertifika kimlik ve şifreleme anahtarını doğrulayan belgedir.", "Yanlış Seçenek Açıklaması (Eklenti (Plugin)): Eklenti bir uygulamaya ek işlev kazandıran modüldür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kullanıcının klavyede bastığı her tuşu gizlice kaydedip saldırgana ileten zararlı yazılım türü hangisidir?",
                    SikA = "Tarayıcı Önbelleği",
                    SikB = "Tuş Kaydedici (Keylogger)",
                    SikC = "Metin Düzenleyici",
                    SikD = "Ekran Koruyucu",
                    Secenekler = new[] { "A) Tarayıcı Önbelleği", "B) Tuş Kaydedici (Keylogger)", "C) Metin Düzenleyici", "D) Ekran Koruyucu" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tarayıcı Önbelleği): Önbellek web sayfalarını hızlı açmak için geçici kaynakları saklar, tuş kaydı yapmaz.", "Yanlış Seçenek Açıklaması (Metin Düzenleyici): Metin düzenleyici kullanıcının isteyerek yazı yazdığı normal bir uygulamadır.", "Yanlış Seçenek Açıklaması (Ekran Koruyucu): Ekran koruyucu sistem boştayken ekranı kapatan veya kilitleyen özelliktir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Tek bir kurum veya belirli bir kişi hakkında önceden bilgi toplanarak ona özel hazırlanan hedefli oltalama saldırısına ne ad verilir?",
                    SikA = "Rastgele Reklam",
                    SikB = "Sistem Yedekleme",
                    SikC = "Hedefli Oltalama (Spear Phishing)",
                    SikD = "Veri Sıkıştırma",
                    Secenekler = new[] { "A) Rastgele Reklam", "B) Sistem Yedekleme", "C) Hedefli Oltalama (Spear Phishing)", "D) Veri Sıkıştırma" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Rastgele Reklam): Rastgele reklamlar kişiye özel araştırma içeren hedefli siber saldırı değildir.", "Yanlış Seçenek Açıklaması (Sistem Yedekleme): Yedekleme veri kurtarma için yapılan koruyucu işlemdir.", "Yanlış Seçenek Açıklaması (Veri Sıkıştırma): Veri sıkıştırma dosya boyutunu küçültmeye yarar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "SMS (kısa mesaj) yoluyla gönderilen sahte kargo veya banka bağlantılarıyla yapılan oltalama saldırısı hangi adla bilinir?",
                    SikA = "Vishing",
                    SikB = "Patching",
                    SikC = "Hashing",
                    SikD = "Smishing",
                    Secenekler = new[] { "A) Vishing", "B) Patching", "C) Hashing", "D) Smishing" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Vishing): Vishing SMS yerine sesli telefon aramasıyla yapılan oltalama saldırısıdır.", "Yanlış Seçenek Açıklaması (Patching): Patching yazılımdaki güvenlik açıklarını yama ile kapatma işlemidir.", "Yanlış Seçenek Açıklaması (Hashing): Hashing veriden sabit uzunlukta özet değeri üretme işlemidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kullanıcının izni olmadan sistemde çalışıp kişisel verilerini, tarayıcı geçmişini veya oturum bilgilerini toplayan zararlı yazılım genel olarak nasıl adlandırılır?",
                    SikA = "Casus Yazılım (Spyware)",
                    SikB = "Açık Kaynak Yazılım",
                    SikC = "Ofis Yazılımı",
                    SikD = "Veritabanı Motoru",
                    Secenekler = new[] { "A) Casus Yazılım (Spyware)", "B) Açık Kaynak Yazılım", "C) Ofis Yazılımı", "D) Veritabanı Motoru" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Açık Kaynak Yazılım): Açık kaynak, kaynak kodunun incelenebilir olmasıdır; zararlı yazılım türü değildir.", "Yanlış Seçenek Açıklaması (Ofis Yazılımı): Ofis yazılımları belge ve tablo düzenlemek için kullanılan üretkenlik araçlarıdır.", "Yanlış Seçenek Açıklaması (Veritabanı Motoru): Veritabanı motoru verileri düzenli saklamak ve sorgulamak için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Şüpheli bir e-postada \"Hesabınız 1 saat içinde kapatılacak, hemen şu bağlantıya tıklayın\" gibi aciliyet hissi uyandıran ifade görmenizde ilk yapmanız gereken nedir?",
                    SikA = "Hemen bağlantıya tıklayıp şifreyi girmek",
                    SikB = "Bağlantıya tıklamadan gönderici adresini kontrol etmek ve kurumun resmî sitesine/uygulamasına doğrudan girerek doğrulamak",
                    SikC = "E-postayı tüm iş arkadaşlarına iletmek",
                    SikD = "Bilgisayarı sıfırlamadan parolayı e-postaya yanıt olarak yazmak",
                    Secenekler = new[] { "A) Hemen bağlantıya tıklayıp şifreyi girmek", "B) Bağlantıya tıklamadan gönderici adresini kontrol etmek ve kurumun resmî sitesine/uygulamasına doğrudan girerek doğrulamak", "C) E-postayı tüm iş arkadaşlarına iletmek", "D) Bilgisayarı sıfırlamadan parolayı e-postaya yanıt olarak yazmak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hemen bağlantıya tıklayıp şifreyi girmek): Sahte giriş sayfasına şifre girmek hesabın anında çalınmasına yol açar.", "Yanlış Seçenek Açıklaması (E-postayı tüm iş arkadaşlarına iletmek): Zararlı bağlantıyı başkalarına yaymak kurum içi riski büyütür.", "Yanlış Seçenek Açıklaması (Bilgisayarı sıfırlamadan parolayı e-postaya yanıt olarak yazmak): Hiçbir güvenilir kurum parolanızı e-posta yanıtı olarak istemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Sosyal mühendislik saldırılarının temel hedefi aşağıdakilerden hangisidir?",
                    SikA = "Yalnızca ağ kablolarını fiziksel olarak kesmek",
                    SikB = "İşlemci saat hızını düşürmek",
                    SikC = "İnsanların güvenini, merakını veya korkusunu kullanarak bilgi ya da erişim elde etmek",
                    SikD = "Veritabanı indekslerini yeniden oluşturmak",
                    Secenekler = new[] { "A) Yalnızca ağ kablolarını fiziksel olarak kesmek", "B) İşlemci saat hızını düşürmek", "C) İnsanların güvenini, merakını veya korkusunu kullanarak bilgi ya da erişim elde etmek", "D) Veritabanı indekslerini yeniden oluşturmak" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca ağ kablolarını fiziksel olarak kesmek): Fiziksel sabotaj sosyal mühendislik değil donanım zararlılığıdır.", "Yanlış Seçenek Açıklaması (İşlemci saat hızını düşürmek): Sosyal mühendislik donanım frekansını değil insan faktörünü hedef alır.", "Yanlış Seçenek Açıklaması (Veritabanı indekslerini yeniden oluşturmak): İndeks bakımı veritabanı yönetimi işlemidir, saldırı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Web tarayıcısında bir adresin HTTP yerine HTTPS ile başlaması neyi garanti eder?",
                    SikA = "Sitenin hiçbir yazılım hatası içermediğini",
                    SikB = "İnternet kotasının harcanmayacağını",
                    SikC = "Bilgisayarın virüslerden tamamen korunduğunu",
                    SikD = "Tarayıcı ile sunucu arasındaki iletişimin TLS ile şifrelendiğini ve sunucu kimliğinin sertifikayla doğrulandığını",
                    Secenekler = new[] { "A) Sitenin hiçbir yazılım hatası içermediğini", "B) İnternet kotasının harcanmayacağını", "C) Bilgisayarın virüslerden tamamen korunduğunu", "D) Tarayıcı ile sunucu arasındaki iletişimin TLS ile şifrelendiğini ve sunucu kimliğinin sertifikayla doğrulandığını" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sitenin hiçbir yazılım hatası içermediğini): HTTPS yalnızca iletişim kanalını şifreler; uygulamanın hatasız veya iyi niyetli olduğunu kanıtlamaz.", "Yanlış Seçenek Açıklaması (İnternet kotasının harcanmayacağını): HTTPS veri transferini ücretsiz veya kotasız yapmaz.", "Yanlış Seçenek Açıklaması (Bilgisayarın virüslerden tamamen korunduğunu): Zararlı dosyalar HTTPS bağlantısı üzerinden de indirilebilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir ağa gelen ve ağdan giden trafiği belirlenen güvenlik kurallarına göre izin veren veya engelleyen sistem hangisidir?",
                    SikA = "Güvenlik Duvarı (Firewall)",
                    SikB = "Yazıcı Sunucusu",
                    SikC = "Metin İşlemci",
                    SikD = "Disk Birleştirici",
                    Secenekler = new[] { "A) Güvenlik Duvarı (Firewall)", "B) Yazıcı Sunucusu", "C) Metin İşlemci", "D) Disk Birleştirici" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yazıcı Sunucusu): Yazıcı sunucusu yazdırma işlerini yönetir, ağ trafiğini filtrelemez.", "Yanlış Seçenek Açıklaması (Metin İşlemci): Metin işlemci belge oluşturma yazılımıdır.", "Yanlış Seçenek Açıklaması (Disk Birleştirici): Disk birleştirici dosya parçalarını depolama alanında düzenler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kafe veya havalimanı gibi halka açık güvensiz bir Wi-Fi ağında internet trafiğini şifreleyerek korumak için hangi teknoloji kullanılır?",
                    SikA = "FTP",
                    SikB = "VPN (Sanal Özel Ağ)",
                    SikC = "Telnet",
                    SikD = "HTTP",
                    Secenekler = new[] { "A) FTP", "B) VPN (Sanal Özel Ağ)", "C) Telnet", "D) HTTP" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (FTP): Standart FTP verileri ve parolaları şifresiz (düz metin) iletir.", "Yanlış Seçenek Açıklaması (Telnet): Telnet uzak erişim için kullanılır ancak tüm trafiği şifresiz gönderdiği için güvensizdir.", "Yanlış Seçenek Açıklaması (HTTP): HTTP web trafiğini şifrelemeden iletir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Kablosuz ağ (Wi-Fi) güvenliğinde güncel ve en güçlü standart aşağıdakilerden hangisidir?",
                    SikA = "WEP",
                    SikB = "Şifresiz Açık Ağ",
                    SikC = "WPA3",
                    SikD = "Telnet-WiFi",
                    Secenekler = new[] { "A) WEP", "B) Şifresiz Açık Ağ", "C) WPA3", "D) Telnet-WiFi" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (WEP): WEP çok eski ve dakikalar içinde kırılabilen zayıf bir kablosuz şifreleme protokolüdür.", "Yanlış Seçenek Açıklaması (Şifresiz Açık Ağ): Şifresiz ağda kablosuz trafik yakındaki saldırganlar tarafından kolayca dinlenebilir.", "Yanlış Seçenek Açıklaması (Telnet-WiFi): Bu isimde bir kablosuz güvenlik standardı yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "İki taraf arasındaki ağ iletişimine gizlice girerek gönderilen verileri dinleyen veya değiştiren saldırı türüne ne ad verilir?",
                    SikA = "Sürüm Yükseltme",
                    SikB = "Birim Testi",
                    SikC = "Yük Testi",
                    SikD = "Ortadaki Adam Saldırısı (MITM — Man-in-the-Middle)",
                    Secenekler = new[] { "A) Sürüm Yükseltme", "B) Birim Testi", "C) Yük Testi", "D) Ortadaki Adam Saldırısı (MITM — Man-in-the-Middle)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sürüm Yükseltme): Sürüm yükseltme yazılımı güncel tutma işlemidir.", "Yanlış Seçenek Açıklaması (Birim Testi): Birim testi yazılım bileşenlerinin doğru çalıştığını doğrulayan geliştirme sürecidir.", "Yanlış Seçenek Açıklaması (Yük Testi): Yük testi sistemin yüksek trafik altındaki performansını ölçer." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Çok sayıda ele geçirilmiş cihazdan (botnet) tek bir hedef sunucuya aynı anda yoğun istek göndererek hizmeti çökertmeye çalışan saldırı hangisidir?",
                    SikA = "DDoS (Dağıtık Hizmet Reddi)",
                    SikB = "SSL Sabitleme",
                    SikC = "Kod İmzalama",
                    SikD = "Veri Yedekleme",
                    Secenekler = new[] { "A) DDoS (Dağıtık Hizmet Reddi)", "B) SSL Sabitleme", "C) Kod İmzalama", "D) Veri Yedekleme" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SSL Sabitleme): SSL sabitleme uygulamanın yalnızca belirli sertifikalara güvenmesini sağlayan bir savunma yöntemidir.", "Yanlış Seçenek Açıklaması (Kod İmzalama): Kod imzalama yazılımın kaynağını ve değiştirilmediğini doğrulamak için kullanılır.", "Yanlış Seçenek Açıklaması (Veri Yedekleme): Veri yedekleme veri kaybını önlemeye yönelik bir güvenlik uygulamasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "HTTPS protokolünün varsayılan olarak kullandığı TCP port numarası hangisidir?",
                    SikA = "21",
                    SikB = "443",
                    SikC = "25",
                    SikD = "53",
                    Secenekler = new[] { "A) 21", "B) 443", "C) 25", "D) 53" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (21): 21 numaralı port varsayılan olarak FTP kontrol bağlantısı için kullanılır.", "Yanlış Seçenek Açıklaması (25): 25 numaralı port e-posta gönderim protokolü olan SMTP için kullanılır.", "Yanlış Seçenek Açıklaması (53): 53 numaralı port alan adı çözümleme sistemi DNS için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Uzak bir sunucuya komut satırından şifreli ve güvenli bağlantı kurmak için Telnet yerine hangi protokol kullanılmalıdır?",
                    SikA = "HTTP",
                    SikB = "FTP",
                    SikC = "SSH (Secure Shell)",
                    SikD = "POP3",
                    Secenekler = new[] { "A) HTTP", "B) FTP", "C) SSH (Secure Shell)", "D) POP3" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTTP): HTTP web sayfalarını düz metin olarak aktarmak içindir, uzak kabuk bağlantısı sağlamaz.", "Yanlış Seçenek Açıklaması (FTP): FTP dosya aktarımı içindir ve şifreleme sunmaz.", "Yanlış Seçenek Açıklaması (POP3): POP3 e-posta almak için kullanılan bir protokoldür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir cihazın ağ kartına üretici tarafından atanan fiziksel donanım adresine ne ad verilir?",
                    SikA = "URL Adresi",
                    SikB = "DNS Kaydı",
                    SikC = "Port Numarası",
                    SikD = "MAC Adresi",
                    Secenekler = new[] { "A) URL Adresi", "B) DNS Kaydı", "C) Port Numarası", "D) MAC Adresi" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (URL Adresi): URL internetteki web kaynaklarının konumunu belirten adrestir.", "Yanlış Seçenek Açıklaması (DNS Kaydı): DNS kaydı alan adlarını IP adresleriyle eşleştirir.", "Yanlış Seçenek Açıklaması (Port Numarası): Port numarası aynı cihaz üzerindeki farklı ağ uygulamalarını ayırt eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir ağdaki bilgisayarların alan adlarını (örneğin ornek.edu.tr) IP adreslerine çeviren sistem hangisidir?",
                    SikA = "DNS (Domain Name System)",
                    SikB = "BIOS",
                    SikC = "RAM",
                    SikD = "SQL",
                    Secenekler = new[] { "A) DNS (Domain Name System)", "B) BIOS", "C) RAM", "D) SQL" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (BIOS): BIOS bilgisayarın açılış donanım yazılımıdır, alan adı çözümlemez.", "Yanlış Seçenek Açıklaması (RAM): RAM bilgisayarın geçici çalışma belleğidir.", "Yanlış Seçenek Açıklaması (SQL): SQL ilişkisel veritabanı sorgulama dilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Şifreleme ve şifre çözme işlemlerinin her ikisinde de aynı gizli anahtarı kullanan kriptografi türü hangisidir?",
                    SikA = "Asimetrik Şifreleme",
                    SikB = "Simetrik Şifreleme",
                    SikC = "Tek Yönlü Özetleme",
                    SikD = "Base64 Kodlama",
                    Secenekler = new[] { "A) Asimetrik Şifreleme", "B) Simetrik Şifreleme", "C) Tek Yönlü Özetleme", "D) Base64 Kodlama" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Asimetrik Şifreleme): Asimetrik şifreleme açık anahtar ve özel anahtar olmak üzere iki farklı anahtar kullanır.", "Yanlış Seçenek Açıklaması (Tek Yönlü Özetleme): Özetleme (hash) geri çözülemez ve şifre çözme anahtarı içermez.", "Yanlış Seçenek Açıklaması (Base64 Kodlama): Base64 şifreleme değildir, gizli anahtar kullanmadan veriyi metin biçimine dönüştürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Açık anahtar (public key) ve özel anahtar (private key) çiftini kullanan şifreleme yaklaşımı hangisidir?",
                    SikA = "Simetrik Şifreleme",
                    SikB = "Sıkıştırma Algoritması",
                    SikC = "Asimetrik Şifreleme",
                    SikD = "Düz Metin Aktarımı",
                    Secenekler = new[] { "A) Simetrik Şifreleme", "B) Sıkıştırma Algoritması", "C) Asimetrik Şifreleme", "D) Düz Metin Aktarımı" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Simetrik Şifreleme): Simetrik şifrelemede taraflar yalnızca tek bir ortak gizli anahtar paylaşır.", "Yanlış Seçenek Açıklaması (Sıkıştırma Algoritması): Sıkıştırma veriyi küçültmek içindir, anahtar çiftiyle şifreleme yapmaz.", "Yanlış Seçenek Açıklaması (Düz Metin Aktarımı): Düz metin aktarımı hiçbir şifreleme uygulamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "İndirilen bir kurulum dosyasının resmî sitede yayımlanan SHA-256 özet değeriyle karşılaştırılması neyi kontrol eder?",
                    SikA = "Dosyanın ne kadar hızlı açılacağını",
                    SikB = "Bilgisayarın RAM miktarını",
                    SikC = "İnternet servis sağlayıcısının adını",
                    SikD = "Dosyanın indirme sırasında bozulmadığını veya zararlı kod eklenerek değiştirilmediğini",
                    Secenekler = new[] { "A) Dosyanın ne kadar hızlı açılacağını", "B) Bilgisayarın RAM miktarını", "C) İnternet servis sağlayıcısının adını", "D) Dosyanın indirme sırasında bozulmadığını veya zararlı kod eklenerek değiştirilmediğini" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Dosyanın ne kadar hızlı açılacağını): SHA-256 özet kontrolü performans değil bütünlük doğrulamasıdır.", "Yanlış Seçenek Açıklaması (Bilgisayarın RAM miktarını): Özet değeri donanım kapasitesini ölçmez.", "Yanlış Seçenek Açıklaması (İnternet servis sağlayıcısının adını): Dosya özeti yalnızca dosyanın bayt içeriğinden hesaplanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Veri kaybına ve fidye yazılımlarına karşı önerilen \"3-2-1 Yedekleme Kuralı\" neyi ifade eder?",
                    SikA = "Verinin 3 kopyası, 2 farklı depolama ortamı ve en az 1 kopyanın tesis dışı/çevrimdışı ortamda saklanmasını",
                    SikB = "Yalnızca ayda 3 kez şifre değiştirmeyi",
                    SikC = "Bilgisayarda 3 farklı tarayıcı kurmayı",
                    SikD = "Dosyaları 2 dakika sonra silmeyi",
                    Secenekler = new[] { "A) Verinin 3 kopyası, 2 farklı depolama ortamı ve en az 1 kopyanın tesis dışı/çevrimdışı ortamda saklanmasını", "B) Yalnızca ayda 3 kez şifre değiştirmeyi", "C) Bilgisayarda 3 farklı tarayıcı kurmayı", "D) Dosyaları 2 dakika sonra silmeyi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca ayda 3 kez şifre değiştirmeyi): 3-2-1 kuralı parola politikası değil yedekleme mimarisidir.", "Yanlış Seçenek Açıklaması (Bilgisayarda 3 farklı tarayıcı kurmayı): Tarayıcı sayısı veri yedekleme stratejisi değildir.", "Yanlış Seçenek Açıklaması (Dosyaları 2 dakika sonra silmeyi): Yedekleme veriyi silmek değil güvenli kopyalarını korumaktır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "İşletim sistemi ve yazılımların güvenlik güncellemelerini (yamalarını) düzenli olarak yüklemenin temel amacı nedir?",
                    SikA = "Ekran duvar kâğıdını değiştirmek",
                    SikB = "Bilinen güvenlik açıklarını kapatarak saldırganların bunları istismar etmesini önlemek",
                    SikC = "Tüm kullanıcı dosyalarını silmek",
                    SikD = "Güvenlik duvarını devre dışı bırakmak",
                    Secenekler = new[] { "A) Ekran duvar kâğıdını değiştirmek", "B) Bilinen güvenlik açıklarını kapatarak saldırganların bunları istismar etmesini önlemek", "C) Tüm kullanıcı dosyalarını silmek", "D) Güvenlik duvarını devre dışı bırakmak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ekran duvar kâğıdını değiştirmek): Güvenlik yamaları görsel tema değişikliği için değil açıkları gidermek için yayımlanır.", "Yanlış Seçenek Açıklaması (Tüm kullanıcı dosyalarını silmek): Yamalar kullanıcı verilerini silmez, yazılım bileşenlerini güvenli sürüme günceller.", "Yanlış Seçenek Açıklaması (Güvenlik duvarını devre dışı bırakmak): Güvenlik yamaları koruma mekanizmalarını kapatmaz, güçlendirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Otoparkta veya koridorda sahipsiz bulunan bir USB belleği iş bilgisayarına takmak neden ciddi bir güvenlik riskidir?",
                    SikA = "Bilgisayarın ekran rengini bozacağı için",
                    SikB = "USB bellekler yalnızca müzik dosyası taşıdığı için",
                    SikC = "İçinde zararlı yazılım veya otomatik komut çalıştıran donanım (BadUSB) bulunabileceği için",
                    SikD = "Klavyenin dilini kalıcı olarak sileceği için",
                    Secenekler = new[] { "A) Bilgisayarın ekran rengini bozacağı için", "B) USB bellekler yalnızca müzik dosyası taşıdığı için", "C) İçinde zararlı yazılım veya otomatik komut çalıştıran donanım (BadUSB) bulunabileceği için", "D) Klavyenin dilini kalıcı olarak sileceği için" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bilgisayarın ekran rengini bozacağı için): Asıl tehlike renk ayarı değil sisteme zararlı kod bulaşmasıdır.", "Yanlış Seçenek Açıklaması (USB bellekler yalnızca müzik dosyası taşıdığı için): USB bellekler çalıştırılabilir dosyalar ve zararlı donanım komutları da barındırabilir.", "Yanlış Seçenek Açıklaması (Klavyenin dilini kalıcı olarak sileceği için): Risk dil ayarı değil sistemin ele geçirilmesi ve ağa zararlı yayılmasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Antivirüs yazılımları bilinen zararlı yazılımları tespit etmek için en temel yöntem olarak hangisini kullanır?",
                    SikA = "İnternet tarayıcısının yer imlerini silme",
                    SikB = "Monitör parlaklığını ölçme",
                    SikC = "Tüm belgeleri PDF'e dönüştürme",
                    SikD = "İmza tabanlı tarama (bilinen zararlı kalıplarla karşılaştırma) ve davranış analizi",
                    Secenekler = new[] { "A) İnternet tarayıcısının yer imlerini silme", "B) Monitör parlaklığını ölçme", "C) Tüm belgeleri PDF'e dönüştürme", "D) İmza tabanlı tarama (bilinen zararlı kalıplarla karşılaştırma) ve davranış analizi" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İnternet tarayıcısının yer imlerini silme): Yer imlerini silmek zararlı tespiti sağlamaz.", "Yanlış Seçenek Açıklaması (Monitör parlaklığını ölçme): Parlaklık ölçümü zararlı yazılım tespitiyle ilgisizdir.", "Yanlış Seçenek Açıklaması (Tüm belgeleri PDF'e dönüştürme): Format dönüştürmek antivirüs çalışma mekanizması değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Sunucu odasına yalnızca kartlı geçiş ve kamera kaydıyla girilebilmesi hangi güvenlik kategorisine girer?",
                    SikA = "Fiziksel Güvenlik",
                    SikB = "Uygulama Katmanı Güvenliği",
                    SikC = "Tarayıcı Güvenliği",
                    SikD = "E-posta Güvenliği",
                    Secenekler = new[] { "A) Fiziksel Güvenlik", "B) Uygulama Katmanı Güvenliği", "C) Tarayıcı Güvenliği", "D) E-posta Güvenliği" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Uygulama Katmanı Güvenliği): Uygulama güvenliği yazılım kodları ve API'lerle ilgilidir, oda kapı erişimi değildir.", "Yanlış Seçenek Açıklaması (Tarayıcı Güvenliği): Tarayıcı güvenliği web istemcisindeki eklenti ve çerez korumalarıyla ilgilidir.", "Yanlış Seçenek Açıklaması (E-posta Güvenliği): E-posta güvenliği spam ve oltalama filtreleriyle ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir yazılım kurulum paketinin dijital imza (Code Signing) ile imzalanmış olması kullanıcıya ne sağlar?",
                    SikA = "Yazılımın internetsiz sınırsız depolama alanı vermesini",
                    SikB = "Yazılımın gerçekten belirttiği yayıncıdan geldiğini ve imzalandıktan sonra değiştirilmediğini doğrulamasını",
                    SikC = "Bilgisayarın işlemci hızının artmasını",
                    SikD = "Uygulamanın parola gerektirmeden çalışmasını",
                    Secenekler = new[] { "A) Yazılımın internetsiz sınırsız depolama alanı vermesini", "B) Yazılımın gerçekten belirttiği yayıncıdan geldiğini ve imzalandıktan sonra değiştirilmediğini doğrulamasını", "C) Bilgisayarın işlemci hızının artmasını", "D) Uygulamanın parola gerektirmeden çalışmasını" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yazılımın internetsiz sınırsız depolama alanı vermesini): Dijital imza depolama kapasitesi sağlamaz.", "Yanlış Seçenek Açıklaması (Bilgisayarın işlemci hızının artmasını): Dijital imza performans artırımı değil kimlik ve bütünlük doğrulaması yapar.", "Yanlış Seçenek Açıklaması (Uygulamanın parola gerektirmeden çalışmasını): Kod imzalama uygulamanın kimlik doğrulama kurallarını kaldırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Kolay",
                    SoruMetni = "Yeni kurulan bir ağ yönlendiricisinde (modem/router) yapılması gereken ilk temel güvenlik işlemi hangisidir?",
                    SikA = "Kablosuz ağ şifresini tamamen kapatmak",
                    SikB = "Yönetim arayüzünü herkese açık hale getirmek",
                    SikC = "Fabrika çıkışı varsayılan yönetici parolasını güçlü ve benzersiz bir parolayla değiştirmek",
                    SikD = "Güvenlik duvarını devre dışı bırakmak",
                    Secenekler = new[] { "A) Kablosuz ağ şifresini tamamen kapatmak", "B) Yönetim arayüzünü herkese açık hale getirmek", "C) Fabrika çıkışı varsayılan yönetici parolasını güçlü ve benzersiz bir parolayla değiştirmek", "D) Güvenlik duvarını devre dışı bırakmak" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kablosuz ağ şifresini tamamen kapatmak): Şifresiz kablosuz ağ yakındaki herkesin ağınıza izinsiz katılmasına izin verir.", "Yanlış Seçenek Açıklaması (Yönetim arayüzünü herkese açık hale getirmek): Yönetim panelini dış ağa açmak saldırganların cihaza erişmesini kolaylaştırır.", "Yanlış Seçenek Açıklaması (Güvenlik duvarını devre dışı bırakmak): Güvenlik duvarını kapatmak ağı dış tehditlere karşı savunmasız bırakır." }
                }
            };
        }
    }
}

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class SiberGuvenlikOrtaSorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir web uygulamasındaki yorum alanına eklenen zararlı JavaScript kodunun veritabanına kaydedilip sayfayı açan her kullanıcının tarayıcısında çalışması hangi XSS türüdür?",
                    SikA = "Stored (Kalıcı) XSS",
                    SikB = "Reflected (Yansıyan) XSS",
                    SikC = "CSRF",
                    SikD = "SQL Injection",
                    Secenekler = new[] { "A) Stored (Kalıcı) XSS", "B) Reflected (Yansıyan) XSS", "C) CSRF", "D) SQL Injection" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Reflected (Yansıyan) XSS): Yansıyan XSS zararlı kodu veritabanında kalıcı saklamaz, tek bir HTTP isteği ve yanıtında anlık yansıtır.", "Yanlış Seçenek Açıklaması (CSRF): CSRF kullanıcının tarayıcısında kod çalıştırmaktan ziyade aktif oturumunu kullanarak yetkisiz istek göndermeye odaklanır.", "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection tarayıcıda JavaScript çalıştırmaz, sunucudaki veritabanı sorgularını manipüle eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "XSS (Siteler Arası Betik Çalıştırma) saldırılarını önlemek için kullanıcıdan gelen metinler HTML çıktısına yazılırken en etkili savunma yöntemi hangisidir?",
                    SikA = "Metni yalnızca büyük harfe dönüştürmek",
                    SikB = "Bağlama uygun çıktı kodlaması (Output Encoding / HTML Encoding) uygulamak ve Content-Security-Policy (CSP) kullanmak",
                    SikC = "Veritabanı tablo adlarını değiştirmek",
                    SikD = "Kullanıcı parolasını Base64 ile kodlamak",
                    Secenekler = new[] { "A) Metni yalnızca büyük harfe dönüştürmek", "B) Bağlama uygun çıktı kodlaması (Output Encoding / HTML Encoding) uygulamak ve Content-Security-Policy (CSP) kullanmak", "C) Veritabanı tablo adlarını değiştirmek", "D) Kullanıcı parolasını Base64 ile kodlamak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Metni yalnızca büyük harfe dönüştürmek): HTML etiketleri büyük harfle de (<SCRIPT>) tarayıcılar tarafından yorumlanabilir.", "Yanlış Seçenek Açıklaması (Veritabanı tablo adlarını değiştirmek): Tablo isimleri tarayıcı tarafındaki betik çalıştırma zafiyetini engellemez.", "Yanlış Seçenek Açıklaması (Kullanıcı parolasını Base64 ile kodlamak): Base64 parola güvenliği veya XSS savunması sağlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir kullanıcının aktif oturumu bulunduğu bir bankacılık veya yönetim sitesinde, kullanıcının haberi olmadan başka bir web sitesi üzerinden istek tetiklenerek işlem yaptırılması hangi zafiyettir?",
                    SikA = "Port Tarama",
                    SikB = "DNS Önbellek Zehirlenmesi",
                    SikC = "CSRF (Cross-Site Request Forgery)",
                    SikD = "Buffer Overflow",
                    Secenekler = new[] { "A) Port Tarama", "B) DNS Önbellek Zehirlenmesi", "C) CSRF (Cross-Site Request Forgery)", "D) Buffer Overflow" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Port Tarama): Port tarama ağ seviyesinde açık servisleri tespit etme işlemidir.", "Yanlış Seçenek Açıklaması (DNS Önbellek Zehirlenmesi): DNS zehirlenmesi alan adı çözümlemesini sahte IP adresine yönlendirir.", "Yanlış Seçenek Açıklaması (Buffer Overflow): Buffer Overflow bellek tamponu taşmasına dayanan düşük seviye bir yazılım zafiyetidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "CSRF saldırılarına karşı web uygulamalarında kullanılan temel sunucu taraflı savunma önlemi aşağıdakilerden hangisidir?",
                    SikA = "Formlarda HTTP GET metodunu zorunlu kılmak",
                    SikB = "Tüm çerezleri silmek",
                    SikC = "Sayfa rengini rastgele değiştirmek",
                    SikD = "Tahmin edilemez Anti-CSRF token (Synchronizer Token) doğrulaması ve SameSite çerez özniteliği kullanmak",
                    Secenekler = new[] { "A) Formlarda HTTP GET metodunu zorunlu kılmak", "B) Tüm çerezleri silmek", "C) Sayfa rengini rastgele değiştirmek", "D) Tahmin edilemez Anti-CSRF token (Synchronizer Token) doğrulaması ve SameSite çerez özniteliği kullanmak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Formlarda HTTP GET metodunu zorunlu kılmak): Durum değiştiren işlemlerde GET kullanmak CSRF saldırılarını daha da kolaylaştırır.", "Yanlış Seçenek Açıklaması (Tüm çerezleri silmek): Çerezleri tamamen silmek oturum yönetimini bozar, doğru çözüm token ve SameSite kullanmaktır.", "Yanlış Seçenek Açıklaması (Sayfa rengini rastgele değiştirmek): Görsel değişiklikler siteler arası sahte istekleri engellemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir öğrencinin `/api/notlar/1042` adresindeki sayıyı `1043` olarak değiştirerek başka bir öğrencinin notlarını görüntüleyebilmesi hangi zafiyete örnektir?",
                    SikA = "IDOR (Insecure Direct Object Reference / Yetkisiz Nesne Erişimi)",
                    SikB = "Man-in-the-Middle",
                    SikC = "DDoS",
                    SikD = "Keylogging",
                    Secenekler = new[] { "A) IDOR (Insecure Direct Object Reference / Yetkisiz Nesne Erişimi)", "B) Man-in-the-Middle", "C) DDoS", "D) Keylogging" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Man-in-the-Middle): MITM ağ iletişiminin dinlenmesi veya değiştirilmesidir, API nesne yetkilendirme hatası değildir.", "Yanlış Seçenek Açıklaması (DDoS): DDoS servisin aşırı trafikle erişilemez hale getirilmesidir.", "Yanlış Seçenek Açıklaması (Keylogging): Keylogging klavye tuşlarının gizlice kaydedilmesidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir dosya indirme parametresinde `../../etc/passwd` veya `..\\..\\Windows\\win.ini` gibi dizin geçiş ifadeleri kullanılarak yetkisiz sistem dosyalarına ulaşılması hangi zafiyettir?",
                    SikA = "Clickjacking",
                    SikB = "Path Traversal (Dizin Gezintisi)",
                    SikC = "Session Timeout",
                    SikD = "ARP Spoofing",
                    Secenekler = new[] { "A) Clickjacking", "B) Path Traversal (Dizin Gezintisi)", "C) Session Timeout", "D) ARP Spoofing" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking gizli iframe katmanlarıyla kullanıcıyı istemediği bir düğmeye tıklatmaya çalışır.", "Yanlış Seçenek Açıklaması (Session Timeout): Oturum zaman aşımı güvenlik önlemidir, dosya yolu zafiyeti değildir.", "Yanlış Seçenek Açıklaması (ARP Spoofing): ARP Spoofing yerel ağda sahte ARP paketleri göndererek trafiği yönlendirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Oturum çerezine (Session Cookie) `HttpOnly` bayrağının eklenmesi hangi riski doğrudan azaltır?",
                    SikA = "Veritabanı bağlantısının kopmasını",
                    SikB = "Sunucunun disk alanının dolmasını",
                    SikC = "Bir XSS zafiyeti durumunda istemci tarafındaki JavaScript kodunun `document.cookie` ile oturum çerezini çalmasını",
                    SikD = "Kullanıcının parolasını unutmasını",
                    Secenekler = new[] { "A) Veritabanı bağlantısının kopmasını", "B) Sunucunun disk alanının dolmasını", "C) Bir XSS zafiyeti durumunda istemci tarafındaki JavaScript kodunun `document.cookie` ile oturum çerezini çalmasını", "D) Kullanıcının parolasını unutmasını" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Veritabanı bağlantısının kopmasını): HttpOnly tarayıcı çerez güvenliğiyle ilgilidir, veritabanı bağlantısını etkilemez.", "Yanlış Seçenek Açıklaması (Sunucunun disk alanının dolmasını): Çerez bayrakları sunucu disk kapasitesini yönetmez.", "Yanlış Seçenek Açıklaması (Kullanıcının parolasını unutmasını): HttpOnly kullanıcı hatırlatma mekanizması değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir çerezin yalnızca şifreli HTTPS bağlantıları üzerinden gönderilmesini zorunlu kılan çerez özniteliği hangisidir?",
                    SikA = "Path",
                    SikB = "Domain",
                    SikC = "Max-Age",
                    SikD = "Secure",
                    Secenekler = new[] { "A) Path", "B) Domain", "C) Max-Age", "D) Secure" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Path): Path çerezin hangi URL yolunda gönderileceğini belirler, HTTPS zorunluluğu getirmez.", "Yanlış Seçenek Açıklaması (Domain): Domain çerezin geçerli olduğu alan adını belirtir.", "Yanlış Seçenek Açıklaması (Max-Age): Max-Age çerezin geçerlilik süresini saniye cinsinden ayarlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Web sunucusunun tarayıcıya `Strict-Transport-Security` (HSTS) başlığını göndermesinin amacı nedir?",
                    SikA = "Tarayıcının belirtilen süre boyunca siteye yalnızca HTTPS üzerinden bağlanmasını zorunlu kılarak protokol düşürme (downgrade) saldırılarını önlemek",
                    SikB = "Siteyi arama motorlarından gizlemek",
                    SikC = "Tarayıcıdaki tüm JavaScript dosyalarını silmek",
                    SikD = "Sunucunun IP adresini gizlemek",
                    Secenekler = new[] { "A) Tarayıcının belirtilen süre boyunca siteye yalnızca HTTPS üzerinden bağlanmasını zorunlu kılarak protokol düşürme (downgrade) saldırılarını önlemek", "B) Siteyi arama motorlarından gizlemek", "C) Tarayıcıdaki tüm JavaScript dosyalarını silmek", "D) Sunucunun IP adresini gizlemek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Siteyi arama motorlarından gizlemek): Arama motoru dizinleme kuralları robots.txt veya meta etiketleriyle yönetilir.", "Yanlış Seçenek Açıklaması (Tarayıcıdaki tüm JavaScript dosyalarını silmek): HSTS betik yürütmeyi değil zorunlu HTTPS kullanımını denetler.", "Yanlış Seçenek Açıklaması (Sunucunun IP adresini gizlemek): HSTS IP adresini gizlemez, şifreli aktarım politikasını dayatır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir web sayfasının başka bir sitenin görünmez `<iframe>` katmanı içine gömülerek kullanıcının farkında olmadan hassas butonlara tıklatılması saldırısına ne ad verilir?",
                    SikA = "SQL Injection",
                    SikB = "Clickjacking (Tıklama Hırsızlığı)",
                    SikC = "Brute Force",
                    SikD = "DNS Tunneling",
                    Secenekler = new[] { "A) SQL Injection", "B) Clickjacking (Tıklama Hırsızlığı)", "C) Brute Force", "D) DNS Tunneling" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection veritabanı sorgusuna kötü amaçlı komut enjekte edilmesidir.", "Yanlış Seçenek Açıklaması (Brute Force): Brute Force parola veya anahtar kombinasyonlarını deneme saldırısıdır.", "Yanlış Seçenek Açıklaması (DNS Tunneling): DNS Tunneling veri sızdırmak için DNS sorgu/yanıtlarını tünel olarak kullanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kullanıcıdan alınan bir verinin doğrulanmadan işletim sistemi kabuğuna (`cmd.exe` veya `/bin/sh`) gönderilmesi hangi kritik zafiyete yol açar?",
                    SikA = "Clickjacking",
                    SikB = "Open Redirect",
                    SikC = "OS Command Injection (İşletim Sistemi Komut Enjeksiyonu)",
                    SikD = "Session Timeout",
                    Secenekler = new[] { "A) Clickjacking", "B) Open Redirect", "C) OS Command Injection (İşletim Sistemi Komut Enjeksiyonu)", "D) Session Timeout" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking arayüz katmanı hilesiyle ilgilidir, sunucu tarafında kabuk komutu çalıştırmaz.", "Yanlış Seçenek Açıklaması (Open Redirect): Open Redirect kullanıcıyı güvenilmeyen harici bir URL'ye yönlendirme zafiyetidir.", "Yanlış Seçenek Açıklaması (Session Timeout): Oturum zaman aşımı bir güvenlik zafiyeti değil koruma mekanizmasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir uygulamanın `Access-Control-Allow-Origin: *` başlığını kimlik doğrulama bilgileri (`Access-Control-Allow-Credentials: true`) ile birlikte kontrolsüz biçimde yansıtması hangi mekanizmanın yanlış yapılandırılmasıdır?",
                    SikA = "NTP",
                    SikB = "DHCP",
                    SikC = "SMTP",
                    SikD = "CORS (Cross-Origin Resource Sharing)",
                    Secenekler = new[] { "A) NTP", "B) DHCP", "C) SMTP", "D) CORS (Cross-Origin Resource Sharing)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (NTP): NTP ağ cihazlarının saat senkronizasyonu için kullanılan protokoldür.", "Yanlış Seçenek Açıklaması (DHCP): DHCP yerel ağdaki cihazlara otomatik IP adresi dağıtır.", "Yanlış Seçenek Açıklaması (SMTP): SMTP e-posta gönderimi için kullanılan protokoldür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Modern simetrik şifreleme standartlarında DES yerine AES (örneğin AES-256) tercih edilmesinin temel nedeni nedir?",
                    SikA = "DES'in 56 bitlik anahtar uzunluğunun günümüz donanımlarıyla kaba kuvvet saldırısıyla kolayca kırılabilmesi, AES'in ise çok daha güvenli ve hızlı olması",
                    SikB = "AES'in anahtar kullanmadan şifreleme yapması",
                    SikC = "DES'in yalnızca ses dosyalarında çalışması",
                    SikD = "AES'in veriyi sıkıştırıp yarı boyuta düşürmesi",
                    Secenekler = new[] { "A) DES'in 56 bitlik anahtar uzunluğunun günümüz donanımlarıyla kaba kuvvet saldırısıyla kolayca kırılabilmesi, AES'in ise çok daha güvenli ve hızlı olması", "B) AES'in anahtar kullanmadan şifreleme yapması", "C) DES'in yalnızca ses dosyalarında çalışması", "D) AES'in veriyi sıkıştırıp yarı boyuta düşürmesi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AES'in anahtar kullanmadan şifreleme yapması): AES 128, 192 veya 256 bitlik gizli anahtar kullanır.", "Yanlış Seçenek Açıklaması (DES'in yalnızca ses dosyalarında çalışması): DES blok şifreleme algoritmasıdır ve her türlü ikili veriyi işleyebilir.", "Yanlış Seçenek Açıklaması (AES'in veriyi sıkıştırıp yarı boyuta düşürmesi): Şifreleme veriyi sıkıştırmaz, gizlilik sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir belgenin dijital imzası oluşturulurken gönderici hangi anahtarı kullanır ve alıcı bu imzayı hangi anahtarla doğrular?",
                    SikA = "Gönderici açık anahtarla imzalar, alıcı kendi özel anahtarıyla doğrular",
                    SikB = "Gönderici kendi özel anahtarıyla (private key) imzalar, alıcı göndericinin açık anahtarıyla (public key) doğrular",
                    SikC = "Her iki taraf da parolasını düz metin olarak belgeye ekler",
                    SikD = "İmzalama ve doğrulama için anahtar kullanılmaz",
                    Secenekler = new[] { "A) Gönderici açık anahtarla imzalar, alıcı kendi özel anahtarıyla doğrular", "B) Gönderici kendi özel anahtarıyla (private key) imzalar, alıcı göndericinin açık anahtarıyla (public key) doğrular", "C) Her iki taraf da parolasını düz metin olarak belgeye ekler", "D) İmzalama ve doğrulama için anahtar kullanılmaz" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Gönderici açık anahtarla imzalar, alıcı kendi özel anahtarıyla doğrular): Açık anahtar herkeste bulunduğu için herkes sahte imza üretebilirdi; imza yalnızca özel anahtarla atılır.", "Yanlış Seçenek Açıklaması (Her iki taraf da parolasını düz metin olarak belgeye ekler): Düz metin parola eklemek dijital imza değil ciddi bir güvenlik açığıdır.", "Yanlış Seçenek Açıklaması (İmzalama ve doğrulama için anahtar kullanılmaz): Dijital imza asimetrik anahtar çiftine dayanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "TLS bağlantısında sunucunun sunduğu X.509 dijital sertifikasının sahte olmadığını doğrulayan güven zincirinin tepesinde hangi yapı bulunur?",
                    SikA = "Yerel DNS Önbelleği",
                    SikB = "DHCP Sunucusu",
                    SikC = "Sertifika Otoritesi (CA — Certificate Authority)",
                    SikD = "Dosya Sistemi Tablosu",
                    Secenekler = new[] { "A) Yerel DNS Önbelleği", "B) DHCP Sunucusu", "C) Sertifika Otoritesi (CA — Certificate Authority)", "D) Dosya Sistemi Tablosu" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yerel DNS Önbelleği): DNS önbelleği alan adını IP ile eşleştirir, X.509 sertifikası imzalamaz.", "Yanlış Seçenek Açıklaması (DHCP Sunucusu): DHCP yalnızca IP ve ağ yapılandırması dağıtır.", "Yanlış Seçenek Açıklaması (Dosya Sistemi Tablosu): Dosya sistemi diskin üzerindeki klasör ve dosya yapısını yönetir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "HMAC (Hash-based Message Authentication Code) mekanizması standart bir SHA-256 özetine ek olarak ne sağlar?",
                    SikA = "Mesajı sıkıştırarak yarı boyuta indirir",
                    SikB = "Mesajın şifresini anahtarsız çözer",
                    SikC = "Ağ gecikmesini sıfırlar",
                    SikD = "Gizli bir anahtar kullanarak hem mesaj bütünlüğünü hem de mesajın yetkili kaynaktan geldiğini (kimlik doğrulama) garanti eder",
                    Secenekler = new[] { "A) Mesajı sıkıştırarak yarı boyuta indirir", "B) Mesajın şifresini anahtarsız çözer", "C) Ağ gecikmesini sıfırlar", "D) Gizli bir anahtar kullanarak hem mesaj bütünlüğünü hem de mesajın yetkili kaynaktan geldiğini (kimlik doğrulama) garanti eder" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Mesajı sıkıştırarak yarı boyuta indirir): HMAC sıkıştırma algoritması değil mesaj doğrulama kodudur.", "Yanlış Seçenek Açıklaması (Mesajın şifresini anahtarsız çözer): HMAC mesajı şifrelemez veya çözmez, bütünlük ve kaynak doğrulaması yapar.", "Yanlış Seçenek Açıklaması (Ağ gecikmesini sıfırlar): Kriptografik doğrulama ağ gecikmesini ortadan kaldırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Parola saklamada SHA-256 yerine BCrypt, Argon2 veya PBKDF2 gibi algoritmaların kullanılmasının teknik gerekçesi nedir?",
                    SikA = "SHA-256 çok hızlı çalıştığı için GPU ile saniyede milyarlarca parola denenebilir; BCrypt/Argon2 ise tuzlu ve ayarlanabilir maliyetle kaba kuvveti yavaşlatır",
                    SikB = "SHA-256 yalnızca 4 karakterli metinleri özetleyebilir",
                    SikC = "BCrypt parolayı geri çözülebilir biçimde şifreler",
                    SikD = "Argon2 internet bağlantısı olmadan çalışamaz",
                    Secenekler = new[] { "A) SHA-256 çok hızlı çalıştığı için GPU ile saniyede milyarlarca parola denenebilir; BCrypt/Argon2 ise tuzlu ve ayarlanabilir maliyetle kaba kuvveti yavaşlatır", "B) SHA-256 yalnızca 4 karakterli metinleri özetleyebilir", "C) BCrypt parolayı geri çözülebilir biçimde şifreler", "D) Argon2 internet bağlantısı olmadan çalışamaz" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SHA-256 yalnızca 4 karakterli metinleri özetleyebilir): SHA-256 herhangi bir uzunluktaki veriyi özetleyebilir, sorun hızının parola kırmaya elverişli olmasıdır.", "Yanlış Seçenek Açıklaması (BCrypt parolayı geri çözülebilir biçimde şifreler): BCrypt tek yönlü parola özetleme algoritmasıdır, geri çözülemez.", "Yanlış Seçenek Açıklaması (Argon2 internet bağlantısı olmadan çalışamaz): Argon2 tamamen yerel olarak hesaplanan bir parola türetme fonksiyonudur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "C# uygulamasında oturum anahtarı, şifre sıfırlama token'ı veya tuz (salt) üretirken neden `new Random()` yerine `RandomNumberGenerator.GetBytes()` kullanılmalıdır?",
                    SikA = "`new Random()` yalnızca negatif sayılar üretir",
                    SikB = "`new Random()` öngörülebilir bir sözde rastgele üreteçtir; `RandomNumberGenerator` ise kriptografik olarak güvenli (CSPRNG) ve tahmin edilemez baytlar üretir",
                    SikC = "`RandomNumberGenerator` yalnızca Linux üzerinde çalışır",
                    SikD = "`new Random()` derleme hatası verir",
                    Secenekler = new[] { "A) `new Random()` yalnızca negatif sayılar üretir", "B) `new Random()` öngörülebilir bir sözde rastgele üreteçtir; `RandomNumberGenerator` ise kriptografik olarak güvenli (CSPRNG) ve tahmin edilemez baytlar üretir", "C) `RandomNumberGenerator` yalnızca Linux üzerinde çalışır", "D) `new Random()` derleme hatası verir" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (`new Random()` yalnızca negatif sayılar üretir): Random pozitif sayılar üretir, ancak iç durumu ve tohum değeri tahmin edilebilir olduğu için güvenlik amaçlı kullanılmaz.", "Yanlış Seçenek Açıklaması (`RandomNumberGenerator` yalnızca Linux üzerinde çalışır): System.Security.Cryptography.RandomNumberGenerator Windows, Linux ve macOS'ta çalışır.", "Yanlış Seçenek Açıklaması (`new Random()` derleme hatası verir): Random derlenir ancak kriptografik token üretimi için güvensizdir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Süresi dolmadan önce özel anahtarı sızdırılan bir dijital sertifikanın geçersiz ilan edildiğini istemcilerin kontrol etmesi için kullanılan mekanizmalar hangileridir?",
                    SikA = "HTML ve CSS",
                    SikB = "SQL ve LINQ",
                    SikC = "CRL (Sertifika İptal Listesi) ve OCSP (Çevrimiçi Sertifika Durum Protokolü)",
                    SikD = "ZIP ve GZIP",
                    Secenekler = new[] { "A) HTML ve CSS", "B) SQL ve LINQ", "C) CRL (Sertifika İptal Listesi) ve OCSP (Çevrimiçi Sertifika Durum Protokolü)", "D) ZIP ve GZIP" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTML ve CSS): HTML ve CSS web sayfası işaretleme ve stil dilleridir.", "Yanlış Seçenek Açıklaması (SQL ve LINQ): SQL ve LINQ veri sorgulama teknolojileridir, PKI iptal mekanizması değildir.", "Yanlış Seçenek Açıklaması (ZIP ve GZIP): ZIP ve GZIP veri sıkıştırma biçimleridir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "TLS el sıkışması (handshake) tamamlandıktan sonra asıl veri iletişiminde RSA gibi asimetrik algoritmalar yerine neden AES gibi simetrik algoritmalar kullanılır?",
                    SikA = "Simetrik algoritmaların anahtarsız çalışması nedeniyle",
                    SikB = "Asimetrik algoritmaların tarayıcılar tarafından desteklenmemesi nedeniyle",
                    SikC = "Simetrik algoritmaların yalnızca metin verisini şifrelemesi nedeniyle",
                    SikD = "Asimetrik şifreleme işlem gücü açısından çok yavaş olduğu için yalnızca oturum anahtarını güvenle paylaşmakta, simetrik şifreleme ise hızlı toplu veri aktarımında kullanılır",
                    Secenekler = new[] { "A) Simetrik algoritmaların anahtarsız çalışması nedeniyle", "B) Asimetrik algoritmaların tarayıcılar tarafından desteklenmemesi nedeniyle", "C) Simetrik algoritmaların yalnızca metin verisini şifrelemesi nedeniyle", "D) Asimetrik şifreleme işlem gücü açısından çok yavaş olduğu için yalnızca oturum anahtarını güvenle paylaşmakta, simetrik şifreleme ise hızlı toplu veri aktarımında kullanılır" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Simetrik algoritmaların anahtarsız çalışması nedeniyle): Simetrik algoritmalar ortak oturum anahtarı kullanır.", "Yanlış Seçenek Açıklaması (Asimetrik algoritmaların tarayıcılar tarafından desteklenmemesi nedeniyle): Tarayıcılar el sıkışma ve sertifika doğrulama için asimetrik kriptografiyi destekler.", "Yanlış Seçenek Açıklaması (Simetrik algoritmaların yalnızca metin verisini şifrelemesi nedeniyle): Simetrik algoritmalar her türlü bayt akışını şifreler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "API anahtarları ve veritabanı parolaları Git deposuna gönderilmemeli; bunun yerine nasıl yönetilmelidir?",
                    SikA = "`.gitignore` içindeki yerel yapılandırma dosyaları, ortam değişkenleri veya güvenli gizli anahtar kasaları (Secret Manager / Vault) aracılığıyla",
                    SikB = "README.md dosyasına tablo olarak yazarak",
                    SikC = "Kaynak kodda yorum satırı içine saklayarak",
                    SikD = "Uygulama penceresinin başlık çubuğunda göstererek",
                    Secenekler = new[] { "A) `.gitignore` içindeki yerel yapılandırma dosyaları, ortam değişkenleri veya güvenli gizli anahtar kasaları (Secret Manager / Vault) aracılığıyla", "B) README.md dosyasına tablo olarak yazarak", "C) Kaynak kodda yorum satırı içine saklayarak", "D) Uygulama penceresinin başlık çubuğunda göstererek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (README.md dosyasına tablo olarak yazarak): README dosyaları genellikle herkese veya tüm ekibe açıktır, parolaların anında sızmasına yol açar.", "Yanlış Seçenek Açıklaması (Kaynak kodda yorum satırı içine saklayarak): Yorum satırları Git geçmişinde kalıcı olarak saklanır ve otomatik tarayıcılarla kolayca bulunur.", "Yanlış Seçenek Açıklaması (Uygulama penceresinin başlık çubuğunda göstererek): Başlık çubuğu ekrandaki herkes tarafından görülebilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "MD5 ve SHA-1 algoritmalarının dijital imza ve sertifika doğrulamada artık güvensiz kabul edilmesinin temel kriptografik nedeni nedir?",
                    SikA = "Çıktılarının yalnızca Türkçe karakter içermesi",
                    SikB = "Çarpışma (Collision) saldırılarına karşı kırılmış olmaları, yani iki farklı verinin aynı özet değerini üretebilmesi",
                    SikC = "Windows işletim sisteminde çalışmamaları",
                    SikD = "Çok fazla bellek (RAM) tüketmeleri",
                    Secenekler = new[] { "A) Çıktılarının yalnızca Türkçe karakter içermesi", "B) Çarpışma (Collision) saldırılarına karşı kırılmış olmaları, yani iki farklı verinin aynı özet değerini üretebilmesi", "C) Windows işletim sisteminde çalışmamaları", "D) Çok fazla bellek (RAM) tüketmeleri" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Çıktılarının yalnızca Türkçe karakter içermesi): Hash çıktıları onaltılık (hex) karakterlerden oluşur.", "Yanlış Seçenek Açıklaması (Windows işletim sisteminde çalışmamaları): Eski uyumluluk için hâlâ kütüphanelerde bulunur, ancak güvenlik için önerilmezler.", "Yanlış Seçenek Açıklaması (Çok fazla bellek (RAM) tüketmeleri): Aksine MD5 ve SHA-1 çok hafif ve hızlı algoritmalardır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Asimetrik şifrelemede gizlilik sağlamak amacıyla Ali, Ayşe'ye yalnızca Ayşe'nin okuyabileceği şifreli bir mesaj göndermek istiyorsa mesajı hangi anahtarla şifrelemelidir?",
                    SikA = "Ali'nin kendi özel anahtarıyla",
                    SikB = "Ali'nin kendi açık anahtarıyla",
                    SikC = "Ayşe'nin açık anahtarıyla (public key)",
                    SikD = "Ortak Wi-Fi parolasıyla",
                    Secenekler = new[] { "A) Ali'nin kendi özel anahtarıyla", "B) Ali'nin kendi açık anahtarıyla", "C) Ayşe'nin açık anahtarıyla (public key)", "D) Ortak Wi-Fi parolasıyla" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ali'nin kendi özel anahtarıyla): Ali'nin özel anahtarıyla yapılan işlem gizlilik değil dijital imza sağlar; Ali'nin açık anahtarına sahip herkes okuyabilir.", "Yanlış Seçenek Açıklaması (Ali'nin kendi açık anahtarıyla): Bu durumda mesajı yalnızca Ali'nin kendisi çözebilir, Ayşe okuyamaz.", "Yanlış Seçenek Açıklaması (Ortak Wi-Fi parolasıyla): Wi-Fi parolası uçtan uca asimetrik mesaj şifreleme anahtarı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kriptografide \"Anahtar Rotasyonu\" (Key Rotation) uygulaması ne anlama gelir?",
                    SikA = "Şifreleme anahtarını metin dosyasına kopyalamak",
                    SikB = "Aynı anahtarı sonsuza kadar kullanmak",
                    SikC = "Anahtarı ters çevirerek kullanmak",
                    SikD = "Şifreleme veya API anahtarlarını belirli periyotlarla veya şüphe durumunda yenileriyle değiştirerek sızıntı etkisini sınırlamak",
                    Secenekler = new[] { "A) Şifreleme anahtarını metin dosyasına kopyalamak", "B) Aynı anahtarı sonsuza kadar kullanmak", "C) Anahtarı ters çevirerek kullanmak", "D) Şifreleme veya API anahtarlarını belirli periyotlarla veya şüphe durumunda yenileriyle değiştirerek sızıntı etkisini sınırlamak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Şifreleme anahtarını metin dosyasına kopyalamak): Düz metin dosyasına kopyalamak anahtar güvenliğini zayıflatır.", "Yanlış Seçenek Açıklaması (Aynı anahtarı sonsuza kadar kullanmak): Süresiz kullanılan anahtar ele geçirildiğinde geçmiş ve gelecek tüm veriler tehlikeye girer.", "Yanlış Seçenek Açıklaması (Anahtarı ters çevirerek kullanmak): Anahtar rotasyonu yeni kriptografik anahtar üretmeyi ifade eder, mevcut anahtarı ters çevirmeyi değil." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "IDS (Saldırı Tespit Sistemi) ile IPS (Saldırı Önleme Sistemi) arasındaki temel fark nedir?",
                    SikA = "IDS şüpheli trafiği pasif olarak izleyip alarm üretir; IPS ise trafik hattında aktif yer alarak zararlı paketleri otomatik olarak engelleyebilir",
                    SikB = "IDS yalnızca Wi-Fi ağlarında, IPS yalnızca kablolu ağlarda çalışır",
                    SikC = "IDS veritabanını yedekler, IPS ekran kartını günceller",
                    SikD = "İkisi arasında hiçbir fark yoktur",
                    Secenekler = new[] { "A) IDS şüpheli trafiği pasif olarak izleyip alarm üretir; IPS ise trafik hattında aktif yer alarak zararlı paketleri otomatik olarak engelleyebilir", "B) IDS yalnızca Wi-Fi ağlarında, IPS yalnızca kablolu ağlarda çalışır", "C) IDS veritabanını yedekler, IPS ekran kartını günceller", "D) İkisi arasında hiçbir fark yoktur" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (IDS yalnızca Wi-Fi ağlarında, IPS yalnızca kablolu ağlarda çalışır): Her iki sistem de farklı ağ ortamlarında kullanılabilir.", "Yanlış Seçenek Açıklaması (IDS veritabanını yedekler, IPS ekran kartını günceller): Her ikisi de ağ ve sistem güvenliği izleme/koruma bileşenleridir.", "Yanlış Seçenek Açıklaması (İkisi arasında hiçbir fark yoktur): Tespit (Detection) pasif uyarı verirken, önleme (Prevention) aktif müdahale uygular." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "SQL Injection ve XSS gibi uygulama katmanı (Layer 7) HTTP/HTTPS saldırılarını filtrelemek için web sunucularının önüne konumlandırılan güvenlik bileşeni hangisidir?",
                    SikA = "DHCP Rölesi",
                    SikB = "WAF (Web Application Firewall)",
                    SikC = "SMTP Sunucusu",
                    SikD = "Yazıcı Kuyruğu",
                    Secenekler = new[] { "A) DHCP Rölesi", "B) WAF (Web Application Firewall)", "C) SMTP Sunucusu", "D) Yazıcı Kuyruğu" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DHCP Rölesi): DHCP rölesi IP dağıtım paketlerini alt ağlar arasında iletir, HTTP saldırısı engellemez.", "Yanlış Seçenek Açıklaması (SMTP Sunucusu): SMTP sunucusu e-posta iletimi yapar.", "Yanlış Seçenek Açıklaması (Yazıcı Kuyruğu): Yazıcı kuyruğu yazdırma belgelerini sıraya koyar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kurumsal ağ mimarisinde internete açık web veya e-posta sunucularının, iç ağdan yalıtılmış ara bir güvenlik bölgesinde barındırılmasına ne ad verilir?",
                    SikA = "BIOS",
                    SikB = "Loopback",
                    SikC = "DMZ (Demilitarized Zone / Tampon Bölge)",
                    SikD = "Swap Alanı",
                    Secenekler = new[] { "A) BIOS", "B) Loopback", "C) DMZ (Demilitarized Zone / Tampon Bölge)", "D) Swap Alanı" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (BIOS): BIOS bilgisayarın açılış yazılımıdır, ağ segmentasyonu değildir.", "Yanlış Seçenek Açıklaması (Loopback): Loopback (127.0.0.1) cihazın kendi içine yönlendirdiği yerel arayüzdür.", "Yanlış Seçenek Açıklaması (Swap Alanı): Swap alanı işletim sisteminin disk üzerinde kullandığı sanal bellek alanıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kurumsal bir ağda misafir Wi-Fi cihazlarını muhasebe ve veritabanı sunucularından mantıksal olarak ayırmak için en yaygın kullanılan ağ tekniği hangisidir?",
                    SikA = "Tek bir ortak Hub kullanmak",
                    SikB = "Tüm portları internete açmak",
                    SikC = "MAC adreslerini silmek",
                    SikD = "VLAN (Sanal Yerel Alan Ağı) ve güvenlik duvarı kurallarıyla ağ segmentasyonu uygulamak",
                    Secenekler = new[] { "A) Tek bir ortak Hub kullanmak", "B) Tüm portları internete açmak", "C) MAC adreslerini silmek", "D) VLAN (Sanal Yerel Alan Ağı) ve güvenlik duvarı kurallarıyla ağ segmentasyonu uygulamak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tek bir ortak Hub kullanmak): Hub tüm trafiği her porta yayınladığı için izolasyon sağlamaz, dinlemeyi kolaylaştırır.", "Yanlış Seçenek Açıklaması (Tüm portları internete açmak): Tüm portları açmak saldırı yüzeyini kontrolsüz biçimde büyütür.", "Yanlış Seçenek Açıklaması (MAC adreslerini silmek): Ağ kartları Katman 2 iletişimi için MAC adresine ihtiyaç duyar, böyle bir izolasyon yöntemi yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "E-posta güvenliğinde sahte gönderici (spoofing) saldırılarını önlemek için birlikte kullanılan üç temel DNS tabanlı doğrulama standardı hangileridir?",
                    SikA = "SPF, DKIM ve DMARC",
                    SikB = "HTTP, FTP ve Telnet",
                    SikC = "PNG, JPEG ve SVG",
                    SikD = "TCP, UDP ve ICMP",
                    Secenekler = new[] { "A) SPF, DKIM ve DMARC", "B) HTTP, FTP ve Telnet", "C) PNG, JPEG ve SVG", "D) TCP, UDP ve ICMP" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTTP, FTP ve Telnet): Bunlar genel aktarım ve erişim protokolleridir, e-posta alan adı doğrulama standardı değildir.", "Yanlış Seçenek Açıklaması (PNG, JPEG ve SVG): Bunlar görüntü dosyası biçimleridir.", "Yanlış Seçenek Açıklaması (TCP, UDP ve ICMP): Bunlar ağ ve taşıma katmanı protokolleridir, e-posta sahteciliğini doğrulamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "TCP üçlü el sıkışma (SYN, SYN-ACK, ACK) sürecini istismar ederek hedef sunucuda çok sayıda yarı açık bağlantı bırakıp kaynakları tüketen saldırı türü hangisidir?",
                    SikA = "SQL Injection",
                    SikB = "SYN Flood",
                    SikC = "XSS",
                    SikD = "Phishing",
                    Secenekler = new[] { "A) SQL Injection", "B) SYN Flood", "C) XSS", "D) Phishing" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection veritabanı sorgularına yönelik bir uygulama katmanı saldırısıdır.", "Yanlış Seçenek Açıklaması (XSS): XSS web tarayıcısında zararlı betik çalıştırma zafiyetidir.", "Yanlış Seçenek Açıklaması (Phishing): Phishing kullanıcıyı kandırmaya dayalı sosyal mühendislik yöntemidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "DNS yanıtlarının kriptografik olarak imzalanarak DNS önbellek zehirlenmesi ve sahte yönlendirme saldırılarına karşı korunmasını sağlayan genişletme hangisidir?",
                    SikA = "DHCPv6",
                    SikB = "SNMPv1",
                    SikC = "DNSSEC",
                    SikD = "TFTP",
                    Secenekler = new[] { "A) DHCPv6", "B) SNMPv1", "C) DNSSEC", "D) TFTP" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DHCPv6): DHCPv6 IPv6 adres dağıtımı içindir, DNS kayıtlarını imzalamaz.", "Yanlış Seçenek Açıklaması (SNMPv1): SNMPv1 eski ve şifresiz bir ağ izleme protokolüdür.", "Yanlış Seçenek Açıklaması (TFTP): TFTP kimlik doğrulamasız basit dosya aktarım protokolüdür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Yerel ağda (LAN) saldırganın kendisini varsayılan ağ geçidi (gateway) gibi tanıtarak kurbanın trafiğini kendi üzerinden geçirmek için sahte IP-MAC eşleşmeleri göndermesi hangi saldırıdır?",
                    SikA = "Password Spraying",
                    SikB = "Clickjacking",
                    SikC = "SQL Injection",
                    SikD = "ARP Spoofing (ARP Zehirlenmesi)",
                    Secenekler = new[] { "A) Password Spraying", "B) Clickjacking", "C) SQL Injection", "D) ARP Spoofing (ARP Zehirlenmesi)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Password Spraying): Password Spraying çok sayıda kullanıcı hesabında birkaç yaygın parolayı deneme saldırısıdır.", "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking web arayüzünde gizli katman kullanarak tıklama yönlendirir.", "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection veritabanı sorgularını manipüle eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Sunucu güvenliğini sıkılaştırma (Hardening) sürecinde kullanılmayan ağ servislerinin ve açık portların kapatılması neden önemlidir?",
                    SikA = "Saldırı yüzeyini küçülterek gereksiz servislerdeki olası zafiyetlerin istismar edilmesini engellemek için",
                    SikB = "Sunucunun ekran çözünürlüğünü büyütmek için",
                    SikC = "Tüm kullanıcı verilerini silmek için",
                    SikD = "IP adresini gizli tutmak için",
                    Secenekler = new[] { "A) Saldırı yüzeyini küçülterek gereksiz servislerdeki olası zafiyetlerin istismar edilmesini engellemek için", "B) Sunucunun ekran çözünürlüğünü büyütmek için", "C) Tüm kullanıcı verilerini silmek için", "D) IP adresini gizli tutmak için" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sunucunun ekran çözünürlüğünü büyütmek için): Ağ portlarını kapatmak görüntü ayarlarını etkilemez.", "Yanlış Seçenek Açıklaması (Tüm kullanıcı verilerini silmek için): Sıkılaştırma kullanıcı verilerini silmez, yalnızca gereksiz erişim noktalarını kapatır.", "Yanlış Seçenek Açıklaması (IP adresini gizli tutmak için): Port kapatmak sunucunun IP adresini değiştirmez, açık servisleri sınırlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Ağ Erişim Kontrolü (NAC — Network Access Control) sistemi bir cihaz kurum ağına bağlanmadan önce neyi denetler?",
                    SikA = "Cihazın kasa rengini",
                    SikB = "Cihazın kimliğini, güvenlik duruşunu (güncel antivirüs/yama durumu) ve hangi ağ segmentine erişim yetkisi olduğunu",
                    SikC = "Kullanıcının masaüstü duvar kâğıdını",
                    SikD = "Monitörün yenileme hızını",
                    Secenekler = new[] { "A) Cihazın kasa rengini", "B) Cihazın kimliğini, güvenlik duruşunu (güncel antivirüs/yama durumu) ve hangi ağ segmentine erişim yetkisi olduğunu", "C) Kullanıcının masaüstü duvar kâğıdını", "D) Monitörün yenileme hızını" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Cihazın kasa rengini): NAC donanımın dış görünümünü değil ağ güvenlik politikasına uyumluluğunu denetler.", "Yanlış Seçenek Açıklaması (Kullanıcının masaüstü duvar kâğıdını): Duvar kâğıdı kurumsal ağ erişim politikasının ölçütü değildir.", "Yanlış Seçenek Açıklaması (Monitörün yenileme hızını): Ekran yenileme hızı ağ güvenliğiyle ilgisizdir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Ağ yöneticisinin yetkili analiz için ağ paketlerini yakalayıp incelediği (örneğin Wireshark ile) işlem, yetkisiz bir saldırgan tarafından şifresiz verileri çalmak için yapıldığında ne olarak adlandırılır?",
                    SikA = "Code Signing",
                    SikB = "Load Balancing",
                    SikC = "Packet Sniffing (Ağ Dinleme)",
                    SikD = "Garbage Collection",
                    Secenekler = new[] { "A) Code Signing", "B) Load Balancing", "C) Packet Sniffing (Ağ Dinleme)", "D) Garbage Collection" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Code Signing): Kod imzalama yürütülebilir dosyaların kaynağını doğrulamaktır.", "Yanlış Seçenek Açıklaması (Load Balancing): Yük dengeleme trafiği sunucular arasında paylaştırır.", "Yanlış Seçenek Açıklaması (Garbage Collection): Garbage Collection yönetilen bellek ortamlarında kullanılmayan nesneleri temizler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir web uygulamasının önünde konumlanan Ters Proxy (Reverse Proxy) güvenlik açısından hangi katkıyı sağlar?",
                    SikA = "İç ağdaki arka uç sunucularının doğrudan internete açılmasını engeller, TLS sonlandırma, hız sınırlama ve erişim filtreleme sunar",
                    SikB = "Tüm kullanıcı parolalarını düz metne çevirir",
                    SikC = "Arka uç sunucularında yama ihtiyacını tamamen kaldırır",
                    SikD = "Veritabanı indekslerini siler",
                    Secenekler = new[] { "A) İç ağdaki arka uç sunucularının doğrudan internete açılmasını engeller, TLS sonlandırma, hız sınırlama ve erişim filtreleme sunar", "B) Tüm kullanıcı parolalarını düz metne çevirir", "C) Arka uç sunucularında yama ihtiyacını tamamen kaldırır", "D) Veritabanı indekslerini siler" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm kullanıcı parolalarını düz metne çevirir): Ters proxy parolaları düz metne çevirmez, trafiği güvenli biçimde yönlendirir.", "Yanlış Seçenek Açıklaması (Arka uç sunucularında yama ihtiyacını tamamen kaldırır): Ters proxy ek bir savunma katmanıdır ancak arka uç sunucularının güncel tutulması yine zorunludur.", "Yanlış Seçenek Açıklaması (Veritabanı indekslerini siler): Ters proxy HTTP/ağ katmanında çalışır, veritabanı yapısını değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Girdi doğrulamada \"Kara Liste\" (Denylist) yerine \"Beyaz Liste\" (Allowlist) yaklaşımının tercih edilmesinin sebebi nedir?",
                    SikA = "Kara listenin yalnızca sayıları kabul etmesi",
                    SikB = "Olası tüm kötü niyetli karakter ve kaçış kombinasyonlarını eksiksiz listelemek neredeyse imkânsızdır; beyaz liste ise yalnızca beklenen geçerli biçime izin verir",
                    SikC = "Beyaz listenin doğrulama yapmadan her girdiyi kabul etmesi",
                    SikD = "Kara listenin C# dilinde desteklenmemesi",
                    Secenekler = new[] { "A) Kara listenin yalnızca sayıları kabul etmesi", "B) Olası tüm kötü niyetli karakter ve kaçış kombinasyonlarını eksiksiz listelemek neredeyse imkânsızdır; beyaz liste ise yalnızca beklenen geçerli biçime izin verir", "C) Beyaz listenin doğrulama yapmadan her girdiyi kabul etmesi", "D) Kara listenin C# dilinde desteklenmemesi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kara listenin yalnızca sayıları kabul etmesi): Kara liste yasaklı ifadeleri tanımlar, yalnızca sayılarla sınırlı değildir.", "Yanlış Seçenek Açıklaması (Beyaz listenin doğrulama yapmadan her girdiyi kabul etmesi): Tam tersine beyaz liste yalnızca açıkça izin verilen kalıpları kabul eder.", "Yanlış Seçenek Açıklaması (Kara listenin C# dilinde desteklenmemesi): İki yaklaşım da herhangi bir dilde yazılabilir, ancak beyaz liste güvenlik açısından daha sağlamdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Üretim ortamındaki bir uygulamada veritabanı veya istisna (exception) hatalarının ham yığın iziyle (stack trace) birlikte son kullanıcıya gösterilmesi neden tehlikelidir?",
                    SikA = "Kullanıcının ekranını karartır",
                    SikB = "Uygulamanın lisansını iptal eder",
                    SikC = "Tablo adları, dosya yolları, kütüphane sürümleri ve SQL yapısı gibi iç mimari bilgileri saldırganlara ifşa eder",
                    SikD = "Veritabanındaki tüm tabloları siler",
                    Secenekler = new[] { "A) Kullanıcının ekranını karartır", "B) Uygulamanın lisansını iptal eder", "C) Tablo adları, dosya yolları, kütüphane sürümleri ve SQL yapısı gibi iç mimari bilgileri saldırganlara ifşa eder", "D) Veritabanındaki tüm tabloları siler" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcının ekranını karartır): Ham hata mesajı ekranı karartmaz, hassas teknik detayları sızdırır.", "Yanlış Seçenek Açıklaması (Uygulamanın lisansını iptal eder): Hata mesajı göstermek lisans durumunu değiştirmez.", "Yanlış Seçenek Açıklaması (Veritabanındaki tüm tabloları siler): Stack trace göstermek bilgi ifşası (Information Disclosure) zafiyetidir, tabloları silmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Uygulama günlükleri (loglar) oluşturulurken aşağıdaki verilerden hangisinin log dosyalarına düz metin olarak yazılmasından kesinlikle kaçınılmalıdır?",
                    SikA = "Olay zaman damgası (Timestamp)",
                    SikB = "Hata kodu (Error Code)",
                    SikC = "İstek süresi (ms)",
                    SikD = "Kullanıcı parolaları, oturum anahtarları (token) ve kredi kartı numaraları",
                    Secenekler = new[] { "A) Olay zaman damgası (Timestamp)", "B) Hata kodu (Error Code)", "C) İstek süresi (ms)", "D) Kullanıcı parolaları, oturum anahtarları (token) ve kredi kartı numaraları" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Olay zaman damgası (Timestamp)): Zaman damgası olay incelemesi ve korelasyon için loglarda bulunması gereken temel bilgidir.", "Yanlış Seçenek Açıklaması (Hata kodu (Error Code)): Hata kodları sorun giderme ve güvenlik analizi için faydalıdır.", "Yanlış Seçenek Açıklaması (İstek süresi (ms)): Performans ve anomali tespiti için istek süresi güvenle loglanabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Rol Tabanlı Erişim Kontrolü (RBAC — Role-Based Access Control) sisteminde izinler kullanıcılara nasıl atanır?",
                    SikA = "İzinler önce \"Öğrenci\", \"Eğitmen\", \"Yönetici\" gibi rollere tanımlanır; kullanıcılar bu rollere atanarak ilgili yetkileri alır",
                    SikB = "Her kullanıcıya her oturumda rastgele izin verilir",
                    SikC = "İzinler yalnızca kullanıcının bilgisayar adına göre belirlenir",
                    SikD = "Tüm kullanıcılar otomatik olarak yönetici yetkisi alır",
                    Secenekler = new[] { "A) İzinler önce \"Öğrenci\", \"Eğitmen\", \"Yönetici\" gibi rollere tanımlanır; kullanıcılar bu rollere atanarak ilgili yetkileri alır", "B) Her kullanıcıya her oturumda rastgele izin verilir", "C) İzinler yalnızca kullanıcının bilgisayar adına göre belirlenir", "D) Tüm kullanıcılar otomatik olarak yönetici yetkisi alır" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Her kullanıcıya her oturumda rastgele izin verilir): Erişim kontrolü deterministik ve politika tabanlıdır, rastgele değildir.", "Yanlış Seçenek Açıklaması (İzinler yalnızca kullanıcının bilgisayar adına göre belirlenir): Bilgisayar adı kolayca değiştirilebilir ve rol tabanlı yetkilendirme ölçütü değildir.", "Yanlış Seçenek Açıklaması (Tüm kullanıcılar otomatik olarak yönetici yetkisi alır): Bu durum En Az Yetki ilkesine ve RBAC mantığına tamamen aykırıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kullanıcı başarıyla giriş yaptığında sunucunun yeni bir oturum kimliği (Session ID) üretmemesi hangi saldırıya zemin hazırlar?",
                    SikA = "ARP Spoofing",
                    SikB = "Oturum Sabitleme (Session Fixation)",
                    SikC = "DNS Amplification",
                    SikD = "Buffer Underflow",
                    Secenekler = new[] { "A) ARP Spoofing", "B) Oturum Sabitleme (Session Fixation)", "C) DNS Amplification", "D) Buffer Underflow" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ARP Spoofing): ARP Spoofing yerel ağdaki Katman 2 paketlerini hedef alır.", "Yanlış Seçenek Açıklaması (DNS Amplification): DNS Amplification yansıtmalı DDoS saldırı tekniğidir.", "Yanlış Seçenek Açıklaması (Buffer Underflow): Buffer Underflow bellek sınır hatasıdır, web oturum kimliği yönetimiyle ilgili değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "JWT (JSON Web Token) kullanan bir API'de sunucunun token içeriğindeki kullanıcı rolüne (`role: admin`) güvenebilmesi için mutlaka ne yapması gerekir?",
                    SikA = "Token'ın yalnızca Base64 uzunluğunu kontrol etmek",
                    SikB = "Token'ı hiç doğrulamadan JSON olarak çözmek",
                    SikC = "Token'ın kriptografik imzasını, beklenen algoritmayı ve geçerlilik süresini (`exp`) sunucu tarafında doğrulamak",
                    SikD = "Token'ı kullanıcıdan e-posta ile tekrar istemek",
                    Secenekler = new[] { "A) Token'ın yalnızca Base64 uzunluğunu kontrol etmek", "B) Token'ı hiç doğrulamadan JSON olarak çözmek", "C) Token'ın kriptografik imzasını, beklenen algoritmayı ve geçerlilik süresini (`exp`) sunucu tarafında doğrulamak", "D) Token'ı kullanıcıdan e-posta ile tekrar istemek" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Token'ın yalnızca Base64 uzunluğunu kontrol etmek): Saldırgan aynı uzunlukta sahte bir payload oluşturabilir.", "Yanlış Seçenek Açıklaması (Token'ı hiç doğrulamadan JSON olarak çözmek): JWT gövdesi yalnızca Base64Url kodludur; imza doğrulanmazsa saldırgan rol alanını kolayca değiştirebilir.", "Yanlış Seçenek Açıklaması (Token'ı kullanıcıdan e-posta ile tekrar istemek): JWT doğrulaması e-posta ile değil kriptografik imza doğrulamasıyla yapılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kullanıcıların profil fotoğrafı yükleyebildiği bir sistemde yalnızca dosya uzantısının `.jpg` olduğunu kontrol etmek neden yetersizdir?",
                    SikA = "JPG dosyaları internette görüntülenemez",
                    SikB = "Windows dosya uzantılarını desteklemez",
                    SikC = "Dosya boyutu her zaman 0 bayt olur",
                    SikD = "Saldırgan zararlı bir betiği `.jpg` adıyla yükleyebilir; dosya imzası (magic bytes), boyut sınırı, yeniden işleme ve güvenli klasörde çalıştırma izni olmadan saklama gerekir",
                    Secenekler = new[] { "A) JPG dosyaları internette görüntülenemez", "B) Windows dosya uzantılarını desteklemez", "C) Dosya boyutu her zaman 0 bayt olur", "D) Saldırgan zararlı bir betiği `.jpg` adıyla yükleyebilir; dosya imzası (magic bytes), boyut sınırı, yeniden işleme ve güvenli klasörde çalıştırma izni olmadan saklama gerekir" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (JPG dosyaları internette görüntülenemez): JPG en yaygın web görüntü formatlarından biridir.", "Yanlış Seçenek Açıklaması (Windows dosya uzantılarını desteklemez): Windows dosya uzantılarını kullanır, ancak uzantı tek başına dosya içeriğini garanti etmez.", "Yanlış Seçenek Açıklaması (Dosya boyutu her zaman 0 bayt olur): Yüklenen dosyalar zararlı içerik barındırabilir, boyutları 0 değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir projede kullanılan üçüncü parti NuGet/npm paketlerindeki bilinen güvenlik açıklarını düzenli olarak takip etmek neden kritik önem taşır?",
                    SikA = "Üçüncü parti kütüphanelerdeki bilinen zafiyetler (CVE) ana uygulamanın kodunda hata olmasa bile sistemin ele geçirilmesine yol açabilir",
                    SikB = "Paket sayısı arttıkça monitör parlaklığı düşer",
                    SikC = "Eski paketler yalnızca hafta sonları çalışır",
                    SikD = "Kütüphane açıkları yalnızca veritabanı olmayan projeleri etkiler",
                    Secenekler = new[] { "A) Üçüncü parti kütüphanelerdeki bilinen zafiyetler (CVE) ana uygulamanın kodunda hata olmasa bile sistemin ele geçirilmesine yol açabilir", "B) Paket sayısı arttıkça monitör parlaklığı düşer", "C) Eski paketler yalnızca hafta sonları çalışır", "D) Kütüphane açıkları yalnızca veritabanı olmayan projeleri etkiler" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Paket sayısı arttıkça monitör parlaklığı düşer): Yazılım bağımlılıklarının donanım parlaklığıyla ilgisi yoktur.", "Yanlış Seçenek Açıklaması (Eski paketler yalnızca hafta sonları çalışır): Zafiyetli paketler her zaman istismar edilebilir durumdadır.", "Yanlış Seçenek Açıklaması (Kütüphane açıkları yalnızca veritabanı olmayan projeleri etkiler): Bağımlılık zafiyetleri (tedarik zinciri riski) tüm modern yazılım projelerini etkiler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Kurumsal güvenlik operasyonlarında farklı sunucu, güvenlik duvarı ve uygulamalardan gelen logları tek merkezde toplayıp ilişkilendirerek saldırı uyarısı üreten sistem hangisidir?",
                    SikA = "IDE",
                    SikB = "SIEM (Security Information and Event Management)",
                    SikC = "BIOS",
                    SikD = "CDN",
                    Secenekler = new[] { "A) IDE", "B) SIEM (Security Information and Event Management)", "C) BIOS", "D) CDN" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (IDE): IDE yazılım geliştirme ortamıdır (örneğin Visual Studio), güvenlik log korelasyonu yapmaz.", "Yanlış Seçenek Açıklaması (BIOS): BIOS donanım başlatma yazılımıdır.", "Yanlış Seçenek Açıklaması (CDN): CDN statik içerikleri coğrafi olarak dağıtarak hızlandıran içerik dağıtım ağıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "\"Sıfır Güven\" (Zero Trust) güvenlik mimarisinin temel ilkesi aşağıdakilerden hangisidir?",
                    SikA = "Kurum içi ağdan gelen tüm isteklere doğrulama yapmadan güvenmek",
                    SikB = "Tüm kullanıcıların sisteme erişimini tamamen engellemek",
                    SikC = "Asla güvenme, her zaman doğrula (Never Trust, Always Verify); ağ konumundan bağımsız her erişim isteğini kimlik, cihaz ve en az yetki temelinde sürekli doğrulamak",
                    SikD = "Yalnızca dış güvenlik duvarına güvenip iç ağı izlememek",
                    Secenekler = new[] { "A) Kurum içi ağdan gelen tüm isteklere doğrulama yapmadan güvenmek", "B) Tüm kullanıcıların sisteme erişimini tamamen engellemek", "C) Asla güvenme, her zaman doğrula (Never Trust, Always Verify); ağ konumundan bağımsız her erişim isteğini kimlik, cihaz ve en az yetki temelinde sürekli doğrulamak", "D) Yalnızca dış güvenlik duvarına güvenip iç ağı izlememek" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kurum içi ağdan gelen tüm isteklere doğrulama yapmadan güvenmek): Bu yaklaşım Zero Trust'ın ortadan kaldırmayı hedeflediği eski çevre güvenliği (perimeter) modelidir.", "Yanlış Seçenek Açıklaması (Tüm kullanıcıların sisteme erişimini tamamen engellemek): Zero Trust işi durdurmaz, her erişimi en az yetkiyle ve sürekli doğrulamayla kontrollü biçimde sağlar.", "Yanlış Seçenek Açıklaması (Yalnızca dış güvenlik duvarına güvenip iç ağı izlememek): İç ağda yanal hareketi (lateral movement) önlemek için iç iletişim de doğrulanmalıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Sızma testi (Penetration Testing) türlerinden hangisinde test uzmanına kaynak kod, ağ topolojisi ve sistem mimarisi hakkında tam bilgi verilir?",
                    SikA = "Kara Kutu (Black Box)",
                    SikB = "Kör Test",
                    SikC = "Rastgele Tarama",
                    SikD = "Beyaz Kutu (White Box)",
                    Secenekler = new[] { "A) Kara Kutu (Black Box)", "B) Kör Test", "C) Rastgele Tarama", "D) Beyaz Kutu (White Box)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kara Kutu (Black Box)): Black Box testinde uzmana sistem hakkında hiçbir ön bilgi verilmez, dışarıdaki bir saldırgan gibi hareket eder.", "Yanlış Seçenek Açıklaması (Kör Test): Kör testte güvenlik ekibine veya test uzmanına sınırlı bilgi verilir, tam mimari paylaşılmaz.", "Yanlış Seçenek Açıklaması (Rastgele Tarama): Rastgele tarama sistematik bir White Box mimari incelemesi değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Bir siber güvenlik olayına müdahale (Incident Response) sürecinde enfekte olmuş bir bilgisayarın ağ bağlantısının kesilmesi hangi aşamaya karşılık gelir?",
                    SikA = "Sınırlandırma / Karantina (Containment)",
                    SikB = "Ön Hazırlık (Preparation)",
                    SikC = "Kullanıcı Eğitimi",
                    SikD = "Pazarlama Analizi",
                    Secenekler = new[] { "A) Sınırlandırma / Karantina (Containment)", "B) Ön Hazırlık (Preparation)", "C) Kullanıcı Eğitimi", "D) Pazarlama Analizi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ön Hazırlık (Preparation)): Hazırlık aşaması olay gerçekleşmeden önce politika, araç ve ekiplerin hazırlanmasını kapsar.", "Yanlış Seçenek Açıklaması (Kullanıcı Eğitimi): Kullanıcı eğitimi önleyici bir farkındalık sürecidir, anlık enfeksiyon karantinası değildir.", "Yanlış Seçenek Açıklaması (Pazarlama Analizi): Pazarlama analizi olay müdahale yaşam döngüsünün bir parçası değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "Henüz yazılım üreticisi tarafından bilinmeyen veya yaması yayımlanmamış bir güvenlik açığına ne ad verilir?",
                    SikA = "Eski Yama",
                    SikB = "Sıfır Gün Zafiyeti (Zero-Day Vulnerability)",
                    SikC = "Açık Kaynak Lisansı",
                    SikD = "Sürüm Notu",
                    Secenekler = new[] { "A) Eski Yama", "B) Sıfır Gün Zafiyeti (Zero-Day Vulnerability)", "C) Açık Kaynak Lisansı", "D) Sürüm Notu" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Eski Yama): Eski yama daha önce yayımlanmış güncellemeleri ifade eder.", "Yanlış Seçenek Açıklaması (Açık Kaynak Lisansı): Lisans yazılımın kullanım haklarını belirler, güvenlik açığı değildir.", "Yanlış Seçenek Açıklaması (Sürüm Notu): Sürüm notu yazılımda yapılan değişiklikleri özetleyen belgedir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Orta",
                    SoruMetni = "KVKK ve GDPR gibi kişisel veri koruma düzenlemelerinde \"Veri Minimizasyonu\" ilkesi neyi gerektirir?",
                    SikA = "Mümkün olan her kişisel veriyi süresiz olarak toplamak ve saklamak",
                    SikB = "Verileri yalnızca küçük yazı tipiyle göstermek",
                    SikC = "Yalnızca belirli ve meşru amaç için gerçekten gerekli olan asgari düzeyde kişisel veriyi toplamak ve amaç bitince silmek/anonimleştirmek",
                    SikD = "Tüm veritabanını herkese açık paylaşmak",
                    Secenekler = new[] { "A) Mümkün olan her kişisel veriyi süresiz olarak toplamak ve saklamak", "B) Verileri yalnızca küçük yazı tipiyle göstermek", "C) Yalnızca belirli ve meşru amaç için gerçekten gerekli olan asgari düzeyde kişisel veriyi toplamak ve amaç bitince silmek/anonimleştirmek", "D) Tüm veritabanını herkese açık paylaşmak" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Mümkün olan her kişisel veriyi süresiz olarak toplamak ve saklamak): Gereksiz veri toplamak veri ihlali durumunda etkiyi büyütür ve veri minimizasyonuna aykırıdır.", "Yanlış Seçenek Açıklaması (Verileri yalnızca küçük yazı tipiyle göstermek): Veri minimizasyonu görsel boyutla değil toplanan veri kapsamıyla ilgilidir.", "Yanlış Seçenek Açıklaması (Tüm veritabanını herkese açık paylaşmak): Kişisel verilerin yetkisiz paylaşımı ciddi bir gizlilik ve mevzuat ihlalidir." }
                }
            };
        }
    }
}

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class SiberGuvenlikZorSorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Blok şifrelemede AES-ECB (Electronic Codebook) modunun yapısal veri ve görselleri şifrelemek için güvensiz kabul edilmesinin temel kriptografik nedeni nedir?",
                    SikA = "Aynı düz metin bloklarını aynı anahtarla her zaman birebir aynı şifreli bloğa dönüştürerek veri içindeki örüntüleri ifşa etmesi",
                    SikB = "Yalnızca 8 bitlik anahtar kabul etmesi",
                    SikC = "Şifrelenen verinin geri çözülememesi",
                    SikD = "Yalnızca asimetrik anahtarlarla çalışması",
                    Secenekler = new[] { "A) Aynı düz metin bloklarını aynı anahtarla her zaman birebir aynı şifreli bloğa dönüştürerek veri içindeki örüntüleri ifşa etmesi", "B) Yalnızca 8 bitlik anahtar kabul etmesi", "C) Şifrelenen verinin geri çözülememesi", "D) Yalnızca asimetrik anahtarlarla çalışması" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca 8 bitlik anahtar kabul etmesi): AES-ECB de 128/192/256 bit anahtar kullanır; zaaf anahtar uzunluğundan değil blokların bağımsız şifrelenmesinden kaynaklanır.", "Yanlış Seçenek Açıklaması (Şifrelenen verinin geri çözülememesi): ECB simetrik bir çalışma modudur ve anahtarla geri çözülür.", "Yanlış Seçenek Açıklaması (Yalnızca asimetrik anahtarlarla çalışması): AES simetrik bir blok şifreleyicidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "AES-GCM veya ChaCha20-Poly1305 gibi AEAD (Authenticated Encryption with Associated Data) algoritmalarının yalnızca şifreleme yapan AES-CBC moduna göre en kritik üstünlüğü nedir?",
                    SikA = "Anahtar kullanmadan çalışması",
                    SikB = "Hem gizliliği hem de şifreli metnin bütünlüğünü/doğruluğunu tek adımda kriptografik etiket (authentication tag) ile garanti ederek manipülasyon ve padding oracle saldırılarını önlemesi",
                    SikC = "Şifreli metni her zaman düz metinden yarı boyutta üretmesi",
                    SikD = "Aynı nonce değerinin sınırsız kez tekrar kullanılmasına izin vermesi",
                    Secenekler = new[] { "A) Anahtar kullanmadan çalışması", "B) Hem gizliliği hem de şifreli metnin bütünlüğünü/doğruluğunu tek adımda kriptografik etiket (authentication tag) ile garanti ederek manipülasyon ve padding oracle saldırılarını önlemesi", "C) Şifreli metni her zaman düz metinden yarı boyutta üretmesi", "D) Aynı nonce değerinin sınırsız kez tekrar kullanılmasına izin vermesi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Anahtar kullanmadan çalışması): AEAD algoritmaları simetrik gizli anahtar ve benzersiz nonce gerektirir.", "Yanlış Seçenek Açıklaması (Şifreli metni her zaman düz metinden yarı boyutta üretmesi): AEAD ek doğrulama etiketi (tag) ekler, sıkıştırma yapmaz.", "Yanlış Seçenek Açıklaması (Aynı nonce değerinin sınırsız kez tekrar kullanılmasına izin vermesi): Aksine AES-GCM'de aynı anahtarla aynı nonce değerini tekrar kullanmak gizliliği ve bütünlüğü kritik biçimde bozar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "TLS protokolünde \"Mükemmel İleri Gizlilik\" (Perfect Forward Secrecy — PFS, örneğin ECDHE ile) sağlanmasının temel güvenlik faydası nedir?",
                    SikA = "Sertifika süresini sonsuza kadar uzatması",
                    SikB = "Sunucunun özel anahtarı hiç kullanılmadan sertifika doğrulaması yapması",
                    SikC = "Sunucunun uzun ömürlü özel anahtarı gelecekte ele geçirilse bile daha önce kaydedilmiş şifreli oturum trafiklerinin geriye dönük çözülememesi",
                    SikD = "İstemcinin parola girmesine gerek kalmaması",
                    Secenekler = new[] { "A) Sertifika süresini sonsuza kadar uzatması", "B) Sunucunun özel anahtarı hiç kullanılmadan sertifika doğrulaması yapması", "C) Sunucunun uzun ömürlü özel anahtarı gelecekte ele geçirilse bile daha önce kaydedilmiş şifreli oturum trafiklerinin geriye dönük çözülememesi", "D) İstemcinin parola girmesine gerek kalmaması" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sertifika süresini sonsuza kadar uzatması): PFS geçici oturum anahtarlarıyla ilgilidir, sertifika geçerlilik süresini değiştirmez.", "Yanlış Seçenek Açıklaması (Sunucunun özel anahtarı hiç kullanılmadan sertifika doğrulaması yapması): Sunucu el sıkışmada kimliğini doğrulamak için özel anahtarıyla imza atar.", "Yanlış Seçenek Açıklaması (İstemcinin parola girmesine gerek kalmaması): PFS taşıma katmanı anahtar değişim özelliğidir, uygulama kullanıcı girişini kaldırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "İki gizli özet (HMAC veya API token) değerini karşılaştırırken normal `==` operatörü yerine `CryptographicOperations.FixedTimeEquals` kullanılmasının sebebi nedir?",
                    SikA = "Normal `==` operatörünün C# dilinde byte dizilerini desteklememesi",
                    SikB = "FixedTimeEquals metodunun belleği otomatik şifrelemesi",
                    SikC = "Normal karşılaştırmanın yalnızca ASCII karakterlerde çalışması",
                    SikD = "İlk uyuşmayan baytta erken dönüş yapılmasını engelleyerek zamanlama yan kanal saldırılarını (Timing Attack) önlemek",
                    Secenekler = new[] { "A) Normal `==` operatörünün C# dilinde byte dizilerini desteklememesi", "B) FixedTimeEquals metodunun belleği otomatik şifrelemesi", "C) Normal karşılaştırmanın yalnızca ASCII karakterlerde çalışması", "D) İlk uyuşmayan baytta erken dönüş yapılmasını engelleyerek zamanlama yan kanal saldırılarını (Timing Attack) önlemek" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Normal `==` operatörünün C# dilinde byte dizilerini desteklememesi): Diziler SequenceEqual ile karşılaştırılabilir ancak erken çıkış yaptığı için süre farkı sızdırır.", "Yanlış Seçenek Açıklaması (FixedTimeEquals metodunun belleği otomatik şifrelemesi): Bu metot şifreleme yapmaz, tüm baytları sabit sürede karşılaştırır.", "Yanlış Seçenek Açıklaması (Normal karşılaştırmanın yalnızca ASCII karakterlerde çalışması): Sorun karakter kümesi değil karşılaştırma süresinden bilgi sızmasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Karşılıklı TLS (mTLS — Mutual TLS) mimarisi standart tek yönlü HTTPS bağlantısından hangi yönüyle ayrılır?",
                    SikA = "Yalnızca sunucunun değil, istemcinin de kendi dijital sertifikasını sunarak her iki tarafın birbirini kriptografik olarak doğrulamasıyla",
                    SikB = "Hiçbir sertifika kullanmadan şifresiz çalışmasıyla",
                    SikC = "Yalnızca tarayıcı yer imlerini şifrelemesiyle",
                    SikD = "TCP yerine yalnızca ICMP protokolünü kullanmasıyla",
                    Secenekler = new[] { "A) Yalnızca sunucunun değil, istemcinin de kendi dijital sertifikasını sunarak her iki tarafın birbirini kriptografik olarak doğrulamasıyla", "B) Hiçbir sertifika kullanmadan şifresiz çalışmasıyla", "C) Yalnızca tarayıcı yer imlerini şifrelemesiyle", "D) TCP yerine yalnızca ICMP protokolünü kullanmasıyla" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hiçbir sertifika kullanmadan şifresiz çalışmasıyla): mTLS tam tersine iki taraflı sertifika tabanlı şifreli iletişim kurar.", "Yanlış Seçenek Açıklaması (Yalnızca tarayıcı yer imlerini şifrelemesiyle): mTLS özellikle mikroservisler ve Zero Trust ağlarında servis-servis kimlik doğrulaması için kullanılır.", "Yanlış Seçenek Açıklaması (TCP yerine yalnızca ICMP protokolünü kullanmasıyla): mTLS standart TLS üzerinde çalışır, ICMP kullanmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bulut ve kurumsal anahtar yönetim sistemlerinde (KMS) kullanılan \"Zarf Şifreleme\" (Envelope Encryption) deseninin çalışma mantığı nedir?",
                    SikA = "Tüm veriyi doğrudan donanım güvenlik modülü (HSM) içine kopyalamak",
                    SikB = "Veriyi hızlı bir yerel Veri Şifreleme Anahtarı (DEK) ile şifreleyip, yalnızca bu DEK'i KMS içindeki Anahtar Şifreleme Anahtarı (KEK) ile sarmalamak",
                    SikC = "Şifreleme anahtarını verinin başına düz metin olarak eklemek",
                    SikD = "Her kullanıcıya aynı sabit anahtarı dağıtmak",
                    Secenekler = new[] { "A) Tüm veriyi doğrudan donanım güvenlik modülü (HSM) içine kopyalamak", "B) Veriyi hızlı bir yerel Veri Şifreleme Anahtarı (DEK) ile şifreleyip, yalnızca bu DEK'i KMS içindeki Anahtar Şifreleme Anahtarı (KEK) ile sarmalamak", "C) Şifreleme anahtarını verinin başına düz metin olarak eklemek", "D) Her kullanıcıya aynı sabit anahtarı dağıtmak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm veriyi doğrudan donanım güvenlik modülü (HSM) içine kopyalamak): HSM/KMS büyük veri hacimlerini doğrudan saklamak ve şifrelemek için değil anahtar korumak için tasarlanmıştır.", "Yanlış Seçenek Açıklaması (Şifreleme anahtarını verinin başına düz metin olarak eklemek): DEK asla düz metin saklanmaz, KEK ile şifrelenmiş olarak tutulur.", "Yanlış Seçenek Açıklaması (Her kullanıcıya aynı sabit anahtarı dağıtmak): Zarf şifreleme her veri kümesi için ayrı DEK kullanımını ve kolay anahtar rotasyonunu destekler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "TLS 1.3 standardının TLS 1.2'ye kıyasla getirdiği en önemli güvenlik iyileştirmelerinden biri aşağıdakilerden hangisidir?",
                    SikA = "MD5 ve RC4 şifre takımlarını yeniden zorunlu kılması",
                    SikB = "Sertifika doğrulamasını isteğe bağlı hale getirmesi",
                    SikC = "Zayıf şifre takımlarını ve statik RSA anahtar değişimini kaldırarak yalnızca Forward Secrecy destekli modern AEAD algoritmalarına izin vermesi",
                    SikD = "El sıkışma aşamasını tamamen şifresiz metne dönüştürmesi",
                    Secenekler = new[] { "A) MD5 ve RC4 şifre takımlarını yeniden zorunlu kılması", "B) Sertifika doğrulamasını isteğe bağlı hale getirmesi", "C) Zayıf şifre takımlarını ve statik RSA anahtar değişimini kaldırarak yalnızca Forward Secrecy destekli modern AEAD algoritmalarına izin vermesi", "D) El sıkışma aşamasını tamamen şifresiz metne dönüştürmesi" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (MD5 ve RC4 şifre takımlarını yeniden zorunlu kılması): TLS 1.3 zayıf ve eski algoritmaları tamamen kaldırmıştır.", "Yanlış Seçenek Açıklaması (Sertifika doğrulamasını isteğe bağlı hale getirmesi): Sertifika doğrulaması TLS güvenliğinin temel direği olmaya devam eder.", "Yanlış Seçenek Açıklaması (El sıkışma aşamasını tamamen şifresiz metne dönüştürmesi): Aksine TLS 1.3 sertifika dahil el sıkışmanın büyük bölümünü şifreler ve 1-RTT ile hızlandırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "HSM (Hardware Security Module) cihazlarının kritik kök anahtarları (Root CA vb.) saklamak için standart sunucu disklerine tercih edilmesinin temel nedeni nedir?",
                    SikA = "Disk alanının sınırsız terabayt olması",
                    SikB = "İnternet hızını doğrudan artırması",
                    SikC = "Açık kaynaklı tarayıcı eklentisi olması",
                    SikD = "Fiziksel kurcalamaya dayanıklı (tamper-resistant) donanım içinde anahtar üretip imzalama yapması ve özel anahtarın cihaz dışına düz metin olarak çıkarılmasına izin vermemesi",
                    Secenekler = new[] { "A) Disk alanının sınırsız terabayt olması", "B) İnternet hızını doğrudan artırması", "C) Açık kaynaklı tarayıcı eklentisi olması", "D) Fiziksel kurcalamaya dayanıklı (tamper-resistant) donanım içinde anahtar üretip imzalama yapması ve özel anahtarın cihaz dışına düz metin olarak çıkarılmasına izin vermemesi" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Disk alanının sınırsız terabayt olması): HSM toplu dosya depolama değil kriptografik anahtar koruma donanımıdır.", "Yanlış Seçenek Açıklaması (İnternet hızını doğrudan artırması): HSM bant genişliği artırmaz, kriptografik güvenliği donanım seviyesinde sağlar.", "Yanlış Seçenek Açıklaması (Açık kaynaklı tarayıcı eklentisi olması): HSM fiziksel veya bulut tabanlı özel güvenlik donanımıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Sertifika Şeffaflığı (Certificate Transparency — CT) kayıtlarının modern tarayıcılarda zorunlu tutulmasının amacı nedir?",
                    SikA = "Herhangi bir sertifika otoritesi (CA) tarafından yanlışlıkla veya ele geçirilerek bir alan adı için izinsiz üretilen sahte TLS sertifikalarının halka açık denetlenebilir günlüklerde hızla tespit edilmesi",
                    SikB = "Alan adı sahiplerinin özel anahtarlarını internette yayımlamak",
                    SikC = "HTTPS sitelerinin tamamını HTTP'ye düşürmek",
                    SikD = "Kullanıcı tarayıcı geçmişini merkezi sunucuda toplamak",
                    Secenekler = new[] { "A) Herhangi bir sertifika otoritesi (CA) tarafından yanlışlıkla veya ele geçirilerek bir alan adı için izinsiz üretilen sahte TLS sertifikalarının halka açık denetlenebilir günlüklerde hızla tespit edilmesi", "B) Alan adı sahiplerinin özel anahtarlarını internette yayımlamak", "C) HTTPS sitelerinin tamamını HTTP'ye düşürmek", "D) Kullanıcı tarayıcı geçmişini merkezi sunucuda toplamak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Alan adı sahiplerinin özel anahtarlarını internette yayımlamak): CT günlüklerinde asla özel anahtar bulunmaz, yalnızca verilen açık sertifikalar kaydedilir.", "Yanlış Seçenek Açıklaması (HTTPS sitelerinin tamamını HTTP'ye düşürmek): CT HTTPS güvenilirliğini ve PKI ekosisteminin denetlenebilirliğini artırır.", "Yanlış Seçenek Açıklaması (Kullanıcı tarayıcı geçmişini merkezi sunucuda toplamak): CT yalnızca CA'ların ürettiği sertifikaları kayıt altına alır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Kuantum Sonrası Kriptografi (Post-Quantum Cryptography — PQC) geçişinin bugün şimdiden planlanmasına yol açan \"Şimdi Topla, Sonra Çöz\" (Harvest Now, Decrypt Later) tehdidi neyi ifade eder?",
                    SikA = "Şifresiz dosyaların silinip geri dönüşüm kutusundan kurtarılmasını",
                    SikB = "Bugün RSA/ECC ile şifrelenmiş uzun ömürlü hassas trafiklerin kaydedilip, gelecekte yeterince güçlü kuantum bilgisayarlar geliştirildiğinde çözülmesi riskini",
                    SikC = "Aynı gün içinde birden fazla yama yüklenmesini",
                    SikD = "Tarayıcı önbelleğinin otomatik temizlenmesini",
                    Secenekler = new[] { "A) Şifresiz dosyaların silinip geri dönüşüm kutusundan kurtarılmasını", "B) Bugün RSA/ECC ile şifrelenmiş uzun ömürlü hassas trafiklerin kaydedilip, gelecekte yeterince güçlü kuantum bilgisayarlar geliştirildiğinde çözülmesi riskini", "C) Aynı gün içinde birden fazla yama yüklenmesini", "D) Tarayıcı önbelleğinin otomatik temizlenmesini" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Şifresiz dosyaların silinip geri dönüşüm kutusundan kurtarılmasını): Bu senaryo yerel dosya kurtarmayla değil uzun vadeli kriptografik gizlilikle ilgilidir.", "Yanlış Seçenek Açıklaması (Aynı gün içinde birden fazla yama yüklenmesini): Yama sıklığı kuantum tehdidiyle ilgisizdir.", "Yanlış Seçenek Açıklaması (Tarayıcı önbelleğinin otomatik temizlenmesini): Önbellek temizleme yerel bir tarayıcı işlemidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir anahtar türetme fonksiyonu olan HKDF (HMAC-based Key Derivation Function) kriptografik protokollerde hangi amaçla kullanılır?",
                    SikA = "Sadece kullanıcı parolalarını saklamak için BCrypt yerine doğrudan kullanılır",
                    SikB = "Bir dosyanın JPEG olup olmadığını anlamak için kullanılır",
                    SikC = "Yüksek entropili ortak bir gizli girdiden (örneğin ECDHE çıktısı) şifreleme ve MAC gibi farklı amaçlar için kriptografik olarak bağımsız alt anahtarlar türetmek için",
                    SikD = "Ağ paketlerini sıkıştırmak için kullanılır",
                    Secenekler = new[] { "A) Sadece kullanıcı parolalarını saklamak için BCrypt yerine doğrudan kullanılır", "B) Bir dosyanın JPEG olup olmadığını anlamak için kullanılır", "C) Yüksek entropili ortak bir gizli girdiden (örneğin ECDHE çıktısı) şifreleme ve MAC gibi farklı amaçlar için kriptografik olarak bağımsız alt anahtarlar türetmek için", "D) Ağ paketlerini sıkıştırmak için kullanılır" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece kullanıcı parolalarını saklamak için BCrypt yerine doğrudan kullanılır): HKDF hızlıdır ve düşük entropili insan parolaları için değil yüksek entropili anahtar malzemesi içindir.", "Yanlış Seçenek Açıklaması (Bir dosyanın JPEG olup olmadığını anlamak için kullanılır): Dosya türü tespiti kriptografik anahtar türetme fonksiyonunun görevi değildir.", "Yanlış Seçenek Açıklaması (Ağ paketlerini sıkıştırmak için kullanılır): HKDF sıkıştırma değil anahtar türetme algoritmasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "AES-CBC gibi dolgu (padding) kullanan şifreleme modlarında sunucunun \"geçersiz dolgu\" ile \"geçersiz veri\" hatalarını birbirinden ayıran farklı yanıtlar döndürmesi hangi saldırı sınıfına yol açar?",
                    SikA = "Clickjacking",
                    SikB = "DNS Spoofing",
                    SikC = "Typosquatting",
                    SikD = "Padding Oracle Saldırısı",
                    Secenekler = new[] { "A) Clickjacking", "B) DNS Spoofing", "C) Typosquatting", "D) Padding Oracle Saldırısı" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking tarayıcı arayüz katmanı aldatmacasıdır.", "Yanlış Seçenek Açıklaması (DNS Spoofing): DNS Spoofing alan adı çözümlemesini hedef alır.", "Yanlış Seçenek Açıklaması (Typosquatting): Typosquatting popüler alan adlarının yazım hatalı benzerlerini kaydetme tekniğidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir sunucu uygulamasının kullanıcıdan aldığı URL'yi doğrulamadan kendi ağı üzerinden istek atması sonucu iç ağ servislerine veya bulut metadata uç noktalarına erişilebilmesi hangi zafiyettir?",
                    SikA = "SSRF (Server-Side Request Forgery)",
                    SikB = "DOM XSS",
                    SikC = "Clickjacking",
                    SikD = "Buffer Overflow",
                    Secenekler = new[] { "A) SSRF (Server-Side Request Forgery)", "B) DOM XSS", "C) Clickjacking", "D) Buffer Overflow" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DOM XSS): DOM XSS istemci tarayıcısındaki JavaScript DOM manipülasyonundan kaynaklanır.", "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking sunucudan iç ağa istek yaptırmaz.", "Yanlış Seçenek Açıklaması (Buffer Overflow): Buffer Overflow bellek taşması zafiyetidir, sunucu taraflı URL isteği sahteciliği değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "XML verisi işleyen bir .NET uygulamasında XXE (XML External Entity) zafiyetini önlemek için `XmlReaderSettings` üzerinde hangi yapılandırma yapılmalıdır?",
                    SikA = "XML verisini Base64'e çevirmek",
                    SikB = "DTD işlemeyi yasaklamak (`DtdProcessing = DtdProcessing.Prohibit`) ve harici kaynak çözümleyiciyi (`XmlResolver = null`) kapatmak",
                    SikC = "Yalnızca UTF-16 kodlamasını zorlamak",
                    SikD = "Dosya adını gizlemek",
                    Secenekler = new[] { "A) XML verisini Base64'e çevirmek", "B) DTD işlemeyi yasaklamak (`DtdProcessing = DtdProcessing.Prohibit`) ve harici kaynak çözümleyiciyi (`XmlResolver = null`) kapatmak", "C) Yalnızca UTF-16 kodlamasını zorlamak", "D) Dosya adını gizlemek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (XML verisini Base64'e çevirmek): Base64 çözüldükten sonra XML ayrıştırıcı DTD işlerse XXE riski aynen devam eder.", "Yanlış Seçenek Açıklaması (Yalnızca UTF-16 kodlamasını zorlamak): Karakter kodlaması harici varlık (entity) çözümlemesini engellemez.", "Yanlış Seçenek Açıklaması (Dosya adını gizlemek): Dosya adını gizlemek XML ayrıştırıcının sistem dosyalarını okumasını önlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = ".NET 8'de `BinaryFormatter` sınıfının varsayılan olarak kaldırılmasının ve güvenilmeyen veride kullanılmamasının temel güvenlik sebebi nedir?",
                    SikA = "Yalnızca tamsayıları serileştirebilmesi",
                    SikB = "Çok yavaş çalışması dışında hiçbir güvenlik sorununun olmaması",
                    SikC = "Güvenilmeyen bayt akışını deserileştirirken rastgele .NET türlerini örnekleyip zararlı kod yürütülmesine (Insecure Deserialization / RCE) yol açabilmesi",
                    SikD = "JSON dosyalarını otomatik silmesi",
                    Secenekler = new[] { "A) Yalnızca tamsayıları serileştirebilmesi", "B) Çok yavaş çalışması dışında hiçbir güvenlik sorununun olmaması", "C) Güvenilmeyen bayt akışını deserileştirirken rastgele .NET türlerini örnekleyip zararlı kod yürütülmesine (Insecure Deserialization / RCE) yol açabilmesi", "D) JSON dosyalarını otomatik silmesi" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca tamsayıları serileştirebilmesi): BinaryFormatter karmaşık nesne grafiklerini ve tip bilgisini taşır; risk de tam buradan kaynaklanır.", "Yanlış Seçenek Açıklaması (Çok yavaş çalışması dışında hiçbir güvenlik sorununun olmaması): Microsoft tarafından güvenli hale getirilemeyecek kritik bir deserileştirme riski olarak işaretlenmiştir.", "Yanlış Seçenek Açıklaması (JSON dosyalarını otomatik silmesi): BinaryFormatter dosya silmez; System.Text.Json gibi şema tabanlı güvenli serileştiriciler önerilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir e-ticaret veya puan sisteminde kullanıcının aynı anda çok sayıda paralel istek göndererek tek kullanımlık bir kuponu veya bakiyeyi birden fazla kez harcayabilmesi hangi güvenlik açığına örnektir?",
                    SikA = "Clickjacking",
                    SikB = "Open Redirect",
                    SikC = "DNS Cache Poisoning",
                    SikD = "Yarış Koşulu / TOCTOU (Time-of-Check to Time-of-Use Race Condition)",
                    Secenekler = new[] { "A) Clickjacking", "B) Open Redirect", "C) DNS Cache Poisoning", "D) Yarış Koşulu / TOCTOU (Time-of-Check to Time-of-Use Race Condition)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking arayüz aldatmacasıdır, eşzamanlı işlem kilitleme eksikliği değildir.", "Yanlış Seçenek Açıklaması (Open Redirect): Open Redirect yönlendirme parametresi zafiyetidir.", "Yanlış Seçenek Açıklaması (DNS Cache Poisoning): DNS zehirlenmesi ağ isim çözümleme saldırısıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "İstemciden gelen JSON gövdesini doğrudan veritabanı varlık (Entity) modeline bağlayan bir API'de saldırganın ek bir `\"IsAdmin\": true` alanı göndererek yetki yükseltebilmesi hangi zafiyettir ve nasıl önlenir?",
                    SikA = "Mass Assignment (Toplu Atama); yalnızca güncellenebilir alanları içeren ayrı DTO (Data Transfer Object) sınıfları kullanarak önlenir",
                    SikB = "SQL Injection; yalnızca SSL sertifikası alarak önlenir",
                    SikC = "ARP Spoofing; VLAN kurarak önlenir",
                    SikD = "Keylogging; ekran klavyesi kullanarak önlenir",
                    Secenekler = new[] { "A) Mass Assignment (Toplu Atama); yalnızca güncellenebilir alanları içeren ayrı DTO (Data Transfer Object) sınıfları kullanarak önlenir", "B) SQL Injection; yalnızca SSL sertifikası alarak önlenir", "C) ARP Spoofing; VLAN kurarak önlenir", "D) Keylogging; ekran klavyesi kullanarak önlenir" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL Injection; yalnızca SSL sertifikası alarak önlenir): Bu zafiyet SQL sözdizimi değil model bağlama (model binding) hatasıdır ve SSL tek başına engellemez.", "Yanlış Seçenek Açıklaması (ARP Spoofing; VLAN kurarak önlenir): ARP Spoofing yerel ağ saldırısıdır, API model bağlama zafiyeti değildir.", "Yanlış Seçenek Açıklaması (Keylogging; ekran klavyesi kullanarak önlenir): Keylogging istemci cihazdaki tuş izlemedir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "İkinci Dereceden (Second-Order) SQL Injection zafiyeti nasıl ortaya çıkar?",
                    SikA = "Veritabanına ilk ekleme sırasında yalnızca küçük harf kullanıldığında",
                    SikB = "İlk kayıtta parametreli sorguyla güvenle veritabanına kaydedilen bir kullanıcı girdisinin, daha sonra başka bir işlemde veritabanından okunup parametresiz string birleştirmeyle yeni bir SQL sorgusuna gömülmesiyle",
                    SikC = "PostgreSQL sunucusu yeniden başlatıldığında",
                    SikD = "İki farklı tarayıcı sekmesi aynı anda açıldığında",
                    Secenekler = new[] { "A) Veritabanına ilk ekleme sırasında yalnızca küçük harf kullanıldığında", "B) İlk kayıtta parametreli sorguyla güvenle veritabanına kaydedilen bir kullanıcı girdisinin, daha sonra başka bir işlemde veritabanından okunup parametresiz string birleştirmeyle yeni bir SQL sorgusuna gömülmesiyle", "C) PostgreSQL sunucusu yeniden başlatıldığında", "D) İki farklı tarayıcı sekmesi aynı anda açıldığında" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Veritabanına ilk ekleme sırasında yalnızca küçük harf kullanıldığında): Harf büyüklüğü SQL Injection kaynağı değildir.", "Yanlış Seçenek Açıklaması (PostgreSQL sunucusu yeniden başlatıldığında): Sunucu yeniden başlatılması SQL enjeksiyonu üretmez.", "Yanlış Seçenek Açıklaması (İki farklı tarayıcı sekmesi aynı anda açıldığında): İkinci dereceden SQLi sekme sayısıyla değil depolanmış verinin sonradan güvensiz sorguda kullanılmasıyla oluşur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Tek sayfalı web uygulamaları (SPA) ve mobil uygulamalarda OAuth 2.0 Yetkilendirme Kodu Akışını (Authorization Code Flow) kod yakalama saldırılarına karşı korumak için hangi genişletme zorunlu önerilir?",
                    SikA = "HTTP Basic Auth",
                    SikB = "Implicit Flow",
                    SikC = "PKCE (Proof Key for Code Exchange)",
                    SikD = "Telnet Tunneling",
                    Secenekler = new[] { "A) HTTP Basic Auth", "B) Implicit Flow", "C) PKCE (Proof Key for Code Exchange)", "D) Telnet Tunneling" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTTP Basic Auth): Basic Auth her istekte kullanıcı adı ve parolayı Base64 olarak iletir, OAuth 2.0 akış koruması değildir.", "Yanlış Seçenek Açıklaması (Implicit Flow): Implicit Flow token'ı URL parçacığında sızdırdığı için OAuth 2.1'de kullanımdan kaldırılmıştır.", "Yanlış Seçenek Açıklaması (Telnet Tunneling): Telnet şifresiz ve güvensiz eski bir protokoldür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "JWT doğrulama kütüphanelerinde başlıkta gelen algoritmaya (`alg` header) körü körüne güvenmek neden kritik bir güvenlik açığı doğurur?",
                    SikA = "Token boyutu 10 MB'ı aşar",
                    SikB = "JWT yalnızca XML formatında çalışmaya başlar",
                    SikC = "Tarayıcı çerezleri silinir",
                    SikD = "Saldırgan `alg: none` veya RSA açık anahtarını HMAC gizli anahtarı gibi kullanan algoritma karışıklığı (Algorithm Confusion) ile sahte token imzalayabilir; sunucu izin verilen algoritmayı sabit beyaz listeden zorlamalıdır",
                    Secenekler = new[] { "A) Token boyutu 10 MB'ı aşar", "B) JWT yalnızca XML formatında çalışmaya başlar", "C) Tarayıcı çerezleri silinir", "D) Saldırgan `alg: none` veya RSA açık anahtarını HMAC gizli anahtarı gibi kullanan algoritma karışıklığı (Algorithm Confusion) ile sahte token imzalayabilir; sunucu izin verilen algoritmayı sabit beyaz listeden zorlamalıdır" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Token boyutu 10 MB'ı aşar): Risk token boyutundan değil imza doğrulamasının atlatılabilmesinden kaynaklanır.", "Yanlış Seçenek Açıklaması (JWT yalnızca XML formatında çalışmaya başlar): JWT her zaman JSON tabanlıdır.", "Yanlış Seçenek Açıklaması (Tarayıcı çerezleri silinir): Algoritma başlığı doğrulama hatası çerez silmez, kimlik doğrulama atlatılmasına yol açar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "HTTP Request Smuggling (HTTP İstek Kaçakçılığı) zafiyeti temel olarak hangi mimari tutarsızlıktan kaynaklanır?",
                    SikA = "Ön uç (reverse proxy/load balancer) ile arka uç sunucusunun `Content-Length` ve `Transfer-Encoding` başlıklarına göre HTTP istek sınırlarını farklı yorumlamasından",
                    SikB = "Kullanıcının yanlış klavye düzeni seçmesinden",
                    SikC = "Sunucunun SSD yerine HDD kullanmasından",
                    SikD = "HTML dosyasında CSS eksik olmasından",
                    Secenekler = new[] { "A) Ön uç (reverse proxy/load balancer) ile arka uç sunucusunun `Content-Length` ve `Transfer-Encoding` başlıklarına göre HTTP istek sınırlarını farklı yorumlamasından", "B) Kullanıcının yanlış klavye düzeni seçmesinden", "C) Sunucunun SSD yerine HDD kullanmasından", "D) HTML dosyasında CSS eksik olmasından" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcının yanlış klavye düzeni seçmesinden): HTTP istek sınır ayrıştırma farkı kullanıcı klavyesiyle ilgili değildir.", "Yanlış Seçenek Açıklaması (Sunucunun SSD yerine HDD kullanmasından): Depolama donanımı HTTP ayrıştırma tutarsızlığına neden olmaz.", "Yanlış Seçenek Açıklaması (HTML dosyasında CSS eksik olmasından): CSS yalnızca sayfa stilini etkiler, HTTP protokol çerçevelemesini etkilemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Güçlü bir `Content-Security-Policy` (CSP) politikasında `unsafe-inline` yerine her HTTP yanıtında yenilenen kriptografik `nonce` değerlerinin kullanılması ne sağlar?",
                    SikA = "Sayfadaki tüm CSS stillerini kalıcı olarak siler",
                    SikB = "Yalnızca sunucunun o yanıt için ürettiği geçerli `nonce` özniteliğine sahip betiklerin çalışmasına izin vererek enjekte edilen satır içi (inline) XSS kodlarını engeller",
                    SikC = "SQL veritabanını otomatik şifreler",
                    SikD = "İnternet bağlantısı olmadan web sayfalarını açar",
                    Secenekler = new[] { "A) Sayfadaki tüm CSS stillerini kalıcı olarak siler", "B) Yalnızca sunucunun o yanıt için ürettiği geçerli `nonce` özniteliğine sahip betiklerin çalışmasına izin vererek enjekte edilen satır içi (inline) XSS kodlarını engeller", "C) SQL veritabanını otomatik şifreler", "D) İnternet bağlantısı olmadan web sayfalarını açar" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sayfadaki tüm CSS stillerini kalıcı olarak siler): CSP izin verilen kaynakları düzenler, dosyaları silmez.", "Yanlış Seçenek Açıklaması (SQL veritabanını otomatik şifreler): CSP tarayıcı taraflı bir yürütme politikasıdır, veritabanını şifrelemez.", "Yanlış Seçenek Açıklaması (İnternet bağlantısı olmadan web sayfalarını açar): Çevrimdışı web çalışma Service Worker ile ilgilidir, CSP nonce ile değil." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Güvenli yazılım geliştirme yaşam döngüsünde (SSDLC) SAST ile DAST arasındaki temel fark nedir?",
                    SikA = "SAST yalnızca ağ kablolarını, DAST ise monitörleri test eder",
                    SikB = "SAST üretim sonrası kullanıcı anketi, DAST ise yedekleme testidir",
                    SikC = "SAST uygulamayı çalıştırmadan kaynak kodu/derlenmiş kodu statik olarak analiz eder; DAST ise çalışan uygulamaya dışarıdan dinamik istekler göndererek zafiyet arar",
                    SikD = "İkisi de aynı araçtır, sadece farklı işletim sistemlerinde çalışır",
                    Secenekler = new[] { "A) SAST yalnızca ağ kablolarını, DAST ise monitörleri test eder", "B) SAST üretim sonrası kullanıcı anketi, DAST ise yedekleme testidir", "C) SAST uygulamayı çalıştırmadan kaynak kodu/derlenmiş kodu statik olarak analiz eder; DAST ise çalışan uygulamaya dışarıdan dinamik istekler göndererek zafiyet arar", "D) İkisi de aynı araçtır, sadece farklı işletim sistemlerinde çalışır" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SAST yalnızca ağ kablolarını, DAST ise monitörleri test eder): Her ikisi de yazılım güvenlik test metodolojisidir.", "Yanlış Seçenek Açıklaması (SAST üretim sonrası kullanıcı anketi, DAST ise yedekleme testidir): Statik ve dinamik uygulama güvenlik testleri otomatik kod/çalışma zamanı analizidir.", "Yanlış Seçenek Açıklaması (İkisi de aynı araçtır, sadece farklı işletim sistemlerinde çalışır): Biri beyaz kutu statik analiz, diğeri kara kutu çalışma zamanı testidir ve birbirini tamamlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Tehdit modellemede kullanılan STRIDE çerçevesi hangi altı tehdit kategorisini temsil eder?",
                    SikA = "Storage, Transfer, Routing, Indexing, Debugging, Encoding",
                    SikB = "Scanning, Testing, Reporting, Installing, Deploying, Exiting",
                    SikC = "Speed, Throughput, Reliability, Integration, Design, Efficiency",
                    SikD = "Spoofing, Tampering, Repudiation, Information Disclosure, Denial of Service, Elevation of Privilege",
                    Secenekler = new[] { "A) Storage, Transfer, Routing, Indexing, Debugging, Encoding", "B) Scanning, Testing, Reporting, Installing, Deploying, Exiting", "C) Speed, Throughput, Reliability, Integration, Design, Efficiency", "D) Spoofing, Tampering, Repudiation, Information Disclosure, Denial of Service, Elevation of Privilege" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Storage, Transfer, Routing, Indexing, Debugging, Encoding): Bunlar genel yazılım kavramlarıdır, STRIDE tehdit kategorileri değildir.", "Yanlış Seçenek Açıklaması (Scanning, Testing, Reporting, Installing, Deploying, Exiting): Bunlar dağıtım/süreç adımlarıdır, STRIDE açılımı değildir.", "Yanlış Seçenek Açıklaması (Speed, Throughput, Reliability, Integration, Design, Efficiency): Bunlar performans ve kalite metrikleridir, tehdit modelleme kategorileri değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "GraphQL tabanlı bir API'de saldırganın iç içe derin ve döngüsel sorgular göndererek sunucu CPU/belleğini tüketmesini (DoS) önlemek için hangi kontroller uygulanmalıdır?",
                    SikA = "Sorgu derinlik sınırı (max depth), karmaşıklık puanı sınırı (cost analysis), zaman aşımı ve kalıcı izinli sorgular (persisted queries)",
                    SikB = "Tüm veritabanı şemasını istemciye açık metin olarak göndermek",
                    SikC = "GraphQL yanıtlarını sıkıştırmamak",
                    SikD = "Yalnızca HTTPS yerine HTTP kullanmak",
                    Secenekler = new[] { "A) Sorgu derinlik sınırı (max depth), karmaşıklık puanı sınırı (cost analysis), zaman aşımı ve kalıcı izinli sorgular (persisted queries)", "B) Tüm veritabanı şemasını istemciye açık metin olarak göndermek", "C) GraphQL yanıtlarını sıkıştırmamak", "D) Yalnızca HTTPS yerine HTTP kullanmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm veritabanı şemasını istemciye açık metin olarak göndermek): Üretimde gereksiz introspection'ı açık bırakmak keşif aşamasını kolaylaştırır, kaynak tüketimini engellemez.", "Yanlış Seçenek Açıklaması (GraphQL yanıtlarını sıkıştırmamak): Sıkıştırmayı kapatmak sunucu sorgu maliyetini azaltmaz.", "Yanlış Seçenek Açıklaması (Yalnızca HTTPS yerine HTTP kullanmak): Şifrelemeyi kaldırmak uygulama güvenliğini düşürür, sorgu derinliği saldırısını engellemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Modern işletim sistemlerinde bellek bozulması (Buffer Overflow) zafiyetlerinin istismar edilmesini zorlaştırmak için birlikte kullanılan ASLR ve DEP/NX mekanizmaları ne yapar?",
                    SikA = "Sabit diski her açılışta biçimlendirir",
                    SikB = "ASLR bellek adres yerleşimini her çalıştırmada rastgeleleştirir; DEP/NX ise yığın (stack) ve yığın-ötesi (heap) gibi veri bölgelerinin kod olarak çalıştırılmasını engeller",
                    SikC = "Ağ kartının MAC adresini gizler",
                    SikD = "Kullanıcı parolalarını otomatik olarak değiştirir",
                    Secenekler = new[] { "A) Sabit diski her açılışta biçimlendirir", "B) ASLR bellek adres yerleşimini her çalıştırmada rastgeleleştirir; DEP/NX ise yığın (stack) ve yığın-ötesi (heap) gibi veri bölgelerinin kod olarak çalıştırılmasını engeller", "C) Ağ kartının MAC adresini gizler", "D) Kullanıcı parolalarını otomatik olarak değiştirir" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sabit diski her açılışta biçimlendirir): ASLR ve DEP disk biçimlendirme değil bellek koruma teknolojileridir.", "Yanlış Seçenek Açıklaması (Ağ kartının MAC adresini gizler): Bu mekanizmalar ağ katmanında değil işlemci ve sanal bellek yönetiminde çalışır.", "Yanlış Seçenek Açıklaması (Kullanıcı parolalarını otomatik olarak değiştirir): Parola yönetimiyle ilgileri yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "PostgreSQL 18 ortamında `pg_hba.conf` yapılandırmasında ağ üzerinden bağlanan istemciler için `trust` veya `md5` yerine `scram-sha-256` kimlik doğrulamasının tercih edilmesinin nedeni nedir?",
                    SikA = "`trust` her bağlantıyı şifreler, `scram-sha-256` ise şifresizdir",
                    SikB = "`md5` yalnızca PostgreSQL 18'de yeni eklenmiştir",
                    SikC = "`trust` hiç parola sormadan erişim verir, `md5` ise kriptografik olarak zayıftır; `scram-sha-256` tuzlu, yinelemeli ve tekrar oynatma saldırılarına dirençli modern kimlik doğrulama sağlar",
                    SikD = "`scram-sha-256` SQL sorgularının yazım hatalarını otomatik düzeltir",
                    Secenekler = new[] { "A) `trust` her bağlantıyı şifreler, `scram-sha-256` ise şifresizdir", "B) `md5` yalnızca PostgreSQL 18'de yeni eklenmiştir", "C) `trust` hiç parola sormadan erişim verir, `md5` ise kriptografik olarak zayıftır; `scram-sha-256` tuzlu, yinelemeli ve tekrar oynatma saldırılarına dirençli modern kimlik doğrulama sağlar", "D) `scram-sha-256` SQL sorgularının yazım hatalarını otomatik düzeltir" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (`trust` her bağlantıyı şifreler, `scram-sha-256` ise şifresizdir): Tam tersine `trust` kimlik doğrulamasız erişime izin verir, ağ bağlantılarında ciddi risktir.", "Yanlış Seçenek Açıklaması (`md5` yalnızca PostgreSQL 18'de yeni eklenmiştir): MD5 çok eski ve zayıf bir yöntemdir, yerini SCRAM-SHA-256 almıştır.", "Yanlış Seçenek Açıklaması (`scram-sha-256` SQL sorgularının yazım hatalarını otomatik düzeltir): SCRAM-SHA-256 bir kimlik doğrulama protokolüdür, sorgu sözdizimi düzeltmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Çok kiracılı (multi-tenant) bir PostgreSQL veritabanında uygulama katmanında bir filtre unutulsa bile bir kullanıcının başka kiracının satırlarını görmesini engelleyen veritabanı seviyesi koruma hangisidir?",
                    SikA = "TRUNCATE TABLE",
                    SikB = "VACUUM FULL",
                    SikC = "CROSS JOIN",
                    SikD = "Satır Düzeyi Güvenlik (RLS — Row-Level Security) politikaları",
                    Secenekler = new[] { "A) TRUNCATE TABLE", "B) VACUUM FULL", "C) CROSS JOIN", "D) Satır Düzeyi Güvenlik (RLS — Row-Level Security) politikaları" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (TRUNCATE TABLE): TRUNCATE tablodaki tüm kayıtları hızlıca siler, erişim politikası değildir.", "Yanlış Seçenek Açıklaması (VACUUM FULL): VACUUM FULL disk alanını geri kazanmaya yarayan bakım komutudur.", "Yanlış Seçenek Açıklaması (CROSS JOIN): CROSS JOIN iki tablonun kartezyen çarpımını alır, güvenlik izolasyonu sağlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Üretim ortamında çalışan bir Docker/OCI konteynerini sıkılaştırmak için aşağıdaki uygulamalardan hangisi en doğru savunma kombinasyonudur?",
                    SikA = "Konteyneri root olmayan (non-root) kullanıcıyla çalıştırmak, salt-okunur kök dosya sistemi (`read-only`) kullanmak, gereksiz Linux yeteneklerini (`cap-drop=ALL`) düşürmek ve minimal imaj seçmek",
                    SikB = "Konteynere `--privileged` bayrağı verip ana makinenin tüm disklerini bağlamak",
                    SikC = "İmajın içine veritabanı parolalarını gömüp herkese açık kayıt defterine göndermek",
                    SikD = "İçine SSH sunucusu ve tüm derleme araçlarını ekleyip root ile çalıştırmak",
                    Secenekler = new[] { "A) Konteyneri root olmayan (non-root) kullanıcıyla çalıştırmak, salt-okunur kök dosya sistemi (`read-only`) kullanmak, gereksiz Linux yeteneklerini (`cap-drop=ALL`) düşürmek ve minimal imaj seçmek", "B) Konteynere `--privileged` bayrağı verip ana makinenin tüm disklerini bağlamak", "C) İmajın içine veritabanı parolalarını gömüp herkese açık kayıt defterine göndermek", "D) İçine SSH sunucusu ve tüm derleme araçlarını ekleyip root ile çalıştırmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Konteynere `--privileged` bayrağı verip ana makinenin tüm disklerini bağlamak): Privileged mod konteyner izolasyonunu neredeyse tamamen ortadan kaldırarak ana makinenin ele geçirilmesine yol açar.", "Yanlış Seçenek Açıklaması (İmajın içine veritabanı parolalarını gömüp herkese açık kayıt defterine göndermek): Gömülü sırlar imaj katmanlarından herkesçe okunabilir.", "Yanlış Seçenek Açıklaması (İçine SSH sunucusu ve tüm derleme araçlarını ekleyip root ile çalıştırmak): Gereksiz araçlar ve root yetkisi saldırı yüzeyini ve etki alanını büyütür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "CI/CD (GitHub Actions vb.) boru hatlarında tedarik zinciri saldırılarını önlemek için üçüncü parti eylemler (actions) neden dal adı (`@main`) yerine değişmez commit SHA özetiyle sabitlenmelidir?",
                    SikA = "Commit SHA yazmak derleme hızını iki katına çıkardığı için",
                    SikB = "Harici bir depo ele geçirildiğinde `@main` veya etiketler değiştirilip zararlı kod enjekte edilebilirken, tam 40 karakterlik commit SHA'sı belirli ve değişmez bir sürümü garanti ettiği için",
                    SikC = "GitHub Actions dal adlarını hiç desteklemediği için",
                    SikD = "Commit SHA tüm test hatalarını otomatik düzelttiği için",
                    Secenekler = new[] { "A) Commit SHA yazmak derleme hızını iki katına çıkardığı için", "B) Harici bir depo ele geçirildiğinde `@main` veya etiketler değiştirilip zararlı kod enjekte edilebilirken, tam 40 karakterlik commit SHA'sı belirli ve değişmez bir sürümü garanti ettiği için", "C) GitHub Actions dal adlarını hiç desteklemediği için", "D) Commit SHA tüm test hatalarını otomatik düzelttiği için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Commit SHA yazmak derleme hızını iki katına çıkardığı için): Sabitleme performans için değil bütünlük ve tedarik zinciri güvenliği içindir.", "Yanlış Seçenek Açıklaması (GitHub Actions dal adlarını hiç desteklemediği için): Dal adları desteklenir ancak sonradan değiştirilebilir oldukları için güvenlik riski taşır.", "Yanlış Seçenek Açıklaması (Commit SHA tüm test hatalarını otomatik düzelttiği için): Commit sabitleme test mantığını değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Windows masaüstü uygulamalarında yerel makinede saklanan hassas yapılandırma verilerini kullanıcı profiline bağlı olarak korumak için işletim sisteminin sunduğu yerleşik API hangisidir?",
                    SikA = "DirectX",
                    SikB = "GDI+",
                    SikC = "DPAPI (Data Protection API — `ProtectedData.Protect`)",
                    SikD = "WinSock",
                    Secenekler = new[] { "A) DirectX", "B) GDI+", "C) DPAPI (Data Protection API — `ProtectedData.Protect`)", "D) WinSock" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DirectX): DirectX grafik ve çoklu ortam arayüzüdür, veri koruma API'si değildir.", "Yanlış Seçenek Açıklaması (GDI+): GDI+ 2B grafik ve çizim işlemleri içindir.", "Yanlış Seçenek Açıklaması (WinSock): WinSock ağ soket iletişimi API'sidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Geleneksel imza tabanlı antivirüslere kıyasla EDR (Endpoint Detection and Response) çözümlerinin en belirgin savunma avantajı nedir?",
                    SikA = "Yalnızca bilinen dosya adlarını engellemesi",
                    SikB = "İnternet tarayıcısını tamamen kaldırması",
                    SikC = "Sunucudaki tüm logları kapatması",
                    SikD = "Uç noktalardaki süreç ağacı, bellek, kayıt defteri ve ağ davranışlarını sürekli telemetriyle izleyerek dosyasız (fileless) veya bilinmeyen saldırıları tespit edip uzaktan izole edebilmesi",
                    Secenekler = new[] { "A) Yalnızca bilinen dosya adlarını engellemesi", "B) İnternet tarayıcısını tamamen kaldırması", "C) Sunucudaki tüm logları kapatması", "D) Uç noktalardaki süreç ağacı, bellek, kayıt defteri ve ağ davranışlarını sürekli telemetriyle izleyerek dosyasız (fileless) veya bilinmeyen saldırıları tespit edip uzaktan izole edebilmesi" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca bilinen dosya adlarını engellemesi): Dosya adına dayalı engelleme çok kolay aşılır; EDR davranışsal telemetri analiz eder.", "Yanlış Seçenek Açıklaması (İnternet tarayıcısını tamamen kaldırması): EDR meşru uygulamaları kaldırmaz, şüpheli süreç davranışlarını izler ve müdahale eder.", "Yanlış Seçenek Açıklaması (Sunucudaki tüm logları kapatması): Aksine EDR derin olay kaydı ve görünürlük sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Kurumsal Active Directory ortamlarında NTLM yerine Kerberos kullanımının teşvik edilmesi ve yönetici hesaplarının ayrıştırılması (Tiering) hangi riski azaltır?",
                    SikA = "Ele geçirilen bir iş istasyonundaki kimlik özetleri veya oturum biletleri üzerinden diğer sunuculara yanal hareket (lateral movement) ve yetki yükseltme riskini",
                    SikB = "Monitör kablosunun gevşeme riskini",
                    SikC = "Yazıcı kartuşunun bitme riskini",
                    SikD = "Disk birleştirme süresini",
                    Secenekler = new[] { "A) Ele geçirilen bir iş istasyonundaki kimlik özetleri veya oturum biletleri üzerinden diğer sunuculara yanal hareket (lateral movement) ve yetki yükseltme riskini", "B) Monitör kablosunun gevşeme riskini", "C) Yazıcı kartuşunun bitme riskini", "D) Disk birleştirme süresini" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Monitör kablosunun gevşeme riskini): Active Directory katmanlandırması fiziksel kablo değil kimlik güvenliği mimarisidir.", "Yanlış Seçenek Açıklaması (Yazıcı kartuşunun bitme riskini): Kimlik doğrulama protokollerinin sarf malzemesiyle ilgisi yoktur.", "Yanlış Seçenek Açıklaması (Disk birleştirme süresini): Tiering modeli etki alanı yöneticisi kimliklerini düşük güvenli uç noktalardan izole eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Mikrosegmentasyon (Microsegmentation) geleneksel çevre güvenlik duvarı (perimeter firewall) mimarisinin hangi önemli açığını kapatır?",
                    SikA = "İnternet hızının düşük olmasını",
                    SikB = "Dış sınırı aşan bir saldırganın iç ağdaki sunucular ve iş yükleri arasında serbestçe doğu-batı (east-west) yönünde hareket etmesini engelleyerek iş yükü bazında sıkı erişim politikası uygulamasını",
                    SikC = "Kullanıcıların uzun parola yazma zorunluluğunu",
                    SikD = "Sunucuların elektrik tüketimini",
                    Secenekler = new[] { "A) İnternet hızının düşük olmasını", "B) Dış sınırı aşan bir saldırganın iç ağdaki sunucular ve iş yükleri arasında serbestçe doğu-batı (east-west) yönünde hareket etmesini engelleyerek iş yükü bazında sıkı erişim politikası uygulamasını", "C) Kullanıcıların uzun parola yazma zorunluluğunu", "D) Sunucuların elektrik tüketimini" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İnternet hızının düşük olmasını): Mikrosegmentasyon bant genişliğini artırmaz, iç ağ izolasyonunu granüler düzeye indirir.", "Yanlış Seçenek Açıklaması (Kullanıcıların uzun parola yazma zorunluluğunu): Parola politikaları ağ segmentasyonundan bağımsızdır.", "Yanlış Seçenek Açıklaması (Sunucuların elektrik tüketimini): Enerji yönetimi değil Zero Trust ağ izolasyonu amacı taşır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "İnternet omurgasında BGP Hijacking (BGP yönlendirme ele geçirme) saldırılarına karşı IP öneki sahipliğini kriptografik olarak doğrulayan mekanizma hangisidir?",
                    SikA = "DHCP Snooping",
                    SikB = "FTP Passive Mode",
                    SikC = "RPKI (Resource Public Key Infrastructure) ve ROA (Route Origin Authorization)",
                    SikD = "SMTP Relay",
                    Secenekler = new[] { "A) DHCP Snooping", "B) FTP Passive Mode", "C) RPKI (Resource Public Key Infrastructure) ve ROA (Route Origin Authorization)", "D) SMTP Relay" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DHCP Snooping): DHCP Snooping yerel ağdaki anahtarlarda (switch) sahte DHCP sunucularını engeller, BGP omurgasında çalışmaz.", "Yanlış Seçenek Açıklaması (FTP Passive Mode): FTP dosya aktarım modudur, yönlendirme protokolü güvenliği sağlamaz.", "Yanlış Seçenek Açıklaması (SMTP Relay): SMTP Relay e-posta iletim mekanizmasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "DNS sorgularının yerel ağdaki dinleyiciler veya aracı noktalar tarafından görülmesini ve değiştirilmesini önlemek için sorgu trafiğini şifreleyen protokoller hangileridir?",
                    SikA = "HTTP ve FTP",
                    SikB = "ICMP ve ARP",
                    SikC = "Telnet ve TFTP",
                    SikD = "DoH (DNS over HTTPS) ve DoT (DNS over TLS)",
                    Secenekler = new[] { "A) HTTP ve FTP", "B) ICMP ve ARP", "C) Telnet ve TFTP", "D) DoH (DNS over HTTPS) ve DoT (DNS over TLS)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTTP ve FTP): Her ikisi de düz metin çalışan ve DNS sorgu şifrelemesi sunmayan protokollerdir.", "Yanlış Seçenek Açıklaması (ICMP ve ARP): Ağ tanılama ve yerel adres çözümleme protokolleridir, DNS şifrelemesi sağlamaz.", "Yanlış Seçenek Açıklaması (Telnet ve TFTP): Eski ve şifresiz aktarım protokolleridir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Derleyici düzeyinde yığın taşması (Stack Buffer Overflow) istismarını dönüş adresine ulaşmadan önce yakalamak için yığın çerçevesine yerleştirilen koruma değeri nedir?",
                    SikA = "Stack Canary (Yığın Kanaryası)",
                    SikB = "Primary Key",
                    SikC = "Session Cookie",
                    SikD = "DNS TXT Kaydı",
                    Secenekler = new[] { "A) Stack Canary (Yığın Kanaryası)", "B) Primary Key", "C) Session Cookie", "D) DNS TXT Kaydı" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Primary Key): Primary Key veritabanı tablosunda satır benzersizliğini sağlar.", "Yanlış Seçenek Açıklaması (Session Cookie): Session Cookie web tarayıcısında oturum takibi içindir.", "Yanlış Seçenek Açıklaması (DNS TXT Kaydı): DNS TXT kaydı alan adı doğrulama ve e-posta politikaları için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Saldırganların harici zararlı dosya indirmeden işletim sisteminin kendi yerleşik yönetim araçlarını (PowerShell, WMI vb.) kötüye kullanmasına (Living off the Land) karşı en etkili katmanlı savunma nedir?",
                    SikA = "İşletim sistemindeki tüm sistem dosyalarını silmek",
                    SikB = "Uygulama beyaz listeleme (WDAC/AppLocker), kısıtlı betik yürütme politikası (Constrained Language Mode), derin komut satırı/betik bloğu loglama ve en az yetki",
                    SikC = "Yalnızca tarayıcı geçmişini temizlemek",
                    SikD = "Güvenlik duvarını tamamen kapatmak",
                    Secenekler = new[] { "A) İşletim sistemindeki tüm sistem dosyalarını silmek", "B) Uygulama beyaz listeleme (WDAC/AppLocker), kısıtlı betik yürütme politikası (Constrained Language Mode), derin komut satırı/betik bloğu loglama ve en az yetki", "C) Yalnızca tarayıcı geçmişini temizlemek", "D) Güvenlik duvarını tamamen kapatmak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İşletim sistemindeki tüm sistem dosyalarını silmek): Sistem dosyalarını silmek işletim sistemini çalışmaz hale getirir.", "Yanlış Seçenek Açıklaması (Yalnızca tarayıcı geçmişini temizlemek): Tarayıcı geçmişi temizliği yerel yönetim araçlarının kötüye kullanımını engellemez.", "Yanlış Seçenek Açıklaması (Güvenlik duvarını tamamen kapatmak): Güvenlik duvarını kapatmak komuta-kontrol iletişimini kolaylaştırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Dijital adli bilişimde (Digital Forensics) \"Uçuculuk Sırası\" (Order of Volatility) kuralına göre canlı bir sistemden kanıt toplanırken en önce hangisi alınmalıdır?",
                    SikA = "Arşivlenmiş çevrimdışı yedekleme teypleri",
                    SikB = "Kâğıt üzerindeki yazıcı çıktıları",
                    SikC = "İşlemci kayıtçıları, önbellek ve RAM belleği (aktif süreçler, ağ bağlantıları, bellekteki şifreleme anahtarları)",
                    SikD = "Sabit disk üzerindeki eski fotoğraf klasörleri",
                    Secenekler = new[] { "A) Arşivlenmiş çevrimdışı yedekleme teypleri", "B) Kâğıt üzerindeki yazıcı çıktıları", "C) İşlemci kayıtçıları, önbellek ve RAM belleği (aktif süreçler, ağ bağlantıları, bellekteki şifreleme anahtarları)", "D) Sabit disk üzerindeki eski fotoğraf klasörleri" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Arşivlenmiş çevrimdışı yedekleme teypleri): Arşiv ortamları kalıcıdır ve güç kesilse de kaybolmaz, en son toplanabilir.", "Yanlış Seçenek Açıklaması (Kâğıt üzerindeki yazıcı çıktıları): Fiziksel belgeler uçucu dijital veri değildir.", "Yanlış Seçenek Açıklaması (Sabit disk üzerindeki eski fotoğraf klasörleri): Kalıcı disk verileri RAM'e göre çok daha az uçucudur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Adli bilişim incelemesinde orijinal kanıt diskinin tek bir baytının bile değişmemesini sağlamak için kullanılan donanım/yazılım aracı ve bütünlük doğrulama yöntemi hangisidir?",
                    SikA = "Disk Biçimlendirici ve ZIP sıkıştırması",
                    SikB = "Ekran Görüntüsü aracı",
                    SikC = "Kayıt Defteri Düzenleyici",
                    SikD = "Yazma Engelleyici (Write-Blocker) ile bit-düzeyinde imaj alma ve kriptografik özet (SHA-256) doğrulaması",
                    Secenekler = new[] { "A) Disk Biçimlendirici ve ZIP sıkıştırması", "B) Ekran Görüntüsü aracı", "C) Kayıt Defteri Düzenleyici", "D) Yazma Engelleyici (Write-Blocker) ile bit-düzeyinde imaj alma ve kriptografik özet (SHA-256) doğrulaması" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Disk Biçimlendirici ve ZIP sıkıştırması): Disk biçimlendirmek delilleri yok eder, ZIP ise silinmiş/tahsis edilmemiş blokları yakalamaz.", "Yanlış Seçenek Açıklaması (Ekran Görüntüsü aracı): Ekran görüntüsü disk düzeyinde adli kopya sağlamaz.", "Yanlış Seçenek Açıklaması (Kayıt Defteri Düzenleyici): Orijinal sistem üzerinde düzenleme yapmak delil bütünlüğünü bozar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir siber olay soruşturmasında \"Delil Zinciri\" (Chain of Custody) belgesinin eksiksiz tutulması neden zorunludur?",
                    SikA = "Kanıtın kim tarafından, ne zaman, nasıl toplandığını, aktarıldığını ve korunduğunu kayıt altına alarak hukuki ve teknik geçerliliğini kanıtlamak için",
                    SikB = "Kanıt dosyalarının boyutunu yarıya indirmek için",
                    SikC = "Güvenlik duvarı hızını artırmak için",
                    SikD = "Saldırganın adını tahmin etmek için",
                    Secenekler = new[] { "A) Kanıtın kim tarafından, ne zaman, nasıl toplandığını, aktarıldığını ve korunduğunu kayıt altına alarak hukuki ve teknik geçerliliğini kanıtlamak için", "B) Kanıt dosyalarının boyutunu yarıya indirmek için", "C) Güvenlik duvarı hızını artırmak için", "D) Saldırganın adını tahmin etmek için" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kanıt dosyalarının boyutunu yarıya indirmek için): Delil zinciri sıkıştırma değil izlenebilirlik ve bütünlük kaydıdır.", "Yanlış Seçenek Açıklaması (Güvenlik duvarı hızını artırmak için): Adli süreç kayıtlarının ağ performansı ile ilgisi yoktur.", "Yanlış Seçenek Açıklaması (Saldırganın adını tahmin etmek için): Delil zinciri tahmin değil kanıtların yetkisiz müdahaleden korunduğunun belgesidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "İş sürekliliği ve felaket kurtarma planlamasında RPO (Kurtarma Noktası Hedefi) ile RTO (Kurtarma Süresi Hedefi) arasındaki fark nedir?",
                    SikA = "RPO sunucu sayısını, RTO ise çalışan sayısını ifade eder",
                    SikB = "RPO kabul edilebilir maksimum veri kaybı süresini (yedekleme sıklığını), RTO ise bir kesinti sonrası sistemin yeniden hizmete alınabileceği maksimum süreyi ifade eder",
                    SikC = "RPO parola uzunluğunu, RTO ise ağ gecikmesini ölçer",
                    SikD = "İkisi de aynı metriktir ve yalnızca donanım maliyetini ölçer",
                    Secenekler = new[] { "A) RPO sunucu sayısını, RTO ise çalışan sayısını ifade eder", "B) RPO kabul edilebilir maksimum veri kaybı süresini (yedekleme sıklığını), RTO ise bir kesinti sonrası sistemin yeniden hizmete alınabileceği maksimum süreyi ifade eder", "C) RPO parola uzunluğunu, RTO ise ağ gecikmesini ölçer", "D) İkisi de aynı metriktir ve yalnızca donanım maliyetini ölçer" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (RPO sunucu sayısını, RTO ise çalışan sayısını ifade eder): İkisi de felaket kurtarma zaman hedefleridir.", "Yanlış Seçenek Açıklaması (RPO parola uzunluğunu, RTO ise ağ gecikmesini ölçer): RPO/RTO kimlik doğrulama veya gecikme ölçütü değildir.", "Yanlış Seçenek Açıklaması (İkisi de aynı metriktir ve yalnızca donanım maliyetini ölçer): RPO veri kaybı toleransını, RTO ise kesinti süresi toleransını tanımlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Fidye yazılımlarının ağ üzerindeki yedekleme sunucularına ulaşarak yedekleri de şifrelemesini veya silmesini engellemek için kullanılan \"Değiştirilemez Yedekleme\" (Immutable Backup / WORM) nasıl çalışır?",
                    SikA = "Yedekleri masaüstünde gizli klasöre koyar",
                    SikB = "Yedek dosyalarının adını rastgele değiştirir",
                    SikC = "Belirlenen saklama süresi dolmadan yönetici yetkisiyle bile yedeklerin değiştirilmesini, üzerine yazılmasını veya silinmesini donanım/politika kilidiyle engeller",
                    SikD = "Yedekleri yalnızca tarayıcı çerezlerinde saklar",
                    Secenekler = new[] { "A) Yedekleri masaüstünde gizli klasöre koyar", "B) Yedek dosyalarının adını rastgele değiştirir", "C) Belirlenen saklama süresi dolmadan yönetici yetkisiyle bile yedeklerin değiştirilmesini, üzerine yazılmasını veya silinmesini donanım/politika kilidiyle engeller", "D) Yedekleri yalnızca tarayıcı çerezlerinde saklar" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yedekleri masaüstünde gizli klasöre koyar): Gizli klasör özelliği fidye yazılımlarını durdurmaz.", "Yanlış Seçenek Açıklaması (Yedek dosyalarının adını rastgele değiştirir): Dosya adı değişikliği fidye yazılımının klasördeki tüm dosyaları şifrelemesini önlemez.", "Yanlış Seçenek Açıklaması (Yedekleri yalnızca tarayıcı çerezlerinde saklar): Çerezler küçük metin verileri içindir, sistem yedeği barındıramaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir SIEM veya IDS kuralında \"Yanlış Negatif\" (False Negative) durumu neyi ifade eder ve neden özellikle tehlikelidir?",
                    SikA = "Normal bir kullanıcı işleminin yanlışlıkla saldırı sanılmasıdır",
                    SikB = "Log dosyasının diskte fazla yer kaplamasıdır",
                    SikC = "Kullanıcının parolasını yanlış yazmasıdır",
                    SikD = "Gerçek bir saldırının sistem tarafından algılanamaması ve hiç uyarı üretilmemesi durumudur; saldırgan fark edilmeden sistemde kalabilir",
                    Secenekler = new[] { "A) Normal bir kullanıcı işleminin yanlışlıkla saldırı sanılmasıdır", "B) Log dosyasının diskte fazla yer kaplamasıdır", "C) Kullanıcının parolasını yanlış yazmasıdır", "D) Gerçek bir saldırının sistem tarafından algılanamaması ve hiç uyarı üretilmemesi durumudur; saldırgan fark edilmeden sistemde kalabilir" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Normal bir kullanıcı işleminin yanlışlıkla saldırı sanılmasıdır): Bu durum Yanlış Negatif değil Yanlış Pozitif (False Positive) olarak adlandırılır.", "Yanlış Seçenek Açıklaması (Log dosyasının diskte fazla yer kaplamasıdır): Disk kullanımı tespit doğruluğu metriği değildir.", "Yanlış Seçenek Açıklaması (Kullanıcının parolasını yanlış yazmasıdır): Hatalı parola girişi bir tespit sınıflandırması değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Güvenlik araştırmacılarının keşfettikleri bir zafiyeti kamuya duyurmadan önce yazılım üreticisine bildirip yama geliştirmesi için makul süre tanıması sürecine ne ad verilir?",
                    SikA = "Koordineli / Sorumlu Zafiyet Bildirimi (Coordinated Vulnerability Disclosure — CVD)",
                    SikB = "Kaba Kuvvet Denemesi",
                    SikC = "Sıfır Gün Satışı",
                    SikD = "Ağ Yönlendirme",
                    Secenekler = new[] { "A) Koordineli / Sorumlu Zafiyet Bildirimi (Coordinated Vulnerability Disclosure — CVD)", "B) Kaba Kuvvet Denemesi", "C) Sıfır Gün Satışı", "D) Ağ Yönlendirme" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kaba Kuvvet Denemesi): Kaba kuvvet kimlik doğrulama saldırısıdır, etik bildirim süreci değildir.", "Yanlış Seçenek Açıklaması (Sıfır Gün Satışı): Zafiyeti yama olmadan üçüncü taraflara satmak kullanıcıları riske atar, sorumlu bildirim değildir.", "Yanlış Seçenek Açıklaması (Ağ Yönlendirme): Ağ yönlendirme paket iletimiyle ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir siber saldırının tespitinden sonra olay müdahale ekibinin yalnızca zararlı dosyayı silmekle yetinmeyip zamanlanmış görevler, servisler, başlangıç kayıtları ve yetkili hesapları da taramasının nedeni nedir?",
                    SikA = "Bilgisayarın açılış logosunu değiştirmek için",
                    SikB = "Saldırganın sisteme yeniden giriş sağlamak amacıyla bıraktığı kalıcılık (persistence) mekanizmalarını tamamen temizlemek (Eradication) için",
                    SikC = "Tüm kullanıcı belgelerini silmek için",
                    SikD = "İnternet hızını test etmek için",
                    Secenekler = new[] { "A) Bilgisayarın açılış logosunu değiştirmek için", "B) Saldırganın sisteme yeniden giriş sağlamak amacıyla bıraktığı kalıcılık (persistence) mekanizmalarını tamamen temizlemek (Eradication) için", "C) Tüm kullanıcı belgelerini silmek için", "D) İnternet hızını test etmek için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bilgisayarın açılış logosunu değiştirmek için): Başlangıç ve servis denetimi görsel ayar için değil kalıcı arka kapıları bulmak içindir.", "Yanlış Seçenek Açıklaması (Tüm kullanıcı belgelerini silmek için): Temizleme (Eradication) yalnızca saldırı izlerini ve kalıcılık mekanizmalarını gidermeyi hedefler.", "Yanlış Seçenek Açıklaması (İnternet hızını test etmek için): Sistem kalıcılık taraması bant genişliği ölçümü değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Kurum ağında saldırganları erken aşamada fark etmek için gerçek sistemlere benzeyen ancak meşru kullanıcıların hiç erişmemesi gereken tuzak sistem veya sahte kimlik bilgilerinin konumlandırılması tekniği hangisidir?",
                    SikA = "Load Balancing",
                    SikB = "Data Compression",
                    SikC = "Bal Küpü / Yanıltma Teknolojisi (Honeypot / Deception)",
                    SikD = "Code Minification",
                    Secenekler = new[] { "A) Load Balancing", "B) Data Compression", "C) Bal Küpü / Yanıltma Teknolojisi (Honeypot / Deception)", "D) Code Minification" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Load Balancing): Yük dengeleme trafiği gerçek sunuculara dağıtır, tuzak mekanizması değildir.", "Yanlış Seçenek Açıklaması (Data Compression): Veri sıkıştırma depolama ve aktarım boyutunu azaltır.", "Yanlış Seçenek Açıklaması (Code Minification): Kod küçültme web kaynaklarının boyutunu azaltmak için boşlukları ve uzun değişken adlarını kısaltır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "CVSS (Common Vulnerability Scoring System) puanlaması tek başına bir kurumun yama önceliklendirmesinde neden yeterli değildir ve hangi bağlamla desteklenmelidir?",
                    SikA = "CVSS yalnızca donanım markasını ölçtüğü için",
                    SikB = "CVSS puanları her gün rastgele değiştiği için",
                    SikC = "CVSS yalnızca mobil uygulamalar için geçerli olduğu için",
                    SikD = "CVSS temel şiddeti ölçer; gerçek önceliklendirme için varlığın kritikliği, internete açıklığı, aktif istismar durumu (KEV/EPSS) ve mevcut telafi edici kontroller de değerlendirilmelidir",
                    Secenekler = new[] { "A) CVSS yalnızca donanım markasını ölçtüğü için", "B) CVSS puanları her gün rastgele değiştiği için", "C) CVSS yalnızca mobil uygulamalar için geçerli olduğu için", "D) CVSS temel şiddeti ölçer; gerçek önceliklendirme için varlığın kritikliği, internete açıklığı, aktif istismar durumu (KEV/EPSS) ve mevcut telafi edici kontroller de değerlendirilmelidir" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (CVSS yalnızca donanım markasını ölçtüğü için): CVSS yazılım ve donanım zafiyetlerinin teknik şiddetini 0–10 arasında puanlar.", "Yanlış Seçenek Açıklaması (CVSS puanları her gün rastgele değiştiği için): Temel CVSS puanı teknik metriklere dayanır, rastgele değildir.", "Yanlış Seçenek Açıklaması (CVSS yalnızca mobil uygulamalar için geçerli olduğu için): CVSS işletim sistemleri, ağ cihazları, web ve masaüstü yazılımların tamamında kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir yazılım geliştirme ekibinin hassas anahtarların yanlışlıkla Git commit geçmişine girmesini önlemek için uygulayabileceği en kapsamlı savunma hattı hangisidir?",
                    SikA = "Yerel `pre-commit` gizli veri taraması + CI/CD gizli veri taraması (Secret Scanning) + sızıntı anında anahtarı derhal iptal edip yenileme (rotation)",
                    SikB = "Yalnızca son commit mesajını değiştirmek",
                    SikC = "Git deposunu klasörde gizli dosya yapmak",
                    SikD = "Sızıntı olan satırı silip yeni commit atmak ama eski anahtarı değiştirmemek",
                    Secenekler = new[] { "A) Yerel `pre-commit` gizli veri taraması + CI/CD gizli veri taraması (Secret Scanning) + sızıntı anında anahtarı derhal iptal edip yenileme (rotation)", "B) Yalnızca son commit mesajını değiştirmek", "C) Git deposunu klasörde gizli dosya yapmak", "D) Sızıntı olan satırı silip yeni commit atmak ama eski anahtarı değiştirmemek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca son commit mesajını değiştirmek): Commit mesajı değişse bile dosya içeriğindeki anahtar Git geçmişinde kalır.", "Yanlış Seçenek Açıklaması (Git deposunu klasörde gizli dosya yapmak): Klasör özniteliği uzak depodaki sızıntıyı önlemez.", "Yanlış Seçenek Açıklaması (Sızıntı olan satırı silip yeni commit atmak ama eski anahtarı değiştirmemek): Git geçmişindeki eski commit'ten anahtar hâlâ okunabilir; sızan anahtar mutlaka iptal edilip yenilenmelidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Zor",
                    SoruMetni = "Bir masaüstü eğitim uygulamasında dışarıdan içe aktarılan `.xlsx`, `.docx` veya `.csv` dosyalarının işlenmesi sırasında güvenli tasarım açısından aşağıdaki kontrollerden hangisi birlikte uygulanmalıdır?",
                    SikA = "Dosya boyutu sınırı koymadan tüm dosyayı tek seferde belleğe almak ve dosya yolunu doğrudan `Program Files` altına yazmak",
                    SikB = "Dosya boyutu ve uzantı kısıtı, güvenli salt-okunur ayrıştırma (makro/harici varlık çalıştırmadan), alan doğrulama (`SoruDogrulayici`), parametreli SQL sorgusu ve işlem (transaction) bütünlüğü",
                    SikC = "Kullanıcının seçtiği dosya adını doğrudan SQL sorgusuna birleştirmek",
                    SikD = "İçe aktarma sırasında hata oluşursa veritabanındaki mevcut tüm tabloları silmek",
                    Secenekler = new[] { "A) Dosya boyutu sınırı koymadan tüm dosyayı tek seferde belleğe almak ve dosya yolunu doğrudan `Program Files` altına yazmak", "B) Dosya boyutu ve uzantı kısıtı, güvenli salt-okunur ayrıştırma (makro/harici varlık çalıştırmadan), alan doğrulama (`SoruDogrulayici`), parametreli SQL sorgusu ve işlem (transaction) bütünlüğü", "C) Kullanıcının seçtiği dosya adını doğrudan SQL sorgusuna birleştirmek", "D) İçe aktarma sırasında hata oluşursa veritabanındaki mevcut tüm tabloları silmek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Dosya boyutu sınırı koymadan tüm dosyayı tek seferde belleğe almak ve dosya yolunu doğrudan `Program Files` altına yazmak): Boyut sınırı olmadan okuma bellek tükenmesine (DoS), Program Files'a yazma ise yetki hatasına yol açar.", "Yanlış Seçenek Açıklaması (Kullanıcının seçtiği dosya adını doğrudan SQL sorgusuna birleştirmek): String birleştirme SQL Injection zafiyeti oluşturur.", "Yanlış Seçenek Açıklaması (İçe aktarma sırasında hata oluşursa veritabanındaki mevcut tüm tabloları silmek): Hata durumunda mevcut veriler korunmalı ve yalnızca başarısız işlem geri alınmalıdır (rollback)." }
                }
            };
        }
    }
}

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class SiberGuvenlikAraSinavSorulari
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir üniversite not sisteminde yetkisiz bir kişi öğrenci notlarını değiştirebiliyorsa CIA üçlüsünün hangi ilkesi doğrudan ihlal edilmiştir?",
                    SikA = "Bütünlük (Integrity)",
                    SikB = "Erişilebilirlik (Availability)",
                    SikC = "Taşınabilirlik",
                    SikD = "Ölçeklenebilirlik",
                    Secenekler = new[] { "A) Bütünlük (Integrity)", "B) Erişilebilirlik (Availability)", "C) Taşınabilirlik", "D) Ölçeklenebilirlik" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Erişilebilirlik (Availability)): Erişilebilirlik sistemin çalışır ve ulaşılabilir olmasıyla ilgilidir; yetkisiz değişiklik bütünlük ihlalidir.", "Yanlış Seçenek Açıklaması (Taşınabilirlik): Taşınabilirlik CIA üçlüsünün bir güvenlik ilkesi değildir.", "Yanlış Seçenek Açıklaması (Ölçeklenebilirlik): Ölçeklenebilirlik sistemin artan yükü karşılama kapasitesidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Giriş formunda kullanıcı adı ve parolayı doğruladıktan sonra sistemin kullanıcının \"Yönetici Paneli\" sayfasını açıp açamayacağını denetlemesi hangi iki adımın sırasıyla gerçekleştiğini gösterir?",
                    SikA = "Önce Şifreleme, sonra Sıkıştırma",
                    SikB = "Önce Kimlik Doğrulama (Authentication), sonra Yetkilendirme (Authorization)",
                    SikC = "Önce Yetkilendirme, sonra Yedekleme",
                    SikD = "Önce Loglama, sonra Biçimlendirme",
                    Secenekler = new[] { "A) Önce Şifreleme, sonra Sıkıştırma", "B) Önce Kimlik Doğrulama (Authentication), sonra Yetkilendirme (Authorization)", "C) Önce Yetkilendirme, sonra Yedekleme", "D) Önce Loglama, sonra Biçimlendirme" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Önce Şifreleme, sonra Sıkıştırma): Bu iki işlem veri koruma/boyutlandırmadır, kullanıcı erişim kontrolü adımları değildir.", "Yanlış Seçenek Açıklaması (Önce Yetkilendirme, sonra Yedekleme): Kimliği bilinmeyen bir kullanıcıya önce yetkilendirme uygulanamaz.", "Yanlış Seçenek Açıklaması (Önce Loglama, sonra Biçimlendirme): Giriş kontrolünün temel iki aşaması kimlik doğrulama ve yetkilendirmedir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kullanıcı parolasının çalındığı bir veri sızıntısında, saldırganın o hesaba yine de giriş yapamamasını sağlayan en etkili ek koruma hangisidir?",
                    SikA = "Aynı parolayı başka sitelerde de kullanmak",
                    SikB = "Tarayıcı geçmişini silmek",
                    SikC = "Çok Faktörlü Kimlik Doğrulamanın (MFA / 2FA) aktif olması",
                    SikD = "Ekran koruyucu süresini uzatmak",
                    Secenekler = new[] { "A) Aynı parolayı başka sitelerde de kullanmak", "B) Tarayıcı geçmişini silmek", "C) Çok Faktörlü Kimlik Doğrulamanın (MFA / 2FA) aktif olması", "D) Ekran koruyucu süresini uzatmak" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Aynı parolayı başka sitelerde de kullanmak): Parola tekrarı diğer hesapları da anında tehlikeye atar.", "Yanlış Seçenek Açıklaması (Tarayıcı geçmişini silmek): Tarayıcı geçmişini temizlemek çalınmış parolayla uzaktan girişi engellemez.", "Yanlış Seçenek Açıklaması (Ekran koruyucu süresini uzatmak): Ekran koruyucu yerel fiziksel erişimle ilgilidir, çalınan parolayla girişi durdurmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir C# masaüstü uygulamasında kullanıcı parolasını veritabanında saklarken neden tuzsuz SHA-256 yerine BCrypt.Net-Next kullanılmalıdır?",
                    SikA = "BCrypt parolayı kolayca düz metne geri çevirebildiği için",
                    SikB = "SHA-256 yalnızca 10 karakterlik parolaları kabul ettiği için",
                    SikC = "BCrypt veritabanında yer kaplamadığı için",
                    SikD = "BCrypt her parola için otomatik benzersiz tuz (salt) üretir ve ayarlanabilir maliyet faktörüyle (work factor) çevrimdışı kaba kuvvet saldırılarını ciddi ölçüde yavaşlatır",
                    Secenekler = new[] { "A) BCrypt parolayı kolayca düz metne geri çevirebildiği için", "B) SHA-256 yalnızca 10 karakterlik parolaları kabul ettiği için", "C) BCrypt veritabanında yer kaplamadığı için", "D) BCrypt her parola için otomatik benzersiz tuz (salt) üretir ve ayarlanabilir maliyet faktörüyle (work factor) çevrimdışı kaba kuvvet saldırılarını ciddi ölçüde yavaşlatır" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (BCrypt parolayı kolayca düz metne geri çevirebildiği için): BCrypt tek yönlüdür; parolalar asla geri çözülebilir biçimde saklanmamalıdır.", "Yanlış Seçenek Açıklaması (SHA-256 yalnızca 10 karakterlik parolaları kabul ettiği için): SHA-256 uzunluk kısıtı olmadan çalışır ancak çok hızlı olduğu için parola saklamaya uygun değildir.", "Yanlış Seçenek Açıklaması (BCrypt veritabanında yer kaplamadığı için): BCrypt yaklaşık 60 karakterlik bir özet dizesi saklar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir geliştirici C# içinde `\"SELECT * FROM kullanicilar WHERE ad = '\" + txtAd.Text + \"'\"` biçiminde sorgu yazdığında uygulama hangi kritik zafiyete açık hale gelir ve kesin çözümü nedir?",
                    SikA = "SQL Injection; kesin çözüm tüm kullanıcı girdilerini parametreli sorgular (`@parametre` / `NpgsqlParameter`) ile bağlamaktır",
                    SikB = "Clickjacking; kesin çözüm formu tam ekran yapmaktır",
                    SikC = "ARP Spoofing; kesin çözüm modemi yeniden başlatmaktır",
                    SikD = "Ransomware; kesin çözüm yazı tipini değiştirmektir",
                    Secenekler = new[] { "A) SQL Injection; kesin çözüm tüm kullanıcı girdilerini parametreli sorgular (`@parametre` / `NpgsqlParameter`) ile bağlamaktır", "B) Clickjacking; kesin çözüm formu tam ekran yapmaktır", "C) ARP Spoofing; kesin çözüm modemi yeniden başlatmaktır", "D) Ransomware; kesin çözüm yazı tipini değiştirmektir" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clickjacking; kesin çözüm formu tam ekran yapmaktır): String birleştirmeli SQL sorgusu arayüz değil veritabanı enjeksiyon açığı doğurur.", "Yanlış Seçenek Açıklaması (ARP Spoofing; kesin çözüm modemi yeniden başlatmaktır): ARP Spoofing yerel ağ saldırısıdır, SQL sorgu yapısıyla ilgisizdir.", "Yanlış Seçenek Açıklaması (Ransomware; kesin çözüm yazı tipini değiştirmektir): Ransomware fidye yazılımıdır, SQL sorgu hatasından farklıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki senaryolardan hangisi En Az Yetki (Least Privilege) ilkesinin doğru bir uygulamasıdır?",
                    SikA = "Tüm stajyerlere veritabanı süper yönetici (`postgres`) parolasını vermek",
                    SikB = "Raporlama uygulamasının veritabanına yalnızca gerekli tablolarda `SELECT` yetkisi olan özel bir hesapla bağlanması",
                    SikC = "Her kullanıcının tüm sistem dosyalarını silebilmesi",
                    SikD = "Güvenlik duvarında tüm gelen portlara izin vermek",
                    Secenekler = new[] { "A) Tüm stajyerlere veritabanı süper yönetici (`postgres`) parolasını vermek", "B) Raporlama uygulamasının veritabanına yalnızca gerekli tablolarda `SELECT` yetkisi olan özel bir hesapla bağlanması", "C) Her kullanıcının tüm sistem dosyalarını silebilmesi", "D) Güvenlik duvarında tüm gelen portlara izin vermek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm stajyerlere veritabanı süper yönetici (`postgres`) parolasını vermek): Gereksiz süper yönetici yetkisi vermek olası hata veya ihlalde tüm veritabanını riske atar.", "Yanlış Seçenek Açıklaması (Her kullanıcının tüm sistem dosyalarını silebilmesi): Standart kullanıcıların sistem dosyalarına yazma/silme yetkisi olmamalıdır.", "Yanlış Seçenek Açıklaması (Güvenlik duvarında tüm gelen portlara izin vermek): Varsayılan reddetme (default deny) yerine her şeye izin vermek saldırı yüzeyini büyütür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kurum çalışanlarına gelen bir e-postada BT destek birimi gibi görünen sahte bir adres üzerinden \"Parolanızı güncellemek için tıklayın\" bağlantısı yer almaktadır. Bu saldırı ve temel savunma hangisidir?",
                    SikA = "DDoS saldırısı — bant genişliğini artırmak",
                    SikB = "Buffer Overflow — RAM yükseltmek",
                    SikC = "Oltalama (Phishing) saldırısı — gönderici alan adını/bağlantıyı doğrulamak, e-posta güvenliği (SPF/DKIM/DMARC), MFA ve kullanıcı farkındalığı sağlamak",
                    SikD = "Disk arızası — diski birleştirmek",
                    Secenekler = new[] { "A) DDoS saldırısı — bant genişliğini artırmak", "B) Buffer Overflow — RAM yükseltmek", "C) Oltalama (Phishing) saldırısı — gönderici alan adını/bağlantıyı doğrulamak, e-posta güvenliği (SPF/DKIM/DMARC), MFA ve kullanıcı farkındalığı sağlamak", "D) Disk arızası — diski birleştirmek" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DDoS saldırısı — bant genişliğini artırmak): Sahte e-posta ile parola çalmaya çalışmak hizmet kesintisi değil oltalama saldırısıdır.", "Yanlış Seçenek Açıklaması (Buffer Overflow — RAM yükseltmek): Bellek taşması ile e-posta tabanlı sosyal mühendislik farklı kavramlardır.", "Yanlış Seçenek Açıklaması (Disk arızası — diski birleştirmek): Bu durum donanım arızası değil kasıtlı bir siber saldırıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir fidye yazılımı (Ransomware) saldırısı sonrasında fidye ödemeden verileri güvenle kurtarabilmenin en güvenilir yolu aşağıdakilerden hangisidir?",
                    SikA = "Bilgisayarı birkaç kez yeniden başlatmak",
                    SikB = "Dosya uzantılarını elle `.docx` olarak değiştirmek",
                    SikC = "Saldırgana daha yüksek fidye teklif etmek",
                    SikD = "Ağdan yalıtılmış/değiştirilemez (çevrimdışı veya immutable) ve düzenli test edilmiş güncel yedeklerden geri yükleme yapmak",
                    Secenekler = new[] { "A) Bilgisayarı birkaç kez yeniden başlatmak", "B) Dosya uzantılarını elle `.docx` olarak değiştirmek", "C) Saldırgana daha yüksek fidye teklif etmek", "D) Ağdan yalıtılmış/değiştirilemez (çevrimdışı veya immutable) ve düzenli test edilmiş güncel yedeklerden geri yükleme yapmak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bilgisayarı birkaç kez yeniden başlatmak): Yeniden başlatmak güçlü kriptografiyle şifrelenmiş dosyaları geri çözmez.", "Yanlış Seçenek Açıklaması (Dosya uzantılarını elle `.docx` olarak değiştirmek): Uzantı değiştirmek şifrelenmiş dosya içeriğini düzeltmez.", "Yanlış Seçenek Açıklaması (Saldırgana daha yüksek fidye teklif etmek): Fidye ödemek verilerin geri verileceğini garanti etmez ve suç ekosistemini finanse eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir web uygulamasında kullanıcı oturum çerezine `HttpOnly`, `Secure` ve `SameSite=Lax` (veya `Strict`) bayraklarının birlikte tanımlanması sırasıyla hangi korumaları sağlar?",
                    SikA = "JavaScript erişimini engeller, yalnızca HTTPS üzerinden iletir ve siteler arası CSRF isteklerinde çerez gönderimini sınırlar",
                    SikB = "Çerezi şifresiz HTTP'ye zorlar, boyutunu artırır ve herkesle paylaşır",
                    SikC = "Veritabanı bağlantısını hızlandırır, SQL sorgusunu önbelleğe alır ve ekranı yeniler",
                    SikD = "Yalnızca tarayıcının koyu temaya geçmesini sağlar",
                    Secenekler = new[] { "A) JavaScript erişimini engeller, yalnızca HTTPS üzerinden iletir ve siteler arası CSRF isteklerinde çerez gönderimini sınırlar", "B) Çerezi şifresiz HTTP'ye zorlar, boyutunu artırır ve herkesle paylaşır", "C) Veritabanı bağlantısını hızlandırır, SQL sorgusunu önbelleğe alır ve ekranı yeniler", "D) Yalnızca tarayıcının koyu temaya geçmesini sağlar" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Çerezi şifresiz HTTP'ye zorlar, boyutunu artırır ve herkesle paylaşır): Secure bayrağı tam tersine çerezin yalnızca şifreli HTTPS kanalından gönderilmesini zorunlu kılar.", "Yanlış Seçenek Açıklaması (Veritabanı bağlantısını hızlandırır, SQL sorgusunu önbelleğe alır ve ekranı yeniler): Çerez öznitelikleri tarayıcı-sunucu oturum güvenliğiyle ilgilidir.", "Yanlış Seçenek Açıklaması (Yalnızca tarayıcının koyu temaya geçmesini sağlar): Bu üç bayrak standart oturum güvenliği savunmalarıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kurumun herkese açık web sitesi ile dahili finans veritabanının aynı ağ segmentinde bulunması yerine web sunucusunun DMZ bölgesine alınmasının temel nedeni nedir?",
                    SikA = "Web sunucusunun daha yüksek çözünürlükte çalışması için",
                    SikB = "İnternete açık web sunucusu ele geçirilse bile saldırganın doğrudan iç ağdaki veritabanına ve kurumsal kaynaklara erişmesini sınırlandırmak için",
                    SikC = "Web sitesinin HTTPS gereksinimini ortadan kaldırmak için",
                    SikD = "Veritabanında parola kullanmamak için",
                    Secenekler = new[] { "A) Web sunucusunun daha yüksek çözünürlükte çalışması için", "B) İnternete açık web sunucusu ele geçirilse bile saldırganın doğrudan iç ağdaki veritabanına ve kurumsal kaynaklara erişmesini sınırlandırmak için", "C) Web sitesinin HTTPS gereksinimini ortadan kaldırmak için", "D) Veritabanında parola kullanmamak için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Web sunucusunun daha yüksek çözünürlükte çalışması için): DMZ görsel çözünürlük değil ağ izolasyonu mimarisidir.", "Yanlış Seçenek Açıklaması (Web sitesinin HTTPS gereksinimini ortadan kaldırmak için): DMZ içindeki sunucuların da HTTPS kullanması zorunludur.", "Yanlış Seçenek Açıklaması (Veritabanında parola kullanmamak için): Ağ segmentasyonu güçlü kimlik doğrulama gereksinimini ortadan kaldırmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kullanıcı profil düzenleme sayfasında başka bir kullanıcının ID'sini değiştirerek o kişinin verilerini güncelleyebiliyorsa bu açık hangi mekanizmanın eksikliğinden kaynaklanır?",
                    SikA = "DNS çözümleme eksikliği",
                    SikB = "Ekran kartı sürücü eksikliği",
                    SikC = "Sunucu tarafında nesne düzeyi yetkilendirme (sahiplik/rol) kontrolünün yapılmaması (IDOR / BOLA)",
                    SikD = "Tarayıcı yer imi eksikliği",
                    Secenekler = new[] { "A) DNS çözümleme eksikliği", "B) Ekran kartı sürücü eksikliği", "C) Sunucu tarafında nesne düzeyi yetkilendirme (sahiplik/rol) kontrolünün yapılmaması (IDOR / BOLA)", "D) Tarayıcı yer imi eksikliği" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DNS çözümleme eksikliği): DNS alan adı çözümlemesidir, uygulama içi nesne sahipliğini denetlemez.", "Yanlış Seçenek Açıklaması (Ekran kartı sürücü eksikliği): Donanım sürücüleri API yetkilendirmesiyle ilgisizdir.", "Yanlış Seçenek Açıklaması (Tarayıcı yer imi eksikliği): Yer imleri yalnızca kullanıcı kısayollarıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Halka açık bir kafede dizüstü bilgisayarla kurum e-postalarına ve kaynaklarına güvenli erişmek için aşağıdaki iki önlemden hangisi birlikte en güçlü korumayı sağlar?",
                    SikA = "HTTP siteleri tercih etmek ve güvenlik duvarını kapatmak",
                    SikB = "Aynı parolayı kullanmak ve otomatik bağlanmayı açmak",
                    SikC = "Ekran parlaklığını sonuna kadar açmak ve Telnet kullanmak",
                    SikD = "Güvenilir bir VPN bağlantısı üzerinden yalnızca HTTPS/TLS kullanan servislere erişmek",
                    Secenekler = new[] { "A) HTTP siteleri tercih etmek ve güvenlik duvarını kapatmak", "B) Aynı parolayı kullanmak ve otomatik bağlanmayı açmak", "C) Ekran parlaklığını sonuna kadar açmak ve Telnet kullanmak", "D) Güvenilir bir VPN bağlantısı üzerinden yalnızca HTTPS/TLS kullanan servislere erişmek" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTTP siteleri tercih etmek ve güvenlik duvarını kapatmak): Şifresiz trafik ve kapalı güvenlik duvarı cihazı yerel ağ saldırılarına tamamen açık bırakır.", "Yanlış Seçenek Açıklaması (Aynı parolayı kullanmak ve otomatik bağlanmayı açmak): Otomatik Wi-Fi bağlantısı sahte erişim noktası (Evil Twin) saldırılarına davetiye çıkarır.", "Yanlış Seçenek Açıklaması (Ekran parlaklığını sonuna kadar açmak ve Telnet kullanmak): Telnet tüm kimlik bilgilerini düz metin iletir, halka açık ağda son derece güvensizdir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Yazılım geliştirme sırasında `appsettings.json` dosyasında veritabanı parolası tutuluyorsa bu dosyanın Git deposuna eklenmemesi için ne yapılmalıdır?",
                    SikA = "`appsettings.json` dosyasını `.gitignore` içine eklemek ve depoda yalnızca gerçek parola içermeyen `appsettings.example.json` şablonunu paylaşmak",
                    SikB = "Parolayı Base64'e çevirip herkesin görebileceği depoya pushlamak",
                    SikC = "Dosyanın adını `sifreler.txt` yapıp main dalına eklemek",
                    SikD = "Parolayı kaynak kodda sabit string olarak tanımlamak",
                    Secenekler = new[] { "A) `appsettings.json` dosyasını `.gitignore` içine eklemek ve depoda yalnızca gerçek parola içermeyen `appsettings.example.json` şablonunu paylaşmak", "B) Parolayı Base64'e çevirip herkesin görebileceği depoya pushlamak", "C) Dosyanın adını `sifreler.txt` yapıp main dalına eklemek", "D) Parolayı kaynak kodda sabit string olarak tanımlamak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Parolayı Base64'e çevirip herkesin görebileceği depoya pushlamak): Base64 şifreleme değildir, tek komutla geri çözülür.", "Yanlış Seçenek Açıklaması (Dosyanın adını `sifreler.txt` yapıp main dalına eklemek): Dosya adını değiştirmek depoya gönderilen parolayı gizlemez.", "Yanlış Seçenek Açıklaması (Parolayı kaynak kodda sabit string olarak tanımlamak): Sabit kodlanmış (hardcoded) parolalar hem Git geçmişinde sızar hem de dağıtım güvenliğini bozar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir simetrik şifreleme algoritması (AES-256) ile asimetrik şifreleme algoritması (RSA-2048) arasındaki temel kullanım farkı nedir?",
                    SikA = "AES iki farklı anahtar kullanır, RSA hiç anahtar kullanmaz",
                    SikB = "AES tek ortak gizli anahtarla yüksek hızda büyük verileri şifreler; RSA ise açık/özel anahtar çiftiyle güvenli anahtar değişimi ve dijital imza işlemlerinde kullanılır",
                    SikC = "RSA yalnızca resimleri, AES yalnızca ses dosyalarını şifreler",
                    SikD = "İkisi de tek yönlü hash fonksiyonudur",
                    Secenekler = new[] { "A) AES iki farklı anahtar kullanır, RSA hiç anahtar kullanmaz", "B) AES tek ortak gizli anahtarla yüksek hızda büyük verileri şifreler; RSA ise açık/özel anahtar çiftiyle güvenli anahtar değişimi ve dijital imza işlemlerinde kullanılır", "C) RSA yalnızca resimleri, AES yalnızca ses dosyalarını şifreler", "D) İkisi de tek yönlü hash fonksiyonudur" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (AES iki farklı anahtar kullanır, RSA hiç anahtar kullanmaz): Tam tersine AES tek simetrik anahtar, RSA ise açık/özel anahtar çifti kullanır.", "Yanlış Seçenek Açıklaması (RSA yalnızca resimleri, AES yalnızca ses dosyalarını şifreler): Her iki algoritma da dosya türüne bağlı olmaksızın bayt verileri üzerinde çalışır.", "Yanlış Seçenek Açıklaması (İkisi de tek yönlü hash fonksiyonudur): AES ve RSA geri çözülebilir şifreleme algoritmalarıdır, hash fonksiyonu değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir web formunda kullanıcıdan alınan yorum metni HTML içine doğrudan yerleştirildiğinde saldırganın `<script>` etiketi çalıştırabilmesi hangi zafiyettir?",
                    SikA = "SQL Injection",
                    SikB = "SYN Flood",
                    SikC = "XSS (Cross-Site Scripting)",
                    SikD = "ARP Spoofing",
                    Secenekler = new[] { "A) SQL Injection", "B) SYN Flood", "C) XSS (Cross-Site Scripting)", "D) ARP Spoofing" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection veritabanı sorgusunu etkiler, tarayıcıda HTML/JavaScript çalıştırmaz.", "Yanlış Seçenek Açıklaması (SYN Flood): SYN Flood ağ taşıma katmanında yapılan bir hizmet reddi saldırısıdır.", "Yanlış Seçenek Açıklaması (ARP Spoofing): ARP Spoofing yerel ağda adres eşleştirme tablosunu zehirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir şirket ağında şüpheli trafiği yalnızca raporlamakla kalmayıp gerçek zamanlı olarak engellemek isteyen bir sistem yöneticisi hangi çözümü satır içi (inline) konumlandırmalıdır?",
                    SikA = "Yalnızca pasif bir metin günlüğü",
                    SikB = "Disk birleştirme aracı",
                    SikC = "DNS önbellek temizleyici",
                    SikD = "IPS (Saldırı Önleme Sistemi — Intrusion Prevention System)",
                    Secenekler = new[] { "A) Yalnızca pasif bir metin günlüğü", "B) Disk birleştirme aracı", "C) DNS önbellek temizleyici", "D) IPS (Saldırı Önleme Sistemi — Intrusion Prevention System)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca pasif bir metin günlüğü): Pasif kayıt tutma saldırıyı gerçek zamanlı olarak durdurmaz.", "Yanlış Seçenek Açıklaması (Disk birleştirme aracı): Disk bakımı ağ saldırılarını engellemez.", "Yanlış Seçenek Açıklaması (DNS önbellek temizleyici): Önbellek temizleme satır içi saldırı önleme mekanizması değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kullanıcının yalnızca e-posta bağlantısına tıklamasıyla aktif banka oturumu üzerinden para transferi isteği gönderilmesini engellemek için hangi savunma kullanılır?",
                    SikA = "Anti-CSRF token doğrulaması, `SameSite` çerez politikası ve hassas işlemlerde yeniden kimlik doğrulama (MFA/OTP)",
                    SikB = "Banka logosunu büyütmek",
                    SikC = "Tüm istekleri HTTP GET ile göndermek",
                    SikD = "Tarayıcı önbelleğini kapatmak",
                    Secenekler = new[] { "A) Anti-CSRF token doğrulaması, `SameSite` çerez politikası ve hassas işlemlerde yeniden kimlik doğrulama (MFA/OTP)", "B) Banka logosunu büyütmek", "C) Tüm istekleri HTTP GET ile göndermek", "D) Tarayıcı önbelleğini kapatmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Banka logosunu büyütmek): Görsel tasarım değişikliği CSRF saldırılarını engellemez.", "Yanlış Seçenek Açıklaması (Tüm istekleri HTTP GET ile göndermek): GET istekleri görsel bağlantılarla bile tetiklenebildiği için CSRF riskini artırır.", "Yanlış Seçenek Açıklaması (Tarayıcı önbelleğini kapatmak): Önbellek kapatma tarayıcının oturum çerezini otomatik göndermesini durdurmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Dijital bir belgenin hem değiştirilmediğini hem de gerçekten belirtilen kişi tarafından onaylandığını (inkâr edememe) kanıtlamak için hangi kriptografik yapı kullanılır?",
                    SikA = "Base64 kodlama",
                    SikB = "Dijital İmza (belge özetinin göndericinin özel anahtarıyla imzalanması)",
                    SikC = "ZIP sıkıştırması",
                    SikD = "Dosya adının büyük harfle yazılması",
                    Secenekler = new[] { "A) Base64 kodlama", "B) Dijital İmza (belge özetinin göndericinin özel anahtarıyla imzalanması)", "C) ZIP sıkıştırması", "D) Dosya adının büyük harfle yazılması" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Base64 kodlama): Base64 kimlik doğrulama veya bütünlük garantisi sunmaz.", "Yanlış Seçenek Açıklaması (ZIP sıkıştırması): Sıkıştırma dosyanın kim tarafından oluşturulduğunu kriptografik olarak kanıtlamaz.", "Yanlış Seçenek Açıklaması (Dosya adının büyük harfle yazılması): Dosya adı biçimlendirmesi güvenlik doğrulaması değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Güvenli kodlama pratiklerinde hata yakalama (`catch`) bloklarında kullanıcıya gösterilecek mesaj nasıl tasarlanmalıdır?",
                    SikA = "SQL sorgusunu, bağlantı dizesini ve tüm stack trace bilgisini doğrudan ekrana basacak şekilde",
                    SikB = "Hiç hata mesajı vermeden uygulamayı sessizce çökertecek şekilde",
                    SikC = "Kullanıcıya sade ve genel bir uyarı gösterip, ayrıntılı teknik hatayı yalnızca güvenli ve maskelenmiş sunucu/yerel loglarına kaydedecek şekilde",
                    SikD = "Veritabanı parolasını kullanıcıdan yeniden isteyecek şekilde",
                    Secenekler = new[] { "A) SQL sorgusunu, bağlantı dizesini ve tüm stack trace bilgisini doğrudan ekrana basacak şekilde", "B) Hiç hata mesajı vermeden uygulamayı sessizce çökertecek şekilde", "C) Kullanıcıya sade ve genel bir uyarı gösterip, ayrıntılı teknik hatayı yalnızca güvenli ve maskelenmiş sunucu/yerel loglarına kaydedecek şekilde", "D) Veritabanı parolasını kullanıcıdan yeniden isteyecek şekilde" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SQL sorgusunu, bağlantı dizesini ve tüm stack trace bilgisini doğrudan ekrana basacak şekilde): Bu yaklaşım hassas mimari bilgileri ve kimlik verilerini ifşa eder.", "Yanlış Seçenek Açıklaması (Hiç hata mesajı vermeden uygulamayı sessizce çökertecek şekilde): Hataları yutmak hem kararlılığı hem de olay izlenebilirliğini bozar.", "Yanlış Seçenek Açıklaması (Veritabanı parolasını kullanıcıdan yeniden isteyecek şekilde): Son kullanıcıların veritabanı parolasına sahip olması güvenlik açısından yanlıştır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kullanıcının sistemde dosya indirmesi için yazılan `/indir?dosya=rapor.pdf` uç noktasında `../` içeren bir girişi engellemek için hangi doğrulama yapılmalıdır?",
                    SikA = "Yalnızca dosyanın boyutunu kontrol etmek",
                    SikB = "Dosya adının sonuna `.txt` eklemek",
                    SikC = "Kullanıcıyı uyarmadan tüm dosyaları silmek",
                    SikD = "Dosya adını yalnızca temel dosya adıyla sınırlamak (`Path.GetFileName`), tam yolu (`Path.GetFullPath`) çözümleyip izin verilen kök klasör içinde kaldığını doğrulamak",
                    Secenekler = new[] { "A) Yalnızca dosyanın boyutunu kontrol etmek", "B) Dosya adının sonuna `.txt` eklemek", "C) Kullanıcıyı uyarmadan tüm dosyaları silmek", "D) Dosya adını yalnızca temel dosya adıyla sınırlamak (`Path.GetFileName`), tam yolu (`Path.GetFullPath`) çözümleyip izin verilen kök klasör içinde kaldığını doğrulamak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca dosyanın boyutunu kontrol etmek): Boyut kontrolü yetkisiz dizinlerden dosya okunmasını engellemez.", "Yanlış Seçenek Açıklaması (Dosya adının sonuna `.txt` eklemek): Üst dizinlere geçişi tek başına uzantı eklemek engellemez.", "Yanlış Seçenek Açıklaması (Kullanıcıyı uyarmadan tüm dosyaları silmek): Güvenli çözüm dosyaları silmek değil geçersiz yolu reddetmektir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdakilerden hangisi Zero Trust (Sıfır Güven) yaklaşımına uygundur?",
                    SikA = "Ofis içi kablolu ağdan bağlanan bir cihazın da VPN ile dışarıdan bağlanan cihaz gibi kimlik, cihaz sağlığı ve en az yetki doğrulamasından geçirilmesi",
                    SikB = "Ofis içindeki tüm cihazlara şifresiz yönetici erişimi tanımlanması",
                    SikC = "Güvenlik duvarı arkasındaki veritabanı trafiğinin hiç izlenmemesi",
                    SikD = "Tüm çalışanların ortak bir yönetici hesabı kullanması",
                    Secenekler = new[] { "A) Ofis içi kablolu ağdan bağlanan bir cihazın da VPN ile dışarıdan bağlanan cihaz gibi kimlik, cihaz sağlığı ve en az yetki doğrulamasından geçirilmesi", "B) Ofis içindeki tüm cihazlara şifresiz yönetici erişimi tanımlanması", "C) Güvenlik duvarı arkasındaki veritabanı trafiğinin hiç izlenmemesi", "D) Tüm çalışanların ortak bir yönetici hesabı kullanması" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ofis içindeki tüm cihazlara şifresiz yönetici erişimi tanımlanması): Ağ konumuna dayalı örtük güven Zero Trust ilkelerine tamamen terstir.", "Yanlış Seçenek Açıklaması (Güvenlik duvarı arkasındaki veritabanı trafiğinin hiç izlenmemesi): Zero Trust iç ağda da sürekli izleme ve doğrulama gerektirir.", "Yanlış Seçenek Açıklaması (Tüm çalışanların ortak bir yönetici hesabı kullanması): Paylaşılan hesaplar hesap verebilirliği ve en az yetki ilkesini yok eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kurumun DNS alan adına `SPF`, `DKIM` ve `DMARC` kayıtlarını eklemesi doğrudan hangi tehdidi azaltır?",
                    SikA = "Sabit disk arızalarını",
                    SikB = "Kurumun alan adı taklit edilerek gönderilen sahte oltalama (email spoofing) e-postalarının alıcıların gelen kutusuna ulaşmasını",
                    SikC = "Bilgisayarın aşırı ısınmasını",
                    SikD = "Uygulama penceresinin donmasını",
                    Secenekler = new[] { "A) Sabit disk arızalarını", "B) Kurumun alan adı taklit edilerek gönderilen sahte oltalama (email spoofing) e-postalarının alıcıların gelen kutusuna ulaşmasını", "C) Bilgisayarın aşırı ısınmasını", "D) Uygulama penceresinin donmasını" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sabit disk arızalarını): DNS e-posta doğrulama kayıtları donanım sağlığını etkilemez.", "Yanlış Seçenek Açıklaması (Bilgisayarın aşırı ısınmasını): Bu standartlar e-posta kimlik doğrulaması içindir.", "Yanlış Seçenek Açıklaması (Uygulama penceresinin donmasını): Arayüz performansı ile DNS kayıtları ilgisizdir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir siber olayın ardından sistemdeki zararlı yazılımın başka bilgisayarlara yayılmasını durdurmak için atılması gereken acil adım hangisidir?",
                    SikA = "Etkilenen bilgisayarı tüm kurum ağına açık tutmak",
                    SikB = "Olayla ilgili tüm log kayıtlarını hemen silmek",
                    SikC = "Etkilenen cihazı ağdan izole etmek (karantina/sınırlandırma) ve olay müdahale ekibine bildirmek",
                    SikD = "Aynı zararlı dosyayı diğer bilgisayarlarda da test etmek",
                    Secenekler = new[] { "A) Etkilenen bilgisayarı tüm kurum ağına açık tutmak", "B) Olayla ilgili tüm log kayıtlarını hemen silmek", "C) Etkilenen cihazı ağdan izole etmek (karantina/sınırlandırma) ve olay müdahale ekibine bildirmek", "D) Aynı zararlı dosyayı diğer bilgisayarlarda da test etmek" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Etkilenen bilgisayarı tüm kurum ağına açık tutmak): İzole edilmeyen cihaz fidye yazılımı veya solucanın tüm ağa yayılmasına neden olur.", "Yanlış Seçenek Açıklaması (Olayla ilgili tüm log kayıtlarını hemen silmek): Logları silmek kök neden analizini ve adli incelemeyi imkânsız hale getirir.", "Yanlış Seçenek Açıklaması (Aynı zararlı dosyayı diğer bilgisayarlarda da test etmek): Zararlı yazılım asla üretim cihazlarında çalıştırılmamalıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir uygulamada 3-2-1 yedekleme stratejisi uygulanırken yedeklerden en az birinin çevrimdışı veya farklı konumda tutulmasının temel nedeni nedir?",
                    SikA = "Yedeklerin renkli görünmesi için",
                    SikB = "Diskin daha hızlı dönmesi için",
                    SikC = "Aynı gün içinde şifre değiştirmek için",
                    SikD = "Yangın, sel gibi fiziksel felaketlerde veya ağ geneline yayılan fidye yazılımı saldırılarında en az bir temiz kopyanın zarar görmeden kurtarılabilmesi için",
                    Secenekler = new[] { "A) Yedeklerin renkli görünmesi için", "B) Diskin daha hızlı dönmesi için", "C) Aynı gün içinde şifre değiştirmek için", "D) Yangın, sel gibi fiziksel felaketlerde veya ağ geneline yayılan fidye yazılımı saldırılarında en az bir temiz kopyanın zarar görmeden kurtarılabilmesi için" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yedeklerin renkli görünmesi için): Çevrimdışı yedekleme görsel değil felaket kurtarma güvencesidir.", "Yanlış Seçenek Açıklaması (Diskin daha hızlı dönmesi için): Harici/çevrimdışı kopya disk hızını artırmaz.", "Yanlış Seçenek Açıklaması (Aynı gün içinde şifre değiştirmek için): Yedekleme politikası parola yenileme sıklığından ayrıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir REST API'de kullanıcı girişi sonrası verilen JWT token'ının süresi dolduğunda veya imzası değiştirildiğinde sunucu nasıl davranmalıdır?",
                    SikA = "İsteği reddedip `401 Unauthorized` döndürmelidir",
                    SikB = "Token'ı geçerli sayıp yönetici yetkisi vermelidir",
                    SikC = "Yeni bir veritabanı oluşturmalıdır",
                    SikD = "Tüm kullanıcıların oturumunu açık bırakmalıdır",
                    Secenekler = new[] { "A) İsteği reddedip `401 Unauthorized` döndürmelidir", "B) Token'ı geçerli sayıp yönetici yetkisi vermelidir", "C) Yeni bir veritabanı oluşturmalıdır", "D) Tüm kullanıcıların oturumunu açık bırakmalıdır" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Token'ı geçerli sayıp yönetici yetkisi vermelidir): Geçersiz veya süresi dolmuş token kabul edilirse kimlik doğrulama tamamen atlatılmış olur.", "Yanlış Seçenek Açıklaması (Yeni bir veritabanı oluşturmalıdır): Hatalı kimlik doğrulama isteğinde kaynak oluşturulmaz, istek reddedilir.", "Yanlış Seçenek Açıklaması (Tüm kullanıcıların oturumunu açık bırakmalıdır): Süresi dolmuş token ile erişime izin verilemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir sunucuda yalnızca 443 (HTTPS) portunun dış dünyaya açık bırakılıp SSH (22) ve PostgreSQL (5432) portlarının dış erişime kapatılması hangi ilkeye örnektir?",
                    SikA = "Sosyal Mühendislik",
                    SikB = "Saldırı Yüzeyini Küçültme ve Sistem Sıkılaştırma (Hardening)",
                    SikC = "Veri Madenciliği",
                    SikD = "Kaba Kuvvet",
                    Secenekler = new[] { "A) Sosyal Mühendislik", "B) Saldırı Yüzeyini Küçültme ve Sistem Sıkılaştırma (Hardening)", "C) Veri Madenciliği", "D) Kaba Kuvvet" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sosyal Mühendislik): Sosyal mühendislik insanları kandırmaya yönelik saldırıdır, ağ sıkılaştırma değildir.", "Yanlış Seçenek Açıklaması (Veri Madenciliği): Veri madenciliği büyük veri analizidir.", "Yanlış Seçenek Açıklaması (Kaba Kuvvet): Kaba kuvvet saldırı yöntemidir, gereksiz port kapatmak ise bu saldırılara karşı savunmadır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir web sitesinde HTTPS kullanılmasına rağmen adres çubuğunda \"Sertifika Geçersiz / Süresi Dolmuş\" uyarısı çıkıyorsa kullanıcı ne yapmalıdır?",
                    SikA = "Uyarıyı görmezden gelip banka bilgilerini girmeye devam etmelidir",
                    SikB = "Antivirüsü devre dışı bırakıp sayfayı yenilemelidir",
                    SikC = "Hassas bilgi girmeden işlemi durdurmalı, olası MITM saldırısı veya sertifika hatasına karşı bağlantıyı doğrulamalıdır",
                    SikD = "Bilgisayarın saatini 10 yıl geri almalıdır",
                    Secenekler = new[] { "A) Uyarıyı görmezden gelip banka bilgilerini girmeye devam etmelidir", "B) Antivirüsü devre dışı bırakıp sayfayı yenilemelidir", "C) Hassas bilgi girmeden işlemi durdurmalı, olası MITM saldırısı veya sertifika hatasına karşı bağlantıyı doğrulamalıdır", "D) Bilgisayarın saatini 10 yıl geri almalıdır" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Uyarıyı görmezden gelip banka bilgilerini girmeye devam etmelidir): Geçersiz sertifika ortadaki adam saldırısının güçlü bir göstergesi olabilir.", "Yanlış Seçenek Açıklaması (Antivirüsü devre dışı bırakıp sayfayı yenilemelidir): Güvenlik yazılımlarını kapatmak kullanıcıyı daha da savunmasız bırakır.", "Yanlış Seçenek Açıklaması (Bilgisayarın saatini 10 yıl geri almalıdır): Sistem saatini yapay olarak geri almak gerçek sertifika güvenliği sorununu çözmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir uygulamada oturum anahtarı veya şifre sıfırlama bağlantısı üretilirken `Guid` veya `new Random()` yerine neden kriptografik rastgele üreteç (`RandomNumberGenerator`) kullanılmalıdır?",
                    SikA = "Üretilen metnin daha kısa olması için",
                    SikB = "Kullanıcının kodu ezberleyebilmesi için",
                    SikC = "Dosya boyutunu artırmak için",
                    SikD = "Saldırganın bir sonraki veya başka bir kullanıcıya ait token'ı istatistiksel olarak tahmin etmesini imkânsız kılmak için",
                    Secenekler = new[] { "A) Üretilen metnin daha kısa olması için", "B) Kullanıcının kodu ezberleyebilmesi için", "C) Dosya boyutunu artırmak için", "D) Saldırganın bir sonraki veya başka bir kullanıcıya ait token'ı istatistiksel olarak tahmin etmesini imkânsız kılmak için" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Üretilen metnin daha kısa olması için): Güvenli token'lar yeterli entropi için en az 128–256 bit uzunluğunda olmalıdır.", "Yanlış Seçenek Açıklaması (Kullanıcının kodu ezberleyebilmesi için): Token'lar insan ezberi için değil kriptografik öngörülemezlik için tasarlanır.", "Yanlış Seçenek Açıklaması (Dosya boyutunu artırmak için): Amaç boyut değil yüksek entropili tahmin edilemezlik sağlamaktır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kullanıcının başka bir siteden sızdırılmış e-posta/parola çiftinin sizin uygulamanızda denenerek hesabın ele geçirilmesini önlemek için hem kullanıcı hem geliştirici tarafında en doğru ikili hangisidir?",
                    SikA = "Kullanıcı her sitede benzersiz parola + MFA kullanmalı; geliştirici ise hız sınırlama (rate limiting), anomali tespiti ve MFA desteği sunmalıdır",
                    SikB = "Kullanıcı tek parola kullanmalı; geliştirici parola uzunluğunu 4 karakterle sınırlamalıdır",
                    SikC = "Kullanıcı parolasını paylaşmalı; geliştirici logları kapatmalıdır",
                    SikD = "Kullanıcı tarayıcı değiştirmeli; geliştirici HTTPS'i kapatmalıdır",
                    Secenekler = new[] { "A) Kullanıcı her sitede benzersiz parola + MFA kullanmalı; geliştirici ise hız sınırlama (rate limiting), anomali tespiti ve MFA desteği sunmalıdır", "B) Kullanıcı tek parola kullanmalı; geliştirici parola uzunluğunu 4 karakterle sınırlamalıdır", "C) Kullanıcı parolasını paylaşmalı; geliştirici logları kapatmalıdır", "D) Kullanıcı tarayıcı değiştirmeli; geliştirici HTTPS'i kapatmalıdır" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcı tek parola kullanmalı; geliştirici parola uzunluğunu 4 karakterle sınırlamalıdır): Bu iki uygulama da kimlik bilgisi doldurma ve kaba kuvvet saldırılarını kolaylaştırır.", "Yanlış Seçenek Açıklaması (Kullanıcı parolasını paylaşmalı; geliştirici logları kapatmalıdır): Parola paylaşımı ve log eksikliği güvenliği tamamen zayıflatır.", "Yanlış Seçenek Açıklaması (Kullanıcı tarayıcı değiştirmeli; geliştirici HTTPS'i kapatmalıdır): HTTPS kapatmak parolaların ağda açık metin gitmesine yol açar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki ağ protokolü çiftlerinden hangisi şifresiz (güvensiz) protokol ile onun şifreli (güvenli) karşılığını doğru eşleştirmektedir?",
                    SikA = "HTTPS → HTTP",
                    SikB = "Telnet → SSH",
                    SikC = "SSH → FTP",
                    SikD = "TLS → HTTP",
                    Secenekler = new[] { "A) HTTPS → HTTP", "B) Telnet → SSH", "C) SSH → FTP", "D) TLS → HTTP" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (HTTPS → HTTP): Burada sıralama terstir; HTTP şifresiz, HTTPS şifreli olanıdır.", "Yanlış Seçenek Açıklaması (SSH → FTP): SSH güvenlidir, FTP ise şifresiz dosya aktarım protokolüdür.", "Yanlış Seçenek Açıklaması (TLS → HTTP): TLS şifreleme protokolüdür, HTTP ise düz metin web protokolüdür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir yazılım ekibi üçüncü parti paketlerden birinde kritik güvenlik açığı (CVE) duyurulduğunu öğrendiğinde ilk ve en doğru aksiyon hangisidir?",
                    SikA = "Kullanıcılara hiçbir şey söylemeden açık sürümü yıllarca kullanmaya devam etmek",
                    SikB = "Tüm testleri silmek",
                    SikC = "Etkilenen sürümü analiz edip yamalı sürüme yükseltmek (veya geçici telafi edici kontrol uygulamak), test edip acil güncelleme yayımlamak",
                    SikD = "Uygulamanın kaynak kodunu şifresiz zip olarak herkese dağıtmak",
                    Secenekler = new[] { "A) Kullanıcılara hiçbir şey söylemeden açık sürümü yıllarca kullanmaya devam etmek", "B) Tüm testleri silmek", "C) Etkilenen sürümü analiz edip yamalı sürüme yükseltmek (veya geçici telafi edici kontrol uygulamak), test edip acil güncelleme yayımlamak", "D) Uygulamanın kaynak kodunu şifresiz zip olarak herkese dağıtmak" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcılara hiçbir şey söylemeden açık sürümü yıllarca kullanmaya devam etmek): Bilinen kritik zafiyetler hızla otomatik istismar araçlarına eklenir.", "Yanlış Seçenek Açıklaması (Tüm testleri silmek): Testleri silmek zafiyeti gidermez, regresyon riskini büyütür.", "Yanlış Seçenek Açıklaması (Uygulamanın kaynak kodunu şifresiz zip olarak herkese dağıtmak): Bu işlem bağımlılık zafiyetini çözmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir web uygulaması başka bir sitenin görünmez çerçevesi (`<iframe>`) içine gömülerek kullanıcıların habersiz işlem yapmasını engellemek için hangi HTTP yanıt başlıklarını kullanabilir?",
                    SikA = "Server ve X-Powered-By",
                    SikB = "Content-Length ve Date",
                    SikC = "Accept-Language ve Host",
                    SikD = "`Content-Security-Policy: frame-ancestors 'none'` veya `X-Frame-Options: DENY`",
                    Secenekler = new[] { "A) Server ve X-Powered-By", "B) Content-Length ve Date", "C) Accept-Language ve Host", "D) `Content-Security-Policy: frame-ancestors 'none'` veya `X-Frame-Options: DENY`" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Server ve X-Powered-By): Bu başlıklar sunucu teknolojisini ifşa eder, Clickjacking koruması sağlamaz.", "Yanlış Seçenek Açıklaması (Content-Length ve Date): Bunlar yanıt gövdesi boyutu ve tarih bilgisidir.", "Yanlış Seçenek Açıklaması (Accept-Language ve Host): Bunlar istemci istek başlıklarıdır, çerçeveleme politikası belirlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir şirket ağında yüzlerce güvenlik duvarı, sunucu ve uç nokta cihazından gelen olay günlüklerini merkezi olarak korele edip saldırı alarmı üretmek için hangi sistem kurulur?",
                    SikA = "SIEM (Güvenlik Bilgi ve Olay Yönetimi)",
                    SikB = "Metin Düzenleyici (Notepad)",
                    SikC = "Hesap Makinesi",
                    SikD = "Yazıcı Sürücüsü",
                    Secenekler = new[] { "A) SIEM (Güvenlik Bilgi ve Olay Yönetimi)", "B) Metin Düzenleyici (Notepad)", "C) Hesap Makinesi", "D) Yazıcı Sürücüsü" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Metin Düzenleyici (Notepad)): Basit metin düzenleyiciler gerçek zamanlı merkezi log korelasyonu ve alarm üretimi yapamaz.", "Yanlış Seçenek Açıklaması (Hesap Makinesi): Hesap makinesi güvenlik izleme sistemi değildir.", "Yanlış Seçenek Açıklaması (Yazıcı Sürücüsü): Yazıcı sürücüsü yalnızca yazdırma donanımıyla iletişim kurar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kullanıcının girdiği dosya adını doğrulamadan doğrudan işletim sistemi komut satırına (`cmd.exe /c dir ` + girdi) ekleyen bir kod parçası hangi zafiyete yol açar?",
                    SikA = "Clickjacking",
                    SikB = "Komut Enjeksiyonu (OS Command Injection)",
                    SikC = "ARP Spoofing",
                    SikD = "Buffer Underflow",
                    Secenekler = new[] { "A) Clickjacking", "B) Komut Enjeksiyonu (OS Command Injection)", "C) ARP Spoofing", "D) Buffer Underflow" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clickjacking): Clickjacking web arayüzünde gizli çerçeveyle tıklama hilesidir.", "Yanlış Seçenek Açıklaması (ARP Spoofing): ARP Spoofing yerel ağ paket manipülasyonudur.", "Yanlış Seçenek Açıklaması (Buffer Underflow): Buffer Underflow bellek okuma sınırı hatasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Girdi doğrulamada \"yalnızca A-Z, 0-9 ve alt çizgi karakterlerinden oluşan 3–20 karakterli kullanıcı adını kabul et\" kuralı hangi doğrulama yaklaşımına örnektir?",
                    SikA = "Kara Liste (Denylist)",
                    SikB = "Doğrulamasız Geçiş",
                    SikC = "Beyaz Liste (Allowlist)",
                    SikD = "Sosyal Mühendislik",
                    Secenekler = new[] { "A) Kara Liste (Denylist)", "B) Doğrulamasız Geçiş", "C) Beyaz Liste (Allowlist)", "D) Sosyal Mühendislik" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kara Liste (Denylist)): Kara liste yalnızca yasaklı karakterleri sıralar, izin verilen tam kalıbı tanımlamaz.", "Yanlış Seçenek Açıklaması (Doğrulamasız Geçiş): Burada açıkça katı bir geçerlilik kuralı uygulanmaktadır.", "Yanlış Seçenek Açıklaması (Sosyal Mühendislik): Sosyal mühendislik girdi doğrulama tekniği değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir uygulamada kullanıcı başarıyla giriş yaptıktan sonra önceki anonim oturum kimliğini (Session ID) iptal edip yeni bir Session ID üretilmesi hangi saldırıyı engeller?",
                    SikA = "DDoS",
                    SikB = "SQL Injection",
                    SikC = "Port Scanning",
                    SikD = "Oturum Sabitleme (Session Fixation)",
                    Secenekler = new[] { "A) DDoS", "B) SQL Injection", "C) Port Scanning", "D) Oturum Sabitleme (Session Fixation)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DDoS): Oturum kimliği yenileme aşırı trafik saldırılarını engellemez.", "Yanlış Seçenek Açıklaması (SQL Injection): SQL Injection parametreli sorgularla önlenir.", "Yanlış Seçenek Açıklaması (Port Scanning): Port tarama ağ keşif tekniğidir, web oturumu yenilemeyle ilgisizdir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kuruluşta yeni bir yazılımı üretim ortamına almadan önce kaynak kodun statik olarak taranması (SAST) ve çalışan uygulamanın dinamik olarak test edilmesi (DAST) birlikte neden değerlidir?",
                    SikA = "SAST kod içindeki mantık/enjeksiyon kusurlarını erken yakalarken DAST çalışma zamanı yapılandırma, kimlik doğrulama ve HTTP başlık açıklarını gerçek ortamda doğrulayarak birbirini tamamlar",
                    SikB = "İkisi de yalnızca ekran rengini test eder",
                    SikC = "SAST kullanılınca artık parola gerekmez",
                    SikD = "DAST tüm güvenlik yamalarını otomatik yazar",
                    Secenekler = new[] { "A) SAST kod içindeki mantık/enjeksiyon kusurlarını erken yakalarken DAST çalışma zamanı yapılandırma, kimlik doğrulama ve HTTP başlık açıklarını gerçek ortamda doğrulayarak birbirini tamamlar", "B) İkisi de yalnızca ekran rengini test eder", "C) SAST kullanılınca artık parola gerekmez", "D) DAST tüm güvenlik yamalarını otomatik yazar" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İkisi de yalnızca ekran rengini test eder): SAST ve DAST uygulama güvenliği zafiyet analiz yöntemleridir.", "Yanlış Seçenek Açıklaması (SAST kullanılınca artık parola gerekmez): Güvenlik testi kimlik doğrulamanın yerini almaz.", "Yanlış Seçenek Açıklaması (DAST tüm güvenlik yamalarını otomatik yazar): DAST zafiyetleri tespit edip raporlar, düzeltmeyi geliştiriciler uygular." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir siber olay incelemesinde çalışan bir sunucunun fişini hemen çekmek yerine önce RAM belleği ve aktif ağ bağlantılarının toplanmasının sebebi nedir?",
                    SikA = "Güç kablosunun ısınmasını önlemek için",
                    SikB = "Yalnızca bellekte (RAM) yaşayan zararlı kodlar, açık oturumlar ve şifreleme anahtarları güç kesildiğinde kalıcı olarak kaybolacağı için (Uçuculuk Sırası)",
                    SikC = "Sabit diskteki tüm dosyaların fiş çekilince silinmesi nedeniyle",
                    SikD = "Monitörün kapanmaması için",
                    Secenekler = new[] { "A) Güç kablosunun ısınmasını önlemek için", "B) Yalnızca bellekte (RAM) yaşayan zararlı kodlar, açık oturumlar ve şifreleme anahtarları güç kesildiğinde kalıcı olarak kaybolacağı için (Uçuculuk Sırası)", "C) Sabit diskteki tüm dosyaların fiş çekilince silinmesi nedeniyle", "D) Monitörün kapanmaması için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Güç kablosunun ısınmasını önlemek için): Bu kural donanım sıcaklığıyla değil adli delil korunmasıyla ilgilidir.", "Yanlış Seçenek Açıklaması (Sabit diskteki tüm dosyaların fiş çekilince silinmesi nedeniyle): Sabit disk verileri kalıcıdır, güç kesilince kaybolan RAM gibi uçucu belleklerdir.", "Yanlış Seçenek Açıklaması (Monitörün kapanmaması için): Amaç görüntü değil bellekteki kritik olay kanıtlarını kaybetmemektir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir web API'sinin kullanıcıdan aldığı bir URL parametresiyle iç ağdaki `http://169.254.169.254` veya `http://localhost:5432` gibi adreslere istek göndermesini önlemek için ne yapılmalıdır?",
                    SikA = "Yalnızca URL uzunluğunu 100 karakterle sınırlamak",
                    SikB = "İsteği HTTP yerine FTP ile yapmak",
                    SikC = "SSRF koruması olarak yalnızca izin verilen harici alan adlarına (allowlist) izin vermek, DNS çözümlemesi sonrası özel/loopback/link-local IP aralıklarını engellemek ve yönlendirmeleri kısıtlamak",
                    SikD = "Kullanıcı adını URL sonuna eklemek",
                    Secenekler = new[] { "A) Yalnızca URL uzunluğunu 100 karakterle sınırlamak", "B) İsteği HTTP yerine FTP ile yapmak", "C) SSRF koruması olarak yalnızca izin verilen harici alan adlarına (allowlist) izin vermek, DNS çözümlemesi sonrası özel/loopback/link-local IP aralıklarını engellemek ve yönlendirmeleri kısıtlamak", "D) Kullanıcı adını URL sonuna eklemek" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca URL uzunluğunu 100 karakterle sınırlamak): İç ağ adresleri çok kısadır, uzunluk sınırı SSRF'yi engellemez.", "Yanlış Seçenek Açıklaması (İsteği HTTP yerine FTP ile yapmak): Farklı protokoller açmak SSRF etkisini daha da tehlikeli hale getirebilir.", "Yanlış Seçenek Açıklaması (Kullanıcı adını URL sonuna eklemek): Bu işlem hedef IP'nin iç ağa yönelmesini engellemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kurumun internet üzerinden erişilen web uygulamasını SQL Injection, XSS ve zararlı bot isteklerine karşı ek bir katman olarak korumak için hangi güvenlik bileşeni kullanılır?",
                    SikA = "DHCP Sunucusu",
                    SikB = "NTP Sunucusu",
                    SikC = "Yazıcı Paylaşımı",
                    SikD = "WAF (Web Uygulama Güvenlik Duvarı)",
                    Secenekler = new[] { "A) DHCP Sunucusu", "B) NTP Sunucusu", "C) Yazıcı Paylaşımı", "D) WAF (Web Uygulama Güvenlik Duvarı)" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DHCP Sunucusu): DHCP IP yapılandırması dağıtır, HTTP saldırılarını denetlemez.", "Yanlış Seçenek Açıklaması (NTP Sunucusu): NTP saat senkronizasyonu yapar.", "Yanlış Seçenek Açıklaması (Yazıcı Paylaşımı): Yazıcı paylaşımı güvenlik katmanı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir sistemin felaket kurtarma planında RPO = 1 saat ve RTO = 4 saat olarak belirlenmişse bu hedefler teknik olarak ne anlama gelir?",
                    SikA = "Felaket anında en fazla 1 saatlik veri kaybı kabul edilebilir (en az saatlik yedekleme gerekir) ve sistem en geç 4 saat içinde tekrar çalışır hale getirilmelidir",
                    SikB = "Sistem yalnızca günde 1 saat açık kalıp 4 saat kapalı duracaktır",
                    SikC = "Kullanıcı parolaları her 1 saatte bir değiştirilecektir",
                    SikD = "Yedek dosyaları 4 saat sonra otomatik silinecektir",
                    Secenekler = new[] { "A) Felaket anında en fazla 1 saatlik veri kaybı kabul edilebilir (en az saatlik yedekleme gerekir) ve sistem en geç 4 saat içinde tekrar çalışır hale getirilmelidir", "B) Sistem yalnızca günde 1 saat açık kalıp 4 saat kapalı duracaktır", "C) Kullanıcı parolaları her 1 saatte bir değiştirilecektir", "D) Yedek dosyaları 4 saat sonra otomatik silinecektir" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sistem yalnızca günde 1 saat açık kalıp 4 saat kapalı duracaktır): RPO/RTO çalışma saati değil kesinti sonrası kurtarma hedefleridir.", "Yanlış Seçenek Açıklaması (Kullanıcı parolaları her 1 saatte bir değiştirilecektir): Bu metrikler parola politikası değildir.", "Yanlış Seçenek Açıklaması (Yedek dosyaları 4 saat sonra otomatik silinecektir): RTO yedek silme süresi değil hizmetin ayağa kalkma süresidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kurum ağına misafir olarak bağlanan kişisel telefonların kurumsal muhasebe sunucularına ulaşamaması için hangi ağ mimarisi uygulanmalıdır?",
                    SikA = "Tüm cihazları aynı düz alt ağda (flat network) toplamak",
                    SikB = "Misafir ağı için ayrı VLAN ve güvenlik duvarı politikaları ile tam ağ segmentasyonu uygulamak",
                    SikC = "Muhasebe sunucusuna Wi-Fi parolası yazmak",
                    SikD = "Misafir telefonlarının ekranını kilitlemek",
                    Secenekler = new[] { "A) Tüm cihazları aynı düz alt ağda (flat network) toplamak", "B) Misafir ağı için ayrı VLAN ve güvenlik duvarı politikaları ile tam ağ segmentasyonu uygulamak", "C) Muhasebe sunucusuna Wi-Fi parolası yazmak", "D) Misafir telefonlarının ekranını kilitlemek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm cihazları aynı düz alt ağda (flat network) toplamak): Düz ağ yapısı misafir cihazların iç sunuculara erişimini ve yanal hareketi kolaylaştırır.", "Yanlış Seçenek Açıklaması (Muhasebe sunucusuna Wi-Fi parolası yazmak): Bu işlem ağ izolasyonu sağlamaz.", "Yanlış Seçenek Açıklaması (Misafir telefonlarının ekranını kilitlemek): Kurum ağı misafir cihazların ekran kilidine güvenerek iç sunucuları koruyamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kriptografide AES-GCM gibi kimlik doğrulamalı şifreleme (AEAD) kullanıldığında şifreli metnin aktarım sırasında tek bir biti bile değiştirilirse alıcı tarafında ne olur?",
                    SikA = "Mesaj sessizce yanlış karakterlerle ekrana yazdırılır",
                    SikB = "Şifreleme anahtarı otomatik silinir",
                    SikC = "Doğrulama etiketi (authentication tag) uyuşmadığı için şifre çözme işlemi hata verir ve bozulmuş/değiştirilmiş veri reddedilir",
                    SikD = "Dosya otomatik sıkıştırılır",
                    Secenekler = new[] { "A) Mesaj sessizce yanlış karakterlerle ekrana yazdırılır", "B) Şifreleme anahtarı otomatik silinir", "C) Doğrulama etiketi (authentication tag) uyuşmadığı için şifre çözme işlemi hata verir ve bozulmuş/değiştirilmiş veri reddedilir", "D) Dosya otomatik sıkıştırılır" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Mesaj sessizce yanlış karakterlerle ekrana yazdırılır): AEAD bütünlük doğrulaması başarısız olduğunda düz metni çıktı olarak vermez.", "Yanlış Seçenek Açıklaması (Şifreleme anahtarı otomatik silinir): Anahtar silinmez, yalnızca ilgili şifreli paket geçersiz sayılır.", "Yanlış Seçenek Açıklaması (Dosya otomatik sıkıştırılır): AEAD sıkıştırma değil gizlilik ve bütünlük doğrulaması yapar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kişisel verilerin (e-posta, T.C. kimlik no, telefon vb.) işlendiği bir eğitim platformunda hem gizlilik hem de mevzuat (KVKK/GDPR) uyumu için aşağıdakilerden hangisi doğrudur?",
                    SikA = "Hiç kullanılmayacak tüm kişisel verileri fazladan toplayıp düz metin loglara yazmak",
                    SikB = "Verileri sınırsız süreyle herkese açık klasörde saklamak",
                    SikC = "Kullanıcılara verilerinin ne amaçla işlendiğini hiç bildirmemek",
                    SikD = "Yalnızca gerekli asgari veriyi toplamak, erişimi en az yetkiyle sınırlamak, şifreleme/maskeleme uygulamak ve saklama süresi dolunca silmek veya anonimleştirmek",
                    Secenekler = new[] { "A) Hiç kullanılmayacak tüm kişisel verileri fazladan toplayıp düz metin loglara yazmak", "B) Verileri sınırsız süreyle herkese açık klasörde saklamak", "C) Kullanıcılara verilerinin ne amaçla işlendiğini hiç bildirmemek", "D) Yalnızca gerekli asgari veriyi toplamak, erişimi en az yetkiyle sınırlamak, şifreleme/maskeleme uygulamak ve saklama süresi dolunca silmek veya anonimleştirmek" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hiç kullanılmayacak tüm kişisel verileri fazladan toplayıp düz metin loglara yazmak): Gereksiz veri toplamak ve loglara yazmak veri minimizasyonu ve gizlilik ilkelerini ihlal eder.", "Yanlış Seçenek Açıklaması (Verileri sınırsız süreyle herkese açık klasörde saklamak): Yetkisiz erişime açık saklama ağır bir veri ihlalidir.", "Yanlış Seçenek Açıklaması (Kullanıcılara verilerinin ne amaçla işlendiğini hiç bildirmemek): Aydınlatma yükümlülüğü kişisel veri koruma mevzuatının temel şartıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir yazılım geliştiricisinin yazdığı Windows uygulamasının dağıtım paketi (`Setup.exe`) dijital kod imzalama sertifikasıyla imzalandığında son kullanıcı tarafında hangi iki fayda sağlanır?",
                    SikA = "Kurulum paketinin yayıncı kimliği ve indirme sonrası değiştirilmediği doğrulanır; Windows SmartScreen güven uyarısı riski azalır",
                    SikB = "Kurulum boyutu %90 küçülür ve internet bağlantısı olmadan web siteleri açılır",
                    SikC = "Uygulamanın tüm mantıksal hataları otomatik düzelir",
                    SikD = "Veritabanı tabloları otomatik şifrelenir",
                    Secenekler = new[] { "A) Kurulum paketinin yayıncı kimliği ve indirme sonrası değiştirilmediği doğrulanır; Windows SmartScreen güven uyarısı riski azalır", "B) Kurulum boyutu %90 küçülür ve internet bağlantısı olmadan web siteleri açılır", "C) Uygulamanın tüm mantıksal hataları otomatik düzelir", "D) Veritabanı tabloları otomatik şifrelenir" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kurulum boyutu %90 küçülür ve internet bağlantısı olmadan web siteleri açılır): Dijital imza dosya sıkıştırması yapmaz.", "Yanlış Seçenek Açıklaması (Uygulamanın tüm mantıksal hataları otomatik düzelir): Kod imzalama kaynak kod hatalarını düzeltmez, bütünlük ve kimlik doğrular.", "Yanlış Seçenek Açıklaması (Veritabanı tabloları otomatik şifrelenir): Kurulum dosyası imzası veritabanı içi şifrelemeyi değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir API anahtarı yanlışlıkla herkese açık bir GitHub deposuna commit edilip pushlandığında yalnızca yeni bir commit ile o satırı silmek neden yeterli değildir?",
                    SikA = "GitHub yeni commit'leri kabul etmediği için",
                    SikB = "Anahtar eski commit geçmişinde kalmaya devam eder ve botlar saniyeler içinde tarayıp kopyalamış olabilir; bu yüzden anahtar derhal iptal edilip yenisiyle değiştirilmelidir",
                    SikC = "Satır silindiğinde derleyici hata verdiği için",
                    SikD = "API anahtarları yalnızca bir kez kullanıldığı için",
                    Secenekler = new[] { "A) GitHub yeni commit'leri kabul etmediği için", "B) Anahtar eski commit geçmişinde kalmaya devam eder ve botlar saniyeler içinde tarayıp kopyalamış olabilir; bu yüzden anahtar derhal iptal edilip yenisiyle değiştirilmelidir", "C) Satır silindiğinde derleyici hata verdiği için", "D) API anahtarları yalnızca bir kez kullanıldığı için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (GitHub yeni commit'leri kabul etmediği için): Yeni commit atılabilir ancak geçmiş commit'lerdeki sızıntıyı tek başına ortadan kaldırmaz.", "Yanlış Seçenek Açıklaması (Satır silindiğinde derleyici hata verdiği için): Asıl risk derleme değil sızmış kimlik bilgisinin hâlâ aktif ve erişilebilir olmasıdır.", "Yanlış Seçenek Açıklaması (API anahtarları yalnızca bir kez kullanıldığı için): API anahtarları iptal edilene kadar süresiz geçerli kalabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "İki taraf arasında paylaşılan bir gizli anahtarla mesajın hem bütünlüğünü hem de gerçekten anahtara sahip tarafça üretildiğini doğrulamak için hangisi kullanılmalıdır?",
                    SikA = "Düz CRC32",
                    SikB = "Base64",
                    SikC = "HMAC-SHA256",
                    SikD = "URL Encoding",
                    Secenekler = new[] { "A) Düz CRC32", "B) Base64", "C) HMAC-SHA256", "D) URL Encoding" },
                    DogruHarf = "C",
                    DogruIndeks = 2,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Düz CRC32): CRC32 kriptografik değildir ve rastgele iletim hatalarını yakalar, saldırgan manipülasyonuna karşı koruma sağlamaz.", "Yanlış Seçenek Açıklaması (Base64): Base64 gizli anahtar kullanmaz ve bütünlük doğrulaması yapmaz.", "Yanlış Seçenek Açıklaması (URL Encoding): URL Encoding özel karakterleri adres çubuğuna uygun hale getirir, güvenlik doğrulaması değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Modern bir web uygulamasında güvenli şifre sıfırlama (Forgot Password) akışı nasıl tasarlanmalıdır?",
                    SikA = "Kullanıcının eski parolasını düz metin olarak e-postayla göndermek",
                    SikB = "Herkes için `123456` geçici şifresi atamak",
                    SikC = "Yalnızca kullanıcının doğum yılını sorup anında şifre değiştirmek",
                    SikD = "Kriptografik olarak rastgele, tek kullanımlık ve kısa süreli bir sıfırlama token'ı üretip özetini saklamak, doğrulama sonrası eski oturumları sonlandırmak",
                    Secenekler = new[] { "A) Kullanıcının eski parolasını düz metin olarak e-postayla göndermek", "B) Herkes için `123456` geçici şifresi atamak", "C) Yalnızca kullanıcının doğum yılını sorup anında şifre değiştirmek", "D) Kriptografik olarak rastgele, tek kullanımlık ve kısa süreli bir sıfırlama token'ı üretip özetini saklamak, doğrulama sonrası eski oturumları sonlandırmak" },
                    DogruHarf = "D",
                    DogruIndeks = 3,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanıcının eski parolasını düz metin olarak e-postayla göndermek): Sistem parolayı düz metin bilememelidir; bu durum parolaların güvenli özetlenmediğini gösterir.", "Yanlış Seçenek Açıklaması (Herkes için `123456` geçici şifresi atamak): Tahmin edilebilir sabit geçici şifreler hesap ele geçirilmesine yol açar.", "Yanlış Seçenek Açıklaması (Yalnızca kullanıcının doğum yılını sorup anında şifre değiştirmek): Doğum yılı sosyal medyadan kolayca bulunabilen çok zayıf bir bilgidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Uygulama güvenliğinde \"Derinlemesine Savunma\" ilkesini bir PostgreSQL + WinForms masaüstü projesine uygularken aşağıdaki katmanların hangilerinin birlikte bulunması en doğrudur?",
                    SikA = "Girdi doğrulama (`SoruDogrulayici`), parametreli SQL sorguları (`NpgsqlParameter`), BCrypt parola özetleme, en az yetkili veritabanı erişimi ve yerel dosya yolu güvenliği",
                    SikB = "Yalnızca uzun bir uygulama başlığı kullanmak",
                    SikC = "Yalnızca arayüzde koyu tema kullanmak",
                    SikD = "Tüm verileri tek bir şifresiz metin dosyasında tutmak",
                    Secenekler = new[] { "A) Girdi doğrulama (`SoruDogrulayici`), parametreli SQL sorguları (`NpgsqlParameter`), BCrypt parola özetleme, en az yetkili veritabanı erişimi ve yerel dosya yolu güvenliği", "B) Yalnızca uzun bir uygulama başlığı kullanmak", "C) Yalnızca arayüzde koyu tema kullanmak", "D) Tüm verileri tek bir şifresiz metin dosyasında tutmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca uzun bir uygulama başlığı kullanmak): Pencere başlığının güvenlik katmanıyla ilgisi yoktur.", "Yanlış Seçenek Açıklaması (Yalnızca arayüzde koyu tema kullanmak): Tema seçimi kullanıcı konforu içindir, siber güvenlik kontrolü değildir.", "Yanlış Seçenek Açıklaması (Tüm verileri tek bir şifresiz metin dosyasında tutmak): Düz metin depolama gizlilik ve bütünlük koruması sağlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "SiberGuvenlik",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir kurumda güvenlik farkındalığı, teknik kontroller ve olay müdahale planı bir arada ele alındığında aşağıdakilerden hangisi en doğru siber güvenlik gerçeğini özetler?",
                    SikA = "Tek bir antivirüs programı kurmak %100 mutlak güvenlik sağlar",
                    SikB = "Siber güvenlik tek seferlik bir ürün değil; insan, süreç ve teknolojinin sürekli izleme, güncelleme ve katmanlı savunma ile yönetildiği kesintisiz bir süreçtir",
                    SikC = "Küçük kurumlar asla siber saldırı hedefi olmaz",
                    SikD = "Yedekleme yapılıyorsa parola güvenliğine gerek kalmaz",
                    Secenekler = new[] { "A) Tek bir antivirüs programı kurmak %100 mutlak güvenlik sağlar", "B) Siber güvenlik tek seferlik bir ürün değil; insan, süreç ve teknolojinin sürekli izleme, güncelleme ve katmanlı savunma ile yönetildiği kesintisiz bir süreçtir", "C) Küçük kurumlar asla siber saldırı hedefi olmaz", "D) Yedekleme yapılıyorsa parola güvenliğine gerek kalmaz" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tek bir antivirüs programı kurmak %100 mutlak güvenlik sağlar): Hiçbir tekil araç tüm tehditleri engelleyemez; çok katmanlı savunma şarttır.", "Yanlış Seçenek Açıklaması (Küçük kurumlar asla siber saldırı hedefi olmaz): Otomatik tarama ve fidye yazılımları kurum büyüklüğü ayırt etmeden zayıf sistemleri hedef alır.", "Yanlış Seçenek Açıklaması (Yedekleme yapılıyorsa parola güvenliğine gerek kalmaz): Yedekleme veri kurtarmayı sağlar ama yetkisiz veri sızıntısını (gizlilik ihlalini) önlemez." }
                }
            };
        }
    }
}
