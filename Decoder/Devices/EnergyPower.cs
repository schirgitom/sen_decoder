namespace Service.Decoder.Devices;

public class EnergyPower : TriphasO
{
    public int ActiveEnergyPhaseA { get; set; }

    public int ActiveEnergyPhaseB { get; set; }

    public int ActiveEnergyPhaseC { get; set; }

    public int ReActiveEnergyPhaseA { get; set; }

    public int ReActiveEnergyPhaseB { get; set; }

    public int ReActiveEnergyPhaseC { get; set; }

    public int ReActiveEnergyPhaseABC { get; set; }

    public int ActiveEnergyPhaseABC { get; set; }
    
}