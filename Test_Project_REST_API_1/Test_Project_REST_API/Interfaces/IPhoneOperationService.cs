namespace Application.Interfaces;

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
}
