using Banca.Transazioni.Repository.Abstraction;
using Banca.Transazioni.Repository.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Banca.Transazioni.Repository;

/// <summary>
/// Implementazione del layer di persistenza per BancaTransazioniDb con supporto a transazioni locali atomiche.
/// </summary>
public class TransazioniRepository(TransazioniDbContext dbContext, ILogger<TransazioniRepository> logger) : ITransazioniRepository
{
    public async Task<Bonifico?> GetBonificoByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Bonifici
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Bonifico>> GetBonificiByIbanAsync(string iban, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return [];
        }

        var normalizedIban = iban.Trim().ToUpperInvariant();
        return await dbContext.Bonifici
            .AsNoTracking()
            .Where(b => b.IbanOrigine == normalizedIban || b.IbanDestinazione == normalizedIban)
            .ToListAsync(cancellationToken);
    }

    public async Task AddBonificoAsync(Bonifico bonifico, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bonifico);
        await dbContext.Bonifici.AddAsync(bonifico, cancellationToken);
    }

    public async Task AddOutboxRecordAsync(TransactionalOutboxRecord outboxRecord, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(outboxRecord);
        await dbContext.TransactionalOutbox.AddAsync(outboxRecord, cancellationToken);
    }

    public async Task InserisciBonificoConOutboxAsync(Bonifico bonifico, TransactionalOutboxRecord outboxRecord, CancellationToken cancellationToken = default)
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

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
