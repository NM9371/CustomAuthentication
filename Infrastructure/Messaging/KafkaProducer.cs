using Confluent.Kafka;
using Microsoft.Extensions.Options;

public class KafkaProducer
{
    private readonly IProducer<Null, string> _producer;
    private readonly string _topic;

    public KafkaProducer(IOptions<KafkaSettings> settings)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = settings.Value.BootstrapServers
        };

        _producer = new ProducerBuilder<Null, string>(config).Build();
        _topic = settings.Value.Topic;
    }

    public async Task PublishAsync(string message)
    {
        Console.WriteLine($"Publishing message to Kafka topic {_topic}: {message}");
        await _producer.ProduceAsync(_topic, new Message<Null, string> { Value = message });
    }
}

public class KafkaSettings
{
    public required string BootstrapServers { get; set; }
    public required string Topic { get; set; }
}
