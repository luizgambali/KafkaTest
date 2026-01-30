using Confluent.Kafka;

Console.WriteLine("Starting PRODUCER...");

var config = new ProducerConfig { BootstrapServers = "localhost:9092", Acks = Acks.All };

using var producer = new ProducerBuilder<Null, string>(config).Build();

await Task.Delay(3000); //aguarda o consumer estar em execucao

for (int i = 0; i < 10; i++)
{
    var value = $"Message {i} at {DateTime.Now}";
    var result = await producer.ProduceAsync("topico-exemplo", new Message<Null, string> { Value = value });
 
    Console.WriteLine($"Produced message to {result.TopicPartitionOffset}: {value}");
}

Console.WriteLine("Producer finished sending messages.");
producer.Flush();

Console.ReadKey();
