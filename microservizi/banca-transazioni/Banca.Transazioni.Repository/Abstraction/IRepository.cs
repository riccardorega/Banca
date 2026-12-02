using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using Microsoft.EntityFrameworkCore.Storage;

namespace Banca.Transazioni.Repository.Abstraction;

/// <summary>
/// Interfaccia del layer di persistenza per il microservizio Transazioni.
/// </summary>
public interface IRepository
{
    Task BeginTransactionAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<Bonifico> CreateBonificoAsync(InsertBonificoDto insertBonificoDto, CancellationToken cancellationToken = default);

    Task<Bonifico?> GetBonificoByIdAsync(Guid id, CancellationToken cancellationToken = default);



    #region TransactionalOutbox

    Task<IEnumerable<TransactionalOutbox>> GetAllTransactionalOutboxAsync(CancellationToken cancellationToken = default);

    Task<TransactionalOutbox?> GetTransactionalOutboxByKeyAsync(long id, CancellationToken cancellationToken = default);

    Task DeleteTransactionalOutboxAsync(long id, CancellationToken cancellationToken = default);

    Task InsertTransactionalOutboxAsync(TransactionalOutbox transactionalOutbox, CancellationToken cancellationToken = default);

    #endregion
   
   
    
    
}
