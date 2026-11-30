using AutoMapper;
using Banca.Transazioni.Shared;

namespace Banca.Transazioni.Business.Abstraction;

/// <summary>
/// Interfaccia della logica di business per la gestione dei bonifici.
/// </summary>
public interface IBusiness
{
    Task CreaBonificoAsync(InsertBonificoDto dto,CancellationToken cancellationToken = default);
    
   
}
