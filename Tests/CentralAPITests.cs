using FWGCentral;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Service.MQTT;
using Utilities.Logging;
using Utils;

namespace Tests;

public class CentralAPITests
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
    public async Task TestHeatDevices()
    {
      
        CentralClient client = new CentralClient(this.Settings);

        var heatDevices = await client.GetEnergyDevices();
        
        Assert.That(heatDevices, Is.Not.Null);

    }
}