namespace Shared;

public static class RabbitSettings
{
    public const string ExchangeName = "payments.topic";   // topic exchange
    public const string ExchangeType = "topic";

    // kendi CloudAMQP bağlantı adresin
    public const string AmqpUrl =
        "amqps://mzqboxum:XoLgxnB0cxyK-ZtQ4tnfxrbHSxMkuWF3@moose.rmq.cloudamqp.com/mzqboxum";
}
