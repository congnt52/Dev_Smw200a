
using System;
using Ivi.Visa.Interop;

namespace _5GAutoTool.V2.Communication
{
    public class ScpiConnection : IScpiConnection
    {
        private ResourceManager resourceManager;
        private FormattedIO488 visa;

        private readonly object syncLock = new object();

        public bool IsConnected { get; private set; }

        public string IpAddress { get; private set; }

        public int Timeout { get; set; } = 15000;

        public void Connect(string ipAddress)
        {
            lock (syncLock)
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                    throw new ArgumentException("Invalid IP address.");

                Disconnect();

                try
                {
                    resourceManager = new ResourceManager();
                    visa = new FormattedIO488();

                    string address =
                        $"TCPIP::{ipAddress}::INSTR";

                    visa.IO = (IMessage)resourceManager.Open(
                        address,
                        AccessMode.NO_LOCK,
                        5000,
                        "");

                    visa.IO.Timeout = Timeout;

                    IpAddress = ipAddress;
                    IsConnected = true;
                }
                catch
                {
                    Disconnect();
                    throw;
                }
            }
        }

        public void Write(string command)
        {
            lock (syncLock)
            {
                CheckConnection();
                visa.IO.Timeout = Timeout;

                visa.WriteString(command, true);
            }
        }

        public string Query(string command)
        {
            lock (syncLock)
            {
                CheckConnection();
                visa.IO.Timeout = Timeout;

                visa.WriteString(command, true);

                return visa.ReadString().Trim();
            }
        }

        private void CheckConnection()
        {
            if (!IsConnected || visa == null)
            {
                throw new InvalidOperationException(
                    "Instrument is not connected.");
            }
        }

        public void Disconnect()
        {
            lock (syncLock)
            {
                try
                {
                    if (visa != null && visa.IO != null)
                    {
                        visa.IO.Close();
                    }
                }
                finally
                {
                    visa = null;
                    resourceManager = null;

                    IsConnected = false;
                    IpAddress = null;
                }
            }
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
