using System.ComponentModel.DataAnnotations;

namespace Banca.Conti.Shared;

public class ClienteDto
{
    [Required(ErrorMessage = "Il codice fiscale è obbligatorio")]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "Il codice fiscale deve essere di 16 caratteri")]
    public string CodiceFiscale { get; set; } = string.Empty;

    [Required(ErrorMessage = "Il nome è obbligatorio")]
    [StringLength(100, ErrorMessage = "Il nome non può superare i 100 caratteri")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Il cognome è obbligatorio")]
    [StringLength(100, ErrorMessage = "Il cognome non può superare i 100 caratteri")]
    public string Cognome { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email è obbligatoria")]
    [EmailAddress(ErrorMessage = "Formato email non valido")]
    [StringLength(150, ErrorMessage = "L'email non può superare i 150 caratteri")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Il recapito telefonico è obbligatorio")]
    [StringLength(30, ErrorMessage = "Il recapito telefonico non può superare i 30 caratteri")]
    public string Telefono { get; set; } = string.Empty;
}

