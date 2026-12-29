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
    }
}