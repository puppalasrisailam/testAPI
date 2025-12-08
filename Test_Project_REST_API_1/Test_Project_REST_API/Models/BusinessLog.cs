namespace Domain.Entities;

public class BusinessLog
{
    public Guid Id { get; set; }
    public string AccountExternalId { get; set; } = default!;
    public string Operation { get; set; } = default!;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string Actor { get; set; } = "System";
    public string Source { get; set; } = "CSX";
    public string Result { get; set; } = "Pending";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? So2Reference { get; set; }
    public string CorrelationId { get; set; } = default!;
}
