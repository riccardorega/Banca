using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Utility.Kafka.Abstractions.MessageHandlers;
using Utility.Kafka.Services;

namespace Banca.Conti.Business.Kafka.MessageHandlers;

public class MessageHandlerFactory(ILogger<ConsumerService<KafkaTopicsInput>> logger, IOptions<KafkaTopicsInput> optionsTopics) : IMessageHandlerFactory<string, string> {
    private readonly KafkaTopicsInput _optionsTopics = optionsTopics.Value;

    public IMessageHandler<string, string> Create(string topic, IServiceProvider serviceProvider) {

        if (topic == _optionsTopics.Bonifici)
            return ActivatorUtilities.CreateInstance<BonificiKafkaMessageHandler>(serviceProvider);

        throw new ArgumentOutOfRangeException(nameof(topic), $"Il topic '{topic}' non è gestito");
    }
}