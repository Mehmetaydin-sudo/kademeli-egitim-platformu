using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using KademeliEgitimPlatformu.Services;
using Xunit;

namespace KademeliEgitimPlatformu.Tests
{
    public class YerelPostgresYoneticisiTests
    {
        [Fact]
        public void GomuluPostgresMevcutMu_PgsqlKlasoruYokkenFalseDonerVeSihirbazAcikKalir()
        {
            Assert.False(YerelPostgresYoneticisi.GomuluPostgresMevcutMu);
            Assert.False(YerelPostgresYoneticisi.CalisiyorMu);
            Assert.False(VeritabaniBaglantisi.GomuluModAktifMi);
            Assert.True(VeritabaniAyarFormu.SihirbazGerekliMi);

            // Başlatılmamış durumda Durdur() çağrısı güvenli şekilde yoksayılmalıdır.
            YerelPostgresYoneticisi.Durdur();
        }

        [Fact]
        public void GomuluPostgresKlasoruGecerliMi_YalnizcaIkisiDeVarsaTrueDoner()
        {
            string geciciKlasor = Path.Combine(Path.GetTempPath(), "kep-pgbin-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(geciciKlasor);

            try
            {
                Assert.False(YerelPostgresYoneticisi.GomuluPostgresKlasoruGecerliMi(geciciKlasor));

                File.WriteAllText(Path.Combine(geciciKlasor, "initdb.exe"), string.Empty);
                Assert.False(YerelPostgresYoneticisi.GomuluPostgresKlasoruGecerliMi(geciciKlasor));

                File.WriteAllText(Path.Combine(geciciKlasor, "pg_ctl.exe"), string.Empty);
                Assert.True(YerelPostgresYoneticisi.GomuluPostgresKlasoruGecerliMi(geciciKlasor));
            }
            finally
            {
                try { Directory.Delete(geciciKlasor, recursive: true); } catch { }
            }
        }

        [Fact]
        public void VarsayilanVeriDizini_LocalAppDataAltindaPgdataOlur()
        {
            string veriDizini = YerelPostgresYoneticisi.VarsayilanVeriDizini;

            Assert.EndsWith(
                Path.Combine("KademeliEgitimPlatformu", "pgdata"),
                veriDizini,
                StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(
                AppContext.BaseDirectory.TrimEnd('\\', '/'),
                veriDizini,
                StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void BosYerelPortBul_TercihEdilenPortMesgulseFarkliBosPortSecer()
        {
            var mesgulDinleyici = new TcpListener(IPAddress.Loopback, 0);
            mesgulDinleyici.Start();
            try
            {
                int mesgulPort = ((IPEndPoint)mesgulDinleyici.LocalEndpoint).Port;
                int secilenPort = YerelPostgresYoneticisi.BosYerelPortBul(mesgulPort);

                Assert.InRange(secilenPort, 1, 65535);
                Assert.NotEqual(mesgulPort, secilenPort);
            }
            finally
            {
                mesgulDinleyici.Stop();
            }
        }
    }
}
