namespace Banca.Conti.Repository.Model;

/// <summary>
/// DTO di lettura per la consultazione dei dettagli e dello stato di un bonifico.
/// </summary>
public class BonificoKafka
{
    public Guid Id { get; set; }
    public string IbanOrigine { get; set; } = string.Empty;
    public string IbanDestinazione { get; set; } = string.Empty;
    public decimal Importo { get; set; }
    public string Causale { get; set; } = string.Empty;
    public string Stato { get; set; } = string.Empty;
}
