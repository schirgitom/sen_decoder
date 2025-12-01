using Service.Decoder.Devices;

namespace Service.Decoder
{
    public interface IDecoder
    {
       // public Task<Dictionary<String,Sample>> Decode(String payload);
        
        public Task<WattecoPayload> GetMeasurement(String input);
    }
    
    
}
