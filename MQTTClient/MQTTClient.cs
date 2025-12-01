using DAL.UnitOfWork;
using MQTTnet;
using MQTTnet.Packets;
using Newtonsoft.Json;
using Serilog;
using System.Text;
using Utilities.Logging;
using Utils;


namespace Service.MQTT;

public class MQTTClient : IMQTTClient
{
    ILogger log = DecoderLogger.Logger.ForContext<MqttClient>();
    private IMqttClient mqttClient = null;
    int timeout = 3000;
    private int currentServerIndex = 0;
    private readonly object lockObj = new object();
    private List<String> Topics = new();

    public event EventHandler<DeviceMessageEventArgs> MessageReceived;
    public event EventHandler<MQTTConnectionStatusEventArgs> ConnectionChanged;


    Boolean isConneted = false;

    private MQTTSettings Settings;

    public MQTTClient(ISettings settings)
    {
        this.Settings = settings.MqttSettings;
    }



    private List<MQTTSettingsWrapper> ClientsOptionList = new();

    public async Task Start()
    {

        log.Information("Starting MQTT");

            log.Information("Adding MQTT Broker {Host}:{Port}", Settings.Host, Settings.Port);
            MQTTSettingsWrapper wrapper = new MQTTSettingsWrapper(this.Settings);

            ClientsOptionList.Add(wrapper);


        var mqttFactory = new MqttClientFactory();

        mqttClient = mqttFactory.CreateMqttClient();

        mqttClient.ApplicationMessageReceivedAsync += HandleReceivedApplicationMessage;
        mqttClient.ConnectingAsync += MqttConnectingEvent;
        mqttClient.DisconnectedAsync += MQTTDisconnectedEvent;
        mqttClient.ConnectedAsync += MQTTConnectedEvent;

        await ConnectAsync();


        if (mqttClient.IsConnected)
        {
            List<MqttTopicFilter> topics = new List<MqttTopicFilter>();
            var subscribeOptions = new MqttClientSubscribeOptionsBuilder();
            log.Information("Setting Up Topic Filter");


            if (Topics != null && Topics.Count > 0)
            {
                foreach (String str in Topics)
                {
                    log.Debug("Setting Up Topic Filter for Topic {Topic}", str);
                    subscribeOptions.WithTopicFilter(new MqttTopicFilterBuilder().WithTopic(str)
                        .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce).Build());
                }
            }
            else
            {
                log.Debug("No Topics set, listening to everyone");
                subscribeOptions.WithTopicFilter(new MqttTopicFilterBuilder().WithTopic("#")
                    .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce).Build());
            }

            log.Information("Subscribing");
            await mqttClient.SubscribeAsync(subscribeOptions.Build());
            log.Information("Listening for Messages and setting Handlers");
        }
        else
        {
            log.Warning("No connection to MQTT Broker");
        }



    }


    private async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        await TryConnectAsync(cancellationToken);
    }

    private async Task TryConnectAsync(CancellationToken cancellationToken)
    {
        bool connected = false;
        int attempts = 0;
        while (!connected && attempts < ClientsOptionList.Count && !cancellationToken.IsCancellationRequested)
        {

            var options = ClientsOptionList[currentServerIndex].ClientOptions;
            var server = ClientsOptionList[currentServerIndex].MqttSettings;
            try
            {


                log.Debug("Trying connection to Broker {Host}:{Port}", server.Host, server.Port);
                await mqttClient.ConnectAsync(options, cancellationToken);
                connected = true;
                log.Information("Connection established to Broker {Host}:{Port}", server.Host, server.Port);
            }
            catch (Exception ex)
            {
                log.Warning(ex, "No connection to Broker {Host}:{Port}", server.Host, server.Port);
                // Schalte zum nächsten Server in der Liste um
                lock (lockObj)
                {
                    currentServerIndex = (currentServerIndex + 1) % ClientsOptionList.Count;
                }
                attempts++;
                // Warte ein wenig, bevor der nächste Versuch gestartet wird
                await Task.Delay(TimeSpan.FromMilliseconds(timeout), cancellationToken);
            }
        }

        if (!connected)
        {
            log.Error("No Connection to MQTT Broker");
        }
    }

    private async Task MQTTConnectedEvent(MqttClientConnectedEventArgs arg)
    {
        log.Debug("Connected to MQTT Broker");
        await HandleConnectionChange(MQTTConnectionStatus.Connected);
    }

    private async Task MQTTDisconnectedEvent(MqttClientDisconnectedEventArgs arg)
    {
        log.Debug("Connection closed");

        await ReconnectAsync();


    }

    private async Task ReconnectAsync()
    {
        while (!mqttClient.IsConnected)
        {
            try
            {
                await TryConnectAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                log.Debug(ex, $"Reconnect failed");
                await HandleConnectionChange(MQTTConnectionStatus.Disconnected);
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
        }
    }

    private async Task MqttConnectingEvent(MqttClientConnectingEventArgs arg)
    {
        await HandleConnectionChange(MQTTConnectionStatus.Connecting);
    }

    private async Task HandleConnectionChange(MQTTConnectionStatus connectionStatus)
    {

        log.Verbose("Detected Connection Change  {Status}", connectionStatus);

        try
        {

            OnConnectionChange(new MQTTConnectionStatusEventArgs(connectionStatus));

        }
        catch (Exception exception)
        {
            log.Warning("Could not update Connection Status");

            throw;
        }

    }



    public async Task<bool> IsConnected()
    {
        return mqttClient.IsConnected;
    }

    protected virtual void OnMessageReceived(DeviceMessageEventArgs e)
    {
        MessageReceived?.Invoke(this, e);
    }

    protected virtual void OnConnectionChange(MQTTConnectionStatusEventArgs e)
    {
        ConnectionChanged?.Invoke(this, e);
    }

    public async Task Publish(string topic, string payload)
    {
        var msg = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
            .Build();

        await mqttClient.PublishAsync(msg);
    }

    public async Task SetTopic(string topic)
    {

        String topics = "$share/Energiewerk/" + topic;

        Topics.Add(topics);
    }

    private async Task HandleReceivedApplicationMessage(MqttApplicationMessageReceivedEventArgs e)
    {
        string payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
        try
        {
            DeviceMessage message = JsonConvert.DeserializeObject<DeviceMessage>(payload);

            if (message.encodingType.Equals("BASE64"))
            {

                log.Verbose("New Message on Topic {Topic}: {Payload}", e.ApplicationMessage.Topic, payload);

                OnMessageReceived(new DeviceMessageEventArgs(e.ApplicationMessage.Topic, message));
            }
            else
            {
                log.Warning("Message is not in Hexadecimal format");
            }
        }
        catch (Exception exception)
        {
            log.Verbose(exception, "Could not Serialize Message on Topic {Topic}: {Payload}", e.ApplicationMessage.Topic, payload);

            throw;
        }

    }


}