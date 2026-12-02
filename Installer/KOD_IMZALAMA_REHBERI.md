# Windows 11 Akıllı Uygulama Denetimi (Smart App Control) ve Kod İmzalama Rehberi

Windows 11 **Akıllı Uygulama Denetimi (Smart App Control)**, Microsoft tarafından güvenilen bir sertifika otoritesi (**Authenticode Code Signing**) ile dijital olarak imzalanmamış `.exe` ve `.dll` dosyalarını otomatik olarak engeller. Bu durum kod hatasından değil, dosyanın henüz resmi kod imzalama sertifikasına sahip olmamasından kaynaklanır.

Bu projede hem **ücretsiz açık kaynak imzalama (SignPath Foundation)** hem de **Microsoft Azure Trusted Signing** için hazır CI/CD altyapısı (`.github/workflows/release-installer.yml`) ve yerel imzalama kancaları (`Installer/publish.ps1`, `Installer/setup.iss`) entegre edilmiştir.

---

## Seçenek 1: SignPath Foundation ile ÜCRETSİZ Kod İmzalama (Önerilen)

Bu proje **MIT lisanslı** ve GitHub'da herkese açık olduğu için [SignPath Foundation](https://signpath.org/) açık kaynak projelere **ücretsiz** ve Microsoft güven zincirinde geçerli kod imzalama sertifikası sağlamaktadır.

### 1. Adım — Başvuru Yapın
1. https://signpath.org/ adresinden **Apply for free code signing** formunu doldurun.
2. Başvuruda şu hazır bilgileri kullanabilirsiniz:
   * **Project Name:** `Kademeli Eğitim Platformu`
   * **Repository URL:** `https://github.com/Mehmetaydin-sudo/kademeli-egitim-platformu`
   * **License:** `MIT`
   * **Signing Policy & Privacy Policy URL:** `https://github.com/Mehmetaydin-sudo/kademeli-egitim-platformu/blob/main/SECURITY.md`
   * **Project Summary:** `Open-source 100% offline Windows desktop education & staged exam platform (.NET 8 WinForms + portable PostgreSQL 18) supporting .docx, .pdf, .xlsx, and .csv question banks with pedagogical explanations.`
   * **Build System:** `GitHub Actions (.github/workflows/release-installer.yml)`

### 2. Adım — Onay Sonrası GitHub Ayarları
SignPath onaylandıktan sonra GitHub deponuzda **Settings → Secrets and variables → Actions** altına şu değerleri ekleyin:

* **Secrets (Gizli Anahtar):**
  * `SIGNPATH_API_TOKEN` — SignPath CI kullanıcısı API anahtarı
* **Variables (Değişkenler):**
  * `SIGNPATH_ORGANIZATION_ID` — SignPath organizasyon kimliği (GUID)
  * `SIGNPATH_PROJECT_SLUG` — SignPath proje slug'ı (ör. `kademeli-egitim-platformu`)
  * `SIGNPATH_SIGNING_POLICY_SLUG` — İmzalama politikası slug'ı (ör. `release-signing`)
  * `SIGNPATH_ARTIFACT_CONFIG_SLUG` — *(Opsiyonel, varsayılan: `default`)*

Bu değerler eklendiğinde `v1.0.1` gibi yeni bir sürüm etiketi (tag) gönderdiğinizde `.github/workflows/release-installer.yml` otomatik çalışır, `Setup.exe` dosyasını derler, SignPath ile imzalar ve `SHA256SUMS.txt` ile birlikte yayınlar.

---

## Seçenek 2: Microsoft Azure Trusted Signing (En Hızlı Resmi Çözüm)

Bekleme süresi olmadan doğrudan Microsoft'un bulut imzalama servisiyle (aylık ~$9.99, USB token gerekmez) imzalamak için:

1. Azure Portal'da bir **Trusted Signing Account** ve **Certificate Profile** oluşturun.
2. GitHub **Settings → Secrets and variables → Actions → Secrets** altına şu 6 gizli anahtarı ekleyin:
   * `AZURE_TENANT_ID`
   * `AZURE_CLIENT_ID`
   * `AZURE_CLIENT_SECRET`
   * `AZURE_SIGNING_ENDPOINT` (ör. `https://eus.codesigning.azure.net/`)
   * `AZURE_SIGNING_ACCOUNT`
   * `AZURE_SIGNING_CERT_PROFILE`
3. **Actions → Kurulum Paketi ve Kod İmzalama (Release Installer) → Run workflow** çalıştırın. İş akışı hem `KademeliEgitimPlatformu.exe` / `.dll` dosyalarını hem de `KademeliEgitimPlatformu_Setup_vX.Y.Z.exe` dosyasını otomatik imzalayacaktır.

---

## Seçenek 3: Yerel PFX Sertifikasıyla Komut Satırından İmzalama

Geçerli bir `.pfx` kod imzalama sertifikanız varsa yerel olarak doğrudan imzalayabilirsiniz:

```powershell
# 1) Uygulamayı derle ve exe/dll dosyalarını imzala
.\Installer\publish.ps1 -Version 1.0.1 -CertificatePath .\sertifika.pfx -CertificatePassword $env:CERT_PASS

# 2) Inno Setup ile kurucuyu ve kaldırıcıyı imzalayarak paketle
ISCC.exe /DMyAppVersion=1.0.1 /DSignToolName=signtool "/Ssigntool=signtool.exe sign /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 /f sertifika.pfx /p $env:CERT_PASS `$f" Installer\setup.iss
```

---

## Ek Destek: Microsoft Defender Geliştirici Dosya Bildirimi

Klasik Windows SmartScreen itibarını hızlandırmak için ürettiğiniz `Setup.exe` dosyasını Microsoft'a temiz geliştirici yazılımı olarak bildirebilirsiniz:

1. https://www.microsoft.com/en-us/wdsi/filesubmission adresini açın.
2. **Software developer** seçeneğiyle giriş yapıp `KademeliEgitimPlatformu_Setup_vX.Y.Z.exe` dosyasını yükleyin.
3. Ürün olarak **Microsoft Defender SmartScreen** seçin ve *"Incorrectly detected as PUA / Unknown publisher"* notuyla gönderin.

### Referans: Mevcut `v1.0.0` Dosya Özetleri (SHA-256)
| Dosya | Boyut (Bayt) | SHA-256 |
| --- | ---: | --- |
| `KademeliEgitimPlatformu_Setup_v1.0.0.exe` | 99.888.275 | `EAF1CD460F1C762D42848AD0EE5B8ED2E1B6A3A3116015B0E163BDE1ACF07ED5` |
| `KademeliEgitimPlatformu.exe` | 267.264 | `67EDDD51E46E1148AB798FC4C500B2D2963EEF16F88495E2DC2AEF35C94C9DD2` |
| `KademeliEgitimPlatformu.dll` | 2.207.744 | `2268ED91652344C9ACED9570744E34B6BCBDB5CF0921C48BF15FFF712A1C1870` |
