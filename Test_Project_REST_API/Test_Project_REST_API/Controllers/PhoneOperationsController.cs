using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

/// <summary>
/// Receives single "add phone number" operation from CSX (or internal tools),
/// logs business event, and dispatches to SO2 via DataPower SOAP.
/// Requires JWT (issued after LDAP login).
/// </summary>
[ApiController]
[Route("api/phone-operations")]
public class PhoneOperationsController : ControllerBase
{
    private readonly IPhoneOperationService _service;
    public PhoneOperationsController(IPhoneOperationService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PhoneOperationDto dto)
    {
        if (HttpContext.Items["UserName"] is null)
            return Unauthorized(new { error = "JWT required. Login via /api/auth/login" });

        var corr = HttpContext.Items["X-Correlation-Id"]?.ToString() ?? Guid.NewGuid().ToString();
        var result = await _service.HandleAsync(dto, corr, HttpContext.RequestAborted);

        return result.IsSuccess
            ? Ok(new { status = result.Status, correlationId = result.CorrelationId, so2DispatchStatus = result.DispatchStatus })
            : StatusCode(result.HttpStatus, new { errorCode = result.ErrorCode, message = result.Message, correlationId = result.CorrelationId });
    }
}
