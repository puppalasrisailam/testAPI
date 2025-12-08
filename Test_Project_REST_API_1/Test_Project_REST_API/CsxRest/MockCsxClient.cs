using Application.DTOs;
using Application.Interfaces;
using System.Text.Json;

namespace Infrastructure.CsxRest;

public class MockCsxClient : ICsxClient
{
    private readonly ILogger<MockCsxClient> _logger;

    public MockCsxClient(ILogger<MockCsxClient> logger)
    {
        _logger = logger;
    }

    public async Task<IReadOnlyList<PhoneOperationDto>> GetRecentOperationsAsync(CancellationToken ct)
    {
        var json = await File.ReadAllTextAsync("sample-csx.json", ct);
        var root = JsonSerializer.Deserialize<SampleRoot>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        _logger.LogInformation("Loaded {Count} operations from sample file", root?.Operations?.Count ?? 0);
        return root?.Operations ?? new List<PhoneOperationDto>();
    }

    private class SampleRoot
    {
        public List<PhoneOperationDto> Operations { get; set; } = new();
    }
}
