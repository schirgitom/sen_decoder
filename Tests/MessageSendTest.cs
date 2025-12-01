using MessageBroker;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Utilities.Logging;
using Utils;

namespace Tests;

public class MessageSendTest
{
    protected ISettings Settings;
    protected ISettingsHandler SettingsHandler;
    private DecoderLogger DecoderLogger;
    private IMessageSender Sender; 
    
    [SetUp]
    public async Task Setup()
    {
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<ISettings, DecoderSettings>();
        serviceCollection.AddSingleton<ISettingsHandler, TestSettingsHandler>();
        serviceCollection.AddSingleton<IMessageSender, MessageSender>();
        // serviceCollection.AddSingleton<IAquariumLogger, AquariumLogger>();


        var serviceProvider = serviceCollection.BuildServiceProvider();
        
        Settings = serviceProvider.GetRequiredService<ISettings>();
        SettingsHandler = serviceProvider.GetRequiredService<ISettingsHandler>();
        await SettingsHandler.Load();
        DecoderLogger = new DecoderLogger(Settings);
        await DecoderLogger.Init();

        Sender = serviceProvider.GetRequiredService<IMessageSender>();

  
        
    }


    [Test]
    public async Task SendTest()
    {
        await Sender.Connect();
        Boolean success = await Sender.Publish("Hallo?");
        
        Assert.IsTrue(success);
    }
    
    
}