namespace Domain.Entities;

public class Account
{
    public Guid Id { get; set; }
    public string ExternalAccountId { get; set; } = default!;
    public string? Name { get; set; }
    public PhoneNumber? Phone { get; set; }
    public DateTime UpdatedAt { get; set; }
}
