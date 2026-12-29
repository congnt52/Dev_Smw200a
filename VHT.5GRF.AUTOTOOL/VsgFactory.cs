using System;
using _5GAutoTool.V2.Communication;

namespace _5GAutoTool.V2.Vsg
{
    public static class VsgFactory
    {
        public static IVsg Create(
            string model,
            IScpiConnection connection,
            int source = 1)
        {
            model = model.Trim().ToUpperInvariant();

            if (source != 1 &&
                !(model == "SMW200A" && source == 2))
            {
                throw new ArgumentException(
                    "Source not supported: " + source);
            }

            switch (model)
            {
                case "SMW200A":
                case "SMBV100B":
                case "SMBV100A":
                case "SGS100A":
                case "SMA100B":
                case "SMB100A":

                    return new RsVsg(
                        connection, model, source);

                case "N5172B":
                case "N5173B":
                case "N5182B":

                    return new KeysightVsg(
                        connection, model);

                default:

                    throw new NotSupportedException(
                        "VSG not supported: " + model);
            }
        }
    }
}