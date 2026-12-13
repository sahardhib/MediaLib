using System.Security.Claims;
using MediaLib.Shared;

namespace MediaLib.Common;

public static class ClaimsExtensions
{
    public static string GetUserId(this ClaimsPrincipal u) => u.FindFirst("sub")?.Value ?? "";
    public static string GetEmail(this ClaimsPrincipal u) => u.FindFirst("email")?.Value ?? "";
    public static bool IsStaff(this ClaimsPrincipal u) => u.IsInRole(Roles.Bibliothecaire) || u.IsInRole(Roles.Admin);
}