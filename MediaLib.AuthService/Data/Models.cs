using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace MediaLib.AuthService.Data;

public class Utilisateur : IdentityUser
{
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
}

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = "";
    public string UserId { get; set; } = "";
    public DateTime ExpiresUtc { get; set; }
    public bool Revoked { get; set; }
}

public class AuthDbContext : IdentityDbContext<Utilisateur>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> o) : base(o) { }
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
}