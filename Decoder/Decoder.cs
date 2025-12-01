using Serilog;
using Service.Decoder.Devices;
using Utilities.Logging;
using Utils;


namespace Service.Decoder
{
    public class Decoder : IDecoder
    {
        ILogger log = DecoderLogger.Logger.ForContext<Decoder>();
        private WattecoEnergyPowerDecoder decoder = new WattecoEnergyPowerDecoder();

        public Decoder()
        {
  
        }
       

        public async Task<WattecoPayload> GetMeasurement(String inputstring)
        {
            
            byte[] payload = Convert.FromBase64String(inputstring);
           
            var result = decoder.Decode(payload, 125);
            return result;
        }

       
    }
}
