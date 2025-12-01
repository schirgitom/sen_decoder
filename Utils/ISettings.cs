using DAL.UnitOfWork;

namespace Utils
{
    public interface ISettings
    {
        public MQTTSettings MqttSettings { get; set; }
        
        public RabbitMQSettings RabbitMQSettings { get; set; }

        public CentralAPISettings CentralAPISettings { get; set; }

        public String LoggerSettings { get; set; }

    }
}
