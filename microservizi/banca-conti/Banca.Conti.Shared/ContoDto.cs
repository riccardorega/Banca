using System.ComponentModel.DataAnnotations;

namespace Banca.Conti.Shared;



public class ContoDto
{
    public string Iban { get; set; } = string.Empty;
    public decimal Importo { get; set; }
    public string CodiceFiscaleCliente { get; set; } = string.Empty;
}

public class ApriContoDto
{
    [Required(ErrorMessage = "L'IBAN è obbligatorio")]
    [StringLength(27, MinimumLength = 15, ErrorMessage = "L'IBAN deve essere compreso tra 15 e 27 caratteri")]
    public string Iban { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "L'importo iniziale deve essere maggiore di zero")]
    public decimal Importo { get; set; }

    [Required(ErrorMessage = "Il codice fiscale del cliente intestatario è obbligatorio")]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "Il codice fiscale deve essere di 16 caratteri")]
    public string CodiceFiscaleCliente { get; set; } = string.Empty;
}

