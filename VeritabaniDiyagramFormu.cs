using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using KademeliEgitimPlatformu.Services;

namespace KademeliEgitimPlatformu
{
    /// <summary>
    /// PostgreSQL 18 (kademeli_egitim) ilişkisel veritabanı tablolarını, PK/FK anahtarlarını,
    /// kardinalite bağlantılarını (1:N, 1:0..1) ve canlı kayıt sayılarını görsel ER diyagramı
    /// biçiminde gösteren etkileşimli pencere. (.Designer.cs olmadan tamamen kodla oluşturulur.)
    /// </summary>
    public sealed class VeritabaniDiyagramFormu : Form
    {
        private const int KartGenisligi = 300;
        private const int BaslikYuksekligi = 34;
        private const int SatirYuksekligi = 21;
        private const int KartAltBosluk = 8;

        private VeritabaniDiyagramModeli _model = null!;
        private readonly Dictionary<string, RectangleF> _tabloDikdortgenleri = new(StringComparer.OrdinalIgnoreCase);
        private string? _seciliTabloAdi;
        private float _yakinlastirma = 0.92f;

        private Label _lblDurum = null!;
        private Panel _pnlTuvalKapsayici = null!;
        private BufferedPanel _tuval = null!;
        private RichTextBox _txtDetay = null!;
        private RichTextBox _txtMermaid = null!;

        public VeritabaniDiyagramFormu()
        {
            ArayuzuOlustur();
            DiyagramiYenile();
        }

        private void ArayuzuOlustur()
        {
            Text = "İlişkisel Veritabanı ER Diyagramı — Kademeli Eğitim Platformu";
            UygulamaIkonu.Uygula(this);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(1340, 820);
            MinimumSize = new Size(1024, 660);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.White;
            Padding = new Padding(16);

            var anaIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            anaIzgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            // 1) ÜST ARAÇ ÇUBUĞU
            var pnlUst = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 32, 50),
                Padding = new Padding(14, 8, 14, 8),
                Margin = new Padding(0, 0, 0, 10)
            };

            var lblBaslik = new Label
            {
                Text = "🗄️ PostgreSQL 18 — İlişkisel ER Diyagramı",
                Font = FontOnbellegi.Al("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Dock = DockStyle.Left,
                AutoSize = true,
                Padding = new Padding(0, 6, 0, 0)
            };

            var flpAraclar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };

            flpAraclar.Controls.Add(AracButonu("🔍 −", Color.FromArgb(30, 41, 59), () => YakinlastirmaDegistir(-0.12f)));
            flpAraclar.Controls.Add(AracButonu("100%", Color.FromArgb(30, 41, 59), () => { _yakinlastirma = 0.92f; TuvalBoyutunuGuncelle(); }));
            flpAraclar.Controls.Add(AracButonu("🔍 +", Color.FromArgb(30, 41, 59), () => YakinlastirmaDegistir(0.12f)));
            flpAraclar.Controls.Add(AracButonu("🔄 Yenile", Color.FromArgb(37, 99, 235), DiyagramiYenile));
            flpAraclar.Controls.Add(AracButonu("📋 Mermaid Kopyala", Color.FromArgb(14, 116, 144), MermaidKopyala));
            flpAraclar.Controls.Add(AracButonu("💾 PNG Kaydet", Color.FromArgb(22, 163, 74), PngKaydet));

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(flpAraclar);

            // 2) ORTA BÖLÜM: SOL GÖRSEL TUVAL + SAĞ DETAY / MERMAID PANELİ
            var govde = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 8,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            _pnlTuvalKapsayici = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(11, 17, 32),
                BorderStyle = BorderStyle.FixedSingle
            };

            _tuval = new BufferedPanel
            {
                Location = new Point(0, 0),
                Size = new Size(1220, 960),
                BackColor = Color.FromArgb(11, 17, 32),
                Cursor = Cursors.Hand
            };
            _tuval.Paint += Tuval_Paint;
            _tuval.MouseClick += Tuval_MouseClick;
            _pnlTuvalKapsayici.Controls.Add(_tuval);
            govde.Panel1.Controls.Add(_pnlTuvalKapsayici);

            // Sağ panel: Seçili Tablo Detayları + Mermaid Kaynak
            var sagIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            sagIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            sagIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

            var pnlDetay = SagBilgiKutusu("Seçili Tablo & İlişkiler", Color.FromArgb(56, 189, 248), out _txtDetay);
            pnlDetay.Margin = new Padding(0, 0, 0, 8);
            var pnlMermaid = SagBilgiKutusu("Mermaid ER Diyagram Kodu", Color.FromArgb(168, 85, 247), out _txtMermaid);

            sagIzgara.Controls.Add(pnlDetay, 0, 0);
            sagIzgara.Controls.Add(pnlMermaid, 0, 1);
            govde.Panel2.Controls.Add(sagIzgara);

            Shown += (_, _) =>
            {
                if (govde.Width > 720)
                {
                    govde.Panel1MinSize = 460;
                    govde.Panel2MinSize = 240;
                    int hedefMesafe = Math.Clamp(govde.Width - 360, govde.Panel1MinSize, govde.Width - govde.Panel2MinSize - govde.SplitterWidth);
                    govde.SplitterDistance = hedefMesafe;
                }
            };

            // 3) ALT DURUM ÇUBUĞU VE AÇIKLAMA ŞERİDİ
            var pnlAlt = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4, 6, 4, 0)
            };

            _lblDurum = new Label
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = FontOnbellegi.Al("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(134, 239, 172)
            };

            var lblAciklama = new Label
            {
                Text = "🟢 Referans   🔵 Çekirdek   🟠 İlişkisel İşlem   ⚪ Sistem   •   Bir tabloya tıklayarak PK/FK bağlantılarını vurgulayın",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = FontOnbellegi.Al("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(148, 163, 184)
            };

            pnlAlt.Controls.Add(_lblDurum);
            pnlAlt.Controls.Add(lblAciklama);

            anaIzgara.Controls.Add(pnlUst, 0, 0);
            anaIzgara.Controls.Add(govde, 0, 1);
            anaIzgara.Controls.Add(pnlAlt, 0, 2);

            Controls.Add(anaIzgara);
        }

        private static Button AracButonu(string metin, Color arkaPlan, Action tiklama)
        {
            var btn = new Button
            {
                Text = metin,
                Font = FontOnbellegi.Al("Segoe UI", 9f, FontStyle.Bold),
                BackColor = arkaPlan,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                AutoSize = true,
                MinimumSize = new Size(64, 34),
                Padding = new Padding(8, 0, 8, 0),
                Margin = new Padding(6, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += (_, _) => tiklama();
            return btn;
        }

        private static Panel SagBilgiKutusu(string baslik, Color baslikRengi, out RichTextBox metinKutusu)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 32, 50),
                Padding = new Padding(12, 8, 12, 10)
            };

            var lbl = new Label
            {
                Text = baslik,
                Font = FontOnbellegi.Al("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = baslikRengi,
                Dock = DockStyle.Top,
                Height = 24
            };

            metinKutusu = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = FontOnbellegi.Al("Consolas", 9f),
                WordWrap = true
            };

            panel.Controls.Add(metinKutusu);
            panel.Controls.Add(lbl);
            return panel;
        }

        private void DiyagramiYenile()
        {
            _model = VeritabaniDiyagramServisi.Yukle();
            _lblDurum.Text = (_model.VeritabaniBagli ? "● " : "▲ ") + _model.DurumMesaji;
            _lblDurum.ForeColor = _model.VeritabaniBagli
                ? Color.FromArgb(134, 239, 172)
                : Color.FromArgb(251, 146, 60);

            _txtMermaid.Text = VeritabaniDiyagramServisi.MermaidMetniUret(_model);

            if (string.IsNullOrEmpty(_seciliTabloAdi) && _model.Tablolar.Count > 0)
                _seciliTabloAdi = "sorular";

            DetayPaneliniGuncelle();
            TuvalBoyutunuGuncelle();
        }

        private void YakinlastirmaDegistir(float fark)
        {
            _yakinlastirma = Math.Clamp(_yakinlastirma + fark, 0.60f, 1.50f);
            TuvalBoyutunuGuncelle();
        }

        private void TuvalBoyutunuGuncelle()
        {
            _tabloDikdortgenleri.Clear();
            float maksX = 1180;
            float maksY = 900;

            foreach (DiyagramTablo t in _model.Tablolar)
            {
                float h = BaslikYuksekligi + (t.Sutunlar.Count * SatirYuksekligi) + KartAltBosluk;
                var rect = new RectangleF(t.VarsayilanKonum.X, t.VarsayilanKonum.Y, KartGenisligi, h);
                _tabloDikdortgenleri[t.Ad] = rect;
                maksX = Math.Max(maksX, rect.Right + 50);
                maksY = Math.Max(maksY, rect.Bottom + 50);
            }

            _tuval.Size = new Size(
                Math.Max(600, (int)Math.Ceiling(maksX * _yakinlastirma)),
                Math.Max(480, (int)Math.Ceiling(maksY * _yakinlastirma)));
            _tuval.Invalidate();
        }

        private void Tuval_MouseClick(object? sender, MouseEventArgs e)
        {
            float mantiksalX = e.X / _yakinlastirma;
            float mantiksalY = e.Y / _yakinlastirma;

            string? tiklanan = null;
            foreach (var kv in _tabloDikdortgenleri)
            {
                if (kv.Value.Contains(mantiksalX, mantiksalY))
                {
                    tiklanan = kv.Key;
                    break;
                }
            }

            _seciliTabloAdi = tiklanan;
            DetayPaneliniGuncelle();
            _tuval.Invalidate();
        }

        private void Tuval_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.FromArgb(11, 17, 32));

            // Arka plan ince ızgara noktaları
            using (var izgaraKalem = new Pen(Color.FromArgb(24, 34, 54), 1))
            {
                int adim = Math.Max(16, (int)(28 * _yakinlastirma));
                for (int x = 0; x < _tuval.Width; x += adim)
                    g.DrawLine(izgaraKalem, x, 0, x, _tuval.Height);
                for (int y = 0; y < _tuval.Height; y += adim)
                    g.DrawLine(izgaraKalem, 0, y, _tuval.Width, y);
            }

            g.ScaleTransform(_yakinlastirma, _yakinlastirma);

            // Önce ilişkileri (FK okları) çiz
            IliskileriCiz(g);

            // Ardından tablo kartlarını çiz
            foreach (DiyagramTablo tablo in _model.Tablolar)
            {
                if (_tabloDikdortgenleri.TryGetValue(tablo.Ad, out RectangleF alan))
                    TabloKartiniCiz(g, tablo, alan);
            }
        }

        private void IliskileriCiz(Graphics g)
        {
            using Font etiketFont = new("Segoe UI", 7.8f, FontStyle.Bold);

            int index = 0;
            foreach (DiyagramIliski iliski in _model.Iliskiler)
            {
                if (!_tabloDikdortgenleri.TryGetValue(iliski.KaynakTablo, out RectangleF kaynakAlan) ||
                    !_tabloDikdortgenleri.TryGetValue(iliski.HedefTablo, out RectangleF hedefAlan))
                {
                    index++;
                    continue;
                }

                bool vurgulu = !string.IsNullOrEmpty(_seciliTabloAdi) &&
                    (iliski.KaynakTablo.Equals(_seciliTabloAdi, StringComparison.OrdinalIgnoreCase) ||
                     iliski.HedefTablo.Equals(_seciliTabloAdi, StringComparison.OrdinalIgnoreCase));

                Color cizgiRengi = vurgulu
                    ? Color.FromArgb(56, 189, 248)
                    : string.IsNullOrEmpty(_seciliTabloAdi)
                        ? Color.FromArgb(100, 116, 139)
                        : Color.FromArgb(45, 58, 78);

                float kalinlik = vurgulu ? 2.4f : 1.3f;

                (PointF p1, PointF p2) = BaglantiNoktalariniBul(hedefAlan, kaynakAlan, index);

                // Yumuşak ortogonal / bezier eğrisi
                float midX = (p1.X + p2.X) / 2f;
                float midY = (p1.Y + p2.Y) / 2f;
                var ctrl1 = new PointF(p1.X + (midX - p1.X) * 0.45f, p1.Y + (midY - p1.Y) * 0.85f);
                var ctrl2 = new PointF(p2.X + (midX - p2.X) * 0.45f, p2.Y + (midY - p2.Y) * 0.15f);

                using var kalem = new Pen(cizgiRengi, kalinlik);
                g.DrawBezier(kalem, p1, ctrl1, ctrl2, p2);

                // Hedef (1 tarafı) küçük daire, Kaynak (N tarafı) dolu nokta
                using var firca = new SolidBrush(cizgiRengi);
                g.FillEllipse(firca, p1.X - 3.5f, p1.Y - 3.5f, 7f, 7f);
                g.FillEllipse(firca, p2.X - 4.5f, p2.Y - 4.5f, 9f, 9f);

                if (vurgulu)
                {
                    string etiket = $"{iliski.Kardinalite} ({iliski.KaynakSutun})";
                    SizeF olcu = g.MeasureString(etiket, etiketFont);
                    var kutu = new RectangleF(midX - (olcu.Width / 2f) - 4, midY - (olcu.Height / 2f) - 2, olcu.Width + 8, olcu.Height + 4);
                    using var arka = new SolidBrush(Color.FromArgb(225, 15, 23, 42));
                    using var yaziFirca = new SolidBrush(Color.FromArgb(125, 211, 252));
                    g.FillRectangle(arka, kutu);
                    g.DrawRectangle(kalem, kutu.X, kutu.Y, kutu.Width, kutu.Height);
                    g.DrawString(etiket, etiketFont, yaziFirca, kutu.X + 4, kutu.Y + 2);
                }

                index++;
            }
        }

        private static (PointF P1, PointF P2) BaglantiNoktalariniBul(RectangleF hedef, RectangleF kaynak, int sapmaIndex)
        {
            float sapma = ((sapmaIndex % 5) - 2) * 14f;

            // Hedef yukarıda, kaynak aşağıdaysa alt-üst kenarlardan bağla
            if (hedef.Bottom < kaynak.Top - 10)
            {
                return (
                    new PointF(Math.Clamp(hedef.Left + hedef.Width / 2f + sapma, hedef.Left + 24, hedef.Right - 24), hedef.Bottom),
                    new PointF(Math.Clamp(kaynak.Left + kaynak.Width / 2f + sapma, kaynak.Left + 24, kaynak.Right - 24), kaynak.Top));
            }

            // Kaynak sağdaysa sağ-sol kenarlardan bağla
            if (hedef.Right < kaynak.Left - 10)
            {
                return (
                    new PointF(hedef.Right, Math.Clamp(hedef.Top + hedef.Height / 2f + sapma, hedef.Top + 24, hedef.Bottom - 24)),
                    new PointF(kaynak.Left, Math.Clamp(kaynak.Top + kaynak.Height / 2f + sapma, kaynak.Top + 24, kaynak.Bottom - 24)));
            }

            // Kaynak soldaysa sol-sağ kenarlardan bağla
            return (
                new PointF(hedef.Left, Math.Clamp(hedef.Top + hedef.Height / 2f + sapma, hedef.Top + 24, hedef.Bottom - 24)),
                new PointF(kaynak.Right, Math.Clamp(kaynak.Top + kaynak.Height / 2f + sapma, kaynak.Top + 24, kaynak.Bottom - 24)));
        }

        private void TabloKartiniCiz(Graphics g, DiyagramTablo tablo, RectangleF alan)
        {
            bool secili = string.Equals(tablo.Ad, _seciliTabloAdi, StringComparison.OrdinalIgnoreCase);
            Color katmanRengi = tablo.Katman switch
            {
                DiyagramTabloKatmani.Referans => Color.FromArgb(34, 197, 94),
                DiyagramTabloKatmani.Cekirdek => Color.FromArgb(56, 189, 248),
                DiyagramTabloKatmani.Islem => Color.FromArgb(245, 158, 11),
                _ => Color.FromArgb(148, 163, 184)
            };

            // Gövde arka planı
            using (var govdeFirca = new SolidBrush(Color.FromArgb(22, 32, 50)))
                g.FillRectangle(govdeFirca, alan);

            // Başlık şeridi
            var baslikAlani = new RectangleF(alan.X, alan.Y, alan.Width, BaslikYuksekligi);
            using (var baslikFirca = new SolidBrush(Color.FromArgb(secili ? 75 : 42, katmanRengi)))
                g.FillRectangle(baslikFirca, baslikAlani);

            using Font baslikFont = new("Segoe UI", 9.5f, FontStyle.Bold);
            using Font rozetFont = new("Segoe UI", 8f, FontStyle.Bold);
            using Font sutunFont = new("Consolas", 8.5f, FontStyle.Regular);
            using Font sutunBold = new("Consolas", 8.5f, FontStyle.Bold);

            using (var baslikYazi = new SolidBrush(Color.White))
                g.DrawString(tablo.Ad, baslikFont, baslikYazi, alan.X + 10, alan.Y + 8);

            if (tablo.CanliKayitSayisi.HasValue)
            {
                string adetMetni = $"{tablo.CanliKayitSayisi.Value} kayıt";
                SizeF adetOlcu = g.MeasureString(adetMetni, rozetFont);
                using var adetFirca = new SolidBrush(katmanRengi);
                g.DrawString(adetMetni, rozetFont, adetFirca, alan.Right - adetOlcu.Width - 10, alan.Y + 10);
            }

            // Sütun satırları
            float y = alan.Y + BaslikYuksekligi + 3;
            foreach (DiyagramSutun s in tablo.Sutunlar)
            {
                string simge = s.BirincilAnahtar ? "PK" : s.YabanciAnahtar ? "FK" : s.Benzersiz ? "UK" : "  ";
                Color simgeRengi = s.BirincilAnahtar
                    ? Color.FromArgb(250, 204, 21)
                    : s.YabanciAnahtar
                        ? Color.FromArgb(56, 189, 248)
                        : Color.FromArgb(148, 163, 184);

                using (var simgeFirca = new SolidBrush(simgeRengi))
                    g.DrawString(simge, sutunBold, simgeFirca, alan.X + 8, y);

                using (var adFirca = new SolidBrush(s.BirincilAnahtar || s.YabanciAnahtar ? Color.White : Color.FromArgb(203, 213, 225)))
                    g.DrawString(s.Ad, s.BirincilAnahtar ? sutunBold : sutunFont, adFirca, alan.X + 34, y);

                SizeF tipOlcu = g.MeasureString(s.VeriTipi, sutunFont);
                using (var tipFirca = new SolidBrush(Color.FromArgb(120, 140, 168)))
                    g.DrawString(s.VeriTipi, sutunFont, tipFirca, alan.Right - tipOlcu.Width - 8, y);

                y += SatirYuksekligi;
            }

            // Kenarlık
            using var cerceveKalem = new Pen(secili ? Color.White : katmanRengi, secili ? 2.4f : 1.3f);
            g.DrawRectangle(cerceveKalem, alan.X, alan.Y, alan.Width, alan.Height);
            using var ayirici = new Pen(Color.FromArgb(51, 65, 85), 1f);
            g.DrawLine(ayirici, alan.Left, alan.Top + BaslikYuksekligi, alan.Right, alan.Top + BaslikYuksekligi);
        }

        private void DetayPaneliniGuncelle()
        {
            DiyagramTablo? tablo = _model.Tablolar
                .FirstOrDefault(t => string.Equals(t.Ad, _seciliTabloAdi, StringComparison.OrdinalIgnoreCase));

            var sb = new StringBuilder();
            if (tablo == null)
            {
                sb.AppendLine("GENEL ÖZET");
                sb.AppendLine($"Toplam Tablo      : {_model.Tablolar.Count}");
                sb.AppendLine($"Toplam FK İlişki  : {_model.Iliskiler.Count}");
                sb.AppendLine();
                sb.AppendLine("Soldaki ER diyagramından herhangi bir tabloya tıklayarak sütunları, birincil/yabancı anahtarları ve bağlı ilişkileri inceleyebilirsiniz.");
                _txtDetay.Text = sb.ToString();
                return;
            }

            sb.AppendLine($"TABLO : {tablo.Ad}");
            sb.AppendLine($"ROL   : {tablo.GorunenAd}");
            sb.AppendLine($"KATMAN: {tablo.Katman}");
            if (tablo.CanliKayitSayisi.HasValue)
                sb.AppendLine($"KAYIT : {tablo.CanliKayitSayisi.Value} satır");
            sb.AppendLine();
            sb.AppendLine(tablo.Aciklama);
            sb.AppendLine();
            sb.AppendLine("--- SÜTUNLAR ---");
            foreach (DiyagramSutun s in tablo.Sutunlar)
            {
                string ek = s.BirincilAnahtar ? "[PK] " : s.YabanciAnahtar ? "[FK] " : s.Benzersiz ? "[UK] " : "     ";
                string refEk = !string.IsNullOrWhiteSpace(s.ReferansHedef) ? $" -> {s.ReferansHedef}" : string.Empty;
                sb.AppendLine($"{ek}{s.Ad} ({s.VeriTipi}){refEk}");
            }

            var gidenler = _model.Iliskiler.Where(r => r.KaynakTablo.Equals(tablo.Ad, StringComparison.OrdinalIgnoreCase)).ToList();
            var gelenler = _model.Iliskiler.Where(r => r.HedefTablo.Equals(tablo.Ad, StringComparison.OrdinalIgnoreCase)).ToList();

            if (gidenler.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("--- BU TABLODAN GİDEN FK İLİŞKİLERİ ---");
                foreach (DiyagramIliski r in gidenler)
                    sb.AppendLine($"• {r.KaynakSutun} -> {r.HedefTablo}.{r.HedefSutun} ({r.Kardinalite}, ON DELETE {r.SilmeKurali})");
            }

            if (gelenler.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("--- BU TABLOYA REFERANS VERENLER ---");
                foreach (DiyagramIliski r in gelenler)
                    sb.AppendLine($"• {r.KaynakTablo}.{r.KaynakSutun} -> {r.HedefSutun} ({r.Kardinalite}, ON DELETE {r.SilmeKurali})");
            }

            _txtDetay.Text = sb.ToString().TrimEnd();
        }

        private void MermaidKopyala()
        {
            try
            {
                Clipboard.SetText(_txtMermaid.Text);
                MessageBox.Show(
                    "Mermaid ER diyagram kodu panoya kopyalandı! Markdown belgelerine doğrudan yapıştırabilirsiniz.",
                    "Kopyalandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Panoya kopyalanamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PngKaydet()
        {
            string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            using var sfd = new SaveFileDialog
            {
                Title = "Veritabanı ER Diyagramını PNG Olarak Kaydet",
                Filter = "PNG Görseli (*.png)|*.png",
                DefaultExt = "png",
                AddExtension = true,
                FileName = $"Veritabani_ER_Diyagrami_{DateTime.Now:yyyyMMdd_HHmm}.png",
                InitialDirectory = Directory.Exists(masaustu) ? masaustu : VeriYolu.VeriKlasoru
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using var bmp = new Bitmap(Math.Max(1, _tuval.Width), Math.Max(1, _tuval.Height));
                _tuval.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                bmp.Save(sfd.FileName, ImageFormat.Png);
                MessageBox.Show(
                    $"Veritabanı ER diyagramı kaydedildi:\n{sfd.FileName}",
                    "PNG Kaydedildi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PNG kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
