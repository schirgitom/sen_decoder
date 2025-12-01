namespace MessageBroker;

public interface IMessageSender
{
    public Task<Boolean> Connect();
    
    public Task Disconnect();

    public Task<Boolean> Publish(String message);

}