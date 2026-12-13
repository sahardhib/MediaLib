using Microsoft.EntityFrameworkCore;
namespace MediaLib.CatalogService.Data;

public class Auteur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string? Biographie { get; set; }
    public List<Livre> Livres { get; set; } = new();
}
public class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; } = "";
    public List<Livre> Livres { get; set; } = new();
}
public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public string ISBN { get; set; } = "";
    public string? Resume { get; set; }
    public int AnneePublication { get; set; }
    public int NombreExemplaires { get; set; }
    public int NombreDisponibles { get; set; }
    public string? CouvertureUrl { get; set; }
    public DateTime DateAjout { get; set; }
    public int AuteurId { get; set; }
    public Auteur Auteur { get; set; } = null!;
    public int CategorieId { get; set; }
    public Categorie Categorie { get; set; } = null!;
}

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> o) : base(o) { }
    public DbSet<Livre> Livres => Set<Livre>();
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Categorie> Categories => Set<Categorie>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Livre>(e =>
        {
            e.HasIndex(l => l.ISBN).IsUnique();
            e.Property(l => l.NombreDisponibles).IsConcurrencyToken(); // évite les doubles réservations
            e.HasOne(l => l.Auteur).WithMany(a => a.Livres).HasForeignKey(l => l.AuteurId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.Categorie).WithMany(c => c.Livres).HasForeignKey(l => l.CategorieId).OnDelete(DeleteBehavior.Restrict);
        });

        var noms = new[] { "Hugo", "Camus", "Zola", "Duras", "Verne", "Flaubert", "Sand", "Balzac", "Yourcenar", "Saint-Exupéry" };
        var prenoms = new[] { "Victor", "Albert", "Émile", "Marguerite", "Jules", "Gustave", "George", "Honoré de", "Marguerite", "Antoine de" };
        var cats = new[] { "Roman", "Science-fiction", "Policier", "Histoire", "Jeunesse" };

        b.Entity<Auteur>().HasData(Enumerable.Range(1, 10).Select(i => new Auteur
        { Id = i, Nom = noms[i - 1], Prenom = prenoms[i - 1], Biographie = $"Biographie de {prenoms[i - 1]} {noms[i - 1]}." }));
        b.Entity<Categorie>().HasData(Enumerable.Range(1, 5).Select(i => new Categorie { Id = i, Libelle = cats[i - 1] }));
        b.Entity<Livre>().HasData(Enumerable.Range(1, 30).Select(i => new Livre
        {
            Id = i,
            Titre = $"Titre du livre n°{i}",
            ISBN = $"978200000{i:D4}",
            Resume = "Résumé du livre de démonstration.",
            AnneePublication = 1950 + i,
            NombreExemplaires = 3,
            NombreDisponibles = 3,
            AuteurId = (i - 1) % 10 + 1,
            CategorieId = (i - 1) % 5 + 1,
            DateAjout = new DateTime(2024, 1, 1).AddDays(i)
        }));
    }
}