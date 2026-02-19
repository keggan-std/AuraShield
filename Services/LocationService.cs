#nullable enable
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace AuraShield.Services
{
    public class LocationResult
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }

    public class LocationService
    {
        private static readonly HttpClient _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<LocationResult?> GetLocationAsync()
        {
            // Try Windows Geolocation API first
            try
            {
                var geolocator = new Windows.Devices.Geolocation.Geolocator();
                var position = await geolocator.GetGeopositionAsync()
                    .AsTask()
                    .WaitAsync(TimeSpan.FromSeconds(10));
                return new LocationResult
                {
                    Latitude = position.Coordinate.Point.Position.Latitude,
                    Longitude = position.Coordinate.Point.Position.Longitude,
                    DisplayName = "GPS Location"
                };
            }
            catch
            {
                // Geolocation not available or denied, fall back to IP
            }

            // Fallback: IP-based geolocation
            try
            {
                string json = await _httpClient.GetStringAsync("https://ipinfo.io/json");
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                string loc = root.GetProperty("loc").GetString() ?? string.Empty;
                string city = root.TryGetProperty("city", out var cityProp) ? cityProp.GetString() ?? "" : "";
                string region = root.TryGetProperty("region", out var regionProp) ? regionProp.GetString() ?? "" : "";

                if (!string.IsNullOrEmpty(loc) && loc.Contains(','))
                {
                    var parts = loc.Split(',');
                    if (double.TryParse(parts[0], System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out double lat) &&
                        double.TryParse(parts[1], System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out double lon))
                    {
                        string name = !string.IsNullOrEmpty(city) ? $"{city}, {region}" : "IP Location";
                        return new LocationResult
                        {
                            Latitude = lat,
                            Longitude = lon,
                            DisplayName = name
                        };
                    }
                }
            }
            catch
            {
                // IP geolocation failed
            }

            return null;
        }
    }
}
