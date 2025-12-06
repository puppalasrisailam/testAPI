using Application.DTOs;
using Application.Interfaces;
using Application.Validators;
using Domain.Entities;
using Infrastructure.Persistence;
using Test_Project_REST_API.Entities;

namespace Application.Services;

/// <summary>
/// Validates input, writes BusinessLogs (audit), and calls SO2 via SOAP.
/// </summary>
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
        if (dto is null) return Fail(400, "CRX_BAD_REQUEST", "Invalid payload.", correlationId);

        var v = PhoneOperationValidator.Validate(dto);
        if (!v.ok) return Fail(400, "CRX_VALIDATION_FAILED", v.error!, correlationId);

        var log = new BusinessLog
        {
            Id = Guid.NewGuid(),
            AccountExternalId = dto.AccountId,
            Operation = dto.Operation.ToString(),
            PhoneNumber = dto.PhoneNumber,
            Source = "CSX",
            Result = "Prepared",
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            OperationTimestamp = dto.OperationTimestamp
        };
        _db.BusinessLogs.Add(log);
        await _db.SaveChangesAsync(ct);

        try
        {
            var (ok, reference, message) = await _so2.DispatchAsync(dto.AccountId, dto.PhoneNumber, dto.Operation.ToString(), correlationId, ct);
            log.Result = ok ? "Sent" : "Failed";
            log.So2Reference = reference;
            await _db.SaveChangesAsync(ct);
            return ok ? Ok("Completed", "Sent", correlationId) : Fail(502, "CRX_SO2_FAILED", message, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SO2 dispatch error corr {Corr}", correlationId);
            log.Result = "Failed";
            await _db.SaveChangesAsync(ct);
            return Fail(504, "CRX_SO2_TIMEOUT", "Downstream timeout or error.", correlationId);
        }
    }

    public async Task<OperationResult> HandleBatchAsync(object batchObj, string correlationId, CancellationToken ct)
    {
        var batch = batchObj as BatchPhoneOperationsDto;
        if (batch is null) return Fail(400, "CRX_BAD_REQUEST", "Invalid batch payload.", correlationId);

        var val = PhoneOperationValidator.ValidateBatch(batch);
        if (!val.ok) return Fail(400, "CRX_VALIDATION_FAILED", val.error!, correlationId);

        for (int i = 0; i < batch.Items.Count; i++)
        {
            var item = batch.Items[i];
            _db.BusinessLogs.Add(new BusinessLog
            {
                Id = Guid.NewGuid(),
                AccountExternalId = item.AccountId,
                Operation = item.Operation.ToString(),
                PhoneNumber = item.PhoneNumber,
                Source = "CSX",
                Result = "Prepared",
                Timestamp = DateTime.UtcNow,
                CorrelationId = correlationId,
                OperationTimestamp = batch.BatchTimestamp,
                SequenceInBatch = i + 1
            });
        }
        await _db.SaveChangesAsync(ct);

        var allOk = true;
        foreach (var item in batch.Items)
        {
            try
            {
                var (ok, _, _) = await _so2.DispatchAsync(item.AccountId, item.PhoneNumber, item.Operation.ToString(), correlationId, ct);
                allOk &= ok;
            }
            catch { allOk = false; }
        }

        return allOk ? Ok("Completed", "Sent", correlationId)
                     : Fail(502, "CRX_SO2_PARTIAL_FAIL", "One or more items failed to dispatch.", correlationId);
    }

    private static OperationResult Ok(string status, string dispatchStatus, string correlationId) =>
        new(true, 200, status, dispatchStatus, "", "", correlationId);

    private static OperationResult Fail(int http, string code, string msg, string correlationId, string dispatchStatus = "NotSent") =>
        new(false, http, "Failed", dispatchStatus, code, msg, correlationId);
}
