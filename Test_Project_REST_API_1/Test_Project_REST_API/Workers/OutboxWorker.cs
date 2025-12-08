

namespace Test_Project_REST_API;

public class OutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxWorker> _logger;

    public OutboxWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxWorker> logger)
    { _scopeFactory = scopeFactory; _logger = logger; }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _logger.LogInformation("Outbox worker started");
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<CrxDbContext>();
                var so2 = scope.ServiceProvider.GetRequiredService<Application.Interfaces.ISo2Dispatcher>();

                var pending = await db.OutboxMessages
                    .Where(o => o.Status == "Pending")
                    .OrderBy(o => o.CreatedAt)
                    .Take(50)
                    .ToListAsync(ct);

                foreach (var msg in pending)
                {
                    msg.AttemptCount++;
                    try
                    {
                        var op = System.Text.Json.JsonSerializer.Deserialize<Domain.Entities.PhoneOperation>(msg.PayloadJson)!;
                        var (ok, reference, _) = await so2.DispatchAsync(op.AccountExternalId, op.PhoneE164, op.Operation.ToString(), msg.CorrelationId, ct);
                        msg.Status = ok ? "Sent" : "Pending";
                        if (ok) _logger.LogInformation("Outbox sent corr {Corr}", msg.CorrelationId);
                        else _logger.LogWarning("Outbox retry needed corr {Corr}", msg.CorrelationId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Outbox send error corr {Corr}", msg.CorrelationId);
                        msg.Status = "Pending";
                    }
                    await db.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox cycle error");
            }
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
        }
    }
}
