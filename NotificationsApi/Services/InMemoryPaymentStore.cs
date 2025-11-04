using Shared;

namespace NotificationsApi.Services;

public static class InMemoryPaymentStore
{
    private static readonly List<PaymentEvent> _payments = new();

    public static void Add(PaymentEvent payment)
    {
        lock (_payments)
        {
            _payments.Add(payment);
        }
    }

    public static IReadOnlyList<PaymentEvent> GetAll()
    {
        lock (_payments)
        {
            return _payments.ToList();
        }
    }
}
