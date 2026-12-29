using System;
using System.Globalization;
using _5GAutoTool.V2.Communication;

namespace _5GAutoTool.V2.Vsg
{
    public abstract class VsgBase : IVsg
    {
        protected readonly IScpiConnection Connection;

        private readonly string frequencyCommand;
        private readonly string powerCommand;
        private readonly string rfCommand;

        public string Model { get; private set; }
        public int Source { get; private set; }

        public string IpAddress
        {
            get { return Connection.IpAddress; }
        }

        protected VsgBase(
            IScpiConnection connection,
            string model,
            int source,
            string freqCmd,
            string powerCmd,
            string rfCmd)
        {
            Connection = connection;

            Model = model;
            Source = source;

            frequencyCommand = freqCmd;
            powerCommand = powerCmd;
            rfCommand = rfCmd;
        }

        public void SetFrequency(double frequencyHz)
        {
            if (frequencyHz <= 0)
                throw new ArgumentException("Invalid frequency.");

            Execute(frequencyCommand + " " +
                    FormatNumber(frequencyHz) + " Hz");
        }

        public double GetFrequency()
        {
            return ReadNumber(frequencyCommand + "?");
        }

        public void SetPower(double powerDbm)
        {
            Execute(powerCommand + " " +
                    FormatNumber(powerDbm) + " dBm");
        }

        public double GetPower()
        {
            return ReadNumber(powerCommand + "?");
        }

        public void SetRF(bool enabled)
        {
            Execute(rfCommand + (enabled ? " 1" : " 0"));
        }

        public bool GetRF()
        {
            string response = Connection
                .Query(rfCommand + "?")
                .Trim()
                .ToUpperInvariant();

            if (response == "ON")
                return true;

            if (response == "OFF")
                return false;

            int value;

            if (int.TryParse(response, out value))
            {
                if (value == 1)
                    return true;

                if (value == 0)
                    return false;
            }

            throw new Exception(
                "Invalid RF response: " + response);
        }

        protected void Execute(string command)
        {
            Connection.Write(command);

            string response = Connection.Query("*OPC?");

            if (response.Trim() != "1" &&
                response.Trim() != "+1")
            {
                throw new Exception(
                    "Instrument operation incomplete.");
            }

            string error = Connection.Query(":SYST:ERR?");

            int errorCode;

            if (!int.TryParse(error.Split(',')[0],
                              out errorCode) ||
                errorCode != 0)
            {
                throw new Exception(error);
            }
        }

        private double ReadNumber(string command)
        {
            string response = Connection.Query(command);

            double value = double.Parse(
                response,
                NumberStyles.Float,
                CultureInfo.InvariantCulture);

            if (double.IsNaN(value) ||
                double.IsInfinity(value) ||
                Math.Abs(value) >= 1e30)
            {
                throw new Exception(
                    "Invalid response: " + response);
            }

            return value;
        }

        private string FormatNumber(double value)
        {
            if (double.IsNaN(value) ||
                double.IsInfinity(value))
            {
                throw new ArgumentException("Invalid value.");
            }

            return value.ToString(
                "G17",
                CultureInfo.InvariantCulture);
        }
    }
}