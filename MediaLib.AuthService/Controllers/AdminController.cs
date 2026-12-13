using MediaLib.AuthService.Data;
using MediaLib.Common;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
namespace MediaLib.AuthService.Controllers;

[ApiController, Route("api/admin/utilisateurs"), Authorize(Policy = Policies.EstAdmin)]
public class AdminController : ControllerBase
{
    private readonly UserManager<Utilisateur> _users;
    public AdminController(UserManager<Utilisateur> users) => _users = users;

    [HttpGet]
    [SwaggerOperation(Summary = "Liste des utilisateurs", OperationId = "GetUtilisateurs")]
    [ProducesResponseType(typeof(List<UtilisateurDto>), 200)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<List<UtilisateurDto>>> Get()
    {
        var list = new List<UtilisateurDto>();
        foreach (var u in await _users.Users.OrderBy(u => u.Email).ToListAsync())
            list.Add(new UtilisateurDto
            {
                Id = u.Id,
                Email = u.Email!,
                Nom = u.Nom,
                Prenom = u.Prenom,
                DateInscription = u.DateInscription,
                Role = (await _users.GetRolesAsync(u)).FirstOrDefault() ?? "",
                EstActif = !(await _users.IsLockedOutAsync(u))
            });
        return list;
    }

    [HttpPut("{id}/role")]
    [SwaggerOperation(Summary = "Change le rôle d'un utilisateur", OperationId = "ChangerRole")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> ChangerRole(string id, ChangerRoleDto dto)
    {
        if (dto.Role is not (Roles.Membre or Roles.Bibliothecaire or Roles.Admin)) return BadRequest("Rôle inconnu.");
        if (id == User.GetUserId()) return Conflict("Vous ne pouvez pas modifier votre propre rôle.");
        var u = await _users.FindByIdAsync(id);
        if (u is null) return NotFound();
        await _users.RemoveFromRolesAsync(u, await _users.GetRolesAsync(u));
        await _users.AddToRoleAsync(u, dto.Role);
        return NoContent();
    }

    [HttpPut("{id}/activation")]
    [SwaggerOperation(Summary = "Active ou désactive un compte", OperationId = "ActiverCompte")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Activation(string id, ActivationDto dto)
    {
        if (id == User.GetUserId()) return Conflict("Vous ne pouvez pas désactiver votre propre compte.");
        var u = await _users.FindByIdAsync(id);
        if (u is null) return NotFound();
        await _users.SetLockoutEnabledAsync(u, true);
        await _users.SetLockoutEndDateAsync(u, dto.Actif ? null : DateTimeOffset.MaxValue);
        if (dto.Actif) await _users.ResetAccessFailedCountAsync(u);
        return NoContent();
    }
}