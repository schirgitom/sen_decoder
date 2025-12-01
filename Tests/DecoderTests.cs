using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Service.Decoder;
using Utilities.Logging;
using Utils;
using Decoder = Service.Decoder.Decoder;

namespace Tests;

public class DecoderTests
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



    }
    
    
    [Test]
    public async Task TestTriphasoCorrect()
    {
        Service.Decoder.Decoder decoder = new  Service.Decoder.Decoder();

        String input = "cQqACgAAQSAAFBs2AJnF+QAAWBUAJSxcAAAAngAAAGoAAAAAAAABJQ==";




        await decoder.GetMeasurement(input);

    }
    
    
        
    
    [Test]
    public async Task TestTriphasoFail()
    {
        Service.Decoder.Decoder decoder = new  Service.Decoder.Decoder();

        String input = "EQqADQAAQRIJLAAHARIJKgAFACwJNAAFAE4=";




        await decoder.GetMeasurement(input);

    }



    


    
   
}