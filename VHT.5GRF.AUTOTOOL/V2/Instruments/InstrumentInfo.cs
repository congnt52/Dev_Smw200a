
using System;

namespace _5GAutoTool.V2.Instruments
{
    public class InstrumentInfo
    {
        public string Manufacturer { get; set; }

        public string Model { get; set; }

        public string SerialNumber { get; set; }

        public string FirmwareVersion { get; set; }

        public string IpAddress { get; set; }

        public static InstrumentInfo Parse(
            string response, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(response))
                throw new ArgumentException("Empty IDN response.");

            string[] data = response.Split(',');

            if (data.Length < 4)
                throw new FormatException("Invalid IDN response.");

            return new InstrumentInfo
            {
                Manufacturer = data[0].Trim(),
                Model = data[1].Trim(),
                SerialNumber = data[2].Trim(),
                FirmwareVersion = data[3].Trim(),
                IpAddress = ipAddress
            };
        }
    }
}
