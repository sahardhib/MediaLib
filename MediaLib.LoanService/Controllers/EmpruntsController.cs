using MediaLib.Common;
using MediaLib.LoanService.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
namespace MediaLib.LoanService.Controllers;

[ApiController, Route("api/emprunts")]
public class EmpruntsController : ControllerBase
{
    private readonly IEmpruntService _svc;
    public EmpruntsController(IEmpruntService svc) => _svc = svc;

    [HttpPost, Authorize(Policy = Policies.PeutEmprunter)]
    [SwaggerOperation(Summary = "Emprunter un livre", OperationId = "Emprunter")]
    [ProducesResponseType(typeof(EmpruntDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<EmpruntDto>> Post(EmprunterDto dto)
    {
        var e = await _svc.EmprunterAsync(User.GetUserId(), User.GetEmail(), dto.LivreId);
        return CreatedAtAction(nameof(GetById), new { id = e.Id }, e);
    }

    [HttpGet("moi"), Authorize(Policy = Policies.PeutEmprunter)]
    [SwaggerOperation(Summary = "Mes emprunts (en cours + historique)", OperationId = "MesEmprunts")]
    [ProducesResponseType(typeof(List<EmpruntDto>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<List<EmpruntDto>>> Moi() => Ok(await _svc.MesEmpruntsAsync(User.GetUserId()));

    [HttpGet("{id:int}"), Authorize(Policy = Policies.PeutEmprunter)]
    [SwaggerOperation(Summary = "Détail d'un emprunt (propriétaire ou bibliothécaire)", OperationId = "GetEmprunt")]
    [ProducesResponseType(typeof(EmpruntDto), 200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<EmpruntDto>> GetById(int id)
    {
        var e = await _svc.ObtenirAsync(id);
        if (e.UtilisateurId != User.GetUserId() && !User.IsStaff()) return Forbid();
        return Ok(e);
    }

    [HttpPost("{id:int}/retour"), Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Enregistrer un retour", OperationId = "RetourEmprunt")]
    [ProducesResponseType(typeof(EmpruntDto), 200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<EmpruntDto>> Retour(int id) => Ok(await _svc.RetourAsync(id));

    [HttpGet, Authorize(Policy = Policies.PeutGererCatalogue)]
    [SwaggerOperation(Summary = "Tous les emprunts (filtre enRetard=true)", OperationId = "GetEmprunts")]
    [ProducesResponseType(typeof(List<EmpruntDto>), 200)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<List<EmpruntDto>>> Get([FromQuery] bool? enRetard) => Ok(await _svc.ListerAsync(enRetard));
}