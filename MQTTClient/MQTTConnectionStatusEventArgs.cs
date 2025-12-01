using System.Security.Principal;

namespace Service.MQTT;

public class MQTTConnectionStatusEventArgs : EventArgs
{
    public MQTTConnectionStatus ConnectionStatus { get; }

    public MQTTConnectionStatusEventArgs(MQTTConnectionStatus ConnectionStatus)
    {
       this.ConnectionStatus = ConnectionStatus;
    }
}


public enum MQTTConnectionStatus
{
    Connecting,
    Connected,
    Disconnected
}
