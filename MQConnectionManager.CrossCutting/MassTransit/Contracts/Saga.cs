namespace MQConnectionManager.MassTransit.Contracts
{
    using MQConnectionManager.Business.Models.RequestResponse.Request;
    using MQConnectionManager.Business.Models.RequestResponse.Response;

    using global::MassTransit;

    using System.Text.Json.Serialization;

    // Clase MtEvent: Representa el mensaje que se enviará a través de MassTransit
    [JsonSerializable(typeof(MQConnectionManagerResponse))]
    public record MtEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; init; } // Identificador de correlación para el mensaje
        public DateTime FechaSolicitud { get; init; } // Fecha y hora de solicitud del mensaje
        public ApplicationDto Req { get; init; } // Datos de la solicitud

        [JsonConstructor]
        public MtEvent(Guid correlationId, DateTime fechaSolicitud, ApplicationDto req)
        {
            CorrelationId = correlationId;
            FechaSolicitud = fechaSolicitud;
            Req = req;
        }
    }

    // Clase MtResultEvent: Representa la respuesta al mensaje enviado a través de MassTransit
    [JsonSerializable(typeof(MtEvent))]
    public record MtResultEvent : CorrelatedBy<Guid>
    {
        public Guid CorrelationId { get; init; } // Identificador de correlación para el mensaje de respuesta
        public DateTime Timestamp { get; init; } // Marca de tiempo de la respuesta
        public ServiceResult Res { get; init; } // Datos de la respuesta

        [JsonConstructor]
        public MtResultEvent(Guid correlationId, DateTime timestamp, ServiceResult res)
        {
            CorrelationId = correlationId;
            Timestamp = timestamp;
            Res = res;
        }
    }
}

