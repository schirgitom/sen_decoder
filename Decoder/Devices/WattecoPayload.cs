using System.Security.Principal;

namespace Service.Decoder.Devices;

public class WattecoPayload
{

    public int Port { get; set; }

    public String PayloadHex { get; set; }

    public DateTime TimeStamp { get; set; }

    public String ClusterID { get; set; }

    public String AttributeID { get; set; }

    public String CommandID {get; set; }

    public TriphasO Data { get; set; }

    public String Error { get; set; }
    
    public String Type { get; set; }
    
 
}