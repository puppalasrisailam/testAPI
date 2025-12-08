namespace Application.Interfaces;

public interface ISo2Dispatcher
{
    Task<(bool ok, string reference, string message)> DispatchAsync(
        string accountExternalId, string? phoneE164, string operation, string correlationId, CancellationToken ct);
}
