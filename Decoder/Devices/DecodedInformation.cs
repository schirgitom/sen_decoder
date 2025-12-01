namespace Service.Decoder.Devices;

public class DecodedInformation
{
    public Sample Sample { get; set; }

    public String Prefix { get; set; }

    public String Information { get; set; }

    public String RemainingPayload { get; set; }
}