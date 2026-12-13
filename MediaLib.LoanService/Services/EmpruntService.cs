using MediaLib.Common;
using MediaLib.LoanService.Data;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;
namespace MediaLib.LoanService.Services;

public interface IEmpruntService
{
    Task<EmpruntDto> EmprunterAsync(string userId, string email, int livreId);
    Task<List<EmpruntDto>> MesEmpruntsAsync(string userId);
    Task<EmpruntDto> ObtenirAsync(int id);
    Task<EmpruntDto> RetourAsync(int id);
    Task<List<EmpruntDto>> ListerAsync(bool? enRetard);
}

public class EmpruntService : IEmpruntService
{
    public const int MaxEmprunts = 5;
    public const int DureeJours = 21;
    private readonly LoanDbContext _db;
    private readonly ICatalogClient _catalog;
    public EmpruntService(LoanDbContext db, ICatalogClient catalog) => (_db, _catalog) = (db, catalog);

    private static EmpruntDto ToDto(Emprunt e) => new()
    {
        Id = e.Id,
        LivreId = e.LivreId,
        LivreTitre = e.LivreTitre,
        UtilisateurId = e.UtilisateurId,
        UtilisateurEmail = e.UtilisateurEmail,
        DateEmprunt = e.DateEmprunt,
        DateRetourPrevue = e.DateRetourPrevue,
        DateRetourEffective = e.DateRetourEffective
    };

    public async Task<EmpruntDto> EmprunterAsync(string userId, string email, int livreId)
    {
        var enCours = _db.Emprunts.Where(e => e.UtilisateurId == userId && e.DateRetourEffective == null);
        if (await enCours.CountAsync() >= MaxEmprunts)
            throw new ConflictException($"Limite de {MaxEmprunts} emprunts en cours atteinte.");
        if (await enCours.AnyAsync(e => e.LivreId == livreId))
            throw new ConflictException("Vous avez déjà emprunté ce livre.");

        var livre = await _catalog.ReserverAsync(livreId);   // 404 / 409 si indisponible

        var now = DateTime.UtcNow;
        var emprunt = new Emprunt
        {
            LivreId = livreId,
            LivreTitre = livre.Titre,
            UtilisateurId = userId,
            UtilisateurEmail = email,
            DateEmprunt = now,
            DateRetourPrevue = now.AddDays(DureeJours)
        };
        try
        {
            _db.Emprunts.Add(emprunt);
            await _db.SaveChangesAsync();
        }
        catch
        {
            await _catalog.LibererAsync(livreId);   // compensation
            throw;
        }
        return ToDto(emprunt);
    }

    public async Task<List<EmpruntDto>> MesEmpruntsAsync(string userId)
        => (await _db.Emprunts.Where(e => e.UtilisateurId == userId).OrderByDescending(e => e.DateEmprunt).ToListAsync())
           .Select(ToDto).ToList();

    public async Task<EmpruntDto> ObtenirAsync(int id)
        => ToDto(await _db.Emprunts.FindAsync(id) ?? throw new NotFoundException("Emprunt introuvable."));

    public async Task<EmpruntDto> RetourAsync(int id)
    {
        var e = await _db.Emprunts.FindAsync(id) ?? throw new NotFoundException("Emprunt introuvable.");
        if (e.DateRetourEffective != null) throw new ConflictException("Ce livre a déjà été rendu.");
        e.DateRetourEffective = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _catalog.LibererAsync(e.LivreId);
        return ToDto(e);
    }

    public async Task<List<EmpruntDto>> ListerAsync(bool? enRetard)
    {
        var q = _db.Emprunts.AsQueryable();
        if (enRetard == true)
        {
            var now = DateTime.UtcNow;
            q = q.Where(e => e.DateRetourEffective == null && e.DateRetourPrevue < now);
        }
        return (await q.OrderByDescending(e => e.DateEmprunt).ToListAsync()).Select(ToDto).ToList();
    }
}