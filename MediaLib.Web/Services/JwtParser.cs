using System.Security.Claims;
using System.Text.Json;
namespace MediaLib.Web.Services;

public static class JwtParser
{
    public static IEnumerable<Claim> Parse(string jwt)
    {
        var payload = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(Convert.FromBase64String(payload))!;

        foreach (var (key, value) in dict)
        {
            if (key == "role")
            {
                if (value.ValueKind == JsonValueKind.Array)
                    foreach (var r in value.EnumerateArray()) yield return new Claim(ClaimTypes.Role, r.GetString()!);
                else yield return new Claim(ClaimTypes.Role, value.GetString()!);
            }
            else yield return new Claim(key, value.ToString());
        }
    }

    public static DateTime GetExpiry(string jwt)
    {
        var exp = Parse(jwt).FirstOrDefault(c => c.Type == "exp")?.Value;
        return exp is null ? DateTime.MinValue : DateTimeOffset.FromUnixTimeSeconds(long.Parse(exp)).UtcDateTime;
    }
}