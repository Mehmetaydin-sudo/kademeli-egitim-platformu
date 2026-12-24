using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using KademeliEgitimPlatformu.Models;
using KademeliEgitimPlatformu.Services;

namespace KademeliEgitimPlatformu
{
    public partial class Form1
    {
        // ==================== 2. SINAV EKRANI ====================
        private void SinavEkraniniCiz()
        {
            TemaPaleti tema = AktifTema;
            Color ikincilYazi = TemaIkincilYaziRengi(tema);
            bool acikTema = KisisellestirmeServisi.ParlakMi(tema.ArkaPlan);

            _pnlSinavEkrani.SuspendLayout();
            PanelTemizle(_pnlSinavEkrani);
            _pnlSinavEkrani.Dock = DockStyle.Fill;
            _pnlSinavEkrani.Padding = new Padding(45, 25, 45, 25);
            _pnlSinavEkrani.BackColor = tema.ArkaPlan;

            _sinavIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6
            };
            _sinavIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            _sinavIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            _sinavIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            _sinavIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            _sinavIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
            _sinavIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));

            Panel pnlUst = new() { Dock = DockStyle.Fill };
            _lblDisiplinBaslik = new()
            {
                Text = "Görsel Programlama — Orta Mod",
                Font = FontOnbellegi.Al("Segoe UI", 17, FontStyle.Bold),
                ForeColor = tema.Yazi,
                Dock = DockStyle.Top,
                AutoSize = true,
                Tag = "TemaYazi"
            };

            _lblSoruSayaci = new()
            {
                Text = "Soru 1 / 3",
                Font = FontOnbellegi.Al("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = tema.Vurgu,
                Dock = DockStyle.Bottom,
                AutoSize = true,
                Tag = "TemaVurgu"
            };

            Button btnAnaMenuyeDon = new()
            {
                Text = "✕ Kapat",
                Font = FontOnbellegi.Al("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 40),
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand
            };
            btnAnaMenuyeDon.FlatAppearance.BorderSize = 0;
            btnAnaMenuyeDon.Click += (s, e) => EkranDegistir("ANA");

            _lblSureSayaci = new()
            {
                Text = "⏱️ 00:00   ",
                Font = FontOnbellegi.Al("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = ikincilYazi,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = true,
                Tag = "TemaIkincilYazi"
            };

            _lblJetonSayaci = new()
            {
                Text = $"🔑 İpucu Jetonu: {_ipucuJetonu}   ",
                Font = FontOnbellegi.Al("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = acikTema ? Color.FromArgb(180, 83, 9) : Color.FromArgb(250, 204, 21),
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = true
            };

            pnlUst.Controls.Add(_lblDisiplinBaslik);
            pnlUst.Controls.Add(_lblSoruSayaci);
            pnlUst.Controls.Add(_lblJetonSayaci);
            pnlUst.Controls.Add(_lblSureSayaci);
            pnlUst.Controls.Add(btnAnaMenuyeDon);

            _pnlSinavIlerlemeArka = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 6,
                BackColor = Color.FromArgb(51, 65, 85),
                Margin = new Padding(0, 4, 0, 0),
                Tag = "SabitRenk"
            };
            _pnlSinavIlerlemeDolu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 40,
                BackColor = tema.Vurgu,
                Tag = "SabitRenk"
            };
            _pnlSinavIlerlemeArka.Controls.Add(_pnlSinavIlerlemeDolu);
            _pnlSinavIlerlemeArka.Resize += (_, _) => SinavIlerlemeCubugunuGuncelle();
            pnlUst.Controls.Add(_pnlSinavIlerlemeArka);
            _ipucuBalonu.SetToolTip(btnAnaMenuyeDon, "Sınavı sonlandırıp ana menüye döner.");

            _lblSoruMetni = new()
            {
                Font = FontOnbellegi.Al("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = tema.Yazi,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Tag = "TemaYazi"
            };

            _pnlKodKapsayici = CerceveliPanelOlustur(Color.FromArgb(51, 65, 85), Color.FromArgb(9, 13, 22), 1);
            _pnlKodKapsayici.Margin = new Padding(0, 4, 0, 10);

            Panel pnlKodUstBar = new()
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(19, 27, 46),
                Padding = new Padding(12, 4, 0, 0)
            };
            Label lblKodDosyaAdi = new()
            {
                Text = "🔴 🟡 🟢    OrnekKodBlogu.cs — Salt Okunur İnceleme Modu",
                Font = FontOnbellegi.Al("Consolas", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true
            };
            pnlKodUstBar.Controls.Add(lblKodDosyaAdi);

            _lblKodSatirNo = new RichTextBox
            {
                Text = "1\n2\n3\n4\n5\n6\n7\n8",
                Font = FontOnbellegi.Al("Consolas", 12.5f),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.FromArgb(13, 18, 30),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = RichTextBoxScrollBars.None,
                Width = 46,
                Dock = DockStyle.Left,
                TabStop = false
            };

            _txtKodBlogu = new()
            {
                Font = FontOnbellegi.Al("Consolas", 12.5f),
                BackColor = Color.FromArgb(9, 13, 22),
                ForeColor = Color.FromArgb(125, 211, 252),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = RichTextBoxScrollBars.Both,
                Dock = DockStyle.Fill
            };
            _txtKodBlogu.VScroll += (s, e) => KodSatirlariniHizala();

            _pnlKodKapsayici.Controls.Add(_txtKodBlogu);
            _pnlKodKapsayici.Controls.Add(_lblKodSatirNo);
            _pnlKodKapsayici.Controls.Add(pnlKodUstBar);

            TableLayoutPanel siklarIzgara = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0, 4, 0, 8)
            };
            for (int i = 0; i < 4; i++)
            {
                siklarIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
                int secenekIndex = i;
                Button btn = new()
                {
                    Font = FontOnbellegi.Al("Segoe UI", 11.5f),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(18, 0, 0, 0),
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 4, 0, 4),
                    Cursor = Cursors.Hand,
                    Tag = "SabitRenk"
                };
                SinavSecenekVarsayilanStiliniUygula(btn);
                btn.Click += (s, e) => SecenekSecildi(secenekIndex);

                _secenekButonlari[i] = btn;
                _ipucuBalonu.SetToolTip(btn, $"Kısayol: {i + 1} tuşu");
                siklarIzgara.Controls.Add(btn, 0, i);
            }

            _pnlNedenYanlis = CerceveliPanelOlustur(Color.FromArgb(234, 88, 12), Color.FromArgb(43, 27, 23), 1);
            _pnlNedenYanlis.Padding = new Padding(18, 10, 18, 10);
            _pnlNedenYanlis.AutoScroll = true;
            _pnlNedenYanlis.Visible = false;

            _lblNedenYanlisAciklama = new()
            {
                Font = FontOnbellegi.Al("Segoe UI", 11f),
                ForeColor = Color.FromArgb(254, 215, 170),
                Dock = DockStyle.Fill
            };

            _lblNedenYanlisBaslik = new()
            {
                Text = "Neden Yanlış Açıklaması",
                Font = FontOnbellegi.Al("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(251, 146, 60),
                Dock = DockStyle.Top,
                Height = 28
            };

            _pnlNedenYanlis.Controls.Add(_lblNedenYanlisAciklama);
            _pnlNedenYanlis.Controls.Add(_lblNedenYanlisBaslik);

            Panel pnlAlt = new() { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };

            _btnIpucuKullan = new()
            {
                Text = "💡 İpucu Kullan (2 Yanlış Şıkkı Ele)",
                Font = FontOnbellegi.Al("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(250, 204, 21),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(300, 46),
                Dock = DockStyle.Left,
                Cursor = Cursors.Hand
            };
            _btnIpucuKullan.FlatAppearance.BorderColor = Color.FromArgb(250, 204, 21);
            _btnIpucuKullan.Click += IpucuKullan_Click;

            _btnSonrakiSoru = new()
            {
                Text = "Sonraki Soru →",
                Font = FontOnbellegi.Al("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(210, 46),
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand,
                Visible = false
            };
            _btnSonrakiSoru.FlatAppearance.BorderSize = 0;
            _btnSonrakiSoru.Click += SonrakiSoru_Click;

            pnlAlt.Controls.Add(_btnIpucuKullan);
            pnlAlt.Controls.Add(_btnSonrakiSoru);
            _ipucuBalonu.SetToolTip(_btnIpucuKullan, "Bu soruda 2 yanlış şıkkı eler (1 İpucu Jetonu harcar).");
            _ipucuBalonu.SetToolTip(_btnSonrakiSoru, "Sonraki soruya geçer (Kısayol: Enter).");

            _sinavIzgara.Controls.Add(pnlUst, 0, 0);
            _sinavIzgara.Controls.Add(_lblSoruMetni, 0, 1);
            _sinavIzgara.Controls.Add(_pnlKodKapsayici, 0, 2);
            _sinavIzgara.Controls.Add(siklarIzgara, 0, 3);
            _sinavIzgara.Controls.Add(_pnlNedenYanlis, 0, 4);
            _sinavIzgara.Controls.Add(pnlAlt, 0, 5);

            _pnlSinavEkrani.Controls.Add(_sinavIzgara);
            _pnlSinavEkrani.ResumeLayout(true);
            Kisisellestirme.TemayiFormUzerineUygula(this, _pnlSidebar, _pnlIcerikAlani, _pnlKisisellestirme, _aktifTercih);
            SidebarAktifButonlariniGuncelle(_aktifEkranKodu);
        }

        private void SinaviBaslat(DisiplinTuru? disiplin, ZorlukSeviyesi? zorluk, string baslik)
        {
            if (!SinavdanCikisOnayiAl())
                return;

            _aktifSinavTuru = SinavTuru.Normal;
            _aktifSinavDisiplini = disiplin;
            _aktifZorluk = zorluk;

            List<Soru> sorular;
            try
            {
                sorular = disiplin.HasValue
                    ? SoruDeposu.SorulariFiltrele(disiplin.Value, zorluk)
                    : SoruDeposu.TumSorulariGetir(zorluk);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sınav soruları PostgreSQL veritabanından yüklenemedi.\n\n" +
                    VeritabaniBaglantisi.KullaniciDostuHataMesaji(ex),
                    "Veritabanı Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!zorluk.HasValue)
            {
                IlerlemeDurumu mevcutDurum = MevcutIlerleme();
                sorular = KademeServisi.ErisilebilirSorulariFiltrele(sorular, mevcutDurum);
                baslik = $"{baslik} ({KademeServisi.ErisilebilirKademeEtiketi(mevcutDurum)})";
            }

            SinaviBaslatInternal(sorular, baslik, disiplin, zorluk);
        }

        /// <summary>
        /// Modül ara sınavını başlatır. Sorular "AraSinav" etiketli havuzdan gelir;
        /// geçme barajı %70'tir ve sonuç kalıcı olarak ilerlemeye yazılır.
        /// </summary>
        private void AraSinaviBaslat(DisiplinTuru disiplin)
        {
            if (!SinavdanCikisOnayiAl())
                return;

            List<Soru> sorular;
            try
            {
                sorular = SoruDeposu.AraSinavSorulariniGetir(disiplin);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ara sınav soruları PostgreSQL veritabanından yüklenemedi.\n\n" +
                    VeritabaniBaglantisi.KullaniciDostuHataMesaji(ex),
                    "Veritabanı Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (sorular.Count == 0)
            {
                MessageBox.Show(
                    "Bu modül için henüz ara sınav sorusu bulunamadı.\n\n" +
                    "Soru havuzunu Word (.docx), PDF (.pdf), Excel (.xlsx) veya .csv içe aktarımıyla genişletebilirsiniz.",
                    "Ara Sınav Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _aktifSinavTuru = SinavTuru.AraSinav;
            _aktifSinavDisiplini = disiplin;
            _aktifZorluk = null;

            SinaviBaslatInternal(sorular, $"{KademeServisi.DisiplinGorunenAdi(disiplin)} — Ara Sınav", disiplin, null);
        }

        /// <summary>
        /// Kolay -> Orta veya Orta -> Zor "Seviye Geçiş Ara Sınavı"nı başlatır.
        /// Sınav sonucu PostgreSQL 'seviye_gecis_sinavlari' tablosuna kaydedilir;
        /// baraj geçildiğinde ilgili üst zorluk seviyesinin kilidi kalıcı olarak açılır.
        /// </summary>
        private void SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi hedefZorluk)
        {
            if (!SinavdanCikisOnayiAl())
                return;

            // Orta -> Zor geçiş sınavı, Orta Mod kilidi açılmadan doğrudan seçilirse kademe bütünlüğünü koru.
            if (hedefZorluk == ZorlukSeviyesi.Zor && !KademeServisi.OrtaModAcikMi(MevcutIlerleme()))
            {
                DialogResult secim = MessageBox.Show(
                    "Orta → Zor Seviye Geçiş Ara Sınavı'na girebilmek için önce 'Kolay → Orta Seviye Geçiş Ara Sınavı'nı " +
                    $"(%{KademeServisi.AraSinavBaraji} baraj) veya 3 modül ara sınavını tamamlamanız gerekir.\n\n" +
                    "Şimdi 'Kolay → Orta Seviye Geçiş Ara Sınavı'nı başlatmak ister misiniz?",
                    "Önce Orta Seviye Kilidi Gerekli",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (secim == DialogResult.Yes)
                    SeviyeGecisAraSinaviniBaslat(ZorlukSeviyesi.Orta);
                return;
            }

            List<Soru> sorular;
            try
            {
                sorular = SoruDeposu.SeviyeGecisSorulariniGetir(hedefZorluk);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Seviye geçiş ara sınavı soruları PostgreSQL veritabanından yüklenemedi.\n\n" +
                    VeritabaniBaglantisi.KullaniciDostuHataMesaji(ex),
                    "Veritabanı Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (sorular.Count == 0)
            {
                MessageBox.Show(
                    "Seviye geçiş ara sınavı için soru bulunamadı.\n\n" +
                    "Soru havuzunu Word (.docx), PDF (.pdf), Excel (.xlsx) veya .csv içe aktarımıyla genişletebilirsiniz.",
                    "Ara Sınav Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _aktifSinavTuru = hedefZorluk == ZorlukSeviyesi.Orta
                ? SinavTuru.KolayOrtaGecisSinavi
                : SinavTuru.OrtaZorGecisSinavi;
            _aktifSinavDisiplini = null;
            _aktifZorluk = hedefZorluk;

            string baslik = hedefZorluk == ZorlukSeviyesi.Orta
                ? "Seviye Geçiş Ara Sınavı (Kolay -> Orta)"
                : "Seviye Geçiş Ara Sınavı (Orta -> Zor)";

            SinaviBaslatInternal(sorular, baslik, null, hedefZorluk);
        }

        private void SinaviBaslatInternal(
            List<Soru> sorular,
            string baslik,
            DisiplinTuru? disiplin,
            ZorlukSeviyesi? zorluk)
        {
            if (sorular.Count == 0)
            {
                MessageBox.Show(
                    "Bu seçimde henüz soru bulunamadı.\n\n" +
                    $"Disiplin: {(disiplin.HasValue ? KademeServisi.DisiplinGorunenAdi(disiplin.Value) : "Tümü")}\n" +
                    $"Zorluk: {(zorluk?.ToString() ?? "Tümü")}\n\n" +
                    "Soru havuzunu Word (.docx), PDF (.pdf), Excel (.xlsx) veya .csv içe aktarımıyla genişletebilirsiniz.",
                    "Soru Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _aktifHavuzBoyutu = sorular.Count;
            int oturumLimiti = UygulamaModuServisi.SinavSoruLimiti(_aktifSinavTuru);

            // Geniş soru havuzundan (600+ soru) aktif moda göre (Standart: 15/10, Test Sürümü: 6/5) dengeli alt küme seç.
            _aktifSorular = HazirSoruHavuzuServisi.OturumSorulariniSec(
                sorular,
                oturumLimiti,
                disiplinDengeli: !disiplin.HasValue);

            // Şıklar da karıştırılır; doğru cevap ve açıklamalar yeni sıraya taşınır.
            _gorunumler = _aktifSorular
                .Select(soru => SoruGorunumu.Olustur(soru, karistir: true))
                .ToList();

            _cevaplar = new List<bool>();
            _oturumYanlislari = new List<YanlisKaydi>();
            _mevcutSoruIndex = 0;
            _gecenSaniye = 0;

            // Ekran ilk kez gösteriliyorsa kontroller burada oluşturulur;
            // ardından başlık ve süre etiketleri güvenle güncellenebilir.
            EkranDegistir("SINAV");

            _lblDisiplinBaslik.Text = UygulamaModuServisi.TestSurumuAktif
                ? $"{baslik}  [TEST SÜRÜMÜ]"
                : baslik;
            _lblSureSayaci.Text = "⏱️ 00:00   ";
            _sinavDevamEdiyor = true;
            _sinavTimer.Start();
            SoruyuEkranaYukle();
        }

        private void SinavIlerlemeCubugunuGuncelle()
        {
            if (_pnlSinavIlerlemeArka.Width <= 0 || _aktifSorular.Count == 0)
                return;

            double oran = Math.Clamp((double)(_mevcutSoruIndex + 1) / _aktifSorular.Count, 0.0, 1.0);
            _pnlSinavIlerlemeDolu.BackColor = AktifTema.Vurgu;
            _pnlSinavIlerlemeDolu.Width = Math.Max(8, (int)(_pnlSinavIlerlemeArka.Width * oran));
        }

        // ==================== KOD GÖRÜNTÜLEYİCİ SATIR NUMARALARI ====================
        private const int EM_GETFIRSTVISIBLELINE = 0xCE;
        private const int EM_LINESCROLL = 0xB6;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Kod kutusu kaydırıldığında satır numarası sütununu aynı konuma getirir.
        /// İki kutu da aynı fontu kullandığı için satır yükseklikleri birebir eşleşir.
        /// </summary>
        private void KodSatirlariniHizala()
        {
            if (!_txtKodBlogu.IsHandleCreated || !_lblKodSatirNo.IsHandleCreated)
                return;

            int hedef = (int)SendMessage(_txtKodBlogu.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);
            int mevcut = (int)SendMessage(_lblKodSatirNo.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);

            if (hedef != mevcut)
                SendMessage(_lblKodSatirNo.Handle, EM_LINESCROLL, IntPtr.Zero, (IntPtr)(hedef - mevcut));
        }

        private void SoruyuEkranaYukle()
        {
            Soru soru = _aktifSorular[_mevcutSoruIndex];
            SoruGorunumu gorunum = _gorunumler[_mevcutSoruIndex];

            string havuzBilgi = _aktifHavuzBoyutu > _aktifSorular.Count
                ? $"  •  Havuz: {_aktifHavuzBoyutu}"
                : string.Empty;
            string etiketBilgi = !string.IsNullOrWhiteSpace(soru.Etiket)
                ? $" ({soru.Etiket})"
                : string.Empty;

            _lblSoruSayaci.Text =
                $"Soru {_mevcutSoruIndex + 1} / {_aktifSorular.Count}  •  Zorluk: {soru.Zorluk}{etiketBilgi}{havuzBilgi}  •  1-4 tuşlarıyla seç";
            SinavIlerlemeCubugunuGuncelle();
            _lblJetonSayaci.Text = $"🔑 İpucu Jetonu: {_ipucuJetonu}   ";
            _lblSoruMetni.Text = soru.Baslik;

            bool kodVar = !string.IsNullOrWhiteSpace(soru.KodBlogu);
            if (_sinavIzgara.RowStyles.Count > 4)
            {
                _sinavIzgara.SuspendLayout();
                _pnlKodKapsayici.Visible = kodVar;
                if (kodVar)
                {
                    _sinavIzgara.RowStyles[2] = new RowStyle(SizeType.Percent, 34F);
                    _sinavIzgara.RowStyles[3] = new RowStyle(SizeType.Percent, 44F);
                    _sinavIzgara.RowStyles[4] = new RowStyle(SizeType.Percent, 22F);
                }
                else
                {
                    // Kavram sorularında boş kod kutusunu gizleyip şıklar ve "Neden Yanlış?" alanını genişlet.
                    _sinavIzgara.RowStyles[2] = new RowStyle(SizeType.Absolute, 0F);
                    _sinavIzgara.RowStyles[3] = new RowStyle(SizeType.Percent, 64F);
                    _sinavIzgara.RowStyles[4] = new RowStyle(SizeType.Percent, 36F);
                }
                _sinavIzgara.ResumeLayout(true);
            }

            if (kodVar)
            {
                _txtKodBlogu.Text = soru.KodBlogu!;
                int satirSayisi = Math.Max(1, _txtKodBlogu.Text.Split('\n').Length);
                var satirlar = new string[satirSayisi];
                for (int s = 0; s < satirSayisi; s++) satirlar[s] = (s + 1).ToString();
                _lblKodSatirNo.Text = string.Join("\n", satirlar);

                // Yeni soruda her iki görünümü de başa sar ve satır numaralarını hizala.
                _txtKodBlogu.SelectionStart = 0;
                _txtKodBlogu.ScrollToCaret();
                _lblKodSatirNo.SelectionStart = 0;
                KodSatirlariniHizala();
            }

            string[] harfler = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
            {
                _secenekButonlari[i].Text = $"{harfler[i]})  {gorunum.Secenekler[i]}";
                SinavSecenekVarsayilanStiliniUygula(_secenekButonlari[i]);
                _secenekButonlari[i].Enabled = true;
            }

            _btnIpucuKullan.Enabled = true;
            _pnlNedenYanlis.Visible = false;
            _btnSonrakiSoru.Visible = false;
            _btnSonrakiSoru.Text = _mevcutSoruIndex == _aktifSorular.Count - 1
                ? "Sınavı Bitir ✓"
                : "Sonraki Soru →";
        }

        private void SecenekSecildi(int secilenIndex)
        {
            Soru soru = _aktifSorular[_mevcutSoruIndex];
            SoruGorunumu gorunum = _gorunumler[_mevcutSoruIndex];
            bool dogruMu = secilenIndex == gorunum.DogruSecenekIndex;

            // Disiplin bazlı değerlendirme için cevabı kaydet.
            if (_cevaplar.Count > _mevcutSoruIndex)
                _cevaplar[_mevcutSoruIndex] = dogruMu;
            else
                _cevaplar.Add(dogruMu);

            foreach (var btn in _secenekButonlari)
                btn.Enabled = false;
            _btnIpucuKullan.Enabled = false;

            _secenekButonlari[gorunum.DogruSecenekIndex].BackColor = Color.FromArgb(20, 83, 45);
            _secenekButonlari[gorunum.DogruSecenekIndex].ForeColor = Color.White;
            _secenekButonlari[gorunum.DogruSecenekIndex].FlatAppearance.BorderColor = Color.FromArgb(34, 197, 94);

            if (dogruMu)
            {
                _pnlNedenYanlis.BackColor = Color.FromArgb(20, 50, 35);
                _lblNedenYanlisBaslik.Text = "✓ Doğru Cevap!";
                _lblNedenYanlisBaslik.ForeColor = Color.FromArgb(74, 222, 128);
                _lblNedenYanlisAciklama.Text = "Tebrikler! Konunun temel mantığını doğru kavradınız. Sonraki soruya geçebilirsiniz.";
                _lblNedenYanlisAciklama.ForeColor = Color.FromArgb(187, 247, 208);
            }
            else
            {
                _secenekButonlari[secilenIndex].BackColor = Color.FromArgb(69, 26, 26);
                _secenekButonlari[secilenIndex].ForeColor = Color.White;
                _secenekButonlari[secilenIndex].FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);

                _pnlNedenYanlis.BackColor = Color.FromArgb(43, 27, 23);
                _lblNedenYanlisBaslik.Text = "✕ Neden Yanlış Açıklaması";
                _lblNedenYanlisBaslik.ForeColor = Color.FromArgb(251, 146, 60);
                _lblNedenYanlisAciklama.ForeColor = Color.FromArgb(254, 215, 170);

                string aciklama = HazirSoruHavuzuServisi.PedagojikGeriBildirimMetni(gorunum, secilenIndex);
                _lblNedenYanlisAciklama.Text = aciklama;

                // Hata karnesi için soru bazlı kayıt tut (PostgreSQL yanlis_cevaplar.soru_id FK ilişkisiyle).
                _oturumYanlislari.Add(new YanlisKaydi(
                    DateTime.Now,
                    soru.Disiplin,
                    soru.Zorluk,
                    soru.Baslik,
                    gorunum.Secenekler[secilenIndex],
                    gorunum.DogruCevap,
                    aciklama,
                    soru.Id > 0 ? soru.Id : null));
            }

            _pnlNedenYanlis.Visible = true;
            _btnSonrakiSoru.Visible = true;
        }

        private void SinavSecenekVarsayilanStiliniUygula(Button btn)
        {
            TemaPaleti tema = AktifTema;
            bool acikTema = KisisellestirmeServisi.ParlakMi(tema.ArkaPlan);

            btn.BackColor = acikTema ? tema.Kart : Color.FromArgb(24, 34, 52);
            btn.ForeColor = acikTema ? tema.Yazi : Color.White;
            btn.FlatAppearance.BorderColor = acikTema ? Color.FromArgb(180, 190, 205) : Color.FromArgb(51, 65, 85);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = acikTema
                ? Color.FromArgb(226, 232, 240)
                : Color.FromArgb(38, 52, 77);
        }

        private void IpucuKullan_Click(object? sender, EventArgs e)
        {
            if (_ipucuJetonu <= 0)
            {
                MessageBox.Show("İpucu jetonunuz kalmadı! Doğru cevaplar vererek yeni jeton kazanabilirsiniz.", "Jeton Bitti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_aktifSorular.Count == 0 || _mevcutSoruIndex < 0 || _mevcutSoruIndex >= _aktifSorular.Count)
                return;

            int dogruIndex = _gorunumler[_mevcutSoruIndex].DogruSecenekIndex;
            var elenebilirIndeksler = new List<int>(3);
            for (int i = 0; i < 4; i++)
            {
                if (i != dogruIndex && _secenekButonlari[i].Enabled)
                    elenebilirIndeksler.Add(i);
            }

            // Yanlış şıkları rastgele sırayla karıştırıp en fazla 2 tanesini ele (tahmin edilebilirliği kaldır).
            for (int i = elenebilirIndeksler.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (elenebilirIndeksler[i], elenebilirIndeksler[j]) = (elenebilirIndeksler[j], elenebilirIndeksler[i]);
            }

            int elenecekAdet = Math.Min(2, elenebilirIndeksler.Count);
            for (int k = 0; k < elenecekAdet; k++)
            {
                int idx = elenebilirIndeksler[k];
                _secenekButonlari[idx].Enabled = false;
                _secenekButonlari[idx].Text += "  [İpucu ile Elendi]";
            }

            _ipucuJetonu--;
            _lblJetonSayaci.Text = $"🔑 İpucu Jetonu: {_ipucuJetonu}   ";
            _btnIpucuKullan.Enabled = false;
            KaliciIlerlemeyiKaydet(); // Jeton harcandığında PostgreSQL'e kaydet
        }

        private void SonrakiSoru_Click(object? sender, EventArgs e)
        {
            _mevcutSoruIndex++;
            if (_mevcutSoruIndex < _aktifSorular.Count)
            {
                SoruyuEkranaYukle();
                return;
            }

            _sinavDevamEdiyor = false;
            _sinavTimer.Stop();

            int toplam = _aktifSorular.Count;
            int dogru = _cevaplar.Count(c => c);
            int basariYuzdesi = PuanlamaServisi.Yuzde(dogru, toplam);
            TimeSpan sure = TimeSpan.FromSeconds(Math.Max(0, _gecenSaniye));

            // Yanlış cevapları hata karnesi için kalıcı kaydet (rapor hatası sınavı engellemez).
            YanlislariKarneyeKaydet();

            // Profil, XP, günlük görev ve son aktiviteleri kaydet (toast bildirimi sonuç kutusu kapandıktan sonra gösterilir).
            void ProfilEtkinliginiTamamla()
            {
                string dersKodu = _aktifSinavDisiplini switch
                {
                    DisiplinTuru.GorselProgramlama => "GORSEL",
                    DisiplinTuru.VeriTabanlari => "SQL",
                    DisiplinTuru.SiberGuvenlik => "SIBER",
                    _ => "KARMA"
                };
                string sinavEtiket = _aktifSinavTuru switch
                {
                    SinavTuru.AraSinav => "Modül ara sınavı tamamlandı",
                    SinavTuru.KolayOrtaGecisSinavi => "Kolay → Orta geçiş sınavı tamamlandı",
                    SinavTuru.OrtaZorGecisSinavi => "Orta → Zor geçiş sınavı tamamlandı",
                    _ => "Değerlendirme sınavı tamamlandı"
                };
                int kazanilanXp = (dogru * 10) + (basariYuzdesi >= 70 ? 25 : 5);
                OyunEtkinligiKaydet(
                    string.Empty,
                    $"{sinavEtiket} (%{basariYuzdesi})",
                    kazanilanXp,
                    cozulenSoruSayisi: toplam,
                    dersKodu: dersKodu);
            }

            if (_aktifSinavTuru == SinavTuru.AraSinav)
            {
                bool araSinavGecti = KademeServisi.AraSinavGectiMi(dogru, toplam);
                if (araSinavGecti)
                    AraSinaviGectiOlarakIsaretle(_aktifSinavDisiplini);

                SeviyeGecisSinaviniVeritabaninaKaydet(
                    "ModulAraSinav",
                    _aktifSinavDisiplini,
                    ZorlukSeviyesi.Orta,
                    toplam,
                    dogru,
                    basariYuzdesi,
                    KademeServisi.AraSinavBaraji,
                    araSinavGecti);

                KaliciIlerlemeyiKaydet();

                IlerlemeDurumu durum = MevcutIlerleme();
                int gecilen = KademeServisi.GecilenAraSinavSayisi(durum);

                string sonucMesaji = araSinavGecti
                    ? $"🎉 Ara sınavı geçtiniz! ({gecilen}/3 tamamlandı)\n" +
                      (KademeServisi.OrtaModAcikMi(durum)
                          ? "Orta Mod kilidi kalıcı olarak açıldı."
                          : KademeServisi.EksikAraSinavMetni(durum))
                    : $"⚠️ Ara sınav barajı %{KademeServisi.AraSinavBaraji}. Tekrar deneyebilirsiniz.\n" +
                      KademeServisi.EksikAraSinavMetni(durum);

                MessageBox.Show(
                    $"Ara Sınav Tamamlandı!\n\n" +
                    $"Doğru Sayısı: {dogru} / {toplam}\n" +
                    $"Geçen Süre: {sure:mm\\:ss}\n" +
                    $"Başarı Yüzdesi: %{basariYuzdesi}\n\n{sonucMesaji}",
                    "Ara Sınav Sonucu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                EkranDegistir("ANA");
                ProfilEtkinliginiTamamla();
                return;
            }

            if (_aktifSinavTuru == SinavTuru.KolayOrtaGecisSinavi)
            {
                bool gecisBasarili = KademeServisi.AraSinavGectiMi(dogru, toplam);
                if (gecisBasarili)
                {
                    _gorselAraSinavGecti = true;
                    _veriTabaniAraSinavGecti = true;
                    _siberAraSinavGecti = true;
                    _ipucuJetonu++;
                }

                SeviyeGecisSinaviniVeritabaninaKaydet(
                    "KolaydanOrtaya",
                    null,
                    ZorlukSeviyesi.Orta,
                    toplam,
                    dogru,
                    basariYuzdesi,
                    KademeServisi.AraSinavBaraji,
                    gecisBasarili);

                KaliciIlerlemeyiKaydet();

                string mesaj = gecisBasarili
                    ? "🎉 TEBRİKLER! Kolay -> Orta Seviye Geçiş Ara Sınavı'nı başarıyla geçtiniz!\n" +
                      "Orta Mod kilidi kalıcı olarak açıldı ve +1 İpucu Jetonu kazandınız."
                    : $"⚠️ Seviye geçiş barajı %{KademeServisi.AraSinavBaraji}. Orta Mod kilidi açılmadı; " +
                      "yanlış açıklamalarını inceleyip tekrar deneyebilirsiniz.";

                MessageBox.Show(
                    $"Kolay -> Orta Seviye Geçiş Ara Sınavı Tamamlandı!\n\n" +
                    $"Doğru Sayısı: {dogru} / {toplam}\n" +
                    $"Geçen Süre: {sure:mm\\:ss}\n" +
                    $"Başarı Yüzdesi: %{basariYuzdesi}\n\n{mesaj}",
                    "Seviye Geçiş Ara Sınavı Sonucu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                EkranDegistir("ANA");
                ProfilEtkinliginiTamamla();
                return;
            }

            if (_aktifSinavTuru == SinavTuru.OrtaZorGecisSinavi)
            {
                bool gecisBasarili = KademeServisi.OrtaModGectiMi(dogru, toplam);
                var gecisSonuclari = PuanlamaServisi.DisiplinBazindaHesapla(_aktifSorular, _cevaplar);
                IlerlemeDurumu birlesik = PuanlamaServisi.Birlestir(MevcutIlerleme(), gecisSonuclari, gecisBasarili ? 1 : 0);

                _gorselBasari = birlesik.GorselBasari;
                _veriTabaniBasari = birlesik.VeriTabaniBasari;
                _siberBasari = birlesik.SiberBasari;
                _ipucuJetonu = birlesik.IpucuJetonu;

                if (gecisBasarili)
                    _ortaModGecti = true;

                SeviyeGecisSinaviniVeritabaninaKaydet(
                    "OrtadanZora",
                    null,
                    ZorlukSeviyesi.Zor,
                    toplam,
                    dogru,
                    basariYuzdesi,
                    KademeServisi.OrtaModBaraji,
                    gecisBasarili);

                KaliciIlerlemeyiKaydet();

                string mesaj = gecisBasarili
                    ? "🎉 TEBRİKLER! Orta -> Zor Seviye Geçiş Ara Sınavı'nı başarıyla geçtiniz!\n" +
                      "Zor Mod (Gömülü Kod Simülatörü) kilidi kalıcı olarak açıldı ve +1 İpucu Jetonu kazandınız."
                    : $"⚠️ Seviye geçiş barajı %{KademeServisi.OrtaModBaraji}. Zor Mod kilidi açılmadı; " +
                      "yanlış açıklamalarını inceleyip tekrar deneyebilirsiniz.";

                MessageBox.Show(
                    $"Orta -> Zor Seviye Geçiş Ara Sınavı Tamamlandı!\n\n" +
                    $"Doğru Sayısı: {dogru} / {toplam}\n" +
                    $"Geçen Süre: {sure:mm\\:ss}\n" +
                    $"Başarı Yüzdesi: %{basariYuzdesi}\n\n{mesaj}",
                    "Seviye Geçiş Ara Sınavı Sonucu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                EkranDegistir("ANA");
                ProfilEtkinliginiTamamla();
                return;
            }

            bool barajGecti = basariYuzdesi >= KademeServisi.OrtaModBaraji;

            var sonuclar = PuanlamaServisi.DisiplinBazindaHesapla(_aktifSorular, _cevaplar);
            IlerlemeDurumu mevcutDurum = MevcutIlerleme();
            IlerlemeDurumu guncelDurum = PuanlamaServisi.Birlestir(mevcutDurum, sonuclar, barajGecti ? 1 : 0);

            _gorselBasari = guncelDurum.GorselBasari;
            _veriTabaniBasari = guncelDurum.VeriTabaniBasari;
            _siberBasari = guncelDurum.SiberBasari;
            _ipucuJetonu = guncelDurum.IpucuJetonu;

            // Orta Mod sınavı %75 ile geçilirse Zor Mod kilidi açılır.
            if (_aktifZorluk == ZorlukSeviyesi.Orta && barajGecti)
                _ortaModGecti = true;

            SeviyeGecisSinaviniVeritabaninaKaydet(
                _aktifZorluk == ZorlukSeviyesi.Orta ? "OrtadanZora" : "NormalSinav",
                _aktifSinavDisiplini,
                _aktifZorluk ?? ZorlukSeviyesi.Kolay,
                toplam,
                dogru,
                basariYuzdesi,
                KademeServisi.OrtaModBaraji,
                barajGecti);

            KaliciIlerlemeyiKaydet();

            string barajMesaji = _aktifZorluk == ZorlukSeviyesi.Orta
                ? (barajGecti
                    ? "🎉 TEBRİKLER! Orta Mod sınavını geçtiniz; Zor Mod (kod simülatörü) kilidi açıldı ve +1 İpucu Jetonu kaydedildi!"
                    : "⚠️ Orta Mod barajının altında kaldınız. Zor Mod için sınavı tekrar deneyin.")
                : (barajGecti
                    ? "🎉 TEBRİKLER! %75 başarı barajını geçtiniz ve +1 İpucu Jetonu kaydedildi!"
                    : "⚠️ %75 başarı barajının altında kaldınız. Yanlış açıklamalarını tekrar gözden geçirin.");

            string yanlisBilgi = _oturumYanlislari.Count > 0
                ? $"\nYanlış Sayısı: {_oturumYanlislari.Count} (hata karnesine kaydedildi)"
                : "\nYanlış cevap yok — tebrikler!";

            MessageBox.Show(
                $"Sınav Tamamlandı!\n\nDoğru Sayısı: {dogru} / {toplam}\nGeçen Süre: {sure:mm\\:ss}\nBaşarı Yüzdesi: %{basariYuzdesi}{yanlisBilgi}\n\n{barajMesaji}",
                "Çevrimdışı Hata Karnesi ve Sonuç",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            EkranDegistir("ANA");
            ProfilEtkinliginiTamamla();
        }

        /// <summary>Oturumdaki yanlış cevapları kalıcı hata karnesine yazar.</summary>
        private void YanlislariKarneyeKaydet()
        {
            if (_oturumYanlislari.Count == 0)
                return;

            try
            {
                KarneDeposu.Kaydet(_oturumYanlislari);
            }
            catch (Exception)
            {
                // Karne yazılamasa bile ilerleme ve sınav sonucu korunur.
            }
        }

        /// <summary>
        /// Sınav veya Seviye Geçiş Ara Sınavı sonucunu PostgreSQL 'seviye_gecis_sinavlari' tablosuna kaydeder.
        /// </summary>
        private void SeviyeGecisSinaviniVeritabaninaKaydet(
            string gecisTuru,
            DisiplinTuru? disiplin,
            ZorlukSeviyesi hedefZorluk,
            int toplamSoru,
            int dogruSayisi,
            int basariYuzdesi,
            int barajYuzdesi,
            bool basariliMi)
        {
            try
            {
                IlerlemeDeposu.SeviyeGecisSinaviKaydet(new SeviyeGecisSinavKaydi(
                    gecisTuru,
                    disiplin,
                    hedefZorluk,
                    toplamSoru,
                    dogruSayisi,
                    basariYuzdesi,
                    barajYuzdesi,
                    basariliMi,
                    Math.Max(0, _gecenSaniye),
                    DateTime.UtcNow));
            }
            catch (Exception)
            {
                // Geçmiş tablosu kaydı başarısız olsa bile sınav akışı kesilmez.
            }
        }

        /// <summary>Ara sınavı geçilen modülün kalıcı bayrağını işaretler.</summary>
        private void AraSinaviGectiOlarakIsaretle(DisiplinTuru? disiplin)
        {
            switch (disiplin)
            {
                case DisiplinTuru.GorselProgramlama:
                    _gorselAraSinavGecti = true;
                    break;
                case DisiplinTuru.VeriTabanlari:
                    _veriTabaniAraSinavGecti = true;
                    break;
                case DisiplinTuru.SiberGuvenlik:
                    _siberAraSinavGecti = true;
                    break;
            }
        }
    }
}
