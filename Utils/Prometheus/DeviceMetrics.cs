using Prometheus;

namespace Utils.Prometheus;

public static class DeviceMetrics
{
    public static readonly Gauge LastSeen = Metrics
        .CreateGauge("device_last_seen_timestamp", "Zeitpunkt (Unix) des letzten Empfangs vom Gerät", 
            new GaugeConfiguration
            {
                LabelNames = new[] { "device_id" }
            });
    
    public static readonly Gauge LastSuccessfulDecoded = Metrics
        .CreateGauge("device_successful_decoded_timestamp", "Zeitpunkt (Unix) des letzten erfolgreichen Empfangs", 
            new GaugeConfiguration
            {
                LabelNames = new[] { "device_id" }
            });
}