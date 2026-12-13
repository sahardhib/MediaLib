using System.Net.Http.Headers;
using MediaLib.Common;
using MediaLib.Shared;
using Microsoft.AspNetCore.Mvc;
namespace MediaLib.LoanService.Services;

public class BearerForwardHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _ctx;
    public BearerForwardHandler(IHttpContextAccessor ctx) => _ctx = ctx;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var auth = _ctx.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth)) request.Headers.Authorization = AuthenticationHeaderValue.Parse(auth);
        return base.SendAsync(request, ct);
    }
}

public interface ICatalogClient
{
    Task<LivreDto> ReserverAsync(int livreId);
    Task LibererAsync(int livreId);
}

public class CatalogClient : ICatalogClient
{
    private readonly HttpClient _http;
    public CatalogClient(HttpClient http) => _http = http;

    public async Task<LivreDto> ReserverAsync(int livreId)
    {
        var r = await _http.PostAsync($"api/livres/{livreId}/reserver", null);
        await EnsureAsync(r);
        return (await r.Content.ReadFromJsonAsync<LivreDto>())!;
    }

    public async Task LibererAsync(int livreId)
        => await EnsureAsync(await _http.PostAsync($"api/livres/{livreId}/liberer", null));

    private static async Task EnsureAsync(HttpResponseMessage r)
    {
        if (r.IsSuccessStatusCode) return;
        var msg = "Erreur du service Catalogue.";
        try { var pd = await r.Content.ReadFromJsonAsync<ProblemDetails>(); if (!string.IsNullOrEmpty(pd?.Title)) msg = pd.Title; } catch { }
        var code = (int)r.StatusCode;
        throw new AppException(code is 404 or 409 ? code : 502, msg);
    }
}