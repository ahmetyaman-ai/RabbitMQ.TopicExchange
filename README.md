RabbitMQ.TopicExchange
A .NET 8 example demonstrating RabbitMQ Topic Exchange for smart message routing in a payment system.

Overview
This project shows how to route payment events dynamically using Topic Exchange and routing key patterns such as:

payment.succeeded.tr
payment.failed.us
payment.pending.de

Real-world analogy

Imagine a payment gateway publishing every transaction event to RabbitMQ:
| Status    | Country | Routing Key            |
| --------- | ------- | ---------------------- |
| succeeded | tr      | `payment.succeeded.tr` |
| failed    | us      | `payment.failed.us`    |
| pending   | de      | `payment.pending.de`   |

Two independent services subscribe to these events:

Notifications Service → listens to all payments (payment.*.*)

Risk Service → listens only to failed or Turkish payments (payment.failed.*, payment.*.tr)

Architecture

PaymentApi (Publisher)
     ↓
[ RabbitMQ Exchange: payments.topic ]
     ↙︎                   ↘︎
NotificationsApi        RiskApi
(payment.*.*)      (payment.failed.*, payment.*.tr)

Test Scenarios

| Routing Key            | Expected Consumer(s)     |
| ---------------------- | ------------------------ |
| `payment.succeeded.tr` | Notifications ✅ + Risk ✅ |
| `payment.failed.us`    | Notifications ✅ + Risk ✅ |
| `payment.pending.de`   | Notifications ✅ only     |
 
 Each service logs received messages in the console and stores them in-memory for inspection.

 You can check them via:

 GET https://localhost:{port}/api/payments


 Requirements

.NET 8 SDK

RabbitMQ or CloudAMQP account

Key takeaway

Topic Exchange = pattern-based routing.
It allows flexible, fine-grained message delivery for distributed systems like payments, orders, or alerts.

GitHub

https://github.com/ahmetyaman-ai/RabbitMQ.TopicExchange