using metiers;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;

namespace Front.Services
{
    public class PatientService
    {
        public readonly HttpClient httpCLient;

        public PatientService(HttpClient httpClient)
        {
            this.httpCLient = httpClient;

        }

        public async Task<List<Patient>> GetAllPatients()
        {
            return await httpCLient.GetFromJsonAsync<List<Patient>>("api/Patient");
        }
        public async Task<Patient> GetPatientById(int id)
        {
            return await httpCLient.GetFromJsonAsync<Patient>($"api/Patient/{id}");
        }
        public async Task<Patient> CreatePatient(Patient patient)
        {
            var result = await httpCLient.PostAsJsonAsync<Patient>("api/Patient", patient);
            result.EnsureSuccessStatusCode();
            return await result.Content.ReadFromJsonAsync<Patient>();
        }

        public async Task<bool> UpdatePatient(Patient patient)
        {
            var result = await httpCLient.PutAsJsonAsync<Patient>("api/Patient", patient);
            if (result.IsSuccessStatusCode)

                return true;
            else

                return false;
        }

        public async Task<bool> DeletePatient(int id)
        {
            var result = await httpCLient.DeleteAsync($"api/Patient/{id}");
            if (result.IsSuccessStatusCode)

                return true;
            else

                return false;
        }

        public async Task<int> GetPatientCountAsync()
        {
            try
            {
                var count = await httpCLient.GetFromJsonAsync<int>($"api/Patient/count");
                return count;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur HTTP: {ex.Message}");
                throw new Exception("Impossible de récupérer le nombre de patients.", ex);
            }
        }
        public async Task<List<Patient>> SearchPatientsAsync(string searchTerm)
        {
            try
            {
                var allPatients = await GetAllPatients();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return allPatients;
                }

                var searchLower = searchTerm.ToLower();

                return allPatients.Where(p =>
                    p.Nom.ToLower().Contains(searchLower) ||
                    p.Prenom.ToLower().Contains(searchLower) ||
                    p.CIN.ToLower().Contains(searchLower) ||
                    (p.Telephone != null && p.Telephone.Contains(searchTerm))
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la recherche: {ex.Message}");
                throw;
            }
        }
    }
}


