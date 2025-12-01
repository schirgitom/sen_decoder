using System.ComponentModel.DataAnnotations;
using Serilog;
using Service.Decoder.Devices;
using Utilities.Logging;
using Utils;

namespace Service.Decoder
{
    public abstract class DataPoint
    {
        protected List<DataPointItem> StartStrings = new();

        public String Name { get; protected set; }

        public int DIB { get; set; }
        protected ILogger log  { get; set; } = DecoderLogger.Logger.ForContext<DataPoint>();

        public DataType DataType { get; set; }
        public int Size { get; set; }

        public int MaxPrefixSize { get; set; }

        protected DataPoint(int DIB, String name)
        {
            this.Name = name;
            this.DIB = DIB;
            SetStrings();
        }


        protected virtual void SetStrings()
        {
            
        }
        
        public abstract DecodedInformation Decode(String payload);

      
        protected string ExtractString(string src, string toFind, int length)
        {

            String input = src.ToUpper();

            int startIndex = input.IndexOf(toFind);

            // Wenn der String nicht gefunden wurde, geben wir null oder eine leere Zeichenkette zurück.
            if (startIndex == -1 || startIndex + toFind.Length >= input.Length)
            {
                return null;
            }

            // Berechnet den Startindex für den zurückzugebenden Substring, direkt nach dem gefundenen Substring.
            int returnStartIndex = startIndex + toFind.Length;

            // Berechnet das Ende des zurückzugebenden Substrings.
            // Stellt sicher, dass das Ende nicht über die Länge des Eingabestrings hinausgeht.
            int endIndex = Math.Min(returnStartIndex + length, input.Length);

            // Berechnet die tatsächliche Länge des zurückzugebenden Substrings.
            int actualLength = endIndex - returnStartIndex;

            // Gibt den Substring zurück, beginnend bei returnStartIndex mit der berechneten Länge.
            return input.Substring(returnStartIndex, actualLength);
        }


       
    }
}
