using EnergiewerkCentral;

namespace FWGCentral;

public interface ICentralClient
{
    public Task<List<Customer>> GetCustomers();
    public Task<Customer> GetCustomer(int id);
    public Task<List<EnergyDevice>> GetEnergyDevices();
    public Task<EnergyDevice> GetEnergyDevice(String deviceId);
    public Task<HttpResponseMessage> CheckHealth();
   
    
}