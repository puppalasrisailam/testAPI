namespace Application.DTOs;

/// <summary>
/// Batch operations grouped by a timestamp window.
/// </summary>
public class BatchPhoneOperationsDto
{
    public DateTime BatchTimestamp { get; set; }
    public List<PhoneOperationDto> Items { get; set; } = new();
}
