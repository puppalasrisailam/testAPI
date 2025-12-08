using Application.DTOs;
using Application.Interfaces;

using Application.Validators;
using Domain.Entities;
using Domain.ValueObjects;
using Test_Project_REST_API.Mapping;
using System.Text.Json;


namespace Test_Project_REST_API.Services;

public class PhoneOperationService : IPhoneOperationService
{
    private readonly CrxDbContext _db;
    private readonly ISo2Dispatcher _so2;
    private readonly ILogger<PhoneOperationService> _logger;

    public PhoneOperationService(CrxDbContext db, ISo2Dispatcher so2, ILogger<PhoneOperationService> logger)
    { _db = db; _so2 = so2; _logger = logger; }

    public async Task<OperationResult> HandleAsync(object dtoObj, string correlationId, CancellationToken ct)
    {
        var dto = dtoObj as PhoneOperationDto;
        if (dto is null)
            return Fail(400, "CRX_BAD_REQUEST", "Invalid payload.", correlationId);

        var val = PhoneOperationValidator.Validate(dto);
        if (!val.ok)
            return Fail(400, "CRX_VALIDATION_FAILED", val.error!, correlationId);

        var op = PhoneMapping.ToDomain(dto);

        var processedKey = $"{op.AccountExternalId}:{op.Operation}:{op.RequestId}";
        var exists = await _db.BusinessLogs.AnyAsync(b => b.CorrelationId == processedKey, ct);
        if (exists)
            return Ok("Completed", "AlreadyProcessed", correlationId);

        var account = await _db.Accounts.Include(a => a.Phone)
            .FirstOrDefaultAsync(a => a.ExternalAccountId == op.AccountExternalId, ct)
            ?? new Account { Id = Guid.NewGuid(), ExternalAccountId = op.AccountExternalId };

        var oldValue = account.Phone?.E164;

        if (op.Operation == PhoneOperationType.Delete)
            account.Phone = null;
        else
        {
            account.Phone ??= new PhoneNumber { Id = Guid.NewGuid() };
            account.Phone.E164 = op.PhoneE164!;
        }
        account.UpdatedAt = DateTime.UtcNow;
        _db.Update(account);

        // Business logs: store ONLY in DB
        var bizLog = new BusinessLog
        {
            Id = Guid.NewGuid(),
            AccountExternalId = account.ExternalAccountId,
            Operation = op.Operation.ToString(),
            OldValue = oldValue,
            NewValue = account.Phone?.E164,
            Source = "CSX",
            Actor = "System",
            Result = "Prepared",
            Timestamp = DateTime.UtcNow,
            CorrelationId = processedKey
        };
        _db.BusinessLogs.Add(bizLog);

        await _db.SaveChangesAsync(ct);

        try
        {
            var (ok, reference, message) =
                await _so2.DispatchAsync(account.ExternalAccountId, account.Phone?.E164, op.Operation.ToString(), correlationId, ct);

            bizLog.Result = ok ? "Sent" : "Failed";
            bizLog.So2Reference = reference;
            await _db.SaveChangesAsync(ct);

            if (ok) return Ok("Completed", "Sent", correlationId);

            await EnqueueOutbox(op, correlationId, ct);
            return Fail(502, "CRX_SO2_FAILED", message, correlationId, "PendingOutbox");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SO2 dispatch error for {Account} corr {Corr}", account.ExternalAccountId, correlationId);
            await EnqueueOutbox(op, correlationId, ct);
            return Fail(504, "CRX_SO2_TIMEOUT", "Downstream timeout or error.", correlationId, "PendingOutbox");
        }
    }

    private async Task EnqueueOutbox(PhoneOperation op, string correlationId, CancellationToken ct)
    {
        var payload = JsonSerializer.Serialize(op);
        _db.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            PayloadJson = payload,
            CorrelationId = correlationId,
            Status = "Pending"
        });
        await _db.SaveChangesAsync(ct);
    }

    private static OperationResult Ok(string status, string dispatchStatus, string correlationId) =>
        new(true, 200, status, dispatchStatus, "", "", correlationId);

    private static OperationResult Fail(int http, string code, string msg, string correlationId, string dispatchStatus = "NotSent") =>
        new(false, http, "Failed", dispatchStatus, code, msg, correlationId);
}
