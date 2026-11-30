using Microsoft.Extensions.DependencyInjection;

namespace Banca.Conti.Business.Kafka;

public class KafkaTopicsInput : AbstractKafkaTopics {

    public string Bonifici { get; set; } = "Bonifici";

    public override IEnumerable<string> GetTopics() => new List<string>() { Bonifici };

}
