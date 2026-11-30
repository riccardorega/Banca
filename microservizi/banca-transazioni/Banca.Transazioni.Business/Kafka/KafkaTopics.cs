using Microsoft.Extensions.DependencyInjection;

namespace Banca.Transazioni.Business.Kafka;

public class KafkaTopicsOutput : AbstractKafkaTopics {
    public string Bonifici { get; set; } = "Bonifici";

    public override IEnumerable<string> GetTopics() => [Bonifici];

}