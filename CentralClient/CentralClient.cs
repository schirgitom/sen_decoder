using DAL.UnitOfWork;
using EnergiewerkCentral;
using Serilog;
using Utilities.Logging;
using Utils;

namespace FWGCentral;

public class CentralClient : ICentralClient
{
    
    ILogger log = DecoderLogger.Logger.ForContext<CentralClient>();
    private CentralAPISettings APISettings = null;
    private String BaseUrl;
    public CentralClient(ISettings settings)
    {
        APISettings = settings.CentralAPISettings;

        if (APISettings != null)
        {

            BaseUrl = APISettings.Host + ":" + APISettings.Port;
        }
    }
    
 
    
    public async Task<List<Customer>> GetCustomers()
    {
        log.Debug("Start Getting Customers");

        using (var httpclient = new HTTPClient(APISettings))
        {
            CustomerClient customerClient = new CustomerClient(BaseUrl, httpclient.Client);

            try
            {
                return await customerClient.AllAsync();
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Customers");
                return null;
            }
        }

        return null;
    }

    public async Task<Customer> GetCustomer(int id)
    {
        log.Debug("Start Getting Customer  with ID {ID}", id);

        using (var httpclient = new HTTPClient(APISettings))
        {
            CustomerClient customerClient = new CustomerClient(BaseUrl, httpclient.Client);

            try
            {
                return await customerClient.CustomerGetAsync(id);
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Customers with ID {ID}", id);
                return null;
            }
        }

        return null;
    }

    public async Task<List<EnergyDevice>> GetEnergyDevices()
    {
        log.Debug("Start Getting Heat Devices");

        using (var httpclient = new HTTPClient(APISettings))
        {
            EnergyDeviceClient heatDeviceClient = new EnergyDeviceClient(BaseUrl, httpclient.Client);

            try
            {
                return await heatDeviceClient.AllAsync();
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Heat Devices");
                return null;
            }
        }

        return null;
    }

    public async Task<EnergyDevice> GetEnergyDevice(string deviceId)
    {
       
        log.Debug("Searching for Heat Device with ID {DeviceId}", deviceId);

        using (var httpclient = new HTTPClient(APISettings))
        {
            EnergyDeviceClient heatDeviceClient = new EnergyDeviceClient(BaseUrl, httpclient.Client);

            try
            {
                return await heatDeviceClient.GetByDeviceIDAsync(deviceId);
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Heat Device with DeviceID {DeviceID}", deviceId);
                return null;
            }
        }

        return null;
    }

   
    public async Task<HttpResponseMessage> CheckHealth()
    {
        log.Debug("Checking Health of Central Service");

        String url = BaseUrl + "/health";

        try
        {
            using (var httpclient = new HTTPClient(APISettings))
            {
                var result = await httpclient.Client.GetAsync(url);

                return result;
            }
        }
        catch (Exception e)
        {
            log.Error(e, "Could not get Health Status");
            return null;
        }
        
    }
}