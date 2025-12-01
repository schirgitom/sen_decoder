using DAL.UnitOfWork;

namespace Utils
{
    public class DecoderSettings : ISettings
    {
        public MQTTSettings MqttSettings { get; set; }
        public RabbitMQSettings RabbitMQSettings { get; set; }
        public CentralAPISettings CentralAPISettings { get; set; }
        public string LoggerSettings { get; set; }
    }
}
