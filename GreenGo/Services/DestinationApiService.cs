using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using GreenGo.Models;

namespace GreenGo.Services
{
    public class DestinationApiService
    {
        private readonly string _apiBaseUrl = "https://localhost:7053/api";
        private static readonly HttpClient _httpClient = new HttpClient();

        public DestinationApiService()
        {
            // Trust the local SSL certificate
            System.Net.ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
        }

        public async Task<List<Place>> GetAllDestinationsAsync(string search = null)
        {
            try
            {
                string url = $"{_apiBaseUrl}/destinations";

                // --- NEW LOGIC: Add search query if it exists ---
                if (!string.IsNullOrEmpty(search))
                {
                    url += $"?search={Uri.EscapeDataString(search)}";
                }
                // ------------------------------------------------

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Place>>(jsonData);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error (All): {ex.Message}");
            }
            return new List<Place>();
        }

        public async Task<List<Place>> GetFeaturedDestinationsAsync()
        {
            try
            {
                string url = $"{_apiBaseUrl}/destinations/featured";
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Place>>(jsonData);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error (Featured): {ex.Message}");
            }
            return new List<Place>();
        }

        public async Task<Place> GetDestinationByIdAsync(int id)
        {
            try
            {
                string url = $"{_apiBaseUrl}/destinations/{id}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Place>(jsonData);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error (Detail): {ex.Message}");
            }
            return null;
        }
    }
}