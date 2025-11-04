using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared;
using System.Text;
using System.Text.Json;

namespace RiskApi.Services;

public class TopicListener : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                Uri = new Uri(RabbitSettings.AmqpUrl),
                DispatchConsumersAsync = true
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            // 1️⃣ Topic exchange tanımı (publisher ile aynı olmalı)
            channel.ExchangeDeclare(
                exchange: RabbitSettings.ExchangeName,
                type: RabbitSettings.ExchangeType,
                durable: false,
                autoDelete: false,
                arguments: null);

            // 2️⃣ Bu subscriber’a özel kuyruk
            var queueName = "queue.risk";
            channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

            // 3️⃣ RiskApi yalnızca "payment.failed.*" ve "payment.*.tr" pattern’lerini dinler
            channel.QueueBind(queue: queueName, exchange: RabbitSettings.ExchangeName, routingKey: "payment.failed.*");
            channel.QueueBind(queue: queueName, exchange: RabbitSettings.ExchangeName, routingKey: "payment.*.tr");

            // 4️⃣ Mesaj dinleme
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var payment = JsonSerializer.Deserialize<PaymentEvent>(json);

                    if (payment is not null)
                    {
                        InMemoryPaymentStore.Add(payment);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[Risk] {payment.Status.ToUpper()} payment from {payment.Country.ToUpper()} - ₺{payment.Amount:0.00}");
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Message handling failed: {ex.Message}");
                    Console.ResetColor();
                }

                await Task.Yield();
            };

            channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("RiskApi listening for failed and TR payments...");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"RabbitMQ connection failed: {ex.Message}");
            Console.WriteLine("Swagger and controllers will still be available.");
            Console.ResetColor();
        }

        return Task.CompletedTask;
    }
}
