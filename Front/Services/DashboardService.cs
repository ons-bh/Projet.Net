using Blazored.LocalStorage;
using Front.Model;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Front.Services
{
    public class DashboardService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly string _baseUrl = "api/Dashboard";

        public DashboardService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        private async Task EnsureAuthenticationAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<DashboardStats?> GetStatsAsync()
        {
            try
            {
                await EnsureAuthenticationAsync();
                return await _httpClient.GetFromJsonAsync<DashboardStats>($"{_baseUrl}/stats");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des statistiques: {ex.Message}");
                return null;
            }
        
    
}

    }
}
