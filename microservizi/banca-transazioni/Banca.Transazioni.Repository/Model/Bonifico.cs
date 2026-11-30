using Banca.Transazioni.Shared;

namespace Banca.Transazioni.Repository.Model;

/// <summary>
/// Entità di persistenza mappata sulla tabella Bonifici in BancaTransazioniDb.
/// </summary>
public class Bonifico
{
    public Guid Id { get; set; }
    public string IbanOrigine { get; set; } = string.Empty;
    public string IbanDestinazione { get; set; } = string.Empty;
    public decimal Importo { get; set; }
    public string Causale { get; set; } = string.Empty;
    public StatiBonifico Stato { get; set; }
}
