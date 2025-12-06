using Application.DTOs;
using Application.Interfaces;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Infrastructure.CsxRest;

/// <summary>
/// Consumes CSX REST API using BaseUrl from appsettings.json.
/// Adds Basic Auth (LDAP creds) and Accept: application/json.
/// </summary>
public class CsxClient : ICsxClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _cfg;
    private readonly ILogger<CsxClient> _logger;

    public CsxClient(HttpClient http, IConfiguration cfg, ILogger<CsxClient> logger)
    {
        _http = http; _cfg = cfg; _logger = logger;
    }

    public async Task<IReadOnlyList<PhoneOperationDto>> GetRecentOperationsAsync(CancellationToken ct)
    {
        // Build Basic Auth header using LDAP credentials
        var user = _cfg["Csx:Username"];
        var pass = _cfg["Csx:Password"];
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{pass}"));
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", basic);

        // Example endpoint path under BaseUrl: GET /phone-operations/recent
        var resp = await _http.GetAsync("phone-operations/recent", ct);
        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogWarning("CSX API call failed: {Status}", resp.StatusCode);
            return Array.Empty<PhoneOperationDto>();
        }

        var json = await resp.Content.ReadAsStringAsync(ct);
        var data = JsonSerializer.Deserialize<List<PhoneOperationDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        _logger.LogInformation("Fetched {Count} operations from CSX", data.Count);
        return data;
    }
}
