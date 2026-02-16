namespace MQConnectionManager.DataAccess.Contracts.Executions
{
    using MQConnectionManager.Business.Models.RequestResponse.Request;
    using MQConnectionManager.Business.Models.RequestResponse.Response;

    public interface IMQConnectionManagerExecute
    {
        Task<MQConnectionManagerResponse> ConsultaMQConnectionManagerClient(ApplicationDto req);
    }
}

