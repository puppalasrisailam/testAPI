using Application.Interfaces;
using System.Net.Http.Headers;
using System.Text;

namespace Infrastructure.Soap;

/// <summary>
/// Sends operations to SO2 via DataPower SOAP. Add WS-Security/M-TLS as required by policy.
/// </summary>
public class So2Dispatcher : ISo2Dispatcher
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _cfg;
    private readonly ILogger<So2Dispatcher> _logger;

    public So2Dispatcher(IHttpClientFactory factory, IConfiguration cfg, ILogger<So2Dispatcher> logger)
    { _factory = factory; _cfg = cfg; _logger = logger; }

    public async Task<(bool ok, string reference, string message)> DispatchAsync(
        string accountExternalId, string phoneE164, string operation, string correlationId, CancellationToken ct)
    {
        var client = _factory.CreateClient();
        var endpoint = _cfg["So2:Endpoint"]!;
        var soapEnvelope = BuildEnvelope(accountExternalId, phoneE164, operation, correlationId);

        var req = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml")
        };
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/xml"));

        var retries = int.TryParse(_cfg["So2:RetryCount"], out var c) ? c : 3;
        var backoff = int.TryParse(_cfg["So2:RetryBackoffMs"], out var b) ? b : 250;

        for (int attempt = 1; attempt <= retries; attempt++)
        {
            try
            {
                var resp = await client.SendAsync(req, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);
                if (resp.IsSuccessStatusCode)
                {
                    var reference = $"SO2-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
                    _logger.LogInformation("SO2 dispatch success corr {Corr}", correlationId);
                    return (true, reference, "OK");
                }
                _logger.LogWarning("SO2 attempt {Attempt} failed: {Status} body: {Body}", attempt, resp.StatusCode, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SO2 dispatch exception attempt {Attempt} corr {Corr}", attempt, correlationId);
            }
            await Task.Delay(backoff * attempt, ct);
        }
        return (false, "", "SO2 dispatch failed after retries.");
    }

    private static string BuildEnvelope(string accountId, string phone, string op, string corrId)
    {
        return $@"<?xml version=""1.0""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns=""http://example.com/so2"">
  <soapenv:Header>
    <ns:CorrelationId>{System.Security.SecurityElement.Escape(corrId)}</ns:CorrelationId>
  </soapenv:Header>
  <soapenv:Body>
    <ns:PhoneOperation>
      <ns:AccountId>{System.Security.SecurityElement.Escape(accountId)}</ns:AccountId>
      <ns:Operation>{System.Security.SecurityElement.Escape(op)}</ns:Operation>
      <ns:Phone>{System.Security.SecurityElement.Escape(phone)}</ns:Phone>
    </ns:PhoneOperation>
  </soapenv:Body>
</soapenv:Envelope>";
    }
}
