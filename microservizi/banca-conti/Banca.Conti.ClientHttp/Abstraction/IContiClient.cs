using Banca.Conti.Shared;

namespace Banca.Conti.ClientHttp.Abstraction;

/// <summary>
/// Interfaccia per il client HTTP tipizzato del microservizio Banca.Conti.
/// Consente al microservizio Transazioni di effettuare la validazione sincrona pre-bonifico
/// e consultare i conti correnti.
/// </summary>
public interface IContiClient
{
  
   
    Task<ContoDto?> GetContoAsync(
        string iban,
        CancellationToken cancellationToken = default);
}
