using Banca.Conti.Shared;

namespace Banca.Conti.Business.Abstraction;

public interface IBusiness
{
    // Clienti
    Task CreaClienteAsync(ClienteDto dto, CancellationToken cancellationToken = default);
    Task<ClienteDto?> GetClienteAsync(string codiceFiscale, CancellationToken cancellationToken = default);

    // Conti
    Task ApriContoAsync(ContoDto dto, CancellationToken cancellationToken = default);
    Task<ContoDto?> GetContoAsync(string iban, CancellationToken cancellationToken = default);

    // Verifica Sincrona Pre-Bonifico
    }
