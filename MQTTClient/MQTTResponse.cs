namespace Service.MQTT;

public class DeviceMessage
{
    public string id { get; set; }
    public EndDevice endDevice { get; set; }
    public int fPort { get; set; }
    public int fCntDown { get; set; }
    public int fCntUp { get; set; }
    public bool adr { get; set; }
    public bool confirmed { get; set; }
    public bool encrypted { get; set; }
    public string payload { get; set; }
    public string encodingType { get; set; }
    public long recvTime { get; set; }
    public long gwRecvTime { get; set; }
    public bool classB { get; set; }
    public bool delayed { get; set; }
    public double ulFrequency { get; set; }
    public string modulation { get; set; }
    public string dataRate { get; set; }
    public string codingRate { get; set; }
    public int gwCnt { get; set; }
    public List<GwInfo> gwInfo { get; set; }
}

public class EndDevice
{
    public string devEui { get; set; }
    public string devAddr { get; set; }
    public Cluster cluster { get; set; }
}

public class Cluster
{
    public long id { get; set; }
}

public class GwInfo
{
    public string gwEui { get; set; }
    public string rfRegion { get; set; }
    public double rssi { get; set; }
    public double snr { get; set; }
    public int channel { get; set; }
    public int radioId { get; set; }
    public int antenna { get; set; }
}


