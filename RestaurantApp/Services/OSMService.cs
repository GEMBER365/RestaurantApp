using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using RestaurantApp.Models;
using static RestaurantApp.Models.OSMResults;

namespace RestaurantApp.Services
{
    public class OSMService
    {
        private readonly HttpClient _httpClient;

        public OSMService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("RestaurantApp/1.0");
        }

        public async Task<List<OSMResults>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<OSMResults>();

            var url =
                $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(query)}&format=json&addressdetails=1&limit=5";

            var response = await _httpClient.GetStringAsync(url);

            return JsonSerializer.Deserialize<List<OSMResults>>(response) ?? new List<OSMResults>();
        }
        public async Task<List<OSMResults>> SearchCitiesAsync(string cityQuery)
        {
            if (string.IsNullOrWhiteSpace(cityQuery))
                return new List<OSMResults>();

            var url =
                $"https://nominatim.openstreetmap.org/search?" +
                $"city={Uri.EscapeDataString(cityQuery)}" +
                $"&format=json" +
                $"&addressdetails=1" +
                $"&limit=5" +
                $"&featuretype=city";

            var response = await _httpClient.GetStringAsync(url);

            return JsonSerializer.Deserialize<List<OSMResults>>(response) ?? new List<OSMResults>();
        }
    }
}
