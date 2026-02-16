namespace MQConnectionManager.Business.Models.RequestResponse.Response
{
    public class MQConnectionManagerResponse
    {
        public List<Messages> messages { get; set; }
    }


    public class Message
    {
        public string value { get; set; }
    }

    public class Messages
    {
        public List<Message> message { get; set; }
    }

}
