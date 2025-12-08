using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Web.Controllers;

[ApiController]
[Route("api/csx/phone-operations")]
public class CsxCallbackController : ControllerBase
{
    private readonly IPhoneOperationService _service;
    public CsxCallbackController(IPhoneOperationService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Receive([FromBody] PhoneOperationDto dto)
    {
        var corr = HttpContext.Items["X-Correlation-Id"]?.ToString() ?? Guid.NewGuid().ToString();
        var result = await _service.HandleAsync(dto, corr, HttpContext.RequestAborted);
        return result.IsSuccess ? Ok() : BadRequest(new { result.ErrorCode, result.Message, result.CorrelationId });
    }
}
