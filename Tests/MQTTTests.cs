using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Service.MQTT;
using Utilities.Logging;
using Utils;

namespace Tests;

public class Tests
{
    
    protected ISettings Settings;
    protected ISettingsHandler SettingsHandler;
    private DecoderLogger DecoderLogger;
    
    [SetUp]
    public async Task Setup()
    {
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<ISettings, DecoderSettings>();
        serviceCollection.AddSingleton<ISettingsHandler, TestSettingsHandler>();
        // serviceCollection.AddSingleton<IAquariumLogger, AquariumLogger>();


        var serviceProvider = serviceCollection.BuildServiceProvider();
        
        Settings = serviceProvider.GetRequiredService<ISettings>();
        SettingsHandler = serviceProvider.GetRequiredService<ISettingsHandler>();
        await SettingsHandler.Load();
        DecoderLogger = new DecoderLogger(Settings);
        await DecoderLogger.Init();


        ILogger log = DecoderLogger.Logger;
            
        log.Information("Starting test");
        
    }

    [Test]
    public async Task Test1()
    {
      
        MQTTClient client = new MQTTClient(this.Settings);

        await client.Start();
        
        Assert.That(client.IsConnected(), Is.True);

    }
    
    [Test]
    public async Task TestWaitMessage()
    {
      
        MQTTClient client = new MQTTClient(this.Settings);

        await client.SetTopic("test/topic");
        
        await client.Start();
        
        Assert.That(client.IsConnected(), Is.True);
        
        
        

    }
}