using System.ComponentModel.DataAnnotations;
namespace MediaLib.Shared;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

// ---------- Auth ----------
public class InscriptionDto
{
    [Required(ErrorMessage = "L'e-mail est obligatoire"), EmailAddress]
    public string Email { get; set; } = "";
    [Required, StringLength(100)] public string Nom { get; set; } = "";
    [Required, StringLength(100)] public string Prenom { get; set; } = "";
    [Required, MinLength(8, ErrorMessage = "8 caractères minimum")]
    public string MotDePasse { get; set; } = "";
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe diffèrent")]
    public string ConfirmationMotDePasse { get; set; } = "";
}
public class ConnexionDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string MotDePasse { get; set; } = "";
}
public class AuthResponseDto
{
    public string AccessToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public DateTime ExpirationUtc { get; set; }
}
public class RefreshDto { [Required] public string RefreshToken { get; set; } = ""; }
public class UtilisateurDto
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Role { get; set; } = "";
    public bool EstActif { get; set; }
    public DateTime DateInscription { get; set; }
}
public class ChangerRoleDto { [Required] public string Role { get; set; } = ""; }
public class ActivationDto { public bool Actif { get; set; } }

// ---------- Catalogue ----------
public class AuteurDto
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nom { get; set; } = "";
    [Required, StringLength(100)] public string Prenom { get; set; } = "";
    [StringLength(2000)] public string? Biographie { get; set; }
}
public class CategorieDto
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Libelle { get; set; } = "";
}
public class LivreDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public string ISBN { get; set; } = "";
    public string? Resume { get; set; }
    public int AnneePublication { get; set; }
    public int NombreExemplaires { get; set; }
    public int NombreDisponibles { get; set; }
    public string? CouvertureUrl { get; set; }
    public int AuteurId { get; set; }
    public string AuteurNom { get; set; } = "";
    public int CategorieId { get; set; }
    public string CategorieLibelle { get; set; } = "";
}
public class LivreSaveDto
{
    [Required, StringLength(200)] public string Titre { get; set; } = "";
    [Required, RegularExpression(@"^(\d{9}[\dXx]|\d{13})$", ErrorMessage = "ISBN invalide (10 ou 13 caractères)")]
    public string ISBN { get; set; } = "";
    [StringLength(4000)] public string? Resume { get; set; }
    [Range(1000, 2100)] public int AnneePublication { get; set; } = DateTime.Now.Year;
    [Range(1, 1000)] public int NombreExemplaires { get; set; } = 1;
    [Url] public string? CouvertureUrl { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un auteur")] public int AuteurId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une catégorie")] public int CategorieId { get; set; }
}

// ---------- Emprunts ----------
public class EmprunterDto { [Range(1, int.MaxValue)] public int LivreId { get; set; } }
public class EmpruntDto
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public string LivreTitre { get; set; } = "";
    public string UtilisateurId { get; set; } = "";
    public string UtilisateurEmail { get; set; } = "";
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
    public bool EnRetard => DateRetourEffective is null && DateRetourPrevue < DateTime.UtcNow;
}