namespace MQConnectionManager.Business.Models.RequestResponse.Response
{
    public class ServiceResult
    {
        public MQConnectionManagerResponse? Data { get; set; }
        public List<ErrorDto>? Error { get; set; }
    }
}

