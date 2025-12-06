namespace Application.Interfaces;

/// <summary>
/// Downstream dispatch to SO2 via DataPower SOAP.
/// </summary>
public interface ISo2Dispatcher
{
    Task<(bool ok, string reference, string message)> DispatchAsync(
        string accountExternalId, string phoneE164, string operation, string correlationId, CancellationToken ct);
}
