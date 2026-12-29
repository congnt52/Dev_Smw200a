using _5GAutoTool.V2.Communication;

namespace _5GAutoTool.V2.Vsg
{
    public class KeysightVsg : VsgBase
    {
        public KeysightVsg(
            IScpiConnection connection,
            string model)
            : base(
                connection,
                model,
                1,
                ":FREQ",
                ":POW",
                ":OUTP")
        {
        }
    }
}