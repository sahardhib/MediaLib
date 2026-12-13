using System.Security.Claims;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
namespace MediaLib.Web.Services;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
    public const string AccessKey = "accessToken";
    public const string RefreshKey = "refreshToken";
    private readonly ILocalStorageService _ls;
    public JwtAuthStateProvider(ILocalStorageService ls) => _ls = ls;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _ls.GetItemAsStringAsync(AccessKey);
        if (string.IsNullOrWhiteSpace(token))
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        var identity = new ClaimsIdentity(JwtParser.Parse(token), "jwt", "name", ClaimTypes.Role);
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public void NotifyChanged() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
}