using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;
namespace MediaLib.Web.Services;

public class TokenAuthHandler : DelegatingHandler
{
    private readonly IAuthService _auth;
    private readonly NavigationManager _nav;
    public TokenAuthHandler(IAuthService auth, NavigationManager nav) => (_auth, _nav) = (auth, nav);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var token = await _auth.GetValidAccessTokenAsync();
        if (token != null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, ct);

        if (response.StatusCode == HttpStatusCode.Unauthorized && token != null)
        {
            await _auth.LogoutAsync();   // session expirée/révoquée : déconnexion propre
            _nav.NavigateTo($"connexion?returnUrl={Uri.EscapeDataString(_nav.ToBaseRelativePath(_nav.Uri))}");
        }
        return response;
    }
}