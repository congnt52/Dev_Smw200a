
using System;
using System.Collections.Generic;
using _5GAutoTool.V2.Communication;

namespace _5GAutoTool.V2.Instruments
{
    public class InstrumentManager : IDisposable
    {
        private readonly Dictionary<string, ScpiConnection>
            connections =
                new Dictionary<string, ScpiConnection>(
                    StringComparer.OrdinalIgnoreCase);

        private readonly object syncLock = new object();

        public ScpiConnection Connect(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                throw new ArgumentException("Invalid IP address.");

            ipAddress = ipAddress.Trim();

            lock (syncLock)
            {
                ScpiConnection connection;

                if (connections.TryGetValue(
                    ipAddress, out connection))
                {
                    if (connection.IsConnected)
                        return connection;

                    connection.Connect(ipAddress);

                    return connection;
                }

                connection = new ScpiConnection();

                connection.Connect(ipAddress);

                connections.Add(ipAddress, connection);

                return connection;
            }
        }

        public InstrumentInfo GetInstrumentInfo(
            string ipAddress)
        {
            ScpiConnection connection = Connect(ipAddress);

            string response = connection.Query("*IDN?");

            return InstrumentInfo.Parse(
                response, connection.IpAddress);
        }

        public void DisconnectAll()
        {
            lock (syncLock)
            {
                List<Exception> errors =
                    new List<Exception>();

                foreach (ScpiConnection connection
                    in connections.Values)
                {
                    try
                    {
                        connection.Disconnect();
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex);
                    }
                }

                connections.Clear();

                if (errors.Count > 0)
                    throw new AggregateException(errors);
            }
        }

        public void Dispose()
        {
            DisconnectAll();
        }
    }
}
