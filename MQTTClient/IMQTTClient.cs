namespace Service.MQTT;

public interface IMQTTClient
{
    public Task Start();
    
    public Task<Boolean> IsConnected();
    
    public event EventHandler<DeviceMessageEventArgs> MessageReceived;
    public event EventHandler<MQTTConnectionStatusEventArgs> ConnectionChanged;

    public Task Publish(String topic, String payload);

    public Task SetTopic(String topic);

}