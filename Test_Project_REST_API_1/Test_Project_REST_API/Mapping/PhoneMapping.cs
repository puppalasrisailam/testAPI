using Application.DTOs;

namespace Test_Project_REST_API.Mapping;

public static class PhoneMapping
{
    public static PhoneOperation ToDomain(PhoneOperationDto dto) => new()
    {
        AccountExternalId = dto.AccountId,
        PhoneE164 = dto.PhoneNumber,
        Operation = dto.Operation,
        RequestId = dto.RequestId ?? Guid.NewGuid().ToString(),
        OccurredAt = DateTime.UtcNow
    };
}
