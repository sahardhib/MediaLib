using MediaLib.CatalogService.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
namespace MediaLib.CatalogService.Controllers;

[ApiController, Route("api/livres")]
public class LivresController : ControllerBase
{
    private readonly ILivreService _svc;
    public LivresController(ILivreService svc) => _svc = svc;

    [HttpGet, AllowAnonymous]
    [SwaggerOperation(Summary = "Liste paginée (recherche titre/auteur, filtre catégorie, tri)", OperationId = "GetLivres")]
    [ProducesResponseType(typeof(PagedResult<LivreDto>), 200)]
    public async Task<ActionResult<PagedResult<LivreDto>>> Get([FromQuery] string? recherche, [FromQuery] int? categorieId,
        [FromQuery] string? tri, [FromQuery] int page = 1, [FromQuery] int taille = 9)
        => Ok(await _svc.ListerAsync(recherche, categorieId, tri, page, taille));

    [HttpGet("{id:int}"), AllowAnonymous]
    [SwaggerOperation(Summary = "Détail d'un livre", OperationId = "GetLivre")]
    [ProducesResponseType(typeof(LivreDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<LivreDto>> GetById(int id) => Ok(await _svc.ObtenirAsync(id));

    [HttpPost, Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Crée un livre", OperationId = "CreerLivre")]
    [ProducesResponseType(typeof(LivreDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<LivreDto>> Post(LivreSaveDto dto)
    {
        var l = await _svc.CreerAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = l.Id }, l);   // en-tête Location
    }

    [HttpPut("{id:int}"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Modifie un livre", OperationId = "ModifierLivre")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Put(int id, LivreSaveDto dto) { await _svc.ModifierAsync(id, dto); return NoContent(); }

    [HttpDelete("{id:int}"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Supprime un livre", OperationId = "SupprimerLivre")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(int id) { await _svc.SupprimerAsync(id); return NoContent(); }

    // --- Endpoints internes appelés par LoanService (le JWT de l'utilisateur est relayé) ---
    [HttpPost("{id:int}/reserver"), Authorize(Policy = Policies.PeutEmprunter)]
    [SwaggerOperation(Summary = "Décrémente le stock (usage interne)", OperationId = "ReserverLivre")]
    [ProducesResponseType(typeof(LivreDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<LivreDto>> Reserver(int id) => Ok(await _svc.ReserverAsync(id));

    [HttpPost("{id:int}/liberer"), Authorize(Policy = Policies.PeutEmprunter)]
    [SwaggerOperation(Summary = "Incrémente le stock (usage interne)", OperationId = "LibererLivre")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Liberer(int id) { await _svc.LibererAsync(id); return NoContent(); }
}