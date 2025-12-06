using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

/// <summary>
/// Receives a batch of "add phone number" operations grouped by a timestamp window.
/// Logs all business events and dispatches each to SO2.
/// Requires JWT (issued after LDAP login).
/// </summary>
[ApiController]
[Route("api/phone-operations/batch")]
public class BatchPhoneOperationsController : ControllerBase
{
    private readonly IPhoneOperationService _service;
    public BatchPhoneOperationsController(IPhoneOperationService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] BatchPhoneOperationsDto batch)
    {
        if (HttpContext.Items["UserName"] is null)
            return Unauthorized(new { error = "JWT required. Login via /api/auth/login" });

        var corr = HttpContext.Items["X-Correlation-Id"]?.ToString() ?? Guid.NewGuid().ToString();
        var result = await _service.HandleBatchAsync(batch, corr, HttpContext.RequestAborted);

        return result.IsSuccess
            ? Ok(new { status = result.Status, correlationId = result.CorrelationId, so2DispatchStatus = result.DispatchStatus })
            : StatusCode(result.HttpStatus, new { errorCode = result.ErrorCode, message = result.Message, correlationId = result.CorrelationId });
    }
}
