using Blazored.LocalStorage;
using Front.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Front
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7071/")
            });

            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<AuthenticationStateProvider, Services.CustomAuthStateProvider>();
            builder.Services.AddScoped<MedicamentService>();
            builder.Services.AddScoped<PatientService>();
            builder.Services.AddScoped<OrdonnanceService>();
            builder.Services.AddScoped<PharmacienService>();
            builder.Services.AddScoped<DashboardService>();

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddBlazoredLocalStorage();

            await builder.Build().RunAsync();
        }
    }
}
