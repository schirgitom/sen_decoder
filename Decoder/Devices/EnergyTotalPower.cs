namespace Service.Decoder.Devices;

public class EnergyTotalPower : TriphasO
{
    public int PositiveActiveEnergy { get; set; }

    public int NegativeActiveEnergy { get; set; }

    public int PositiveReActiveEnergy { get; set; }

    public int NegativeReActiveEnergy { get; set; }

    public int PositiveActivePower { get; set; }

    public int NegativeActivePower { get; set; }

    public int PositiveReActivePower { get; set; }

    public int NegativeReActivePower { get; set; }
    
}