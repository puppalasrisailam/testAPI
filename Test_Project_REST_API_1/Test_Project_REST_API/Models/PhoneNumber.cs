namespace Domain.Entities;

public class PhoneNumber
{
    public Guid Id { get; set; }
    public string E164 { get; set; } = default!;
}
