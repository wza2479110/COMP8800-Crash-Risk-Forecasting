using System.Globalization;
using System.Text.RegularExpressions;

namespace CrashMapApi_Project.Services.Forecasting
{
    /// <summary>
    /// Collapses near-duplicate intersection names and coordinates into one site key.
    /// About 0.001 degrees is ~100 m at Metro Vancouver latitudes.
    /// </summary>
    public sealed class LocationNormalizer
    {
        public const double SnapDegrees = 0.001;

        public string SiteKey(string? location, double latitude, double longitude)
        {
            var name = NormalizeName(location);
            var lat = Snap(latitude);
            var lon = Snap(longitude);
            return $"{name}|{lat.ToString("0.000", CultureInfo.InvariantCulture)}|{lon.ToString("0.000", CultureInfo.InvariantCulture)}";
        }

        public string NormalizeName(string? location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return "UNKNOWN";

            var compact = Regex.Replace(location.Trim().ToUpperInvariant(), @"\s+", " ");
            compact = compact.Replace(" AND ", " & ");

            var parts = compact
                .Split('&')
                .Select(p => Regex.Replace(p.Trim(), @"[^\w\s]", ""))
                .Select(p => Regex.Replace(p, @"\s+", " ").Trim())
                .Where(p => p.Length > 0)
                .OrderBy(p => p, StringComparer.Ordinal)
                .ToArray();

            return parts.Length == 0 ? "UNKNOWN" : string.Join(" & ", parts);
        }

        public double Snap(double coordinate)
        {
            return Math.Round(coordinate / SnapDegrees) * SnapDegrees;
        }
    }
}
