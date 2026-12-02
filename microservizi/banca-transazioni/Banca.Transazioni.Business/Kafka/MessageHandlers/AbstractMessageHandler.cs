using AutoMapper;
using Banca.Transazioni.Repository.Abstraction;
using Banca.Transazioni.Shared;
using Microsoft.Extensions.Logging;
using Utility.Kafka.MessageHandlers;

namespace Banca.Transazioni.Business.Kafka.MessageHandlers;

public abstract class AbstractMessageHandler<TMessageDTO, TDomainDTO>(
    ILogger<AbstractMessageHandler<TMessageDTO, TDomainDTO>> logger,
    IRepository repository,
    IMapper map)
    : AbstractOperationMessageHandler<TMessageDTO, TDomainDTO>(logger, map)
    where TMessageDTO : class, new()
    where TDomainDTO : class, new()
{
    protected override async Task InsertAsync(TDomainDTO domainDto, CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Insert del DTO {domainDTOType}...", DomainDtoType);
        await InsertDtoAsync(domainDto, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        Logger.LogInformation("Insert del DTO {domainDTOType} completata!", DomainDtoType);
    }

    protected override async Task UpdateAsync(TDomainDTO domainDto, CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Update del DTO {domainDTOType}...", DomainDtoType);
        await UpdateDtoAsync(domainDto, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        Logger.LogInformation("Update del DTO {domainDTOType} completata!", DomainDtoType);
    }

    protected override async Task DeleteAsync(TDomainDTO domainDto, CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Delete del DTO {domainDTOType}...", DomainDtoType);
        await DeleteDtoAsync(domainDto, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        Logger.LogInformation("Delete del DTO {domainDTOType} completata!", DomainDtoType);
    }

    protected abstract Task InsertDtoAsync(TDomainDTO domainDto, CancellationToken cancellationToken = default);
    protected abstract Task UpdateDtoAsync(TDomainDTO domainDto, CancellationToken cancellationToken = default);
    
    protected abstract Task DeleteDtoAsync(TDomainDTO domainDto, CancellationToken cancellationToken = default);
}