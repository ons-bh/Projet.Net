
using metiers;
using System.Net.Http.Json;

namespace Front.Services
{
    public class PharmacienService
    {
        private readonly HttpClient _httpClient;
        public PharmacienService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<metiers.Pharmacien> GetProfileAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Pharmacien/profile");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Erreur API: {response.StatusCode}");
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Contenu erreur: {errorContent}");
                    return null;
                }

                var pharmacienData = await response.Content.ReadFromJsonAsync<metiers.Pharmacien>();

                if (pharmacienData == null) return null;


                return pharmacienData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur récupération profil: {ex.Message}");
                return null;
            }
        }

        //
        public async Task<(bool IsSuccess, string? ErrorMessage)> UpdateProfileAsync(metiers.Pharmacien pharmacien)
        {
            try
            {
                var dto = new
                {
                    Nom = pharmacien.Nom,
                    Prenom = pharmacien.Prenom,
                    Telephone = pharmacien.Telephone,
                    DateNaissance = pharmacien.DateNaissance
                    // Pas besoin d'inclure Email
                };

                var response = await _httpClient.PutAsJsonAsync("api/Pharmacien/profile", dto);

                if (response.IsSuccessStatusCode)
                    return (true, null);

                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Erreur mise à jour: {errorContent}");
                return (false, errorContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception lors de la mise à jour: {ex.Message}");
                return (false, ex.Message);
            }
        }
    }
}
