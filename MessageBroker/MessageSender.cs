using DAL.UnitOfWork;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using System.Text;
using Utilities.Logging;
using Utils;

namespace MessageBroker;

public class MessageSender : IMessageSender
{
    private RabbitMQSettings RabbitMqSettings = null;

    private ConnectionFactory Factory = null;
    private IConnection Connection = null;
    private IChannel Channel = null;
    private String exchangeName = "";
    
    String QueueName = "energiewerk.data.received";

    ILogger log = DecoderLogger.Logger.ForContext<MessageSender>();

    public MessageSender(ISettings settings)
    {
        this.RabbitMqSettings = settings.RabbitMQSettings;
    }

    public async Task<Boolean> Connect()
    {
        try
        {
            log.Information("Starting connection to RabbitMQ - {Host}:{Port}", RabbitMqSettings.Host, RabbitMqSettings.Port);
            Factory = new ConnectionFactory
            {
                HostName = RabbitMqSettings.Host,
                Port = RabbitMqSettings.Port,
                VirtualHost = RabbitMqSettings.VirtualHost,
                AutomaticRecoveryEnabled = RabbitMqSettings.AutomaticRecoveryEnabled,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(RabbitMqSettings.NetworkRecoveryInterval)
            };

            if (!String.IsNullOrEmpty(RabbitMqSettings.UserName) && !String.IsNullOrEmpty(RabbitMqSettings.Password))
            {
                Factory.UserName = RabbitMqSettings.UserName;
                Factory.Password = RabbitMqSettings.Password;
            }
            
             exchangeName = RabbitMqSettings.ExchangeName;

            Connection = await Factory.CreateConnectionAsync();
            Channel = await Connection.CreateChannelAsync();

            Connection.ConnectionShutdownAsync += ConnectionOnConnectionShutdownAsync;
            Connection.RecoverySucceededAsync += ConnectionOnRecoverySucceededAsync;
            Connection.ConnectionRecoveryErrorAsync += ConnectionOnConnectionRecoveryErrorAsync;
            Connection.CallbackExceptionAsync += ConnectionOnCallbackExceptionAsync;

            await Channel.QueueDeclareAsync(
                queue: QueueName, 
                durable: false, exclusive: false,
                autoDelete: false,
                arguments: null);

            if (Connection.IsOpen)
            {
                log.Information("Connection established");
            }
            else
            {
                log.Warning("Connection not established");
            }


            if (Channel.IsOpen)
            {
                log.Information("Channel open");
            }
            else
            {
                log.Warning("Channel not open");
            }

            if (Channel.IsOpen && Connection.IsOpen)
            {
                return true;
            }

        }
        catch (Exception e)
        {
            log.Error(e, "Connection could not be established");
            // throw;
        }


        return false;
    }

    private async Task ConnectionOnCallbackExceptionAsync(object sender, CallbackExceptionEventArgs @event)
    {
        log.Warning(@event.Exception, "Callback Exception");
    }

    private async Task ConnectionOnConnectionRecoveryErrorAsync(object sender, ConnectionRecoveryErrorEventArgs @event)
    {
        log.Warning(@event.Exception, "Recovery Error");
    }

    private async Task ConnectionOnRecoverySucceededAsync(object sender, AsyncEventArgs @event)
    {
        log.Debug("Recovery Succeeded");
    }

    private async Task ConnectionOnConnectionShutdownAsync(object sender, ShutdownEventArgs @event)
    {
        log.Debug("Connection shut down - {Reason}", @event.ReplyText);
    }

    public async Task Disconnect()
    {
        if (Connection != null)
        {
            Connection.Dispose();
        }

        if (Channel != null)
        {
            Channel.Dispose();
        }

        if (Factory != null)
        {
        }
    }

    public async Task<Boolean> Publish(string message)
    {

        var body = Encoding.UTF8.GetBytes(message);

        // Nachricht über den Standard-Exchange an die Queue senden

        try
        {
            if (Channel != null && Channel.IsOpen)
            {
                await Channel.BasicPublishAsync(
                    exchange: exchangeName,
                    routingKey: "data.received",
                    body: body);

                log.Verbose("Published Message {Message} to Queue {Queue}", message, QueueName);

                return true;
            }
        }
        catch (Exception e)
        {
            log.Warning(e, "Failed to publish message to Queue {Queue}", QueueName);
        }

        return false;
    }
}