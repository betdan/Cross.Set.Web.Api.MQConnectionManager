namespace MQConnectionManager.DataAccess.Contracts.Connections
{
    using MQConnectionManager.Business.Models.RequestResponse.Request;

    public interface IMQConnectionManagerConnect
    {
        string MQSendMessage(MQConnectionManagerRequest req);

    }
}

