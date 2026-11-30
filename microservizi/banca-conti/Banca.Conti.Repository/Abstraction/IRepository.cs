using Banca.Conti.Repository.Model;
using Banca.Conti.Shared;
namespace Banca.Conti.Repository.Abstraction;

public interface IRepository
{
    // Clienti
    Task<ClienteDto?> GetClienteByCodiceFiscaleAsync(string codiceFiscale, CancellationToken cancellationToken = default);
    Task AddClienteAsync(Cliente cliente, CancellationToken cancellationToken = default);

    // Conti
    Task<ContoDto?> GetContoByIbanAsync(string iban, CancellationToken cancellationToken = default);
    Task  AddContoAsync(Conto conto, CancellationToken cancellationToken = default);

    // Unit of work
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task InsertVersamentoKafka(BonificoKafka bonificoKafka, CancellationToken cancellationToken = default);
}
