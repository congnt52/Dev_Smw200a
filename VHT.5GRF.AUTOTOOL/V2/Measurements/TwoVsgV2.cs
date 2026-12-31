using System;
using _5GAutoTool.Measurements;
using _5GAutoTool.V2.Vsg;
using _5GAutoTool.V2.Measurements;

namespace _5GAutoTool.V2.Measurements
{
    internal class TwoVsgV2
    {
        private readonly MeasurementV2 measurement;

        internal TwoVsgV2(MeasurementV2 measurement)
        {
            this.measurement = measurement;
        }

        //====================================
        // MEASURE TWO SIGNALS
        //====================================

        internal double MeasureOffset(
            string testcase,
            PortMapping mapping,
            double wsFrequency,
            double isFrequency,
            double wsPower,
            double isPower,
            double wsAtt,
            double isAtt,
            string bandwidth,
            string wsRbOffset,
            string isRbOffset,
            bool manual,
            bool setPower,
            double maxWsPower,
            double maxIsPower,
            string statePath,
            Func<string, bool> confirm,
            out double wsInput,
            out double isInput,
            int[] sweepOffsets = null,
            Action<int, double, double, double> recordPoint = null)
        {
            wsInput = double.NaN;
            isInput = double.NaN;

            IVsg ws = measurement.GetVsg(0);
            IVsg interference = measurement.GetVsg(1);

            measurement.CheckCancellation();

            if (double.IsNaN(wsAtt) ||
                double.IsInfinity(wsAtt) ||
                wsAtt <= 0 ||
                double.IsNaN(isAtt) ||
                double.IsInfinity(isAtt) ||
                isAtt <= 0)
            {
                throw new Exception(
                    "Invalid WS/IS attenuation.");
            }

            double expectedWsPower = wsPower + wsAtt;
            double expectedIsPower = isPower + isAtt;

            measurement.Log(
                $"[V2][{testcase}] Port = {mapping.Port}");

            measurement.Log(
                $"[V2][{testcase}] WS RB Offset = {wsRbOffset}");

            measurement.Log(
                $"[V2][{testcase}] IS RB Offset = {isRbOffset}");

            measurement.Log(
                $"[V2][{testcase}] WS Att = {wsAtt:F2} dB");

            measurement.Log(
                $"[V2][{testcase}] IS Att = {isAtt:F2} dB");

            try
            {
                // 1. Disable both RF outputs
                measurement.StopRf();

                // 2. Prepare state
                string description =
                    $"{testcase}\n\n" +
                    $"Port: {mapping.Port}\n" +
                    $"WS Frequency: {wsFrequency / 1e6} MHz\n" +
                    $"IS Frequency: {isFrequency / 1e6} MHz\n" +
                    $"WS RB Offset: {wsRbOffset}\n" +
                    $"IS RB Offset: {isRbOffset}\n\n" +
                    "LOAD state cho cả Source 1 và Source 2.";

                StateLoadV2.Prepare(
                    ws,
                    manual,
                    statePath,
                    description,
                    confirm,
                    measurement.Log);

                measurement.CheckCancellation();

                // 3. Verify RF status
                if (ws.GetRF() || interference.GetRF())
                {
                    throw new Exception(
                        "Both RF outputs must be OFF.");
                }

                // 4. Verify frequency
                CheckFrequency(
                    ws, wsFrequency, "WS");

                CheckFrequency(
                    interference, isFrequency, "IS");

                // 5. Prepare WS power
                double actualWsPower =
                    measurement.PreparePower(
                        ws,
                        expectedWsPower,
                        !manual && setPower,
                        maxWsPower);

                // 6. Prepare IS power
                double actualIsPower =
                    measurement.PreparePower(
                        interference,
                        expectedIsPower,
                        !manual && setPower,
                        maxIsPower);

                wsInput = actualWsPower - wsAtt;
                isInput = actualIsPower - isAtt;

                measurement.Log(
                    $"[V2][{testcase}] WS Input = " +
                    $"{wsInput:F2} dBm");

                measurement.Log(
                    $"[V2][{testcase}] IS Input = " +
                    $"{isInput:F2} dBm");

                // Prepare IS RB Offset sweep
                RsVsg sweepDriver = null;

                if (sweepOffsets != null)
                {
                    if (sweepOffsets.Length == 0)
                    {
                        throw new Exception(
                            "Sweep RB Offset list is empty.");
                    }

                    sweepDriver = interference as RsVsg;

                    if (sweepDriver == null)
                    {
                        throw new NotSupportedException(
                            "IS RB Offset sweep requires RS VSG.");
                    }

                    measurement.CheckCancellation();

                    sweepDriver.SetIsRbOffset(sweepOffsets[0]);

                    measurement.Log(
                        $"[V2][{testcase}] First IS RB Offset = " +
                        $"{sweepOffsets[0]}");
                }
                // 7. Prepare OAM port mapping
                measurement.PrepareRx(mapping);

                measurement.CheckCancellation();

                // 8. Enable both signals
                ws.SetRF(true);
                interference.SetRF(true);

                if (!ws.GetRF() ||
                    !interference.GetRF())
                {
                    throw new Exception(
                        "Cannot enable WS/IS RF outputs.");
                }

                measurement.Log(
                    $"[V2][{testcase}] WS + IS RF ON");

                // 9. Measure throughput
            

                double tp;

                if (sweepOffsets == null)
                {
                    // ICS / ACS
                    tp = measurement.ReadSensitivity(
                        bandwidth,
                        wsRbOffset,
                        mapping.StreamIndex);
                }
                else
                {
                    // NBB sweep
                    double wsLevel = wsInput;
                    double isLevel = isInput;

                    tp = measurement.ReadSensitivitySweep(
                        bandwidth,
                        wsRbOffset,
                        mapping.StreamIndex,
                        sweepOffsets,
                        offset => sweepDriver.SetIsRbOffset(offset),
                        (offset, pointTP) =>
                        {
                            recordPoint?.Invoke(
                                offset,
                                pointTP,
                                wsLevel,
                                isLevel);
                        });
                }

                measurement.Log(
                    $"[V2][{testcase}] TP = {tp:F2}%");

                return tp;
            }
            finally
            {
                // Always turn OFF both signals
                measurement.StopRf();
            }
        }

        internal static int[] ParseSweepOffsets(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                // Keep legacy default RB Offset
                return new int[] { 0 };
            }

            string[] values = value.Split(
                new char[] { ',' },
                StringSplitOptions.RemoveEmptyEntries);

            if (values.Length == 0)
            {
                throw new ArgumentException(
                    "Invalid RB Offset list.");
            }

            int[] offsets = new int[values.Length];

            for (int i = 0; i < values.Length; i++)
            {
                if (!int.TryParse(
                        values[i].Trim(),
                        out offsets[i]) ||
                    offsets[i] < 0)
                {
                    throw new ArgumentException(
                        "Invalid RB Offset: " + values[i]);
                }
            }

            return offsets;
        }

        //====================================
        // VERIFY FREQUENCY
        //====================================

        private void CheckFrequency(
    IVsg driver,
    double expectedFrequency,
    string signal)
        {
            double actualFrequency =
                driver.GetFrequency();

            double deltaHz =
                Math.Abs(actualFrequency - expectedFrequency);

            measurement.Log(
                $"[V2][{signal}] Expected Frequency = " +
                $"{expectedFrequency / 1e6:F6} MHz");

            measurement.Log(
                $"[V2][{signal}] Actual Frequency = " +
                $"{actualFrequency / 1e6:F6} MHz");

            measurement.Log(
                $"[V2][{signal}] Frequency Delta = " +
                $"{deltaHz:F2} Hz");

            if (double.IsNaN(expectedFrequency) ||
                double.IsInfinity(expectedFrequency) ||
                expectedFrequency <= 0 ||
                double.IsNaN(actualFrequency) ||
                double.IsInfinity(actualFrequency) ||
                actualFrequency <= 0 ||
                deltaHz > 1)
            {
                throw new Exception(
                    $"Incorrect {signal} state frequency. " +
                    $"Expected={expectedFrequency / 1e6:F6} MHz, " +
                    $"Actual={actualFrequency / 1e6:F6} MHz.");
            }
        }
    }
}