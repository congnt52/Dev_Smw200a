using System;
using _5GAutoTool.V2.Communication;
using _5GAutoTool.V2.Instruments;
using _5GAutoTool.V2.Vsg;

namespace _5GAutoTool
{
    public partial class Form5GAT
    {
        internal readonly InstrumentManager VsgManagerV2
            = new InstrumentManager();

        internal readonly ScpiConnection[] VsgConnectionsV2
            = new ScpiConnection[3];

        internal readonly IVsg[] VsgDriversV2
            = new IVsg[3];

        internal bool UseVsgV2 { get; set; }

        internal bool VsgConnectionAttemptV2 { get; set; }

        internal IVsg GetVsgV2(int index)
        {
            if (index < 0 || index >= VsgDriversV2.Length)
                throw new ArgumentOutOfRangeException("index");

            if (VsgConnectionsV2[index] == null ||
                !VsgConnectionsV2[index].IsConnected ||
                VsgDriversV2[index] == null)
            {
                throw new InvalidOperationException(
                    $"VSG{index + 1} V2 is not ready.");
            }

            return VsgDriversV2[index];
        }

        private void LogVsgConnectionsV2()
        {
            Log("[V2] Checking VSG connections.");

            for (int i = 0; i < VsgDriversV2.Length; i++)
            {
                IVsg driver = VsgDriversV2[i];

                if (driver != null &&
                    VsgConnectionsV2[i] != null &&
                    VsgConnectionsV2[i].IsConnected)
                {
                    Log(
                        $"[V2] VSG{i + 1}: " +
                        $"{driver.Model} - " +
                        $"{driver.IpAddress} - " +
                        $"Source {driver.Source}");
                }
                else
                {
                    Log($"[V2] VSG{i + 1}: Not connected.");
                }
            }
        }
    }
}