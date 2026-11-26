using Banca.Transazioni.Shared;

namespace Banca.Transazioni.Business.Abstraction;

/// <summary>
/// Interfaccia della logica di business per la gestione dei bonifici.
/// </summary>
public interface IBonificiBusiness
{
    Task<BonificoDto> CreaBonificoAsync(CreaBonificoDto dto, CancellationToken cancellationToken = default);
    Task<BonificoDto?> GetBonificoByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<BonificoDto>> GetBonificiByIbanAsync(string iban, CancellationToken cancellationToken = default);
}
