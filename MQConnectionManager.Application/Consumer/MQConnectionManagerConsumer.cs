namespace MQConnectionManager.MassTransit.Contracts
{
    using MQConnectionManager.Business.Models.RequestResponse.Response;

    using global::MassTransit;

    using Microsoft.Extensions.Logging;

    using Newtonsoft.Json;

    using ScheduledableCreditCard.Application.Contracts.Services;

    public class MQConnectionManagerConsumer(ILogger<MQConnectionManagerConsumer> logger, IMQConnectionManagerServices srv ) : IConsumer<MtEvent>
    {
        private readonly ILogger<MQConnectionManagerConsumer> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IMQConnectionManagerServices _srv = srv ?? throw new ArgumentNullException(nameof(srv));

        public async Task Consume(ConsumeContext<MtEvent> context)
        {
            ServiceResult res = new ServiceResult();
            var req = context.Message.Req;
            var reqJson = JsonConvert.SerializeObject(req);
            _logger.LogDebug("Mensaje recibido: {reqJson}", reqJson);
            res = await _srv.EjecutaServicioAsync(req);

            MtResultEvent resEvent = new MtResultEvent(context.Message.CorrelationId, DateTime.Now, res);
            await context.RespondAsync<MtResultEvent>(resEvent);
        }


    }
}
