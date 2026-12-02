using System.Drawing;
using KademeliEgitimPlatformu.Services;
using Xunit;

namespace KademeliEgitimPlatformu.Tests
{
    public class UygulamaIkonuTests
    {
        [Fact]
        public void GomuluUygulamaIkonu_YuklenebilirVeGecerliBoyuttadir()
        {
            Icon? ikon = UygulamaIkonu.Al();

            Assert.NotNull(ikon);
            Assert.True(ikon!.Width > 0);
            Assert.True(ikon.Height > 0);
        }
    }
}
