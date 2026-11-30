
namespace Banca.Transazioni.Shared;

/// <summary>
/// DTO di richiesta per la creazione di un nuovo bonifico.
/// </summary>
public class InsertBonificoDto
{
    public string IbanOrigine { get; set; } = string.Empty;

    public string IbanDestinazione { get; set; } = string.Empty;

     public decimal Importo { get; set; }
     public string Causale { get; set; } = string.Empty;
}
