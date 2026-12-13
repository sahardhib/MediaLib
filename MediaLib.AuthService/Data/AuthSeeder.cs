using MediaLib.Shared;
using Microsoft.AspNetCore.Identity;
namespace MediaLib.AuthService.Data;

public static class AuthSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<Utilisateur>>();

        foreach (var r in new[] { Roles.Membre, Roles.Bibliothecaire, Roles.Admin })
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

        await Creer(users, "membre@medialib.com", "Membre123", "Martin", "Alice", Roles.Membre);
        await Creer(users, "biblio@medialib.com", "Biblio123", "Durand", "Bruno", Roles.Bibliothecaire);
        await Creer(users, "admin@medialib.com", "Admin1234", "Admin", "Super", Roles.Admin);
    }

    private static async Task Creer(UserManager<Utilisateur> um, string email, string pwd, string nom, string prenom, string role)
    {
        if (await um.FindByEmailAsync(email) != null) return;
        var u = new Utilisateur { UserName = email, Email = email, Nom = nom, Prenom = prenom, EmailConfirmed = true };
        var res = await um.CreateAsync(u, pwd);
        if (res.Succeeded) await um.AddToRoleAsync(u, role);
    }
}