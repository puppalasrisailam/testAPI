using Application.DTOs;
using Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace Application.Validators;

public static class PhoneOperationValidator
{
    private static readonly Regex E164 = new(@"^\+?[1-9]\d{1,14}$", RegexOptions.Compiled);

    public static (bool ok, string? error) Validate(PhoneOperationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.AccountId))
            return (false, "AccountId is required.");

        if (dto.Operation != PhoneOperationType.Delete)
        {
            if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || !E164.IsMatch(dto.PhoneNumber!))
                return (false, "PhoneNumber must be E.164 format for add/update.");
        }
        return (true, null);
    }
}
