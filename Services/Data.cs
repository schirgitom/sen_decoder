using System.Security.AccessControl;
using EnergiewerkCentral;
using FWGCentral;
using Service.Decoder;
using Service.Decoder.Devices;

namespace Service;

public class Data
{
    
    public WattecoPayload Payload { get; set; }
    public EnergyDevice EnergyDevice { get; set; }
    public String Type { get; set; }


}