namespace Cross.Set.Web.Api.MQConnectionManager.Controllers
{

    using Microsoft.AspNetCore.Mvc;
    using System.Net;
    using System.Text.Json;
    using Framework.Services.CanonicalSignature;
    using ScheduledableCreditCard.Application.Contracts.Services;
    using global::MQConnectionManager.Business.Models.RequestResponse.Request;
    using global::MQConnectionManager.Business.Models.RequestResponse.Response;

    [Route("api/v1/[controller]")]
    [ApiController]

    public class MQConnectionManagerController(ILogger<MQConnectionManagerController> logger, IConfiguration config, IMQConnectionManagerServices srv) : ControllerBase
    {
        private readonly ILogger<MQConnectionManagerController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IConfiguration _configuration = config ?? throw new ArgumentNullException(nameof(config));
        private readonly IMQConnectionManagerServices _srv = srv ?? throw new ArgumentNullException(nameof(srv));

        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ServiceResponse<object>))]
        [Produces("application/json")]
        [HttpPost]
        public async Task<IActionResult> Add(ServiceRequest<ApplicationDto> req)
        {
            ApplicationDto applicationDto = req.Body!;
            _logger.LogInformation("Request: POST Servicio Body: {body}", JsonSerializer.Serialize(applicationDto));

            if (!ModelState.IsValid)
            {
                var serviceResult = new ServiceResult();

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    serviceResult!.Error!.Add(new ErrorDto
                    {
                        Message = error.ErrorMessage,
                        Code = "400"
                    });
                }
                return BadRequest(serviceResult);
            }

            ServiceResult sr = await _srv.EjecutaServicioAsync(applicationDto);

            var response = new ServiceResponse<MQConnectionManagerResponse>
            {
                SessionId = HttpContext.Items[key: "x-SessionId"]!.ToString() ?? "",
                TransactionId = HttpContext.Items[key: "x-TransactionId"]!.ToString() ?? "",
                Succeeded = sr.Error!.All(errorDto => errorDto.Code == "0"),
                Data = sr.Data,
                Errors = sr.Error!.Select(errorDto => new ErrorDetail { Code = errorDto.Code, Message = errorDto.Message }).ToList()
            };

            return Ok(response);
        }
    }
}



