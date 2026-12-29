using System;
using _5GAutoTool.Measurements;
using _5GAutoTool.V2.Vsg;

namespace _5GAutoTool.V2.Measurements
{
    internal class OneVsgV2
    {
        private readonly MeasurementV2 measurement;

        internal OneVsgV2(MeasurementV2 measurement)
        {
            this.measurement = measurement;
        }

        //====================================
        // REFERENCE SENSITIVITY LEVEL
        //====================================

        internal double MeasurePsen(
            PortMapping mapping,
            double frequency,
            double wsPower,
            double attenuation,
            string bandwidth,
            string rbOffset,
            bool manual,
            string statePath,
            Func<string, bool> confirm,
            out double tp)
        {
            tp = double.NaN;

            IVsg ws = measurement.GetVsg(0);
            IVsg unusedSource = measurement.GetVsg(1);

            if (double.IsNaN(attenuation) ||
                double.IsInfinity(attenuation) ||
                attenuation <= 0)
            {
                throw new Exception(
                    "Invalid attenuation value.");
            }

            double expectedPower =
                wsPower + attenuation;

            if (double.IsNaN(expectedPower) ||
                double.IsInfinity(expectedPower) ||
                double.IsNaN(frequency) ||
                double.IsInfinity(frequency) ||
                frequency <= 0)
            {
                throw new Exception(
                    "Invalid measurement parameters.");
            }

            measurement.CheckCancellation();

            measurement.Log(
                $"[V2][P-SENS] Port = {mapping.Port}");

            measurement.Log(
                $"[V2][P-SENS] Att = {attenuation:F2} dB");

            if (!manual)
            {
                measurement.Log(
                    $"[V2][P-SENS] Expected RF power = " +
                    $"{expectedPower:F2} dBm");
            }

            try
            {
                // 1. Prepare state
                string description =
                    "Reference Sensitivity Level\n\n" +
                    $"Port: {mapping.Port}\n" +
                    $"Frequency: {frequency / 1e6} MHz\n\n" +
                    "Công suất sử dụng theo state đã load.\n" +
                    "Kiểm tra công suất phù hợp giới hạn bàn đo.";

                StateLoadV2.Prepare(
                    ws,
                    manual,
                    statePath,
                    description,
                    confirm,
                    measurement.Log);

                measurement.CheckCancellation();

                // 2. Verify RF status
                if (ws.GetRF() || unusedSource.GetRF())
                {
                    throw new Exception(
                        "Both RF outputs must be OFF.");
                }

                // 3. Verify frequency
                double actualFrequency =
                    ws.GetFrequency();

                measurement.Log(
                    $"[V2][P-SENS] Frequency = " +
                    $"{actualFrequency / 1e6} MHz");

                if (double.IsNaN(actualFrequency) ||
                    double.IsInfinity(actualFrequency) ||
                    Math.Abs(
                        actualFrequency - frequency) > 1)
                {
                    throw new Exception(
                        "Incorrect state frequency.");
                }

                // 4. Prepare RF power
                double actualPower =
                    measurement.PreparePower(
                        ws,
                        expectedPower,
                        manual);

                // 5. Prepare OAM
                measurement.PrepareRx(mapping);

                measurement.CheckCancellation();

                // 6. Enable wanted signal
                if (unusedSource.GetRF())
                {
                    throw new Exception(
                        "Source 2 must be OFF.");
                }

                ws.SetRF(true);

                if (!ws.GetRF() || unusedSource.GetRF())
                {
                    throw new Exception(
                        "Incorrect RF output status.");
                }

                // 7. Measure TP
                tp = measurement.ReadSensitivity(
                    bandwidth,
                    rbOffset,
                    mapping.StreamIndex);

                // 8. Calculate input level
                double inputLevel =
                    actualPower - attenuation;

                measurement.Log(
                    $"[V2][P-SENS] Input Level = " +
                    $"{inputLevel:F2} dBm");

                return inputLevel;
            }
            finally
            {
                measurement.StopRf();
            }
        }
    }
}