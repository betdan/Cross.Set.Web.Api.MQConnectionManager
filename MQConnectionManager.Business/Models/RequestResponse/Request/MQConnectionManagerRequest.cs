namespace MQConnectionManager.Business.Models.RequestResponse.Request
{
    public class MQConnectionManagerRequest
    {
        public String host { get; set; } = null;
        public String port { get; set; } = null;
        public String channel { get; set; } = null;
        public String queueManager { get; set; } = null;
        public String queueNameSender { get; set; } = null;
        public String queueNameReceiver { get; set; } = null;
        public String message { get; set; } = null;
    }
}

