namespace Web.Middleware;

/// <summary>
/// Adds/propagates a correlation ID for tracing across REST and SOAP.
/// </summary>
public class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        var corr = context.Request.Headers.TryGetValue(HeaderName, out var val) ? val.ToString() : Guid.NewGuid().ToString();
        context.Items[HeaderName] = corr;
        context.Response.Headers[HeaderName] = corr;
        using (context.RequestServices.GetRequiredService<ILogger<CorrelationIdMiddleware>>()
            .BeginScope(new Dictionary<string, object> { ["CorrelationId"] = corr }))
        {
            await _next(context);
        }
    }
}
