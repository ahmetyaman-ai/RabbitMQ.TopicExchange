namespace Shared;

public class PaymentEvent
{
    public Guid PaymentId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;  // succeeded, failed, pending
    public string Country { get; set; } = string.Empty; // tr, us, de
    public DateTime CreatedAtUtc { get; set; }
}
