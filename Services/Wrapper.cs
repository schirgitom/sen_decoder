using FWGCentral;
using MessageBroker;
using Newtonsoft.Json;
using Serilog;
using Service.Decoder;
using Service.MQTT;
using System.Collections.Concurrent;
using EnergiewerkCentral;
using Polly;
using Polly.Retry;
using Service.Decoder.Devices;
using Utilities.Logging;
using Utils;
using Utils.Prometheus;

namespace Service;

public class Wrapper : IWrapper
{
    private ILogger log = DecoderLogger.Logger.ForContext<Wrapper>();

    private ConcurrentDictionary<String, EnergyDevice> EnergyDevices = new ConcurrentDictionary<String, EnergyDevice>();
    private ConcurrentDictionary<int, Customer> Customers = new ConcurrentDictionary<int, Customer>();

    public Wrapper(IMQTTClient client, IDecoder decoder, ICentralClient centralClient, IMessageSender messageSender,
        ISettings settings)
    {
        this.MqttClient = client;
        this.Decoder = decoder;
        this.CentralClient = centralClient;
        this.MessageSender = messageSender;
        this.Settings = settings;
    }

    public ISettings Settings { get; set; }
    public IMQTTClient MqttClient { get; set; }
    public IDecoder Decoder { get; set; }
    public ICentralClient CentralClient { get; set; }
    public IMessageSender MessageSender { get; set; }
  

    public async Task Start()
    {
        log.Information("Starting Application");


        var retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .OrResult<HttpResponseMessage>(r => r == null || !r.IsSuccessStatusCode)
            .WaitAndRetryAsync(
                retryCount: int.MaxValue,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Min(60, Math.Pow(2, attempt))),
                onRetry: (outcome, timespan, attempt, context) =>
                {
                    log.Warning(
                        $"Connection Attempt #{attempt} failed. Next attempt in {timespan.TotalSeconds} Seconds.");
                });


        HttpResponseMessage response = await retryPolicy.ExecuteAsync(async () =>
        {
            log.Information("Trying Connection to Central Serivce On {Url}", Settings.CentralAPISettings.Host+":"+Settings.CentralAPISettings.Port);
            var result = await CentralClient.CheckHealth();
            return result;
        });


        List<EnergyDevice> devices = new List<EnergyDevice>();
        log.Information("Loading Devices");

        devices = await CentralClient.GetEnergyDevices();

        if (devices != null)
        {
            log.Verbose("Devices found");
            foreach (var device in devices)
            {
                DeviceMetrics.LastSeen
                    .WithLabels(device.DeviceID)
                    .Set(0);
                log.Verbose("Adding Device {Device}", device.DeviceName);
                await MqttClient.SetTopic(device.Topic);

                if (EnergyDevices.ContainsKey(device.DeviceID) == false)
                {
                    EnergyDevices.TryAdd(device.DeviceID, device);
                }
                else
                {
                    EnergyDevices[device.DeviceID] = device;
                }
            }
        }
        else
        {
            log.Error("No Energy Devices Found");
        }

        List<Customer> customers = new List<Customer>();

        log.Information("Loading Customers");

        customers = await CentralClient.GetCustomers();

        if (customers != null)
        {
            log.Verbose("Customers found");
            foreach (Customer customer in customers)
            {
                log.Verbose("Adding Customer {Customer}", customer.Name);
                if (Customers.ContainsKey(customer.Id) == false)
                {
                    Customers.TryAdd(customer.Id, customer);
                }
                else
                {
                    Customers[customer.Id] = customer;
                }
            }
        }
        else
        {
            log.Error("No Customers Found");
        }



        await MessageSender.Connect();
        await MqttClient.Start();
        MqttClient.MessageReceived += MessageReceived;
    }


    private async void MessageReceived(object? sender, DeviceMessageEventArgs e)
    {
        var unixTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        DeviceMetrics.LastSeen
            .WithLabels(e.DeviceMessage.endDevice.devEui)
            .Set(unixTimestamp);

        EnergyDevice device = await CentralClient.GetEnergyDevice(e.DeviceMessage.endDevice.devEui);

        if (device == null)
        {
            if (EnergyDevices.ContainsKey(e.DeviceMessage.endDevice.devEui))
            {
                device = EnergyDevices[e.DeviceMessage.endDevice.devEui];
            }
        }
        
        if (device != null)
        {
            Task<WattecoPayload> tsk = Decoder.GetMeasurement(e.DeviceMessage.payload);
            tsk.Wait();

            if (tsk.Result != null)
            {
                if (tsk.Result.Data != null)
                {

                    log.Verbose("Measurement found from Device {Device}", e.DeviceMessage.endDevice.devEui);

                    DeviceMetrics.LastSuccessfulDecoded
                        .WithLabels(e.DeviceMessage.endDevice.devEui)
                        .Set(unixTimestamp);



                    Customer customer = await CentralClient.GetCustomer(device.FK_Customer);

                    if (customer == null)
                    {
                        if (Customers.ContainsKey(device.FK_Customer))
                        {
                            customer = Customers[device.FK_Customer];
                        }
                    }

                    if (customer != null)
                    {

                        Data data = new Data();
                        data.EnergyDevice = device;
                        data.Payload = tsk.Result;
                        data.Type = tsk.Result.Data.GetType().ToString();

                        String payload = JsonConvert.SerializeObject(data);

                        MessageSender.Publish(payload);
                    }
                }
            }
            else
            {
                log.Warning("Device {DeviceEUI} -  Message {Message} not decoded", e.DeviceMessage.endDevice.devEui,  e.DeviceMessage.payload);
            }
        }
        else
        {
            log.Warning("Device {DeviceEUI} not found", e.DeviceMessage.endDevice.devEui);
        }
    }

    public Task Stop()
    {
        throw new NotImplementedException();
    }
}