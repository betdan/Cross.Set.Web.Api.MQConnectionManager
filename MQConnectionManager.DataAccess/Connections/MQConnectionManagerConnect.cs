namespace MQConnectionManager.DataAccess.Connections
{
    using IBM.WMQ;

    using Microsoft.Extensions.Configuration;

    using MQConnectionManager.Business.Models.RequestResponse.Request;
    using MQConnectionManager.DataAccess.Contracts.Connections;

    using System;
    using System.Text;

    public class MQConnectionManagerConnect(IConfiguration conf) : IMQConnectionManagerConnect
    {
        private MQQueueManager _queueManager;
        private MQQueue _queue;
        private MQQueue _receiveQueue;
        private readonly IConfiguration _conf = conf ?? throw new ArgumentNullException(nameof(conf));

        // Método para conectar y enviar mensaje a MQ con respuesta
        public string MQSendMessage(MQConnectionManagerRequest req)
        {
            try
            {
                // Habilitar soporte para codificaciones extendidas (EBCDIC)
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                // Configurar conexión a MQ
                MQEnvironment.Hostname = req.host;
                MQEnvironment.Port = int.TryParse(req.port, out int port) ? port : 1414;
                MQEnvironment.Channel = req.channel;

                // Conectar al Queue Manager
                _queueManager = new MQQueueManager(req.queueManager);

                // Abrir la cola de envío
                _queue = _queueManager.AccessQueue(req.queueNameSender, MQC.MQOO_OUTPUT);

                // Crear mensaje de envío
                MQMessage mqMessage = new MQMessage();
                mqMessage.Format = MQC.MQFMT_STRING;
                mqMessage.CharacterSet = 1208; // UTF-8 para evitar problemas de codificación
                mqMessage.WriteString(req.message);
                mqMessage.ReplyToQueueName = req.queueNameReceiver; // Definir la cola de respuesta

                MQPutMessageOptions pmo = new MQPutMessageOptions();
                _queue.Put(mqMessage, pmo); // Enviar mensaje

                Console.WriteLine("Mensaje enviado correctamente a MQ.");

                // Leer la respuesta solo si hay cola de respuesta
                if (!string.IsNullOrEmpty(req.queueNameReceiver))
                {
                    _receiveQueue = _queueManager.AccessQueue(req.queueNameReceiver, MQC.MQOO_INPUT_AS_Q_DEF);

                    MQMessage receivedMessage = new MQMessage();
                    receivedMessage.CharacterSet = 1208; // UTF-8 para evitar problemas de decodificación

                    MQGetMessageOptions gmo = new MQGetMessageOptions
                    {
                        Options = MQC.MQGMO_WAIT | MQC.MQGMO_SYNCPOINT, // Leer y marcar el mensaje para eliminación
                        WaitInterval = 5000 // Espera hasta 5 segundos por la respuesta
                    };

                    try
                    {
                        _receiveQueue.Get(receivedMessage, gmo);
                        string responseText = receivedMessage.ReadString(receivedMessage.DataLength);

                        _queueManager.Commit(); // Confirma la eliminación del mensaje de la cola

                        Console.WriteLine($"Respuesta recibida y mensaje eliminado: {responseText}");
                        return responseText;
                    }
                    catch (MQException ex) when (ex.ReasonCode == MQC.MQRC_NO_MSG_AVAILABLE)
                    {
                        Console.WriteLine("No hay mensajes en la cola de respuesta.");
                        return "No response message available.";
                    }
                }

                return "Mensaje enviado sin respuesta esperada.";
            }
            catch (MQException ex)
            {
                Console.WriteLine($"Error en MQ: {ex.Message}");
                return $"Error MQ: {ex.Message}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general: {ex.Message}");
                return $"Error general: {ex.Message}";
            }
            finally
            {
                // Cerrar recursos
                _queue?.Close();
                _receiveQueue?.Close();
                _queueManager?.Disconnect();
            }
        }


    }
}
