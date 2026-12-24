using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using KademeliEgitimPlatformu.Models;
using KademeliEgitimPlatformu.Services;

namespace KademeliEgitimPlatformu
{
    public partial class Form1
    {
        private ListView? _lstAraSinavlar;

        private sealed record AraSinavSecenegi(
            string Ad,
            string TurEtiketi,
            int Baraj,
            int SoruSayisi,
            string DurumMetni,
            bool GecildiMi,
            Action BaslatAksiyonu);

        // ==================== 1. SADELEŞTİRİLMİŞ ANA SAYFA ====================
        private void AnaMenuyuCiz()
        {
            TemaPaleti tema = AktifTema;
            Color ikincilYazi = TemaIkincilYaziRengi(tema);
            bool testModu = UygulamaModuServisi.TestSurumuAktif;

            _pnlAnaMenu.SuspendLayout();
            PanelTemizle(_pnlAnaMenu);
            _pnlAnaMenu.Dock = DockStyle.Fill;
            _pnlAnaMenu.Padding = new Padding(32, 22, 32, 22);
            _pnlAnaMenu.BackColor = tema.ArkaPlan;

            TableLayoutPanel anaIzgara = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));  // 1) Sade Üst Bar
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));  // 2) Modül Başlığı
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));   // 3) 3 Temiz Ders Kartı (Ara Sınav butonu yok)
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));   // 4) Sol: Zorluklar | Sağ: Seçilebilir Ara Sınav Listesi

            // ---------- 1) SADE ÜST BAR ----------
            Panel pnlUst = new() { Dock = DockStyle.Fill };

            int soruSayisi = GuvenliSoruSayisi(out bool veritabaniAktif);
            bool gomuluMod = VeritabaniBaglantisi.GomuluModAktifMi;

            Panel pnlBaslikGrubu = new() { Dock = DockStyle.Left, Width = 540 };
            Label lblBaslik = new()
            {
                Text = testModu ? "Kademeli Eğitim Platformu  •  TEST SÜRÜMÜ" : "Kademeli Eğitim Platformu",
                Font = FontOnbellegi.Al("Segoe UI", 17.5f, FontStyle.Bold),
                ForeColor = testModu ? Color.FromArgb(251, 191, 36) : tema.Yazi,
                Dock = DockStyle.Top,
                Height = 34,
                Tag = testModu ? "SabitRenk" : "TemaYazi"
            };
            Label lblOzet = new()
            {
                Text = $"{soruSayisi} soru   •   🔑 {_ipucuJetonu} jeton   •   {UygulamaModuServisi.ModEtiketi}",
                Font = FontOnbellegi.Al("Segoe UI", 9.5f),
                ForeColor = ikincilYazi,
                Dock = DockStyle.Top,
                Height = 22,
                Tag = "TemaIkincilYazi"
            };
            pnlBaslikGrubu.Controls.Add(lblOzet);
            pnlBaslikGrubu.Controls.Add(lblBaslik);

            FlowLayoutPanel flpUstAksiyonlar = new()
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Color.Transparent
            };

            if (testModu)
            {
                Button btnTestSifirla = UstKompaktButon("🔄 Testi Sıfırla", Color.FromArgb(146, 64, 14), Color.FromArgb(254, 243, 199));
                btnTestSifirla.Click += (_, _) => TestIlerlemesiniSifirla();
                flpUstAksiyonlar.Controls.Add(btnTestSifirla);
            }

            Button btnSoruYukle = UstKompaktButon("📥 Soru Yükle", Color.FromArgb(30, 41, 59), Color.FromArgb(125, 211, 252));
            btnSoruYukle.FlatAppearance.BorderColor = Color.FromArgb(56, 189, 248);
            btnSoruYukle.FlatAppearance.BorderSize = 1;
            btnSoruYukle.Click += UsbPaketYukle_Click;
            _ipucuBalonu.SetToolTip(btnSoruYukle, "Word (.docx), PDF (.pdf), Excel (.xlsx) veya .csv dosyalarından soru içe aktarır.");
            flpUstAksiyonlar.Controls.Add(btnSoruYukle);

            Button btnDiyagram = UstKompaktButon("🗄️ ER Diyagram", Color.FromArgb(30, 41, 59), Color.FromArgb(167, 243, 208));
            btnDiyagram.FlatAppearance.BorderColor = Color.FromArgb(16, 185, 129);
            btnDiyagram.FlatAppearance.BorderSize = 1;
            btnDiyagram.Click += (_, _) => VeritabaniDiyagraminiAc();
            _ipucuBalonu.SetToolTip(btnDiyagram, "PostgreSQL 18 ilişkisel veritabanı ER diyagramını ve canlı tablo ilişkilerini açar.");
            flpUstAksiyonlar.Controls.Add(btnDiyagram);

            Label lblDbDurum = new()
            {
                Text = veritabaniAktif
                    ? (gomuluMod ? "● PG 18 (Gömülü)" : "● PG 18 Aktif")
                    : "● PG Bağlantısı Yok",
                Font = FontOnbellegi.Al("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = veritabaniAktif ? Color.FromArgb(74, 222, 128) : Color.FromArgb(251, 146, 60),
                BackColor = veritabaniAktif ? Color.FromArgb(20, 65, 40) : Color.FromArgb(69, 26, 26),
                AutoSize = true,
                Padding = new Padding(10, 9, 10, 9),
                Margin = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = "SabitRenk"
            };
            lblDbDurum.Click += (_, _) => VeritabaniAyarlariniAc(yenidenYukle: true);
            _ipucuBalonu.SetToolTip(
                lblDbDurum,
                gomuluMod
                    ? "Taşınabilir (gömülü) PostgreSQL 18 otomatik modda çalışıyor. Ayrıntılar için tıklayın."
                    : "PostgreSQL 18 bağlantı ayarlarını açmak için tıklayın.");
            flpUstAksiyonlar.Controls.Add(lblDbDurum);

            pnlUst.Controls.Add(pnlBaslikGrubu);
            pnlUst.Controls.Add(flpUstAksiyonlar);

            // ---------- 2) DERS MODÜLLERİ BAŞLIĞI ----------
            Label lblModulBaslik = new()
            {
                Text = "Ders Modülleri",
                Font = FontOnbellegi.Al("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = ikincilYazi,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Tag = "TemaIkincilYazi"
            };

            // ---------- 3) 3 TEMİZ DERS KARTI (ARA SINAV BUTONSUZ) ----------
            TableLayoutPanel modullerIzgara = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 6, 0, 12)
            };
            modullerIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            modullerIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            modullerIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

            modullerIzgara.Controls.Add(ModulKartiOlustur(
                "</>  Görsel Programlama",
                "WinForms bileşenleri, olay yönetimi ve asenkron akış.",
                _gorselBasari,
                Color.FromArgb(20, 184, 166),
                DisiplinTuru.GorselProgramlama), 0, 0);

            modullerIzgara.Controls.Add(ModulKartiOlustur(
                "🗄️  Veri Tabanları",
                "PostgreSQL 18, ilişkisel ER diyagramı ve SQL sorguları.",
                _veriTabaniBasari,
                Color.FromArgb(245, 158, 11),
                DisiplinTuru.VeriTabanlari), 1, 0);

            modullerIzgara.Controls.Add(ModulKartiOlustur(
                "🛡️  Siber Güvenlik",
                "Güvenli kodlama, BCrypt özetleme ve saldırı analizi.",
                _siberBasari,
                Color.FromArgb(236, 72, 153),
                DisiplinTuru.SiberGuvenlik), 2, 0);

            // ---------- 4) ALT İKİ SÜTUN: ZORLUK SEVİYELERİ + SEÇİLEBİLİR ARA SINAV LİSTESİ ----------
            TableLayoutPanel altBolum = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            altBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            altBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));

            altBolum.Controls.Add(ZorlukPaneliOlustur(), 0, 0);
            altBolum.Controls.Add(AraSinavListesiPaneliOlustur(), 1, 0);

            anaIzgara.Controls.Add(pnlUst, 0, 0);
            anaIzgara.Controls.Add(lblModulBaslik, 0, 1);
            anaIzgara.Controls.Add(modullerIzgara, 0, 2);
            anaIzgara.Controls.Add(altBolum, 0, 3);

            _pnlAnaMenu.Controls.Add(anaIzgara);
            _pnlAnaMenu.ResumeLayout(true);
            _anaMenuKirli = false;

            // Kullanıcının yazı tipi/boyutu tercihini yeni oluşturulan kontrollere de uygula.
            Kisisellestirme.TemayiFormUzerineUygula(this, _pnlSidebar, _pnlIcerikAlani, _pnlKisisellestirme, _aktifTercih);
            SidebarAktifButonlariniGuncelle(_aktifEkranKodu);
        }

        private static Button UstKompaktButon(string metin, Color arkaPlan, Color yaziRengi)
        {
            var btn = new Button
            {
                Text = metin,
                Font = FontOnbellegi.Al("Segoe UI", 9f, FontStyle.Bold),
                BackColor = arkaPlan,
                ForeColor = yaziRengi,
                FlatStyle = FlatStyle.Flat,
                AutoSize = true,
                MinimumSize = new Size(105, 36),
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = "SabitRenk"
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Panel ModulKartiOlustur(string baslik, string kisaAciklama, int ilerlemeYuzdesi, Color vurguRengi, DisiplinTuru disiplin)
        {
            TemaPaleti tema = AktifTema;
            Color ikincilYazi = TemaIkincilYaziRengi(tema);

            Panel kart = CerceveliPanelOlustur(vurguRengi, tema.Kart, 1);
            kart.Tag = "TemaKart";
            kart.Margin = new Padding(0, 4, 12, 4);
            kart.Padding = new Padding(18, 14, 18, 14);

            TableLayoutPanel icIzgara = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent
            };
            icIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            icIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            icIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            icIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F));
            icIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            Label lblAd = new()
            {
                Text = baslik,
                Font = FontOnbellegi.Al("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = tema.Yazi,
                Dock = DockStyle.Fill,
                Tag = "TemaYazi"
            };

            Label lblAciklama = new()
            {
                Text = kisaAciklama,
                Font = FontOnbellegi.Al("Segoe UI", 9.5f),
                ForeColor = ikincilYazi,
                Dock = DockStyle.Fill,
                Tag = "TemaIkincilYazi"
            };

            Label lblGelisim = new()
            {
                Text = $"İlerleme: %{ilerlemeYuzdesi}",
                Font = FontOnbellegi.Al("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = vurguRengi,
                Dock = DockStyle.Fill,
                Tag = "SabitRenk"
            };

            Panel pnlOzelBar = new()
            {
                Dock = DockStyle.Top,
                Height = 8,
                BackColor = Color.FromArgb(11, 17, 32),
                Tag = "SabitRenk"
            };
            pnlOzelBar.Paint += (s, e) =>
            {
                int doluGenislik = (int)(pnlOzelBar.Width * (Math.Min(100, ilerlemeYuzdesi) / 100.0));
                using SolidBrush firca = new(vurguRengi);
                e.Graphics.FillRectangle(firca, 0, 0, doluGenislik, pnlOzelBar.Height);
            };

            Button btnBasla = new()
            {
                Text = ilerlemeYuzdesi > 20 ? "Derse Devam Et →" : "Derse Başla →",
                Font = FontOnbellegi.Al("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 0),
                Cursor = Cursors.Hand,
                Tag = "SabitRenk"
            };
            btnBasla.FlatAppearance.BorderColor = vurguRengi;
            btnBasla.FlatAppearance.BorderSize = 1;
            btnBasla.FlatAppearance.MouseOverBackColor = vurguRengi;
            btnBasla.Click += (s, e) => SinaviBaslat(disiplin, null, $"{KademeServisi.DisiplinGorunenAdi(disiplin)} — Kademeli Eğitim");

            icIzgara.Controls.Add(lblAd, 0, 0);
            icIzgara.Controls.Add(lblAciklama, 0, 1);
            icIzgara.Controls.Add(lblGelisim, 0, 2);
            icIzgara.Controls.Add(pnlOzelBar, 0, 3);
            icIzgara.Controls.Add(btnBasla, 0, 4);

            kart.Controls.Add(icIzgara);
            return kart;
        }

        private Panel ZorlukPaneliOlustur()
        {
            TemaPaleti tema = AktifTema;
            IlerlemeDurumu durum = MevcutIlerleme();
            bool ortaAcik = KademeServisi.OrtaModAcikMi(durum);
            bool zorAcik = KademeServisi.ZorModAcikMi(durum);
            int gecilenAraSinav = KademeServisi.GecilenAraSinavSayisi(durum);

            Panel kart = CerceveliPanelOlustur(Color.FromArgb(51, 65, 85), tema.Kart, 1);
            kart.Tag = "TemaKart";
            kart.Margin = new Padding(0, 4, 12, 0);
            kart.Padding = new Padding(18, 14, 18, 14);

            TableLayoutPanel izgara = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            izgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            Label lblBaslik = new()
            {
                Text = "🎯 Zorluk Seviyeleri",
                Font = FontOnbellegi.Al("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = tema.Yazi,
                Dock = DockStyle.Fill,
                Tag = "TemaYazi"
            };

            izgara.Controls.Add(lblBaslik, 0, 0);
            izgara.Controls.Add(ZorlukSatirKarti(
                "Kolay Seviye",
                "Temel kavramlar • Her zaman açık",
                "✓ Açık",
                Color.FromArgb(34, 197, 94),
                () => SinaviBaslat(null, ZorlukSeviyesi.Kolay, "Kolay Mod — Karma Değerlendirme")), 0, 1);

            izgara.Controls.Add(ZorlukSatirKarti(
                "Orta Seviye",
                ortaAcik ? "Kilidi açık • Orta seviye sınavı başlat" : $"Kilidi açmak için geçiş ara sınavı (%70) • {gecilenAraSinav}/3",
                ortaAcik ? "✓ Açık" : "🔒 Geçiş",
                Color.FromArgb(245, 158, 11),
                OrtaModuAc), 0, 2);

            izgara.Controls.Add(ZorlukSatirKarti(
                "Zor Seviye",
                zorAcik ? "İleri seviye sorular ve Kod Simülatörü açık" : "Kilidi açmak için Orta → Zor geçiş sınavı (%75)",
                zorAcik ? "✓ Açık" : "🔒 Geçiş",
                Color.FromArgb(139, 92, 246),
                () => ZorModuAc(simulatoruAc: false)), 0, 3);

            kart.Controls.Add(izgara);
            return kart;
        }

        private Panel ZorlukSatirKarti(string baslik, string altBilgi, string durumRozet, Color vurgu, Action tiklama)
        {
            TemaPaleti tema = AktifTema;
            Color ikincilYazi = TemaIkincilYaziRengi(tema);

            Panel satir = CerceveliPanelOlustur(vurgu, tema.ArkaPlan, 1);
            satir.Margin = new Padding(0, 5, 0, 5);
            satir.Padding = new Padding(14, 8, 12, 8);
            satir.Cursor = Cursors.Hand;

            Label lblRozet = new()
            {
                Text = durumRozet,
                Font = FontOnbellegi.Al("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = vurgu,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(8, 0, 2, 0),
                Cursor = Cursors.Hand,
                Tag = "SabitRenk"
            };

            Label lblAd = new()
            {
                Text = baslik,
                Font = FontOnbellegi.Al("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = tema.Yazi,
                Dock = DockStyle.Top,
                Height = 22,
                Cursor = Cursors.Hand,
                Tag = "TemaYazi"
            };

            Label lblAlt = new()
            {
                Text = altBilgi,
                Font = FontOnbellegi.Al("Segoe UI", 8.8f),
                ForeColor = ikincilYazi,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                Cursor = Cursors.Hand,
                Tag = "TemaIkincilYazi"
            };

            void Calistir(object? s, EventArgs e) => tiklama();
            satir.Click += Calistir;
            lblAd.Click += Calistir;
            lblAlt.Click += Calistir;
            lblRozet.Click += Calistir;

            satir.Controls.Add(lblAlt);
            satir.Controls.Add(lblAd);
            satir.Controls.Add(lblRozet);
            return satir;
        }

        /// <summary>
        /// Ders kartlarının altından ayrılan tüm Modül Ara Sınavları ve Seviye Geçiş Ara Sınavlarını
        /// tek bir düzenli, seçilebilir liste halinde sunar.
        /// </summary>
        private Panel AraSinavListesiPaneliOlustur()
        {
            TemaPaleti tema = AktifTema;
            Color ikincilYazi = TemaIkincilYaziRengi(tema);
            bool acikTema = KisisellestirmeServisi.ParlakMi(tema.ArkaPlan);

            IlerlemeDurumu durum = MevcutIlerleme();
            bool ortaAcik = KademeServisi.OrtaModAcikMi(durum);
            bool zorAcik = KademeServisi.ZorModAcikMi(durum);
            int araSoruLimiti = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.AraSinav);
            int gecisSoruLimiti = UygulamaModuServisi.SinavSoruLimiti(SinavTuru.KolayOrtaGecisSinavi);

            Panel kart = CerceveliPanelOlustur(Color.FromArgb(56, 189, 248), tema.Kart, 1);
            kart.Tag = "TemaKart";
            kart.Margin = new Padding(0, 4, 0, 0);
            kart.Padding = new Padding(18, 14, 18, 14);

            TableLayoutPanel izgara = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            izgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            Panel pnlBaslik = new() { Dock = DockStyle.Fill };
            Label lblBaslik = new()
            {
                Text = "📋 Ara Sınavlar Listesi",
                Font = FontOnbellegi.Al("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = tema.Yazi,
                Dock = DockStyle.Left,
                AutoSize = true,
                Tag = "TemaYazi"
            };
            Label lblIpucu = new()
            {
                Text = "Listeden bir ara sınav seçip başlatın (veya çift tıklayın)",
                Font = FontOnbellegi.Al("Segoe UI", 8.8f),
                ForeColor = ikincilYazi,
                Dock = DockStyle.Right,
                AutoSize = true,
                Padding = new Padding(0, 5, 0, 0),
                Tag = "TemaIkincilYazi"
            };
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblIpucu);

            var secenekler = new AraSinavSecenegi[]
            {
                new("Görsel Programlama — Modül Ara Sınavı", "Modül", KademeServisi.AraSinavBaraji, araSoruLimiti,
                    _gorselAraSinavGecti ? "✓ Geçildi" : "Bekliyor", _gorselAraSinavGecti,
                    () => AraSinaviBaslat(DisiplinTuru.GorselProgramlama)),

                new("Veri Tabanları — Modül Ara Sınavı", "Modül", KademeServisi.AraSinavBaraji, araSoruLimiti,
                    _veriTabaniAraSinavGecti ? "✓ Geçildi" : "Bekliyor", _veriTabaniAraSinavGecti,
                    () => AraSinaviBaslat(DisiplinTuru.VeriTabanlari)),

                new("Siber Güvenlik — Modül Ara Sınavı", "Modül", KademeServisi.AraSinavBaraji, araSoruLimiti,
                    _siberAraSinavGecti ? "✓ Geçildi" : "Bekliyor", _siberAraSinavGecti,
                    () => AraSinaviBaslat(DisiplinTuru.SiberGuvenlik)),

                new("Kolay → Orta Seviye Geçiş Ara Sınavı", "Seviye Geçiş", KademeServisi.AraSinavBaraji, gecisSoruLimiti,
                    ortaAcik ? "✓ Orta Açık" : "Bekliyor", ortaAcik,
                    () => SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi.Orta)),

                new("Orta → Zor Seviye Geçiş Ara Sınavı", "Seviye Geçiş", KademeServisi.OrtaModBaraji, gecisSoruLimiti,
                    zorAcik ? "✓ Zor Açık" : (ortaAcik ? "Hazır" : "Önce Orta"), zorAcik,
                    () => SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi.Zor))
            };

            _lstAraSinavlar = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                HideSelection = false,
                GridLines = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = acikTema ? tema.ArkaPlan : Color.FromArgb(15, 23, 42),
                ForeColor = tema.Yazi,
                Font = FontOnbellegi.Al("Segoe UI", 9.8f),
                Margin = new Padding(0, 6, 0, 8),
                Tag = "SabitRenk"
            };

            _lstAraSinavlar.Columns.Add("Ara Sınav", 290);
            _lstAraSinavlar.Columns.Add("Tür", 95);
            _lstAraSinavlar.Columns.Add("Kapsam", 115);
            _lstAraSinavlar.Columns.Add("Durum", 100);

            foreach (AraSinavSecenegi secenek in secenekler)
            {
                var item = new ListViewItem(secenek.Ad)
                {
                    Tag = secenek,
                    ForeColor = secenek.GecildiMi
                        ? (acikTema ? Color.FromArgb(21, 128, 61) : Color.FromArgb(134, 239, 172))
                        : tema.Yazi
                };
                item.SubItems.Add(secenek.TurEtiketi);
                item.SubItems.Add($"%{secenek.Baraj} • {secenek.SoruSayisi} soru");
                item.SubItems.Add(secenek.DurumMetni);
                _lstAraSinavlar.Items.Add(item);
            }

            if (_lstAraSinavlar.Items.Count > 0)
                _lstAraSinavlar.Items[0].Selected = true;

            _lstAraSinavlar.Resize += (_, _) => AraSinavSutunlariniHizala();
            _lstAraSinavlar.DoubleClick += (_, _) => SeciliAraSinaviBaslat();

            Button btnAraSinavBaslat = new()
            {
                Text = "▶ Seçili Ara Sınavı Başlat",
                Font = FontOnbellegi.Al("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 0),
                Cursor = Cursors.Hand,
                Tag = "SabitRenk"
            };
            btnAraSinavBaslat.FlatAppearance.BorderSize = 0;
            btnAraSinavBaslat.Click += (_, _) => SeciliAraSinaviBaslat();

            izgara.Controls.Add(pnlBaslik, 0, 0);
            izgara.Controls.Add(_lstAraSinavlar, 0, 1);
            izgara.Controls.Add(btnAraSinavBaslat, 0, 2);

            kart.Controls.Add(izgara);
            return kart;
        }

        private void AraSinavSutunlariniHizala()
        {
            if (_lstAraSinavlar is null || _lstAraSinavlar.IsDisposed || _lstAraSinavlar.Columns.Count < 4)
                return;

            int toplam = Math.Max(420, _lstAraSinavlar.ClientSize.Width - 6);
            int turW = 92;
            int kapsamW = 112;
            int durumW = 96;
            int adW = Math.Max(160, toplam - turW - kapsamW - durumW);

            _lstAraSinavlar.Columns[0].Width = adW;
            _lstAraSinavlar.Columns[1].Width = turW;
            _lstAraSinavlar.Columns[2].Width = kapsamW;
            _lstAraSinavlar.Columns[3].Width = durumW;
        }

        private void SeciliAraSinaviBaslat()
        {
            if (_lstAraSinavlar is null || _lstAraSinavlar.SelectedItems.Count == 0)
            {
                MessageBox.Show(
                    "Lütfen listeden başlamak istediğiniz ara sınavı seçin.",
                    "Ara Sınav Seçimi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (_lstAraSinavlar.SelectedItems[0].Tag is AraSinavSecenegi secenek)
                secenek.BaslatAksiyonu();
        }

        /// <summary>
        /// Orta Mod henüz açık değilse katı blokaj yerine Kolay -> Orta
        /// "Seviye Geçiş Ara Sınavı"nı başlatmayı önerir.
        /// </summary>
        private void OrtaModuAc()
        {
            IlerlemeDurumu durum = MevcutIlerleme();
            if (!KademeServisi.OrtaModAcikMi(durum))
            {
                DialogResult secim = MessageBox.Show(
                    "Orta Mod kilidini açmak için 'Kolay -> Orta Seviye Geçiş Ara Sınavı'nı " +
                    $"(%{KademeServisi.AraSinavBaraji} başarı barajı) geçmeniz gerekir.\n\n" +
                    $"Tamamlanan Modül Ara Sınavları: {KademeServisi.GecilenAraSinavSayisi(durum)}/3\n" +
                    $"{KademeServisi.EksikAraSinavMetni(durum)}\n\n" +
                    "Şimdi 'Kolay -> Orta Seviye Geçiş Ara Sınavı'nı başlatmak ister misiniz?",
                    "Kolay -> Orta Seviye Geçiş Ara Sınavı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (secim == DialogResult.Yes)
                {
                    SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi.Orta);
                }
                return;
            }

            SinaviBaslat(null, ZorlukSeviyesi.Orta, "Orta Mod — Karma Değerlendirme");
        }

        /// <summary>
        /// Zor Mod henüz açık değilse katı blokaj yerine önce eksik olan
        /// Kolay -> Orta veya Orta -> Zor "Seviye Geçiş Ara Sınavı"nı başlatmayı önerir.
        /// </summary>
        private void ZorModuAc(bool simulatoruAc = false)
        {
            IlerlemeDurumu durum = MevcutIlerleme();
            if (!KademeServisi.ZorModAcikMi(durum))
            {
                if (!KademeServisi.OrtaModAcikMi(durum))
                {
                    DialogResult ilkSecim = MessageBox.Show(
                        "Zor Mod'a geçebilmek için önce Orta Mod kilidini açmanız gerekir.\n\n" +
                        $"{KademeServisi.EksikAraSinavMetni(durum)}\n\n" +
                        "Şimdi 'Kolay -> Orta Seviye Geçiş Ara Sınavı'nı başlatmak ister misiniz?",
                        "Kolay -> Orta Seviye Geçiş Ara Sınavı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (ilkSecim == DialogResult.Yes)
                    {
                        SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi.Orta);
                    }
                    return;
                }

                DialogResult ortaZorSecim = MessageBox.Show(
                    "Zor Mod (İleri Seviye Sınav & Kod Simülatörü) kilidini açmak için " +
                    $"'Orta -> Zor Seviye Geçiş Ara Sınavı'nı en az %{KademeServisi.OrtaModBaraji} " +
                    "başarıyla geçmeniz gerekir.\n\n" +
                    "Şimdi 'Orta -> Zor Seviye Geçiş Ara Sınavı'nı başlatmak ister misiniz?",
                    "Orta -> Zor Seviye Geçiş Ara Sınavı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ortaZorSecim == DialogResult.Yes)
                {
                    SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi.Zor);
                }
                return;
            }

            if (simulatoruAc)
                EkranDegistir("SIM");
            else
                SinaviBaslat(null, ZorlukSeviyesi.Zor, "Zor Mod — İleri Seviye Değerlendirme");
        }

        private int GuvenliSoruSayisi(out bool veritabaniAktif)
        {
            try
            {
                int adet = SoruDeposu.SoruSayisi();
                veritabaniAktif = true;
                return adet;
            }
            catch (Exception ex)
            {
                veritabaniAktif = false;
                if (!_veritabaniUyarisiGosterildi)
                {
                    _veritabaniUyarisiGosterildi = true;
                    MessageBox.Show(
                        VeritabaniBaglantisi.KullaniciDostuHataMesaji(ex),
                        "PostgreSQL Bağlantı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                return 0;
            }
        }

        private async void UsbPaketYukle_Click(object? sender, EventArgs e)
        {
            string belgelerim = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using OpenFileDialog ofd = new()
            {
                Title = "Soru Dosyası Seçin (.docx, .pdf, .xlsx veya .csv)",
                Filter = "Soru Belgeleri (*.docx;*.pdf;*.xlsx;*.csv)|*.docx;*.pdf;*.xlsx;*.csv|" +
                         "Word ve PDF Belgeleri (*.docx;*.pdf)|*.docx;*.pdf|" +
                         "Word Belgesi (*.docx)|*.docx|" +
                         "PDF Belgesi (*.pdf)|*.pdf|" +
                         "Excel Dosyası (*.xlsx)|*.xlsx|" +
                         "CSV Dosyası (*.csv)|*.csv",
                FilterIndex = 1,
                InitialDirectory = Directory.Exists(belgelerim) ? belgelerim : string.Empty
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            Button? kaynakButon = sender as Button;
            Cursor oncekiImlec = this.Cursor;

            try
            {
                if (kaynakButon is not null) kaynakButon.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                string secilenYol = ofd.FileName;
                string uzanti = Path.GetExtension(secilenYol).ToLowerInvariant();
                if (uzanti is ".docx" or ".pdf")
                {
                    BelgeDonusturmeSonucu onizlemeSonucu = await Task.Run(
                        () => BelgeSoruDonusturucu.DosyadanDonustur(secilenYol));

                    if (IsDisposed)
                        return;

                    this.Cursor = oncekiImlec;

                    using var onizleme = new BelgeOnizlemeFormu(
                        secilenYol,
                        DisiplinTuru.GorselProgramlama,
                        onizlemeSonucu);

                    if (onizleme.ShowDialog(this) != DialogResult.OK || onizleme.OnaylananSorular.Count == 0)
                        return;

                    this.Cursor = Cursors.WaitCursor;
                    int onayliAdet = onizleme.OnaylananSorular.Count;
                    var onayliListe = onizleme.OnaylananSorular;

                    (int eklenen, int toplamHavuz) = await Task.Run(() =>
                    {
                        int aktarilan = SoruDeposu.SorulariVeritabaninaAktar(onayliListe);
                        return (aktarilan, SoruDeposu.SoruSayisi());
                    });

                    if (IsDisposed)
                        return;

                    int mevcutOlduguIcinAtlanan = Math.Max(0, onayliAdet - eklenen);
                    string mukerrerBilgi = mevcutOlduguIcinAtlanan > 0
                        ? $"\nVeritabanında Zaten Bulunduğu İçin Atlanan: {mevcutOlduguIcinAtlanan}"
                        : "";

                    MessageBox.Show(
                        $"Onaylanan sorular PostgreSQL veri tabanına aktarıldı!\n\n" +
                        $"Yeni Eklenen Soru Sayısı: {eklenen}{mukerrerBilgi}\n" +
                        $"Toplam Soru Havuzu: {toplamHavuz}",
                        "Belgeden Soru İçe Aktarma Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    AnaMenuyuCiz();
                    return;
                }

                (int paketEklenen, int atlananAdet, int toplamSoru) = await Task.Run(() =>
                {
                    int aktarilan = SoruDeposu.DisaridanPaketYukle(secilenYol);
                    return (aktarilan, SoruDeposu.SonPaketAtlananSayisi, SoruDeposu.SoruSayisi());
                });

                if (IsDisposed)
                    return;

                string atlananBilgi = atlananAdet > 0
                    ? $"\nGeçersiz Olduğu İçin Atlanan: {atlananAdet}"
                    : "";

                MessageBox.Show(
                    $"Sorular PostgreSQL veri tabanına aktarıldı!\n\nYeni Eklenen Soru Sayısı: {paketEklenen}{atlananBilgi}\nToplam Soru Havuzu: {toplamSoru}",
                    "Soru İçe Aktarma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                AnaMenuyuCiz();
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "Seçilen paket dosyası bulunamadı. Dosya taşınmış veya silinmiş olabilir.",
                    "Dosya Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(
                    "Paket biçimi geçersiz. Dosya geçerli bir soru paketi değil.\n\n" + ex.Message,
                    "Paket Biçimi Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    "Paket dosyasına erişim izni yok. Dosyayı Belgelerim veya Masaüstü klasörüne kopyalayıp tekrar deneyin.\n\n" + ex.Message,
                    "Erişim Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Paket yüklenirken bir hata oluştu.\n\n" +
                    VeritabaniBaglantisi.KullaniciDostuHataMesaji(ex),
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    this.Cursor = oncekiImlec;
                    if (kaynakButon is not null && !kaynakButon.IsDisposed)
                        kaynakButon.Enabled = true;
                }
            }
        }
    }
}
