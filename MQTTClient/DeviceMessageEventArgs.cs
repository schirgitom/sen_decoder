using System.Security.Principal;

namespace Service.MQTT;

public class DeviceMessageEventArgs : EventArgs
{
    public DeviceMessage DeviceMessage { get; }

    public String Topic { get; set; }
    public DeviceMessageEventArgs(String topic, DeviceMessage deviceMessage)
    {
        this.Topic = topic;
        this.DeviceMessage = deviceMessage;
    }
}
