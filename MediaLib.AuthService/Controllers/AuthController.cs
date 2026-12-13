using MediaLib.AuthService.Data;
using MediaLib.AuthService.Services;
using MediaLib.Common;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
namespace MediaLib.AuthService.Controllers;

[ApiController, Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Utilisateur> _users;
    private readonly TokenService _tokens;
    public AuthController(UserManager<Utilisateur> users, TokenService tokens) => (_users, _tokens) = (users, tokens);

    [HttpPost("inscription"), AllowAnonymous]
    [SwaggerOperation(Summary = "Crée un compte (rôle Membre)", OperationId = "Inscription")]
    [ProducesResponseType(typeof(UtilisateurDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<UtilisateurDto>> Inscription(InscriptionDto dto)
    {
        var u = new Utilisateur { UserName = dto.Email, Email = dto.Email, Nom = dto.Nom, Prenom = dto.Prenom };
        var res = await _users.CreateAsync(u, dto.MotDePasse);
        if (!res.Succeeded)
        {
            foreach (var e in res.Errors) ModelState.AddModelError(e.Code, e.Description);
            return ValidationProblem(ModelState);
        }
        await _users.AddToRoleAsync(u, Roles.Membre);
        return Created("/api/auth/moi", await ToDto(u));
    }

    [HttpPost("connexion"), AllowAnonymous]
    [SwaggerOperation(Summary = "Connexion : renvoie access token + refresh token", OperationId = "Connexion")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<AuthResponseDto>> Connexion(ConnexionDto dto)
    {
        var u = await _users.FindByEmailAsync(dto.Email);
        if (u is null) return Problem(title: "Identifiants invalides.", statusCode: 401);
        if (await _users.IsLockedOutAsync(u))
            return Problem(title: "Compte verrouillé ou désactivé.", statusCode: 403);
        if (!await _users.CheckPasswordAsync(u, dto.MotDePasse))
        {
            await _users.AccessFailedAsync(u);   // verrouillage après 5 échecs
            return Problem(title: "Identifiants invalides.", statusCode: 401);
        }
        await _users.ResetAccessFailedCountAsync(u);
        return Ok(await _tokens.CreerAsync(u));
    }

    [HttpPost("refresh"), AllowAnonymous]
    [SwaggerOperation(Summary = "Renouvelle l'access token", OperationId = "Refresh")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshDto dto)
    {
        var r = await _tokens.RenouvelerAsync(dto.RefreshToken);
        return r is null ? Problem(title: "Refresh token invalide ou expiré.", statusCode: 401) : Ok(r);
    }

    [HttpPost("deconnexion"), AllowAnonymous]
    [SwaggerOperation(Summary = "Révoque le refresh token", OperationId = "Deconnexion")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Deconnexion(RefreshDto dto)
    {
        await _tokens.RevoquerAsync(dto.RefreshToken);
        return NoContent();
    }

    [HttpGet("moi"), Authorize]
    [SwaggerOperation(Summary = "Profil de l'utilisateur connecté", OperationId = "Moi")]
    [ProducesResponseType(typeof(UtilisateurDto), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<UtilisateurDto>> Moi()
    {
        var u = await _users.FindByIdAsync(User.GetUserId());
        return u is null ? NotFound() : Ok(await ToDto(u));
    }

    private async Task<UtilisateurDto> ToDto(Utilisateur u) => new()
    {
        Id = u.Id,
        Email = u.Email!,
        Nom = u.Nom,
        Prenom = u.Prenom,
        DateInscription = u.DateInscription,
        Role = (await _users.GetRolesAsync(u)).FirstOrDefault() ?? "",
        EstActif = !(await _users.IsLockedOutAsync(u))
    };
}