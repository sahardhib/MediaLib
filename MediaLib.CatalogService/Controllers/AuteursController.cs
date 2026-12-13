using MediaLib.CatalogService.Data;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
namespace MediaLib.CatalogService.Controllers;

[ApiController, Route("api/auteurs")]
public class AuteursController : ControllerBase
{
    private readonly CatalogDbContext _db;
    public AuteursController(CatalogDbContext db) => _db = db;

    [HttpGet, AllowAnonymous]
    [SwaggerOperation(Summary = "Liste des auteurs", OperationId = "GetAuteurs")]
    [ProducesResponseType(typeof(List<AuteurDto>), 200)]
    public async Task<ActionResult<List<AuteurDto>>> Get() =>
        await _db.Auteurs.OrderBy(a => a.Nom).Select(a => new AuteurDto { Id = a.Id, Nom = a.Nom, Prenom = a.Prenom, Biographie = a.Biographie }).ToListAsync();

    [HttpGet("{id:int}"), AllowAnonymous]
    [SwaggerOperation(Summary = "Détail d'un auteur", OperationId = "GetAuteur")]
    [ProducesResponseType(typeof(AuteurDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<AuteurDto>> GetById(int id)
    {
        var a = await _db.Auteurs.FindAsync(id);
        return a is null ? NotFound() : new AuteurDto { Id = a.Id, Nom = a.Nom, Prenom = a.Prenom, Biographie = a.Biographie };
    }

    [HttpPost, Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Crée un auteur", OperationId = "CreerAuteur")]
    [ProducesResponseType(typeof(AuteurDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<AuteurDto>> Post(AuteurDto dto)
    {
        var a = new Auteur { Nom = dto.Nom, Prenom = dto.Prenom, Biographie = dto.Biographie };
        _db.Auteurs.Add(a); await _db.SaveChangesAsync();
        dto.Id = a.Id;
        return CreatedAtAction(nameof(GetById), new { id = a.Id }, dto);
    }

    [HttpPut("{id:int}"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Modifie un auteur", OperationId = "ModifierAuteur")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Put(int id, AuteurDto dto)
    {
        var a = await _db.Auteurs.FindAsync(id);
        if (a is null) return NotFound();
        a.Nom = dto.Nom; a.Prenom = dto.Prenom; a.Biographie = dto.Biographie;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Supprime un auteur (interdit s'il a des livres)", OperationId = "SupprimerAuteur")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Auteurs.FindAsync(id);
        if (a is null) return NotFound();
        if (await _db.Livres.AnyAsync(l => l.AuteurId == id)) return Conflict("Cet auteur est lié à au moins un livre.");
        _db.Auteurs.Remove(a); await _db.SaveChangesAsync();
        return NoContent();
    }
}