using FWGCentral;
using Service.Decoder;
using Service.MQTT;

namespace Service;

public interface IWrapper
{

    public IMQTTClient MqttClient { get; set; }
    public IDecoder Decoder { get; set; }
    public ICentralClient CentralClient { get; set; }
    public Task Start();

    public Task Stop();
}