namespace Service.Decoder;

public class Measurement
{
    public DateTime Time { get; set; }
    public Double Energy { get; set; }

    public Double Power { get; set; }

    public Double Volume { get; set; }

    public Double Flow { get; set; }

    public Double FlowRun { get; set; }

    public Double ReturnRun { get; set; }

  


    public String Raw { get; set; }
}