using System.Net;
using System.Text.Json;
using Banca.Conti.ClientHttp.Abstraction;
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


public class Business(
    IRepository repository,
    IContiClient contiClient,
    IMapper map,
    ILogger<Business> logger,
    IBonificiObserver observer) : IBusiness
{
    

    public async Task CreaBonificoAsync(InsertBonificoDto dto, CancellationToken cancellationToken = default)
    {
        var c = await contiClient.GetContoAsync(dto.IbanDestinazione, cancellationToken);
        var c1 = await contiClient.GetContoAsync(dto.IbanOrigine, cancellationToken);
        if(c == null || c1 == null)
        {
            throw new InvalidOperationException("iban non corretti");
        }
        if(c1.Importo < dto.Importo)
        {
            throw new InvalidOperationException("saldo non sufficiente");
        }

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

}
