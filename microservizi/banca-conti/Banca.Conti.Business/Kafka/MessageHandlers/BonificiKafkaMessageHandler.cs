using AutoMapper;
using Banca.Conti.Repository.Abstraction;
using Banca.Conti.Repository.Model;
using Banca.Transazioni.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Utility.Kafka.Abstractions.Clients;
using Utility.Kafka.Clients;
using Utility.Kafka.Constants;
using Utility.Kafka.Messages;

namespace Banca.Conti.Business.Kafka.MessageHandlers;

public class BonificiKafkaMessageHandler(ILogger<BonificiKafkaMessageHandler> logger, IRepository repository, IMapper map, IProducerClient<string, string> producerClient) : AbstractMessageHandler<BonificoDto, BonificoKafka>(logger, repository, map) {
    protected override async Task InsertDtoAsync(BonificoKafka domainDto, CancellationToken cancellationToken = default) {
        await repository.InsertVersamentoKafka(domainDto, cancellationToken);

        // 2. Recupera i due conti dal repository di Banca.Conti
        // (adatta i nomi dei metodi ai metodi reali della tua IRepository)
        var contoOrigine = await repository.GetContoByIbanAsync(domainDto.IbanOrigine, cancellationToken);
        var contoDestinazione = await repository.GetContoByIbanAsync(domainDto.IbanDestinazione, cancellationToken);

        EsitoBonificoDto esito;

        if (contoOrigine is null )
        {
            esito = new EsitoBonificoDto
            {
                Id = domainDto.Id,
                Stato = StatiBonifico.Rifiutato,
                
            };
        }
        else if (contoDestinazione is null )
        {
            esito = new EsitoBonificoDto
            {
                Id = domainDto.Id,
                Stato = StatiBonifico.Rifiutato,
                
            };
        }
        else if (contoOrigine.Importo < domainDto.Importo)
        {
            esito = new EsitoBonificoDto
            {
                Id = domainDto.Id,
                Stato = StatiBonifico.Rifiutato,
                
            };
        }
        else
        {
            // 3. Addebito e accredito sui saldi
            contoOrigine.Importo -= domainDto.Importo;
            contoDestinazione.Importo += domainDto.Importo;
            await repository.SaveChangesAsync(cancellationToken);

            esito = new EsitoBonificoDto
            {
                Id = domainDto.Id,
                Stato = StatiBonifico.Eseguito,
                
            };
        }

        // 4. Invia l'esito su Kafka nel formato OperationMessage atteso dal consumer di Transazioni
        var messaggioEsito = new OperationMessage<EsitoBonificoDto>
        {
            Operation = Operations.Update,
            Dto = esito
        };

        string payloadJson = JsonSerializer.Serialize(messaggioEsito);
        await producerClient.ProduceAsync("bonifico-esiti", domainDto.Id.ToString(), payloadJson, cancellationToken);
    }
    protected override async Task UpdateDtoAsync(BonificoKafka domainDto, CancellationToken cancellationToken = default) {
        await Task.CompletedTask;
        throw new NotImplementedException();
    }
    protected override async Task DeleteDtoAsync(BonificoKafka domainDto, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
        throw new NotImplementedException();
    }
}
