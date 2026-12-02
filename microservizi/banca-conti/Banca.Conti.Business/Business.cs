using Banca.Conti.Business.Abstraction;
using Banca.Conti.Repository.Abstraction;
using Banca.Conti.Repository.Model;
using Banca.Conti.Shared;
using Microsoft.Extensions.Logging;

namespace Banca.Conti.Business;

public class Business(IRepository repository, ILogger<Business> logger) : IBusiness
{
    // Clienti
    public async Task CreaClienteAsync(ClienteDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var cf = dto.CodiceFiscale.Trim().ToUpperInvariant();
        logger.LogInformation("Creazione nuovo cliente con CF: {CodiceFiscale}", cf);

        if (string.IsNullOrWhiteSpace(cf) || cf.Length != 16)
        {
            throw new ArgumentException("Il codice fiscale deve essere esattamente di 16 caratteri.", nameof(dto.CodiceFiscale));
        }

        if (await repository.GetClienteByCodiceFiscaleAsync(cf, cancellationToken) != null)
        {
            logger.LogWarning("Cliente con CF {CodiceFiscale} già esistente", cf);
            throw new InvalidOperationException($"Il cliente con codice fiscale '{cf}' è già registrato.");
        }


        
        await repository.AddClienteAsync(new Cliente { CodiceFiscale=dto.CodiceFiscale,Nome=dto.Nome,Cognome = dto.Cognome,Email=dto.Email,Telefono=dto.Telefono}, cancellationToken);
        logger.LogInformation("Cliente {CodiceFiscale} creato con successo", cf);

        
    }

    public async Task<ClienteDto?> GetClienteAsync(string codiceFiscale, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codiceFiscale))
        {
            return null;
        }

        var cf = codiceFiscale.Trim().ToUpperInvariant();
        var cliente = await repository.GetClienteByCodiceFiscaleAsync(cf, cancellationToken);

        return cliente;
    }

    // Conti
    public async Task ApriContoAsync(ContoDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var iban = dto.Iban.Trim().ToUpperInvariant();
        var cf = dto.CodiceFiscaleCliente.Trim().ToUpperInvariant();

        logger.LogInformation("Richiesta apertura conto IBAN: {Iban} per cliente: {CodiceFiscaleCliente}, Importo: {Importo}",
            iban, cf, dto.Importo);

        if (dto.Importo <= 0)
        {
            throw new ArgumentException("L'importo iniziale deve essere strettamente maggiore di zero.", nameof(dto.Importo));
        }

        var clienteExists = await repository.GetClienteByCodiceFiscaleAsync(cf, cancellationToken);
        if (clienteExists == null)
        {
            logger.LogWarning("Cliente con CF {CodiceFiscale} non trovato per apertura conto", cf);
            throw new KeyNotFoundException($"Cliente con codice fiscale '{cf}' non trovato.");
        }

        var ibanExists = await repository.GetContoByIbanAsync(iban, cancellationToken);
        if (ibanExists != null)
        {
            logger.LogWarning("Conto con IBAN {Iban} già esistente", iban);
            throw new InvalidOperationException($"Un conto con IBAN '{iban}' è già presente.");
        }

        

        await repository.AddContoAsync(new Conto { CodiceFiscaleCliente = dto.CodiceFiscaleCliente,Iban =dto.Iban,Importo = dto.Importo}, cancellationToken);
        logger.LogInformation("Conto {Iban} aperto con successo", iban);

        
    }

    public async Task<ContoDto?> GetContoAsync(string iban, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return null;
        }

        var normalizedIban = iban.Trim().ToUpperInvariant();
        var conto = await repository.GetContoByIbanAsync(normalizedIban, cancellationToken);
        if(conto == null)
        {
            return null;
        }
        return new ContoDto
        {
            Iban = conto.Iban,
            Importo = conto.Importo,
            CodiceFiscaleCliente = conto.CodiceFiscaleCliente,
        };
    }

    
    

    
}
