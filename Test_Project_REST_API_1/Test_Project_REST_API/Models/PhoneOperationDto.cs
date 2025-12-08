using Domain.ValueObjects;

namespace Application.DTOs;

public class PhoneOperationDto
{
    public string AccountId { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public PhoneOperationType Operation { get; set; }
    public string? RequestId { get; set; }
}
