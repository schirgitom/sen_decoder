using DAL.UnitOfWork;
using Utils;

namespace Tests
{
    public class TestSettingsHandler : ISettingsHandler
    {
        ISettings Settings = null;
        public TestSettingsHandler(ISettings settings)
        {
            this.Settings = settings;
        }

        public async Task Load()
        {
           // Settings.LoggerSettings = "{\"Using\": [ \"Serilog.Sinks.Console\", \"Serilog.Sinks.File\", \"Serilog.Enrichers.Environment\" ],\r\n    \"MinimumLevel\": {\r\n      \"Default\": \"Verbose\",\r\n      \"Override\": {\r\n        \"Microsoft\": \"Warning\",\r\n        \"System\": \"Warning\",\r\n        \"Context.DataAcquisition\": \"Warning\"\r\n      }\r\n    },\r\n    \"WriteTo\": [\r\n      {\r\n        \"Name\": \"Console\",\r\n        \"Args\": {\r\n          \"theme\": \"Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console\",\r\n          \"outputTemplate\": \"{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}\"\r\n        }\r\n      },\r\n      {\r\n        \"Name\": \"File\",\r\n        \"Args\": {\r\n          \"path\": \"\\\\Logs\\\\log.log\",\r\n          \"rollingInterval\": \"Day\"\r\n        }\r\n      }\r\n    ],\r\n    \"Enrich\": [ \"FromLogContext\", \"WithMachineName\", \"WithThreadId\" ]}";

           String cfg = "{\n  \"Serilog\": {\n    \"MinimumLevel\": {\n      \"Default\": \"Information\",\n      \"Override\": {\n        \"Microsoft\": \"Warning\",\n        \"System\": \"Warning\"\n      }\n    },\n    \"WriteTo\": [\n      {\n        \"Name\": \"Console\"\n      },\n      {\n        \"Name\": \"File\",\n        \"Args\": {\n          \"path\": \"Logs/log-.txt\",\n          \"rollingInterval\": \"Day\"\n        }\n      }\n    ],\n    \"Enrich\": [\"FromLogContext\", \"WithMachineName\"]\n  }\n}\n";
           Settings.LoggerSettings = cfg;
           
           
        MQTTSettings mqttSettings = new MQTTSettings();
    


        Settings.MqttSettings = mqttSettings;
        
        
        CentralAPISettings centralAPISettings = new CentralAPISettings();
        centralAPISettings.Host = "http://127.0.0.1";
        centralAPISettings.Port = 5288;
        
        Settings.CentralAPISettings = centralAPISettings;
        
        
        RabbitMQSettings  rabbitMQSettings = new RabbitMQSettings();
        rabbitMQSettings.Host = "10.150.20.103";
        rabbitMQSettings.Port = 5672;
        rabbitMQSettings.ExchangeName = "fwg";
        rabbitMQSettings.UserName = "fwguser";
        rabbitMQSettings.Password = "fwgpass";
        
        Settings.RabbitMQSettings = rabbitMQSettings;

        }
    }
}