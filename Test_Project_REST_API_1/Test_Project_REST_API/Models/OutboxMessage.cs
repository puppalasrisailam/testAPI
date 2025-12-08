namespace Domain.Entities;

public class OutboxMessage
{
    public Guid Id { get; set; }
    public string Type { get; set; } = "SO2";
    public string PayloadJson { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int AttemptCount { get; set; }
    public string Status { get; set; } = "Pending";
    public string CorrelationId { get; set; } = default!;
}
