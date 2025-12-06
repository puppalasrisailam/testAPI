using Application.DTOs;

namespace Application.Interfaces;

/// <summary>
/// Client to consume CSX REST API.
/// </summary>
public interface ICsxClient
{
    Task<IReadOnlyList<PhoneOperationDto>> GetRecentOperationsAsync(CancellationToken ct);
}
