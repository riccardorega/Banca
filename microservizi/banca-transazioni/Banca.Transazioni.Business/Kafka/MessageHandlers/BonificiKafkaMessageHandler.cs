using AutoMapper;
using Banca.Conti.Shared; // dove definisci EsitoBonificoDto
using Banca.Transazioni.Repository.Abstraction;
using Banca.Transazioni.Shared;
using Microsoft.Extensions.Logging;

namespace Banca.Transazioni.Business.Kafka.MessageHandlers;

public class EsitiBonificiKafkaMessageHandler(
    ILogger<EsitiBonificiKafkaMessageHandler> logger,
    IRepository repository,
    IMapper map)
    : AbstractMessageHandler<EsitoBonificoDto, EsitoBonificoDto>(logger, repository, map)
{
    protected override async Task UpdateDtoAsync(EsitoBonificoDto domainDto, CancellationToken cancellationToken = default)
    {
        var bonifico = await repository.GetBonificoByIdAsync(domainDto.Id, cancellationToken);
        if (bonifico is null)
        {
            logger.LogWarning("Bonifico {Id} non trovato su BancaTransazioniDb.", domainDto.Id);
            return;
        }

        // Idempotenza: se non è più InElaborazione, è già stato aggiornato
        if (bonifico.Stato!= StatiBonifico.InElaborazione)
        {
            logger.LogInformation("Bonifico {Id} già elaborato (Stato: {Stato}).", bonifico.Id, bonifico.Stato);
            return;
        }

        bonifico.Stato = domainDto.Stato;
    }

    protected override Task InsertDtoAsync(EsitoBonificoDto domainDto, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    protected override Task DeleteDtoAsync(EsitoBonificoDto domainDto, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}