using DAL.UnitOfWork;
using MQTTnet;
using Serilog;
using Utilities.Logging;

namespace Service.MQTT;

public class MQTTSettingsWrapper
{
    private ILogger log = DecoderLogger.Logger.ForContext<MQTTSettingsWrapper>();

    public MqttClientOptions ClientOptions { get; set; }


    public MQTTSettings MqttSettings { get; set; }
    
    public MQTTSettingsWrapper(MQTTSettings Settings)
    {
        int timeout = 3;
        
        if (Settings.Timeout > 0)
        {
            timeout = Settings.Timeout;
        }
        MqttClientOptionsBuilder serverOptions1 = new MqttClientOptionsBuilder()
            .WithClientId(Settings.ClientID)
            .WithTcpServer(Settings.Host, Settings.Port)
            .WithTimeout(TimeSpan.FromSeconds(timeout))
            .WithCleanSession();
            
        log.Debug("Adding MQTT Broker {Host}:{Port}", Settings.Host, Settings.Port);

        if (!String.IsNullOrEmpty(Settings.Username) && !String.IsNullOrEmpty(Settings.Password))
        {
            serverOptions1.WithCredentials(Settings.Username, Settings.Password);
            log.Debug("Adding Username and Passwort for MQTT Broker {Host}:{Port}", Settings.Host, Settings.Port);
        }

        if (Settings.UseTls)
        {
            log.Debug("MQTT Broker {Host}:{Port} using TLS", Settings.Host, Settings.Port);
            serverOptions1.WithTlsOptions(  o => o.WithCertificateValidationHandler(
                // The used public broker sometimes has invalid certificates. This sample accepts all
                // certificates. This should not be used in live environments.
                _ => true));
        }


        var options = serverOptions1.Build();
        
        ClientOptions = options;

        MqttSettings = Settings;

    }
}