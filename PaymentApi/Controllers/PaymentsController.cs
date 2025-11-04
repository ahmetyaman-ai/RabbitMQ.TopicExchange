using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using Shared;
using System.Text;
using System.Text.Json;

namespace PaymentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    [HttpPost]
    public IActionResult PublishPayment([FromBody] PaymentEvent payment)
    {
        var factory = new ConnectionFactory { Uri = new Uri(RabbitSettings.AmqpUrl) };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        // 1️⃣ Topic exchange oluştur
        channel.ExchangeDeclare(
            exchange: RabbitSettings.ExchangeName,
            type: RabbitSettings.ExchangeType,
            durable: false,
            autoDelete: false,
            arguments: null);

        // 2️⃣ Routing key oluştur: payment.status.country
        var routingKey = $"payment.{payment.Status}.{payment.Country}";

        // 3️⃣ Mesajı JSON’a çevir
        var json = JsonSerializer.Serialize(payment);
        var body = Encoding.UTF8.GetBytes(json);

        // 4️⃣ Yayınla
        channel.BasicPublish(
            exchange: RabbitSettings.ExchangeName,
            routingKey: routingKey,
            basicProperties: null,
            body: body);

        return Ok($"Payment published with routingKey = {routingKey}");
    }
}
