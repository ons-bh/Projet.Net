using Blazored.LocalStorage;
using Front.Model;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json.Nodes;

namespace Front.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly HttpClient HttpClient;
        private readonly ISyncLocalStorageService LocalStorage;

        public CustomAuthStateProvider(HttpClient httpClient, ISyncLocalStorageService localStorage)
        {
            this.HttpClient = httpClient;
            this.LocalStorage = localStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // Vérifier si un token existe dans le local storage
            var savedToken = LocalStorage.GetItem<string>("authToken");

            if (string.IsNullOrEmpty(savedToken))
            {
                // Pas de token = utilisateur non authentifié
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            // Ajouter le token au header
            HttpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", savedToken);

            try
            {
                var response = await HttpClient.GetAsync("api/Account/userinfo");

                if (response.IsSuccessStatusCode)
                {
                    var json = JsonNode.Parse(await response.Content.ReadAsStringAsync());
                    var email = json?["Email"]?.ToString() ?? json?["email"]?.ToString();
                    var name = json?["Name"]?.ToString() ?? json?["name"]?.ToString();
                    var userId = json?["UserId"]?.ToString() ?? json?["userId"]?.ToString();

                    if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(email))
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, name ?? email ?? "User"),
                            new Claim(ClaimTypes.Email, email ?? ""),
                            new Claim(ClaimTypes.NameIdentifier, userId ?? "")
                        };

                        var identity = new ClaimsIdentity(claims, "Token");
                        var user = new ClaimsPrincipal(identity);
                        return new AuthenticationState(user);
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // Token invalide ou expiré, nettoyer
                    LocalStorage.RemoveItem("authToken");
                    HttpClient.DefaultRequestHeaders.Authorization = null;
                }
            }
            catch
            {
                // En cas d'erreur, nettoyer le token
                LocalStorage.RemoveItem("authToken");
                HttpClient.DefaultRequestHeaders.Authorization = null;
            }

            // Retourner un utilisateur non authentifié
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        public async Task<FormResult> LoginAsync(string email, string password)
        {
            try
            {
                var response = await HttpClient.PostAsJsonAsync("api/Account/login",
                    new { Email = email, Password = password });

                if (response.IsSuccessStatusCode)
                {
                    var json = JsonNode.Parse(await response.Content.ReadAsStringAsync());
                    var token = json?["token"]?.ToString() ?? json?["Token"]?.ToString();

                    if (!string.IsNullOrEmpty(token))
                    {
                        // Stocker le token
                        LocalStorage.SetItem("authToken", token);

                        // Ajouter dans HttpClient
                        HttpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", token);

                        // Recharger l'état
                        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

                        return new FormResult { IsSuccess = true };
                    }
                }

                return new FormResult { IsSuccess = false, ErrorMessage = "Email ou mot de passe invalide" };
            }
            catch (Exception ex)
            {
                return new FormResult { IsSuccess = false, ErrorMessage = $"Erreur de connexion: {ex.Message}" };
            }
        }

        public async Task<FormResult> RegisterAsync(Model.Register register)
        {
            try
            {
                // confirme mot de passe
                if (register.Password != register.ConfirmPassword)
                {
                    return new FormResult { IsSuccess = false, ErrorMessage = "Les mots de passe ne correspondent pas" };
                }
                var response = await HttpClient.PostAsJsonAsync("api/Account/register",
                    new
                    {
                        UserName = register.UserName,
                        Email = register.Email,
                        Password = register.Password,
                        ConfirmPassword = register.ConfirmPassword,
                        Role = register.Role
                    });

                if (response.IsSuccessStatusCode)
                {
                    return await LoginAsync(register.Email, register.Password);
                }

                var err = await response.Content.ReadAsStringAsync();
                return new FormResult { IsSuccess = false, ErrorMessage = err };
            }
            catch (Exception ex)
            {
                return new FormResult { IsSuccess = false, ErrorMessage = $"Erreur d'inscription: {ex.Message}" };
            }
        }

        public void Logout()
        {
            LocalStorage.RemoveItem("authToken");
            HttpClient.DefaultRequestHeaders.Authorization = null;
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public class FormResult
        {
            public bool IsSuccess { get; set; }
            public string? ErrorMessage { get; set; }
        }
    }
}