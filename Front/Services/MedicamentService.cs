using metiers;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Front.Services
{
    public class MedicamentService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "api/Medicament";

        public MedicamentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Medicament>> GetAllMedicamentsAsync()
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<Medicament>>(_baseUrl);
                return result ?? new List<Medicament>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des médicaments: {ex.Message}");
                return new List<Medicament>();
            }
        }

        public async Task<Medicament?> GetMedicamentByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Medicament>($"{_baseUrl}/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération du médicament: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CreateMedicamentAsync(Medicament medicament, Stream? imageStream, string? imageName)
        {
            try
            {
                using var content = new MultipartFormDataContent();

                content.Add(new StringContent(medicament.Nom), "Nom");
                content.Add(new StringContent(medicament.Prix.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Prix");

                if (!string.IsNullOrEmpty(medicament.Reference))
                    content.Add(new StringContent(medicament.Reference), "Reference");

                if (!string.IsNullOrEmpty(medicament.Description))
                    content.Add(new StringContent(medicament.Description), "Description");

                if (imageStream != null && !string.IsNullOrEmpty(imageName))
                {
                    var streamContent = new StreamContent(imageStream);

                    // Déterminer le type MIME en fonction de l'extension
                    var extension = Path.GetExtension(imageName).ToLowerInvariant();
                    var contentType = extension switch
                    {
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".png" => "image/png",
                        ".gif" => "image/gif",
                        ".webp" => "image/webp",
                        _ => "image/jpeg"
                    };

                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    content.Add(streamContent, "ImageUrl", imageName);
                }

                var response = await _httpClient.PostAsync(_baseUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Erreur API: {response.StatusCode} - {error}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la création du médicament: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateMedicamentAsync(int id, Medicament medicament, Stream? imageStream, string? imageName)
        {
            try
            {
                using var content = new MultipartFormDataContent();

                content.Add(new StringContent(medicament.Nom), "Nom");
                content.Add(new StringContent(medicament.Prix.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Prix");

                if (!string.IsNullOrEmpty(medicament.Reference))
                    content.Add(new StringContent(medicament.Reference), "Reference");

                if (!string.IsNullOrEmpty(medicament.Description))
                    content.Add(new StringContent(medicament.Description), "Description");

                if (imageStream != null && !string.IsNullOrEmpty(imageName))
                {
                    var streamContent = new StreamContent(imageStream);

                    // Déterminer le type MIME en fonction de l'extension
                    var extension = Path.GetExtension(imageName).ToLowerInvariant();
                    var contentType = extension switch
                    {
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".png" => "image/png",
                        ".gif" => "image/gif",
                        ".webp" => "image/webp",
                        _ => "image/jpeg"
                    };

                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    content.Add(streamContent, "ImageUrl", imageName);
                }

                var response = await _httpClient.PutAsync($"{_baseUrl}/{id}", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Erreur API: {response.StatusCode} - {error}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour du médicament: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteMedicamentAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Erreur API: {response.StatusCode} - {error}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression du médicament: {ex.Message}");
                return false;
            }
        }

        // Méthode utilitaire pour obtenir l'URL complète de l'image
        private string GetImagePath(string imagePath)
            {
            if (string.IsNullOrEmpty(imagePath)) return string.Empty;
            if (imagePath.StartsWith("http") || imagePath.StartsWith("data:")) return imagePath;
            if (!imagePath.StartsWith("/")) return $"/Images/Medicaments/{imagePath}";
            return imagePath;
         }
        //recherche par nom
        public async Task<List<Medicament>> SearchMedicamentsAsync(string nom)
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<Medicament>>($"{_baseUrl}/search?nom={nom}");
                return result ?? new List<Medicament>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la recherche: {ex.Message}");
                return new List<Medicament>();
            }
        }


    }
}
