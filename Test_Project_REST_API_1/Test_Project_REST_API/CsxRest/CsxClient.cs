using Application.DTOs;
using Application.Interfaces;
using System.Text.Json;

namespace Infrastructure.CsxRest;

public class CsxClient : ICsxClient
{
    private readonly HttpClient _http;
    private readonly ILogger<CsxClient> _logger;

    public CsxClient(HttpClient http, ILogger<CsxClient> logger)
    { _http = http; _logger = logger; }

    public async Task<IReadOnlyList<PhoneOperationDto>> GetRecentOperationsAsync(CancellationToken ct)
    {
        // Replace path with actual CSX endpoint
        var resp = await _http.GetAsync("api/phone-operations/recent", ct);
        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogWarning("CSX HTTP {Status}", resp.StatusCode);
            return Array.Empty<PhoneOperationDto>();
        }

        var json = await resp.Content.ReadAsStringAsync(ct);
        var data = JsonSerializer.Deserialize<List<PhoneOperationDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        _logger.LogInformation("Fetched {Count} operations from CSX", data.Count);
        return data;
    }
}
