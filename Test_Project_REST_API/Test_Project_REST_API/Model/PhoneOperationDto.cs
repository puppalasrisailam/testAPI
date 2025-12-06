using Domain.ValueObjects;

namespace Application.DTOs;

/// <summary>
/// Incoming single operation from CSX to CRX.
/// </summary>
public class PhoneOperationDto
{
    public string AccountId { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public PhoneOperationType Operation { get; set; } = PhoneOperationType.Add;
    public string? RequestId { get; set; }
    public DateTime? OperationTimestamp { get; set; }
}
