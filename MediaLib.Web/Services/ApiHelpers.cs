using System.Net;
using System.Text.Json;
using System.Net.Http.Json;
namespace MediaLib.Web.Services;

public record ApiResult(bool Ok, string? Error = null);

public static class HttpExtensions
{
    public static async Task<ApiResult> ToResultAsync(this HttpResponseMessage r)
    {
        if (r.IsSuccessStatusCode) return new(true);
        var msg = r.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Veuillez vous connecter.",
            HttpStatusCode.Forbidden => "Accès refusé.",
            HttpStatusCode.TooManyRequests => "Trop de tentatives, réessayez dans une minute.",
            _ => "Une erreur est survenue."
        };
        try
        {
            var doc = await r.Content.ReadFromJsonAsync<JsonElement>();
            if (doc.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
            {
                var first = errs.EnumerateObject().FirstOrDefault().Value;
                if (first.ValueKind == JsonValueKind.Array && first.GetArrayLength() > 0) msg = first[0].GetString() ?? msg;
            }
            else if (doc.TryGetProperty("title", out var t)) msg = t.GetString() ?? msg;
        }
        catch { /* corps non JSON */ }
        return new(false, msg);
    }
}