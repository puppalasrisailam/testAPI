using Domain.ValueObjects;



public class PhoneOperation
{
    public string AccountExternalId { get; set; } = default!;
    public string? PhoneE164 { get; set; }
    public PhoneOperationType Operation { get; set; }
    public string RequestId { get; set; } = Guid.NewGuid().ToString();
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
