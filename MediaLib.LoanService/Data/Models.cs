using Microsoft.EntityFrameworkCore;
namespace MediaLib.LoanService.Data;

public class Emprunt
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public string LivreTitre { get; set; } = "";
    public string UtilisateurId { get; set; } = "";
    public string UtilisateurEmail { get; set; } = "";
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
}

public class LoanDbContext : DbContext
{
    public LoanDbContext(DbContextOptions<LoanDbContext> o) : base(o) { }
    public DbSet<Emprunt> Emprunts => Set<Emprunt>();
}