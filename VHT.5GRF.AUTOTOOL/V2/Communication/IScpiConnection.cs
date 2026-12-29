
using System;

namespace _5GAutoTool.V2.Communication
{
    public interface IScpiConnection : IDisposable
    {
        bool IsConnected { get; }

        string IpAddress { get; }

        void Connect(string ipAddress);

        void Disconnect();

        void Write(string command);

        string Query(string command);
    }
}
