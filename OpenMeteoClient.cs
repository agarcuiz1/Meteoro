using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meteoro
{
    public class OpenMeteoClient
    {
        private static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };

        private static async Task<string> ReadStringAsync(HttpContent httpContent)
        {
            try
            {
                return await httpContent.ReadAsStringAsync();
            }
            catch (ArgumentException)
            {
                byte[] bytes = await httpContent.ReadAsByteArrayAsync();
                return Encoding.UTF8.GetString(bytes);
            }

        } // ReadStringAsync

        // Geocoding
        // https://open-meteo.com/en/docs/geocoding-api
        public async Task<List<GeoResult>> GeocodeSearchAsync(string name, int count = 10, string language = "es")
        {
            // Escapamos los parámatros que vamos a pasar al API Rest
            // Convertimos caracteres especiales a su correspondiente código HTML
            string nameEscaped = Uri.EscapeDataString(name);
            string languageEscaped = Uri.EscapeDataString(language);

            // Construimos la URI
            string uri = $"https://geocoding-api.open-meteo.com/v1/search?name={nameEscaped}&count={count}&format=json" +
                      (string.IsNullOrWhiteSpace(language) ? "" : $"&language={languageEscaped}");

            // Llamamos al API Rest
            HttpResponseMessage response = await http.GetAsync(uri);
            response.EnsureSuccessStatusCode();

            // Obtenemos la respuesta y la deserializamos
            var json = await ReadStringAsync(response.Content);
            GeocodingResponse result;
            try
            {
                result = JsonSerializer.Deserialize<GeocodingResponse>(json) ?? new GeocodingResponse();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al interpretar JSON de Open-Meteo: {ex.Message}\n\nContenido:\n{json[..Math.Min(500, json.Length)]}");
            }

            return result.Results ?? new List<GeoResult>();

        } // GeocodeSearchAsync

        // Forecast
        // https://open-meteo.com/en/docs
        public async Task<ForecastResponse> GetForecastAsync(double lat, double lon, string tz = "auto")
        {
            // Construimos la URI
            var dailyVars = "temperature_2m_max,temperature_2m_min,precipitation_probability_max,weathercode,windspeed_10m_max";
            var uri = $"https://api.open-meteo.com/v1/forecast?latitude={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                      $"&longitude={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                      $"&current_weather=true&daily={dailyVars}&forecast_days=7&timezone={Uri.EscapeDataString(tz)}";

            // Llamamos al API Rest
            HttpResponseMessage response = await http.GetAsync(uri);
            response.EnsureSuccessStatusCode();

            // Obtenemos la respuesta y la deserializamos
            var json = await ReadStringAsync(response.Content);
            ForecastResponse data;
            try
            {
                data = JsonSerializer.Deserialize<ForecastResponse>(json) ?? new ForecastResponse();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al interpretar JSON de Open-Meteo: {ex.Message}\n\nContenido:\n{json[..Math.Min(500, json.Length)]}");
            }

            if (data == null)
                throw new Exception("No se pudo deserializar la respuesta de Open-Meteo.");

            return data;
        }

    } // OpenMeteoClient

    #region GeocodingResponse

    public class GeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeoResult>? Results { get; set; }
    }

    public class GeoResult
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        [JsonPropertyName("population")]
        public int? Population { get; set; }

        public string DisplayName
        {
            get
            {
                var parts = new List<string> { Name };

                if (!string.IsNullOrWhiteSpace(Admin1))
                    parts.Add(Admin1);

                if (!string.IsNullOrWhiteSpace(Country))
                    parts.Add(Country);

                return string.Join(", ", parts);
            }

        } // DisplayName

    } // GeoResult

    #endregion

    #region ForecastResponse

    public class ForecastResponse
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        [JsonPropertyName("timezone_abbreviation")]
        public string? TimezoneAbbreviation { get; set; }

        [JsonPropertyName("current_weather")]
        public CurrentWeather? CurrentWeather { get; set; }

        [JsonPropertyName("daily")]
        public DailyWeather? Daily { get; set; }

    } // ForecastRaw

    // Observación
    public class CurrentWeather
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; }

        [JsonPropertyName("windspeed")]
        public double? Windspeed { get; set; }

        [JsonPropertyName("winddirection")]
        public double? Winddirection { get; set; }

        [JsonPropertyName("weathercode")]
        public int Weathercode { get; set; }

        [JsonPropertyName("time")]
        public DateTimeOffset Time { get; set; }

    } // CurrentWeatherRaw

    // Predicción
    public class DailyWeather
    {
        [JsonPropertyName("time")]
        public List<DateTime> Time { get; set; } = new();

        [JsonPropertyName("temperature_2m_max")]
        public List<double?>? TemperatureMax { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public List<double?>? TemperatureMin { get; set; }

        [JsonPropertyName("precipitation_probability_max")]
        public List<double?>? PrecipProbMax { get; set; }

        [JsonPropertyName("weathercode")]
        public List<int?>? Weathercode { get; set; }

        [JsonPropertyName("windspeed_10m_max")]
        public List<double?>? Windspeed10mMax { get; set; }
        public object UvIndexMax { get; internal set; }
    } // DailyRaw

    #endregion

}

