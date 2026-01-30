using Confluent.Kafka;

Console.WriteLine("Starting CONSUMER...");


var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "test-consumer-group",
    AutoOffsetReset = Confluent.Kafka.AutoOffsetReset.Earliest
};

using var consumer = new ConsumerBuilder<Null, string>(config).Build();
consumer.Subscribe("topico-exemplo");

while (true)
{
    var consumeResult = consumer.Consume(CancellationToken.None);
    Console.WriteLine($"Consumed message at {consumeResult.TopicPartitionOffset}: {consumeResult.Message.Value}");

    if (Console.KeyAvailable)
    {
        var tecla = Console.ReadKey(intercept: true); // não imprime no console

        if (tecla.Key == ConsoleKey.Escape)
            break;
    }
}

consumer.Close();
Console.WriteLine("Consumer finished.");
