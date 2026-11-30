using Banca.Transazioni.Repository.Abstraction;
using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Banca.Transazioni.Repository;

/// <summary>
/// Implementazione del layer di persistenza per BancaTransazioniDb con supporto a transazioni locali atomiche.
/// </summary>
public class Repository(BonificiDbContext dbContext, ILogger<Repository> logger) : IRepository
{
    public async Task<Bonifico?> GetBonificoByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Bonifici
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    

    public async Task AddBonificoAsync(Bonifico bonifico, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bonifico);
        await dbContext.Bonifici.AddAsync(bonifico, cancellationToken);
    }

    public async Task AddOutboxRecordAsync(TransactionalOutbox outboxRecord, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(outboxRecord);
        await dbContext.TransactionalOutbox.AddAsync(outboxRecord, cancellationToken);
    }

    public async Task InserisciBonificoConOutboxAsync(Bonifico bonifico, TransactionalOutbox outboxRecord, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bonifico);
        ArgumentNullException.ThrowIfNull(outboxRecord);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await dbContext.Bonifici.AddAsync(bonifico, cancellationToken);
            await dbContext.TransactionalOutbox.AddAsync(outboxRecord, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("Bonifico {BonificoId} e record outbox inseriti con successo in transazione atomica", bonifico.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Errore durante l'inserimento atomico di bonifico {BonificoId} e record outbox", bonifico.Id);
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }


    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }

    #region TransactionalOutbox

    public async Task<IEnumerable<TransactionalOutbox>> GetAllTransactionalOutboxAsync(CancellationToken cancellationToken = default) => await dbContext.TransactionalOutbox.ToListAsync(cancellationToken);

    public async Task<TransactionalOutbox?> GetTransactionalOutboxByKeyAsync(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.TransactionalOutbox.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task DeleteTransactionalOutboxAsync(long id, CancellationToken cancellationToken = default)
    {
        dbContext.TransactionalOutbox.Remove(
            (await GetTransactionalOutboxByKeyAsync(id, cancellationToken)) ??
            throw new ArgumentException($"TransactionalOutbox con id {id} non trovato", nameof(id)));
    }

    public async Task InsertTransactionalOutboxAsync(TransactionalOutbox transactionalOutbox, CancellationToken cancellationToken = default)
    {
        await dbContext.TransactionalOutbox.AddAsync(transactionalOutbox, cancellationToken);
    }

    public async Task BeginTransactionAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await action(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    public async Task<Bonifico> CreateBonificoAsync(InsertBonificoDto insertBonificoDto, CancellationToken cancellationToken = default)
    {
        var bonifico = new Bonifico
        {
            Id = Guid.NewGuid(),
            IbanOrigine = insertBonificoDto.IbanOrigine.Trim(),
            IbanDestinazione = insertBonificoDto.IbanDestinazione.Trim(),
            Importo = insertBonificoDto.Importo,
            Causale = insertBonificoDto.Causale.Trim(),
            Stato = StatiBonifico.InElaborazione
        };

        await dbContext.Bonifici.AddAsync(bonifico, cancellationToken);
        return bonifico;
    }
    #endregion
}
