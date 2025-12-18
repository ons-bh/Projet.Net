using metiers;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Blazored.LocalStorage;

namespace Front.Services
{
    public class OrdonnanceService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly string _baseUrl = "api/Ordonnance";

        public OrdonnanceService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        // Méthode pour s'assurer que le token est toujours présent
        private async Task EnsureAuthenticationAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // Récupérer toutes les ordonnances du pharmacien connecté
        public async Task<List<Ordonnance>> GetAllOrdonnancesAsync()
        {
            try
            {
                await EnsureAuthenticationAsync();
                var result = await _httpClient.GetFromJsonAsync<List<Ordonnance>>(_baseUrl);
                return result ?? new List<Ordonnance>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des ordonnances: {ex.Message}");
                return new List<Ordonnance>();
            }
        }

        // Récupérer une ordonnance par ID
        public async Task<Ordonnance?> GetOrdonnanceByIdAsync(int id)
        {
            try
            {
                await EnsureAuthenticationAsync();
                return await _httpClient.GetFromJsonAsync<Ordonnance>($"{_baseUrl}/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de l'ordonnance: {ex.Message}");
                return null;
            }
        }
        // Ajoutez ces classes et méthode dans votre OrdonnanceService.cs

        // Classes pour la désérialisation JSON
        public class DeliveranceResponse
        {
            public string Message { get; set; }
            public int OrdonnanceId { get; set; }
            public DateTime? DateDelivrance { get; set; }
        }

        public class DeliveranceError
        {
            public string Message { get; set; }
            public List<string>? Medicaments { get; set; }
        }

        // Méthode pour délivrer une ordonnance
        public async Task<(bool success, string message, List<string>? medicaments)> DelivrerOrdonnanceAsync(int id)
        {
            try
            {
                await EnsureAuthenticationAsync();

                var response = await _httpClient.PostAsync($"{_baseUrl}/{id}/delivrer", null);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<DeliveranceResponse>();
                    return (true, result?.Message ?? "Ordonnance délivrée avec succès", null);
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<DeliveranceError>();
                    return (false, error?.Message ?? "Erreur lors de la délivrance", error?.Medicaments);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la délivrance: {ex.Message}");
                return (false, $"Erreur: {ex.Message}", null);
            }
        }
    }
}