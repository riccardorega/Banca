using Banca.Conti.Repository.Abstraction;
using Banca.Conti.Repository.Model;
using Banca.Conti.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Banca.Conti.Repository;

public class Repository(ContiDbContext dbContext, ILogger<Repository> logger) : IRepository
{
    // Clienti
    public async Task<ClienteDto?> GetClienteByCodiceFiscaleAsync(string codiceFiscale, CancellationToken cancellationToken = default)
    {
         var cliente = await dbContext.Clienti
            .Include(c => c.Conti)
            .FirstOrDefaultAsync(c => c.CodiceFiscale == codiceFiscale, cancellationToken);
        return new ClienteDto
        {
            CodiceFiscale = cliente.CodiceFiscale,
            Nome = cliente.Nome,
            Cognome = cliente.Cognome,
            Telefono = cliente.Telefono,
            Email = cliente.Email
        };
    }

    

    public async Task AddClienteAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        await dbContext.Clienti.AddAsync(cliente, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        
        
    }

   

    // Conti
    public async Task<ContoDto?> GetContoByIbanAsync(string iban, CancellationToken cancellationToken = default)
    {
         var conto = await dbContext.Conti
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.Iban == iban, cancellationToken);

        return new ContoDto
        {
            Iban = conto.Iban,
            Importo = conto.Importo,
            CodiceFiscaleCliente = conto.CodiceFiscaleCliente,
        };


    }

   

    public async Task AddContoAsync(Conto conto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(conto);

        await dbContext.Conti.AddAsync(conto, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogDebug("Conto {Iban} inserito nel database", conto.Iban);


        
    }

   

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task InsertVersamentoKafka(BonificoKafka bonificoKafka, CancellationToken cancellationToken = default)
    {
        await dbContext.BonificiKafka.AddAsync(bonificoKafka, cancellationToken);
    }

}
