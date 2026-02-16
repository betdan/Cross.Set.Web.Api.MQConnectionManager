namespace MQConnectionManager.DataAccess.Executions
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    using MQConnectionManager.Business.Models.RequestResponse.Request;
    using MQConnectionManager.Business.Models.RequestResponse.Response;
    using MQConnectionManager.DataAccess.Contracts.Connections;
    using MQConnectionManager.DataAccess.Contracts.Executions;

    public class MQConnectionManagerExecute(IMQConnectionManagerConnect con, ILogger<MQConnectionManagerExecute> logger, IConfiguration conf) : IMQConnectionManagerExecute
    {
        private readonly IMQConnectionManagerConnect _con = con ?? throw new ArgumentNullException(nameof(con));
        private readonly ILogger<MQConnectionManagerExecute> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IConfiguration _conf = conf ?? throw new ArgumentNullException(nameof(conf));

        public async Task<MQConnectionManagerResponse> ConsultaMQConnectionManagerClient(ApplicationDto req)
        {
            MQConnectionManagerRequest reqMQ = new MQConnectionManagerRequest();
            reqMQ = req.data;
            string res = await Task.Run(() => _con.MQSendMessage(reqMQ));

            return new MQConnectionManagerResponse
            {
                messages = new List<Messages>
                {
                    new Messages
                    {
                        message = new List<Message>
                        {
                            new Message { value = res ?? "Sin respuesta" }
                        }
                    }
                }
            };
        }
    }

}

