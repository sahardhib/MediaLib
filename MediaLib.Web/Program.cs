using Blazored.LocalStorage;
using MediaLib.Web;
using MediaLib.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var api = new Uri(builder.Configuration["ApiBaseUrl"]!);

builder.Services.AddBlazoredLocalStorageAsSingleton();
builder.Services.AddAuthorizationCore();
builder.Services.AddSingleton<JwtAuthStateProvider>();
builder.Services.AddSingleton<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthStateProvider>());
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddTransient<TokenAuthHandler>();

builder.Services.AddHttpClient("ApiAnon", c => c.BaseAddress = api);                   // appels d'authentification
builder.Services.AddHttpClient<CatalogApi>(c => c.BaseAddress = api).AddHttpMessageHandler<TokenAuthHandler>();
builder.Services.AddHttpClient<LoanApi>(c => c.BaseAddress = api).AddHttpMessageHandler<TokenAuthHandler>();
builder.Services.AddHttpClient<AdminApi>(c => c.BaseAddress = api).AddHttpMessageHandler<TokenAuthHandler>();

await builder.Build().RunAsync();