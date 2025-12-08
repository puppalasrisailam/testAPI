using Application.DTOs;

namespace Application.Interfaces;

public interface ICsxClient
{
    Task<IReadOnlyList<PhoneOperationDto>> GetRecentOperationsAsync(CancellationToken ct);
}
