using AutoMapper;
using Banca.Conti.Repository.Abstraction;
using Banca.Conti.Repository.Model;
using Microsoft.Extensions.Logging;
using Banca.Transazioni.Shared;

namespace Banca.Conti.Business.Kafka.MessageHandlers;

public class BonificiKafkaMessageHandler(ILogger<BonificiKafkaMessageHandler> logger, IRepository repository, IMapper map) : AbstractMessageHandler<BonificoDto, BonificoKafka>(logger, repository, map) {
    protected override async Task InsertDtoAsync(BonificoKafka domainDto, CancellationToken cancellationToken = default) {
        await repository.InsertVersamentoKafka(domainDto, cancellationToken);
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
