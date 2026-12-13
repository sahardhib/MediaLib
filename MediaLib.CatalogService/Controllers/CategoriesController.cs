using MediaLib.CatalogService.Data;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
namespace MediaLib.CatalogService.Controllers;

[ApiController, Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly CatalogDbContext _db;
    public CategoriesController(CatalogDbContext db) => _db = db;

    [HttpGet, AllowAnonymous]
    [SwaggerOperation(Summary = "Liste des catégories", OperationId = "GetCategories")]
    [ProducesResponseType(typeof(List<CategorieDto>), 200)]
    public async Task<ActionResult<List<CategorieDto>>> Get() =>
        await _db.Categories.OrderBy(c => c.Libelle).Select(c => new CategorieDto { Id = c.Id, Libelle = c.Libelle }).ToListAsync();

    [HttpGet("{id:int}"), AllowAnonymous]
    [SwaggerOperation(Summary = "Détail d'une catégorie", OperationId = "GetCategorie")]
    [ProducesResponseType(typeof(CategorieDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<CategorieDto>> GetById(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        return c is null ? NotFound() : new CategorieDto { Id = c.Id, Libelle = c.Libelle };
    }

    [HttpPost, Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Crée une catégorie", OperationId = "CreerCategorie")]
    [ProducesResponseType(typeof(CategorieDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<CategorieDto>> Post(CategorieDto dto)
    {
        var c = new Categorie { Libelle = dto.Libelle };
        _db.Categories.Add(c); await _db.SaveChangesAsync();
        dto.Id = c.Id;
        return CreatedAtAction(nameof(GetById), new { id = c.Id }, dto);
    }

    [HttpPut("{id:int}"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Modifie une catégorie", OperationId = "ModifierCategorie")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Put(int id, CategorieDto dto)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();
        c.Libelle = dto.Libelle; await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Supprime une catégorie (interdit si liée à un livre)", OperationId = "SupprimerCategorie")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();
        if (await _db.Livres.AnyAsync(l => l.CategorieId == id)) return Conflict("Cette catégorie est liée à au moins un livre.");
        _db.Categories.Remove(c); await _db.SaveChangesAsync();
        return NoContent();
    }
}