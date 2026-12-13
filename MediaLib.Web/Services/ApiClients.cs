using MediaLib.Shared;
using System.Net.Http.Json;

namespace MediaLib.Web.Services;

public class CatalogApi
{
    private readonly HttpClient _http;
    public CatalogApi(HttpClient http) => _http = http;

    public async Task<PagedResult<LivreDto>> GetLivresAsync(string? recherche, int? categorieId, string tri, int page, int taille = 9)
        => (await _http.GetFromJsonAsync<PagedResult<LivreDto>>(
            $"api/livres?recherche={Uri.EscapeDataString(recherche ?? "")}&categorieId={categorieId}&tri={tri}&page={page}&taille={taille}"))!;

    public async Task<LivreDto?> GetLivreAsync(int id)
    {
        var r = await _http.GetAsync($"api/livres/{id}");
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<LivreDto>() : null;
    }
    public async Task<ApiResult> CreerLivreAsync(LivreSaveDto d) => await (await _http.PostAsJsonAsync("api/livres", d)).ToResultAsync();
    public async Task<ApiResult> ModifierLivreAsync(int id, LivreSaveDto d) => await (await _http.PutAsJsonAsync($"api/livres/{id}", d)).ToResultAsync();
    public async Task<ApiResult> SupprimerLivreAsync(int id) => await (await _http.DeleteAsync($"api/livres/{id}")).ToResultAsync();

    public async Task<List<AuteurDto>> GetAuteursAsync() => await _http.GetFromJsonAsync<List<AuteurDto>>("api/auteurs") ?? new();
    public async Task<ApiResult> CreerAuteurAsync(AuteurDto d) => await (await _http.PostAsJsonAsync("api/auteurs", d)).ToResultAsync();
    public async Task<ApiResult> ModifierAuteurAsync(AuteurDto d) => await (await _http.PutAsJsonAsync($"api/auteurs/{d.Id}", d)).ToResultAsync();
    public async Task<ApiResult> SupprimerAuteurAsync(int id) => await (await _http.DeleteAsync($"api/auteurs/{id}")).ToResultAsync();

    public async Task<List<CategorieDto>> GetCategoriesAsync() => await _http.GetFromJsonAsync<List<CategorieDto>>("api/categories") ?? new();
    public async Task<ApiResult> CreerCategorieAsync(CategorieDto d) => await (await _http.PostAsJsonAsync("api/categories", d)).ToResultAsync();
    public async Task<ApiResult> ModifierCategorieAsync(CategorieDto d) => await (await _http.PutAsJsonAsync($"api/categories/{d.Id}", d)).ToResultAsync();
    public async Task<ApiResult> SupprimerCategorieAsync(int id) => await (await _http.DeleteAsync($"api/categories/{id}")).ToResultAsync();
}

public class LoanApi
{
    private readonly HttpClient _http;
    public LoanApi(HttpClient http) => _http = http;

    public async Task<ApiResult> EmprunterAsync(int livreId)
        => await (await _http.PostAsJsonAsync("api/emprunts", new EmprunterDto { LivreId = livreId })).ToResultAsync();
    public async Task<List<EmpruntDto>> MesEmpruntsAsync() => await _http.GetFromJsonAsync<List<EmpruntDto>>("api/emprunts/moi") ?? new();
    public async Task<List<EmpruntDto>> ListerAsync(bool enRetard)
        => await _http.GetFromJsonAsync<List<EmpruntDto>>(enRetard ? "api/emprunts?enRetard=true" : "api/emprunts") ?? new();
    public async Task<ApiResult> RetourAsync(int id) => await (await _http.PostAsync($"api/emprunts/{id}/retour", null)).ToResultAsync();
}

public class AdminApi
{
    private readonly HttpClient _http;
    public AdminApi(HttpClient http) => _http = http;

    public async Task<List<UtilisateurDto>> GetUtilisateursAsync() => await _http.GetFromJsonAsync<List<UtilisateurDto>>("api/admin/utilisateurs") ?? new();
    public async Task<ApiResult> ChangerRoleAsync(string id, string role)
        => await (await _http.PutAsJsonAsync($"api/admin/utilisateurs/{id}/role", new ChangerRoleDto { Role = role })).ToResultAsync();
    public async Task<ApiResult> ActivationAsync(string id, bool actif)
        => await (await _http.PutAsJsonAsync($"api/admin/utilisateurs/{id}/activation", new ActivationDto { Actif = actif })).ToResultAsync();
}