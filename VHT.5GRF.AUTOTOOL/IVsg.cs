using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5GAutoTool.V2.Vsg
{
    public interface IVsg
    {
        string Model { get; }
        string IpAddress { get; }
        int Source { get; }

        void SetFrequency(double frequencyHz);
        double GetFrequency();

        void SetPower(double powerDbm);
        double GetPower();

        void SetRF(bool enabled);
        bool GetRF();
    }
}