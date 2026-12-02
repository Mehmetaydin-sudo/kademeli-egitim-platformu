# Güvenlik ve Kod İmzalama Politikası (Security & Code Signing Policy)

## 🔒 Güvenlik Bildirimi
Kademeli Eğitim Platformu ile ilgili bir güvenlik açığı tespit ederseniz, lütfen herkese açık Issue açmak yerine doğrudan GitHub **Security Advisories** üzerinden veya proje lideri **@Mehmetaydin-sudo** ile iletişime geçerek sorumlu bildirimde bulunun.

## 🔏 Kod İmzalama Politikası (Code Signing Policy)
Bu proje açık kaynak (MIT) lisanslıdır ve resmi yayın (Release) kurulum paketlerinin bütünlüğünü doğrulamak için aşağıdaki kuralları uygular:

* **Açık Kaynak Kod İmzalama:** Ücretsiz kod imzalama başvurusu onaylandığında imzalama hizmeti [SignPath.io](https://signpath.io/) tarafından, dijital sertifika ise [SignPath Foundation](https://signpath.org/) tarafından sağlanır. *(Alternatif olarak Microsoft Azure Trusted Signing desteklenir.)*
* **Onay ve Ekip Rolleri:**
  * **Committers & Reviewers:** Proje geliştirme ekibi (`@Mehmetaydin-sudo` ve yetkili ekip üyeleri).
  * **Approver:** Yalnızca korumalı `main` dalından, CI (`Derle ve Test Et`) kontrollerinden geçmiş sürüm etiketleri (`v*.*.*`) proje lideri **@Mehmetaydin-sudo** onayıyla imzalanır.
* **Doğrulama:** Her resmi sürüm, kurulum paketleriyle birlikte `SHA256SUMS.txt` doğrulama özetlerini içerir.

## 🛡️ Gizlilik Politikası (Privacy Policy)
* Kademeli Eğitim Platformu **%100 çevrimdışı** çalışan yerel bir masaüstü uygulamasıdır.
* Kullanıcı verileri, soru havuzu ve sınav ilerlemeleri yalnızca kullanıcının kendi bilgisayarındaki yerel PostgreSQL 18 veritabanında saklanır.
* Uygulama hiçbir harici sunucuya telemetri, analiz, parola veya kişisel veri göndermez.
