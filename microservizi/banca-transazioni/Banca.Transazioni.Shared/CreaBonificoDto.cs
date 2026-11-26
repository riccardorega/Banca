using System.ComponentModel.DataAnnotations;

namespace Banca.Transazioni.Shared;

/// <summary>
/// DTO di richiesta per la creazione di un nuovo bonifico.
/// </summary>
public class CreaBonificoDto
{
    [Required(ErrorMessage = "L'IBAN di origine è obbligatorio")]
    [StringLength(27, MinimumLength = 15, ErrorMessage = "L'IBAN di origine deve essere compreso tra 15 e 27 caratteri")]
    public string IbanOrigine { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'IBAN di destinazione è obbligatorio")]
    [StringLength(27, MinimumLength = 15, ErrorMessage = "L'IBAN di destinazione deve essere compreso tra 15 e 27 caratteri")]
    public string IbanDestinazione { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "L'importo del bonifico deve essere maggiore di zero")]
    public decimal Importo { get; set; }

    [Required(ErrorMessage = "La causale del bonifico è obbligatoria")]
    [StringLength(255, ErrorMessage = "La causale non può superare i 255 caratteri")]
    public string Causale { get; set; } = string.Empty;
}
