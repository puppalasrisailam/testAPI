
    using Application.DTOs;
    using Application.Interfaces;
    using Microsoft.AspNetCore.Mvc;


namespace Test_Project_REST_API.Controllers
{
    [ApiController]
    [Route("api/phone-operations")]
    public class PhoneOperationsController : ControllerBase
    {
        private readonly IPhoneOperationService _service;
        public PhoneOperationsController(IPhoneOperationService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PhoneOperationDto dto)
        {
            var corr = HttpContext.Items["X-Correlation-Id"]?.ToString() ?? Guid.NewGuid().ToString();
            var result = await _service.HandleAsync(dto, corr, HttpContext.RequestAborted);

            return result.IsSuccess
                ? Ok(new { status = result.Status, correlationId = result.CorrelationId, so2DispatchStatus = result.DispatchStatus })
                : StatusCode(result.HttpStatus, new { errorCode = result.ErrorCode, message = result.Message, correlationId = result.CorrelationId });
        }
    }

}