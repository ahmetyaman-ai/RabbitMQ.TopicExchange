using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared;
using System.Text;
using System.Text.Json;

namespace NotificationsApi.Services;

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

            channel.ExchangeDeclare(
                exchange: RabbitSettings.ExchangeName,
                type: RabbitSettings.ExchangeType,
                durable: false,
                autoDelete: false,
                arguments: null);

            var queueName = "queue.notifications";
            channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

            // tüm payment.*.* mesajlarını dinle
            channel.QueueBind(queue: queueName, exchange: RabbitSettings.ExchangeName, routingKey: "payment.*.*");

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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[Notifications] {payment.Status.ToUpper()} payment ({payment.Country}) - ₺{payment.Amount:0.00}");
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
            Console.WriteLine("NotificationsApi listening for ALL payment events...");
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
