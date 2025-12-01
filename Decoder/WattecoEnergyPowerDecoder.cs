using System;
using System.Collections.Generic;
using System.Globalization;
using Service.Decoder.Devices;

public class WattecoEnergyPowerDecoder
{
    // Hilfsfunktion: Unsigned → Signed Integer

        // Hilfsfunktion: Unsigned → Signed Integer
        private static int UintToInt(uint value, int size)
        {
            switch (size)
            {
                case 2:
                    if ((value & 0x8000) > 0)
                        return (int)(value - 0x10000);
                    break;
                case 3:
                    if ((value & 0x800000) > 0)
                        return (int)(value - 0x1000000);
                    break;
                case 4:
                    if ((value & 0x80000000) > 0)
                        return (int)(value - 0x100000000);
                    break;
            }
            return (int)value;
        }

        // Hilfsfunktion: Hex-String für Debug-Ausgabe
        private string ToHex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");

        // Haupt-Decoder
        public WattecoPayload Decode(byte[] bytes, int port)
        {
            
            WattecoPayload response = new WattecoPayload();
            
            response.Port = port;
            response.PayloadHex = BitConverter.ToString(bytes).Replace("-", "");
            response.TimeStamp = DateTime.UtcNow;
            
            
            
            var decoded = new Dictionary<string, object>
            {
                ["lora_port"] = port,
                ["payload_hex"] = BitConverter.ToString(bytes).Replace("-", ""),
                ["timestamp_utc"] = DateTime.UtcNow.ToString("o")
            };

            if (port != 125)
            {
                response.Error = "Unsupported LoRa port.";
                return response;
            }

            if (bytes.Length < 10)
            {
                response.Error = "Payload too short.";
                return response;
            }

            int cmdId = bytes[1];
            int clusterId = bytes[2] * 256 + bytes[3];
            int attributeId = bytes[4] * 256 + bytes[5];

            response.ClusterID = $"0x{clusterId:X4}";
            response.AttributeID = $"0x{attributeId:X4}";
            response.CommandID = $"0x{cmdId:X2}";

            int index = (cmdId == 0x01) ? 8 : 7;

            var data = new Dictionary<string, object>();

            switch (clusterId)
            {
                case 0x800A:
                    if (attributeId == 0x0000)
                    {
                        response.Data = DecodeEnergyTotalPowerThreePhase(bytes, index);
                        response.Type = "EnergyTotalPowerThreePhase";
                    }

                    break;

                case 0x8010:
                    if (attributeId == 0x0000)
                    {
                        response.Data = DecodeEnergyPowerThreePhase(bytes, index);
                        response.Type = "EnergyPowerThreePhase";
                    }
                    else if (attributeId == 0x0001)
                        DecodePowerThreePhase(bytes, index, data);
                    break;

                case 0x800B:
                    if (attributeId == 0x0000)
                        DecodeRms(bytes, index, data);
                    break;

                default:
                    data["info"] = "Unsupported cluster or attribute.";
                    break;
            }

            decoded["data"] = data;
            return response;
        }

       

        // Cluster 0x800B
        private void DecodeRms(byte[] b, int index, Dictionary<string, object> data)
        {
            int i = index;
            data["Vrms_V"] = UintToInt((uint)(b[i + 1] * 256 + b[i + 2]), 2) / 10.0;
            data["Irms_A"] = UintToInt((uint)(b[i + 3] * 256 + b[i + 4]), 2) / 10.0;
            data["phase_angle_deg"] = UintToInt((uint)(b[i + 5] * 256 + b[i + 6]), 2);
        }

        private uint ToUInt32(byte[] b, int i)
            => (uint)(b[i] * 16777216 + b[i + 1] * 65536 + b[i + 2] * 256 + b[i + 3]);
        
        private void DecodeEnergyPowerSinglePhase(byte[] b, int index, Dictionary<string, object> data)
        {
            int i = index;
            data["sum_positive_active_energy_Wh"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["sum_negative_active_energy_Wh"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["sum_positive_reactive_energy_Wh"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["sum_negative_reactive_energy_Wh"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["positive_active_power_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["negative_active_power_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["positive_reactive_power_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["negative_reactive_power_W"] = UintToInt(ToUInt32(b, i + 1), 4);
        }

// ---------- Energy & Power Three Phase (0x8010)
        private EnergyPower DecodeEnergyPowerThreePhase(byte[] b, int index)
        {
            int i = index;
            
            EnergyPower ep = new EnergyPower();
            
            ep.ActiveEnergyPhaseA = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ReActiveEnergyPhaseA  = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ActiveEnergyPhaseB  = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ReActiveEnergyPhaseB = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ActiveEnergyPhaseC  = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ReActiveEnergyPhaseC = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ActiveEnergyPhaseABC = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.ReActiveEnergyPhaseABC = UintToInt(ToUInt32(b, i + 1), 4);

            return ep;
        }
        
        private EnergyTotalPower DecodeEnergyTotalPowerThreePhase(byte[] b, int index)
        {
            int i = index;
            
            EnergyTotalPower ep = new EnergyTotalPower();
            
            ep.PositiveActiveEnergy = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.NegativeActiveEnergy  = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.PositiveReActiveEnergy  = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.NegativeReActiveEnergy = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.PositiveActivePower  = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.NegativeActivePower = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.PositiveReActivePower = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            ep.NegativeReActivePower = UintToInt(ToUInt32(b, i + 1), 4);

            return ep;
        }

// ---------- Power 3-Phase Instantaneous (0x8010 attr=0x0001)
        private void DecodePowerThreePhase(byte[] b, int index, Dictionary<string, object> data)
        {
            int i = index;
            data["active_power_A_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["reactive_power_A_VAr"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["active_power_B_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["reactive_power_B_VAr"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["active_power_C_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["reactive_power_C_VAr"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["active_power_total_W"] = UintToInt(ToUInt32(b, i + 1), 4); i += 4;
            data["reactive_power_total_VAr"] = UintToInt(ToUInt32(b, i + 1), 4);
        }
}

