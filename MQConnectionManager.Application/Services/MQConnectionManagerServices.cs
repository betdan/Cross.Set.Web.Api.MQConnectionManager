namespace MQConnectionManager.Application.Services
{
    using Microsoft.Extensions.Logging;
    using System.Text.Json;
    using MQConnectionManager.DataAccess.Contracts.Executions;
    using ScheduledableCreditCard.Application.Contracts.Services;
    using MQConnectionManager.Business.Models.RequestResponse.Response;
    using MQConnectionManager.Business.Models.RequestResponse.Request;

    public class MQConnectionManagerServices(ILogger<MQConnectionManagerServices> logger, IMQConnectionManagerExecute exec) : IMQConnectionManagerServices
    {
        private readonly ILogger<MQConnectionManagerServices> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IMQConnectionManagerExecute _exec = exec ?? throw new ArgumentNullException(nameof(exec));

        public async Task<ServiceResult> EjecutaServicioAsync(ApplicationDto req)
        {
            ServiceResult res = new ServiceResult();
            List<ErrorDto> errors = new List<ErrorDto>();

            _logger.LogDebug($"Mensaje recibido: {JsonSerializer.Serialize(req)}");
            var resdb = await _exec.ConsultaMQConnectionManagerClient(req);
            res.Data = resdb;

            ErrorDto error = new ErrorDto
            {
                Code = "0",
                Message = "OK"
            };
            errors.Add(error);

            res.Error = errors;

            return res;
        }
    }
}

