using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MediaLib.AuthService.Data;
using MediaLib.Common;
using MediaLib.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace MediaLib.AuthService.Services;

public class TokenService
{
    private readonly JwtSettings _jwt;
    private readonly AuthDbContext _db;
    private readonly UserManager<Utilisateur> _users;

    public TokenService(IOptions<JwtSettings> jwt, AuthDbContext db, UserManager<Utilisateur> users)
        => (_jwt, _db, _users) = (jwt.Value, db, users);

    public async Task<AuthResponseDto> CreerAsync(Utilisateur u)
    {
        var roles = await _users.GetRolesAsync(u);
        var claims = new List<Claim>
        {
            new("sub", u.Id), new("email", u.Email!),
            new("name", $"{u.Prenom} {u.Nom}"), new("jti", Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim("role", r)));

        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)), SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);
        var jwt = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expires, signingCredentials: creds);

        var rt = new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            UserId = u.Id,
            ExpiresUtc = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays)
        };
        _db.RefreshTokens.Add(rt);
        await _db.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(jwt),
            RefreshToken = rt.Token,
            ExpirationUtc = expires
        };
    }

    public async Task<AuthResponseDto?> RenouvelerAsync(string refreshToken)
    {
        var rt = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (rt is null || rt.Revoked || rt.ExpiresUtc < DateTime.UtcNow) return null;
        var user = await _users.FindByIdAsync(rt.UserId);
        if (user is null || await _users.IsLockedOutAsync(user)) return null;

        rt.Revoked = true;                    // rotation du refresh token
        await _db.SaveChangesAsync();
        return await CreerAsync(user);
    }

    public async Task RevoquerAsync(string refreshToken)
    {
        var rt = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (rt is null) return;
        rt.Revoked = true;
        await _db.SaveChangesAsync();
    }
}