using Blazored.LocalStorage;
using MediaLib.Shared;
using System.Net.Http.Json;

namespace MediaLib.Web.Services;

public interface IAuthService
{
    Task<ApiResult> LoginAsync(ConnexionDto dto);
    Task<ApiResult> RegisterAsync(InscriptionDto dto);
    Task LogoutAsync();
    Task<string?> GetValidAccessTokenAsync();
}

public class AuthService : IAuthService
{
    private readonly IHttpClientFactory _factory;
    private readonly ILocalStorageService _ls;
    private readonly JwtAuthStateProvider _provider;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public AuthService(IHttpClientFactory f, ILocalStorageService ls, JwtAuthStateProvider p) => (_factory, _ls, _provider) = (f, ls, p);
    private HttpClient Anon => _factory.CreateClient("ApiAnon");

    public async Task<ApiResult> LoginAsync(ConnexionDto dto)
    {
        var r = await Anon.PostAsJsonAsync("api/auth/connexion", dto);
        if (!r.IsSuccessStatusCode) return await r.ToResultAsync();
        await SaveAsync((await r.Content.ReadFromJsonAsync<AuthResponseDto>())!);
        return new(true);
    }

    public async Task<ApiResult> RegisterAsync(InscriptionDto dto)
        => await (await Anon.PostAsJsonAsync("api/auth/inscription", dto)).ToResultAsync();

    public async Task LogoutAsync()
    {
        var rt = await _ls.GetItemAsStringAsync(JwtAuthStateProvider.RefreshKey);
        if (!string.IsNullOrEmpty(rt))
            try { await Anon.PostAsJsonAsync("api/auth/deconnexion", new RefreshDto { RefreshToken = rt }); } catch { }
        await ClearAsync();
    }

    // Renvoie un token valide ; le rafraîchit s'il expire dans moins de 30 s ; sinon déconnecte proprement.
    public async Task<string?> GetValidAccessTokenAsync()
    {
        var token = await _ls.GetItemAsStringAsync(JwtAuthStateProvider.AccessKey);
        if (string.IsNullOrEmpty(token)) return null;
        if (JwtParser.GetExpiry(token) > DateTime.UtcNow.AddSeconds(30)) return token;

        await _lock.WaitAsync();
        try
        {
            token = await _ls.GetItemAsStringAsync(JwtAuthStateProvider.AccessKey);   // un autre appel a peut-être déjà rafraîchi
            if (!string.IsNullOrEmpty(token) && JwtParser.GetExpiry(token) > DateTime.UtcNow.AddSeconds(30)) return token;

            var rt = await _ls.GetItemAsStringAsync(JwtAuthStateProvider.RefreshKey);
            if (string.IsNullOrEmpty(rt)) { await ClearAsync(); return null; }

            var r = await Anon.PostAsJsonAsync("api/auth/refresh", new RefreshDto { RefreshToken = rt });
            if (!r.IsSuccessStatusCode) { await ClearAsync(); return null; }
            var data = (await r.Content.ReadFromJsonAsync<AuthResponseDto>())!;
            await SaveAsync(data);
            return data.AccessToken;
        }
        finally { _lock.Release(); }
    }

    private async Task SaveAsync(AuthResponseDto d)
    {
        await _ls.SetItemAsStringAsync(JwtAuthStateProvider.AccessKey, d.AccessToken);
        await _ls.SetItemAsStringAsync(JwtAuthStateProvider.RefreshKey, d.RefreshToken);
        _provider.NotifyChanged();
    }

    private async Task ClearAsync()
    {
        await _ls.RemoveItemAsync(JwtAuthStateProvider.AccessKey);
        await _ls.RemoveItemAsync(JwtAuthStateProvider.RefreshKey);
        _provider.NotifyChanged();
    }
}