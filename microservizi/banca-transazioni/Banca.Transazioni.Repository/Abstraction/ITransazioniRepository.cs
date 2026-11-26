using Banca.Transazioni.Repository.Model;
using Microsoft.EntityFrameworkCore.Storage;

namespace Banca.Transazioni.Repository.Abstraction;

/// <summary>
/// Interfaccia del layer di persistenza per il microservizio Transazioni.
/// </summary>
public interface ITransazioniRepository
{
    Task<Bonifico?> GetBonificoByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Bonifico>> GetBonificiByIbanAsync(string iban, CancellationToken cancellationToken = default);
    Task AddBonificoAsync(Bonifico bonifico, CancellationToken cancellationToken = default);
    Task AddOutboxRecordAsync(TransactionalOutboxRecord outboxRecord, CancellationToken cancellationToken = default);
    Task InserisciBonificoConOutboxAsync(Bonifico bonifico, TransactionalOutboxRecord outboxRecord, CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
