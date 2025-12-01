using Service.Decoder.Devices;

namespace Service.Decoder
{
    public class DataPointItem
    {

        public DataPointItem(String prefix, String unit, int decimals, Double scalingfactor = 1)
        {
            this.Unit = unit;
            this.Prefix = prefix;
            this.Decimals = decimals;
            this.ScalingFactor = scalingfactor;
        }

        public String Prefix { get; set; }

        public String Unit { get; set; }

        public int Decimals { get; set; }

        public Double ScalingFactor { get; set; } = 1;
        

     

    }
}
