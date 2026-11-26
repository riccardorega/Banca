namespace Banca.Transazioni.Repository.Model;

/// <summary>
/// Entità di persistenza mappata sulla tabella TransactionalOutbox in BancaTransazioniDb.
/// </summary>
public class TransactionalOutboxRecord
{
    public long Id { get; set; }
    public string Tabella { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public string Messaggio { get; set; } = string.Empty;
}
