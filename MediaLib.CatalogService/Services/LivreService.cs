using MediaLib.CatalogService.Data;
using MediaLib.Common;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;
namespace MediaLib.CatalogService.Services;

public interface ILivreService
{
    Task<PagedResult<LivreDto>> ListerAsync(string? recherche, int? categorieId, string? tri, int page, int taille);
    Task<LivreDto> ObtenirAsync(int id);
    Task<LivreDto> CreerAsync(LivreSaveDto dto);
    Task ModifierAsync(int id, LivreSaveDto dto);
    Task SupprimerAsync(int id);
    Task<LivreDto> ReserverAsync(int id);
    Task LibererAsync(int id);
}

public class LivreService : ILivreService
{
    private readonly CatalogDbContext _db;
    public LivreService(CatalogDbContext db) => _db = db;

    private static LivreDto ToDto(Livre l) => new()
    {
        Id = l.Id,
        Titre = l.Titre,
        ISBN = l.ISBN,
        Resume = l.Resume,
        AnneePublication = l.AnneePublication,
        NombreExemplaires = l.NombreExemplaires,
        NombreDisponibles = l.NombreDisponibles,
        CouvertureUrl = l.CouvertureUrl,
        AuteurId = l.AuteurId,
        AuteurNom = $"{l.Auteur.Prenom} {l.Auteur.Nom}",
        CategorieId = l.CategorieId,
        CategorieLibelle = l.Categorie.Libelle
    };

    private IQueryable<Livre> Livres => _db.Livres.Include(l => l.Auteur).Include(l => l.Categorie);

    public async Task<PagedResult<LivreDto>> ListerAsync(string? recherche, int? categorieId, string? tri, int page, int taille)
    {
        page = Math.Max(1, page); taille = Math.Clamp(taille, 1, 50);
        var q = Livres.AsQueryable();
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var r = recherche.Trim();
            q = q.Where(l => l.Titre.Contains(r) || l.Auteur.Nom.Contains(r) || l.Auteur.Prenom.Contains(r));
        }
        if (categorieId.HasValue) q = q.Where(l => l.CategorieId == categorieId);

        q = tri switch
        {
            "titre" => q.OrderBy(l => l.Titre),
            "titre_desc" => q.OrderByDescending(l => l.Titre),
            "annee" => q.OrderByDescending(l => l.AnneePublication),
            _ => q.OrderByDescending(l => l.DateAjout)
        };

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * taille).Take(taille).ToListAsync();
        return new PagedResult<LivreDto> { Items = items.Select(ToDto).ToList(), Page = page, PageSize = taille, TotalCount = total };
    }

    public async Task<LivreDto> ObtenirAsync(int id)
        => ToDto(await Livres.FirstOrDefaultAsync(l => l.Id == id) ?? throw new NotFoundException("Livre introuvable."));

    public async Task<LivreDto> CreerAsync(LivreSaveDto dto)
    {
        if (await _db.Livres.AnyAsync(l => l.ISBN == dto.ISBN)) throw new ConflictException("Cet ISBN existe déjà.");
        await VerifierRefs(dto);
        var l = new Livre
        {
            Titre = dto.Titre,
            ISBN = dto.ISBN,
            Resume = dto.Resume,
            AnneePublication = dto.AnneePublication,
            NombreExemplaires = dto.NombreExemplaires,
            NombreDisponibles = dto.NombreExemplaires,
            CouvertureUrl = dto.CouvertureUrl,
            AuteurId = dto.AuteurId,
            CategorieId = dto.CategorieId,
            DateAjout = DateTime.UtcNow
        };
        _db.Livres.Add(l);
        await _db.SaveChangesAsync();
        return await ObtenirAsync(l.Id);
    }

    public async Task ModifierAsync(int id, LivreSaveDto dto)
    {
        var l = await _db.Livres.FindAsync(id) ?? throw new NotFoundException("Livre introuvable.");
        if (await _db.Livres.AnyAsync(x => x.ISBN == dto.ISBN && x.Id != id)) throw new ConflictException("Cet ISBN existe déjà.");
        await VerifierRefs(dto);

        var enCours = l.NombreExemplaires - l.NombreDisponibles;
        if (dto.NombreExemplaires < enCours)
            throw new BadRequestException($"Il y a {enCours} exemplaires actuellement empruntés.");

        l.Titre = dto.Titre; l.ISBN = dto.ISBN; l.Resume = dto.Resume; l.AnneePublication = dto.AnneePublication;
        l.CouvertureUrl = dto.CouvertureUrl; l.AuteurId = dto.AuteurId; l.CategorieId = dto.CategorieId;
        l.NombreExemplaires = dto.NombreExemplaires;
        l.NombreDisponibles = dto.NombreExemplaires - enCours;
        await _db.SaveChangesAsync();
    }

    public async Task SupprimerAsync(int id)
    {
        var l = await _db.Livres.FindAsync(id) ?? throw new NotFoundException("Livre introuvable.");
        if (l.NombreDisponibles < l.NombreExemplaires) throw new ConflictException("Des exemplaires sont encore empruntés.");
        _db.Livres.Remove(l);
        await _db.SaveChangesAsync();
    }

    public async Task<LivreDto> ReserverAsync(int id)
    {
        var l = await Livres.FirstOrDefaultAsync(x => x.Id == id) ?? throw new NotFoundException("Livre introuvable.");
        if (l.NombreDisponibles <= 0) throw new ConflictException("Aucun exemplaire disponible.");
        l.NombreDisponibles--;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { throw new ConflictException("Le stock vient de changer, réessayez."); }
        return ToDto(l);
    }

    public async Task LibererAsync(int id)
    {
        var l = await _db.Livres.FindAsync(id) ?? throw new NotFoundException("Livre introuvable.");
        if (l.NombreDisponibles < l.NombreExemplaires) l.NombreDisponibles++;
        await _db.SaveChangesAsync();
    }

    private async Task VerifierRefs(LivreSaveDto dto)
    {
        if (!await _db.Auteurs.AnyAsync(a => a.Id == dto.AuteurId)) throw new BadRequestException("Auteur inconnu.");
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategorieId)) throw new BadRequestException("Catégorie inconnue.");
    }
}