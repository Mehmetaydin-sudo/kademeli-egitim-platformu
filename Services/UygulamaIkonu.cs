using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace KademeliEgitimPlatformu.Services
{
    /// <summary>
    /// Uygulamanın gömülü <c>Assets/app.ico</c> simgesini tek bir önbellek üzerinden yükler
    /// ve tüm pencerelere (ana form, açılış penceresi, yönetim/diyalog formları) güvenli biçimde uygular.
    /// </summary>
    public static class UygulamaIkonu
    {
        private const string KaynakAdi = "KademeliEgitimPlatformu.Assets.app.ico";

        private static readonly Lazy<Icon?> Onbellek = new(IkonYukle, isThreadSafe: true);

        /// <summary>Önbelleğe alınmış uygulama ikonu (yüklenemezse <c>null</c>).</summary>
        public static Icon? Al() => Onbellek.Value;

        /// <summary>Verilen forma uygulama ikonunu uygular; ikon yoksa sessizce geçer.</summary>
        public static void Uygula(Form? form)
        {
            if (form == null || form.IsDisposed)
                return;

            Icon? ikon = Onbellek.Value;
            if (ikon != null)
                form.Icon = ikon;
        }

        private static Icon? IkonYukle()
        {
            try
            {
                Assembly assembly = typeof(UygulamaIkonu).Assembly;
                using Stream? akis = assembly.GetManifestResourceStream(KaynakAdi);
                if (akis != null)
                    return new Icon(akis);
            }
            catch
            {
                // Gömülü kaynak okunamazsa çalıştırılabilir dosya ikonuna düş.
            }

            try
            {
                string exeYolu = Application.ExecutablePath;
                if (!string.IsNullOrWhiteSpace(exeYolu) && File.Exists(exeYolu))
                    return Icon.ExtractAssociatedIcon(exeYolu);
            }
            catch
            {
                // Başsız test ortamlarında ikon yüklenemezse null dön.
            }

            return null;
        }
    }
}
