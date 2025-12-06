using Application.DTOs;
using Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace Application.Validators;

/// <summary>
/// Validates "add phone number" requests.
/// </summary>
public static class PhoneOperationValidator
{
    private static readonly Regex E164 = new(@"^\+?[1-9]\d{1,14}$", RegexOptions.Compiled);

    public static (bool ok, string? error) Validate(PhoneOperationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.AccountId))
            return (false, "AccountId is required.");

        if (dto.Operation != PhoneOperationType.Add)
            return (false, "Only Add operation is supported currently.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || !E164.IsMatch(dto.PhoneNumber))
            return (false, "PhoneNumber must be E.164 format for add.");

        return (true, null);
    }

    public static (bool ok, string? error) ValidateBatch(BatchPhoneOperationsDto batch)
    {
        if (batch.Items is null || batch.Items.Count == 0)
            return (false, "Batch must contain at least one item.");
        foreach (var item in batch.Items)
        {
            var v = Validate(item);
            if (!v.ok) return v;
        }
        return (true, null);
    }
}
