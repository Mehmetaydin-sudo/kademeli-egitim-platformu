using System;

namespace KademeliEgitimPlatformu.Models
{
    /// <summary>
    /// Hazır soru havuzu sınıflarından (Görsel Programlama, Veri Tabanları ve Siber Güvenlik)
    /// gelen ham soru ve "Neden Yanlış?" pedagojik açıklama kaydını temsil eder.
    /// Platformun ana <see cref="Soru"/> varlığıyla isim çakışmasını önlemek için ayrılmıştır.
    /// </summary>
    public class HavuzSoruKaydi
    {
        public int SoruNo { get; set; }
        public string Disiplin { get; set; } = string.Empty;
        public string Zorluk { get; set; } = string.Empty;
        public string SoruMetni { get; set; } = string.Empty;
        public string SikA { get; set; } = string.Empty;
        public string SikB { get; set; } = string.Empty;
        public string SikC { get; set; } = string.Empty;
        public string SikD { get; set; } = string.Empty;
        public string[] Secenekler { get; set; } = Array.Empty<string>();
        public string DogruHarf { get; set; } = string.Empty;
        public int DogruIndeks { get; set; }
        public string[] YanlisSecenekAciklamalari { get; set; } = Array.Empty<string>();
    }
}
