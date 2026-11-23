using Banca.Conti.Repository.Model;

namespace Banca.Conti.Repository.Abstraction;

public interface IRepository
{
    // Clienti
    Task<Cliente?> GetClienteByCodiceFiscaleAsync(string codiceFiscale, CancellationToken cancellationToken = default);
    Task<bool> ClienteExistsAsync(string codiceFiscale, CancellationToken cancellationToken = default);
    Task<Cliente> AddClienteAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cliente>> GetClientiAsync(CancellationToken cancellationToken = default);

    // Conti
    Task<Conto?> GetContoByIbanAsync(string iban, CancellationToken cancellationToken = default);
    Task<bool> ContoExistsAsync(string iban, CancellationToken cancellationToken = default);
    Task<Conto> AddContoAsync(Conto conto, CancellationToken cancellationToken = default);
    Task<Conto> UpdateContoAsync(Conto conto, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conto>> GetContiByClienteAsync(string codiceFiscale, CancellationToken cancellationToken = default);

    // Unit of work
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
