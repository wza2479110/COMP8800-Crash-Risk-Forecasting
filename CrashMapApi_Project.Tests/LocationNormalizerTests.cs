using CrashMapApi_Project.Services.Forecasting;

namespace CrashMapApi_Project.Tests
{
    public class LocationNormalizerTests
    {
        private readonly LocationNormalizer _n = new();

        [Fact]
        public void U5_swapped_street_order_and_spacing_map_to_one_name()
        {
            var a = _n.NormalizeName("E KENT AVE N & KINROSS ST");
            var b = _n.NormalizeName("KINROSS ST & E KENT AVE N");
            var c = _n.NormalizeName("  e kent ave n and kinross st  ");
            Assert.Equal(a, b);
            Assert.Equal(a, c);
        }

        [Fact]
        public void Nearby_coordinates_snap_to_the_same_site_key()
        {
            var k1 = _n.SiteKey("MAIN ST & 1ST AVE", 49.2600, -123.1000);
            var k2 = _n.SiteKey("1ST AVE & MAIN ST", 49.2604, -123.1003);
            Assert.Equal(k1, k2);
        }
    }
}
