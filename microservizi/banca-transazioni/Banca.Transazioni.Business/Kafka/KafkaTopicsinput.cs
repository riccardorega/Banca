using Microsoft.Extensions.DependencyInjection;

namespace Banca.Transazioni.Business.Kafka;

public class KafkaTopicsInput : AbstractKafkaTopics {

    public string EsitiBonifici { get; set; } = "bonifico-esiti";

    public override IEnumerable<string> GetTopics() => new List<string>() { EsitiBonifici };

}
