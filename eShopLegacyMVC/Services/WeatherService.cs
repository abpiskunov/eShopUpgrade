using eShopLegacyMVC.Models;
using System.Net.Http;
using System;
using System.Text.Json;

namespace eShopLegacyMVC.Services
{
    public class WeatherService
    {
        const int DefaultZipCode = 98052;
        const string RequestFormatString = "http://api.weatherapi.com/v1/current.json?key={0}&q={1}&aqi=no";
        private static readonly HttpClient Client = new HttpClient();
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
            var data = Client.GetStringAsync(string.Format(RequestFormatString, _apiKey, zipCode)).GetAwaiter().GetResult();

            if (!string.IsNullOrEmpty(data))
            {
                using var doc = JsonDocument.Parse(data);
                if (doc.RootElement.TryGetProperty("current", out var current))
                {
                    return (int)current.GetProperty(celsius ? "temp_c" : "temp_f").GetDouble();
                }
            }

            return null;
        }
    }
}