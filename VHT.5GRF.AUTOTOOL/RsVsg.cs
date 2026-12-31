using System;
using _5GAutoTool.V2.Communication;

namespace _5GAutoTool.V2.Vsg
{
    public class RsVsg : VsgBase
    {
        public RsVsg(
            IScpiConnection connection,
            string model,
            int source)
            : base(
                connection,
                model,
                source,

                model == "SMW200A"
                    ? $":SOUR{source}:FREQ:CW"
                    : ":SOUR:FREQ:CW",

                model == "SMW200A"
                    ? $":SOUR{source}:POW:LEV:IMM:AMPL"
                    : ":SOUR:POW:LEV:IMM:AMPL",

                model == "SMW200A"
                    ? $":OUTP{source}:STAT"
                    : ":OUTP:STAT")
        {
        }

        // V2.03A - Recall State
        public void RecallState(string path)
        {
            if (Model != "SMW200A" &&
                Model != "SMBV100B")
            {
                throw new NotSupportedException(
                    $"Recall State is not supported for {Model}.");
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "State path is empty.");
            }

            path = path.Trim();

            if (!path.StartsWith("/") ||
                !path.EndsWith(".savrcltxt",
                    StringComparison.OrdinalIgnoreCase) ||
                path.IndexOfAny(
                    new[] { '\r', '\n', '\'', '"', ';' }) >= 0)
            {
                throw new ArgumentException(
                    "Invalid state path.");
            }

            Execute($":SYST:RCL '{path}'");
        }

        //====================================
        // SET INTERFERING SIGNAL RB OFFSET
        //====================================

        public void SetIsRbOffset(int rbOffset)
        {
            if (Model != "SMW200A" || Source != 2)
            {
                throw new NotSupportedException(
                    "IS RB Offset requires SMW200A Source 2.");
            }

            if (rbOffset < 0)
            {
                throw new ArgumentException(
                    "Invalid RB Offset.");
            }

            string command =
                $":SOUR{Source}:BB:NR5G:SCH:CELL0:" +
                "SUBF0:USER0:BWP0:ALL0:RBOF";

            Execute(command + " " + rbOffset);

            // Read back RB Offset
            string response =
                Connection.Query(command + "?").Trim();

            if (!int.TryParse(response, out int actualOffset) ||
                actualOffset != rbOffset)
            {
                throw new Exception(
                    $"Incorrect IS RB Offset. " +
                    $"Expected={rbOffset}, Actual={response}");
            }
        }
    }
}