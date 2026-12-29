
namespace _5GAutoTool.V2.Instruments
{
    public class InstrumentCapabilities
    {
        public int SourceCount { get; set; } = 1;

        public bool SupportsRF { get; set; }

        public bool SupportsIQ { get; set; }

        public bool SupportsStateRecall { get; set; }

        public bool SupportsRBOffset { get; set; }
    }
}
