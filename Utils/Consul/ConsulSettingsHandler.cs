using DAL.UnitOfWork;
using Newtonsoft.Json;
using System.ComponentModel;

namespace Utils.Consul
{
    public class ConsulSettingsHandler : ISettingsHandler
    {
        ISettings Settings { get; set; }
        public ConsulSettingsHandler(ISettings settings)
        {
            Settings = settings;
        }
        public async Task Load()
        {
            using (ConsulClient cli = new ConsulClient())
            {
                Boolean conn = await cli.Connect();

                if (conn)
                {
                    try
                    {
                        String logger = await cli.GetKey("Decoder/Logger");
                        Settings.LoggerSettings = logger;
                        
                        String mqtt = await cli.GetKey("Decoder/MQTT");
                        MQTTSettings mqttSettings = JsonConvert.DeserializeObject<MQTTSettings>(mqtt);
                        Settings.MqttSettings = mqttSettings;
                        
                        String rabbitmq = await cli.GetKey("Decoder/RabbitMQ");
                        RabbitMQSettings rabbitSettings = JsonConvert.DeserializeObject<RabbitMQSettings>(rabbitmq);
                        Settings.RabbitMQSettings = rabbitSettings;
                        
                        String centrtalapi = await cli.GetKey("Decoder/CentralAPI");
                        CentralAPISettings centralAPISettings = JsonConvert.DeserializeObject<CentralAPISettings>(centrtalapi);
                        Settings.CentralAPISettings = centralAPISettings;
                    }
                    catch (Exception ex)
                    {
                        WarningException myEx = new WarningException("Error during reading configuration", ex);
                        Console.WriteLine(myEx);
                    }

                }

            }
        }
    }
}
