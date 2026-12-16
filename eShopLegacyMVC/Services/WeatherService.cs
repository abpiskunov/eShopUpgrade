using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using eShopLegacyMVC.Models;

namespace eShopLegacyMVC.Services
{
    public class WeatherService
    {
        const int DefaultZipCode = 98052;
        const string RequestFormatString = "http://api.weatherapi.com/v1/current.json?key={0}&q={1}&aqi=no";
        private readonly string _apiKey;

        public WeatherService(string apiKey)
        {
            _apiKey = apiKey ?? Environment.GetEnvironmentVariable("WEATHER_API_KEY");
        }

        public int? GetUserCurrentTemperature(ApplicationUser user, bool celsius)
        {
            var zipCode = user.ZipCode ?? DefaultZipCode;

            return GetTemperature(zipCode, celsius);
        }

        private int? GetTemperature(int zipCode, bool celsius)
        {
            using (var client = new HttpClient())
            {
                var data = client.GetByteArrayAsync(string.Format(RequestFormatString, _apiKey, zipCode)).GetAwaiter().GetResult();

                if (data != null && data.Length > 0)
                {
                    var weatherData = JsonSerializer.Deserialize<WeatherResponse>(data);
                    if (weatherData?.Current != null)
                    {
                        return (int)Math.Round(celsius ? weatherData.Current.TempC : weatherData.Current.TempF);
                    }
                }
            }

            return null;
        }

        private class WeatherResponse
        {
            [JsonPropertyName("current")]
            public CurrentWeather Current { get; set; }
        }

        private class CurrentWeather
        {
            [JsonPropertyName("temp_c")]
            public double TempC { get; set; }

            [JsonPropertyName("temp_f")]
            public double TempF { get; set; }
        }
    }
}
