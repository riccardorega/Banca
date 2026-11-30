using System.Net;
using System.Text.Json;
using Banca.Conti.ClientHttp.Abstraction;
using Banca.Conti.Shared;
using Banca.Transazioni.Business.Abstraction;
using Banca.Transazioni.Repository.Abstraction;
using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using Microsoft.Extensions.Logging;
using Utility.Kafka.Constants;
using Utility.Kafka.Messages;
using AutoMapper;
using Banca.Transazioni.Business.Factory;
namespace Banca.Transazioni.Business;

/// <summary>
/// Implementazione della logica di business dei bonifici:
/// - Validazione formale iniziale (3.1)
/// - Verifica sincrona tramite IContiClient (3.2)
/// - Generazione GUID e persistenza atomica transactional outbox (3.3)
/// - Consultazione bonifico per id e storico per iban
/// </summary>
public class Business(
    IRepository repository,
    IContiClient contiClient,
    IMapper map,
    ILogger<Business> logger,
    IBonificiObserver observer) : IBusiness
{
    

    public async Task CreaBonificoAsync(InsertBonificoDto dto, CancellationToken cancellationToken = default)
    {
        await repository.BeginTransactionAsync(async (CancellationToken cancellation) =>
        {
            var bonfico = await repository.CreateBonificoAsync(dto, cancellation);

            await repository.SaveChangesAsync(cancellation); // Save intermedia per recuperare l'Id: è autogenerato dal DB e al termine di questa chiamata viene compilato automaticamente sul record

            var newBonificoRecord = map.Map<BonificoDto>(bonfico); // travasiamo il record su un dto (newVersamentoRecord conterrà anche l'Id)

           await repository.InsertTransactionalOutboxAsync(TransactionalOutboxFactory.CreateInsert(newBonificoRecord), cancellation);

            await repository.SaveChangesAsync(cancellation);
        }, cancellationToken);


        observer.NuovoBonfico.OnNext(1);




    }

   
  
    private async Task<ContoDto?> VerificaContoAsync(string iban, string ruoloConto, CancellationToken cancellationToken)
    {
        try
        {
            return await contiClient.GetContoAsync(iban, cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (HttpRequestException ex)
        {
            return null;
        }
        catch (Exception ex) when (ex is TimeoutException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return null;
        }
    }
}
