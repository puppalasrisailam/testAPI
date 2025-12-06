using Application.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Workers;

/// <summary>
/// Periodically polls CSX REST for new operations and hands them to CRX.
/// </summary>
public class CsxPollerHostedService : BackgroundService
{
    private readonly ICsxClient _csx;
    private readonly IPhoneOperationService _ops;
    private readonly ILogger<CsxPollerHostedService> _logger;
    private readonly int _intervalSec;

    public CsxPollerHostedService(ICsxClient csx, IPhoneOperationService ops,
                                  ILogger<CsxPollerHostedService> logger, IConfiguration cfg)
    {
        _csx = csx; _ops = ops; _logger = logger;
        _intervalSec = int.TryParse(cfg["Csx:PollIntervalSeconds"], out var s) ? s : 10;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _logger.LogInformation("CSX poller started (interval {Interval}s)", _intervalSec);
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var batch = await _csx.GetRecentOperationsAsync(ct);
                foreach (var item in batch)
                {
                    var corr = Guid.NewGuid().ToString();
                    var result = await _ops.HandleAsync(item, corr, ct);
                    if (!result.IsSuccess)
                        _logger.LogWarning("CSX item failed: {Code} {Msg} corr {Corr}",
                            result.ErrorCode, result.Message, corr);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CSX poller cycle error");
            }
            await Task.Delay(TimeSpan.FromSeconds(_intervalSec), ct);
        }
    }
}
