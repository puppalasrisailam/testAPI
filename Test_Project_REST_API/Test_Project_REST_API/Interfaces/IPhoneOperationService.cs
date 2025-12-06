namespace Application.Interfaces;

/// <summary>
/// Service orchestrating validation, business logging, and SOAP dispatch.
/// </summary>
public record OperationResult(
    bool IsSuccess,
    int HttpStatus,
    string Status,
    string DispatchStatus,
    string ErrorCode,
    string Message,
    string CorrelationId);

public interface IPhoneOperationService
{
    Task<OperationResult> HandleAsync(object dto, string correlationId, CancellationToken ct);
    Task<OperationResult> HandleBatchAsync(object batchDto, string correlationId, CancellationToken ct);
}
