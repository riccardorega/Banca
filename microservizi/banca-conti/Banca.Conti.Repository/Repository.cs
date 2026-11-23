using Banca.Conti.Repository.Abstraction;
using Banca.Conti.Repository.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Banca.Conti.Repository;

public class Repository(ContiDbContext dbContext, ILogger<Repository> logger) : IRepository
{
    // Clienti
    public async Task<Cliente?> GetClienteByCodiceFiscaleAsync(string codiceFiscale, CancellationToken cancellationToken = default)
    {
        return await dbContext.Clienti
            .Include(c => c.Conti)
            .FirstOrDefaultAsync(c => c.CodiceFiscale == codiceFiscale, cancellationToken);
    }

    public async Task<bool> ClienteExistsAsync(string codiceFiscale, CancellationToken cancellationToken = default)
    {
        return await dbContext.Clienti
            .AnyAsync(c => c.CodiceFiscale == codiceFiscale, cancellationToken);
    }

    public async Task<Cliente> AddClienteAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        await dbContext.Clienti.AddAsync(cliente, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogDebug("Cliente {CodiceFiscale} inserito nel database", cliente.CodiceFiscale);
        return cliente;
    }

    public async Task<IEnumerable<Cliente>> GetClientiAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Clienti
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    // Conti
    public async Task<Conto?> GetContoByIbanAsync(string iban, CancellationToken cancellationToken = default)
    {
        return await dbContext.Conti
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.Iban == iban, cancellationToken);
    }

    public async Task<bool> ContoExistsAsync(string iban, CancellationToken cancellationToken = default)
    {
        return await dbContext.Conti
            .AnyAsync(c => c.Iban == iban, cancellationToken);
    }

    public async Task<Conto> AddContoAsync(Conto conto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(conto);

        await dbContext.Conti.AddAsync(conto, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogDebug("Conto {Iban} inserito nel database", conto.Iban);
        return conto;
    }

    public async Task<Conto> UpdateContoAsync(Conto conto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(conto);

        dbContext.Conti.Update(conto);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogDebug("Conto {Iban} aggiornato nel database", conto.Iban);
        return conto;
    }

    public async Task<IEnumerable<Conto>> GetContiByClienteAsync(string codiceFiscale, CancellationToken cancellationToken = default)
    {
        return await dbContext.Conti
            .AsNoTracking()
            .Where(c => c.CodiceFiscaleCliente == codiceFiscale)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
