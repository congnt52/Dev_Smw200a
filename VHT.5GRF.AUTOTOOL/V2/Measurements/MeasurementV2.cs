using System;
using System.Globalization;
using System.Threading;
using _5GAutoTool.Measurements;
using _5GAutoTool.V2.Vsg;

namespace _5GAutoTool.V2.Measurements
{
    internal class MeasurementV2
    {
        private readonly BBU bbu;
        private readonly string oamHost;
        private readonly int oamPort;
        private readonly IVsg[] drivers;
        private readonly Func<bool> cancellationPending;
        private readonly Action<string> log;
        private readonly Action<string> logError;

        internal OneVsgV2 OneVsg { get; }
        internal bool RxStartRequested { get; private set; }
        internal MeasurementV2(
            BBU bbu,
            IVsg[] drivers,
            string oamHost,
            int oamPort,
            Func<bool> cancellationPending,
            Action<string> log,
            Action<string> logError)
        {
            this.bbu = bbu;
            this.drivers = (IVsg[])drivers.Clone();

            this.oamHost = oamHost;
            this.oamPort = oamPort;

            this.cancellationPending = cancellationPending;
            this.log = log;
            this.logError = logError;

            OneVsg = new OneVsgV2(this);
        }

        internal IVsg GetVsg(int index)
        {
            if (index < 0 ||
                index >= drivers.Length ||
                drivers[index] == null)
            {
                throw new InvalidOperationException(
                    $"VSG{index + 1} is not connected.");
            }

            return drivers[index];
        }

        internal void Log(string message)
        {
            log(message);
        }

        internal void CheckCancellation()
        {
            if (cancellationPending())
                throw new OperationCanceledException();
        }

        internal void StopRf()
        {
            bool success = true;

            for (int i = 0; i < drivers.Length; i++)
            {
                if (drivers[i] == null)
                    continue;

                try
                {
                    drivers[i].SetRF(false);

                    if (drivers[i].GetRF())
                        throw new Exception("RF is still ON.");

                    log($"[V2][RF OFF] {drivers[i].Model} " +
    $"Source {drivers[i].Source}");
                }
                catch (Exception ex)
                {
                    success = false;

                    log($"[V2][RF OFF] {drivers[i].Model} " +
                        $"Source {drivers[i].Source}");
                }
            }

            if (!success)
                throw new Exception("Cannot confirm RF OFF.");
        }

        internal double PreparePower(
    IVsg driver,
    double expectedPower,
    bool setPower,
    double maxSafePower)
        {
            CheckCancellation();

            // Ensure RF is OFF before power configuration
            if (driver.GetRF())
            {
                throw new InvalidOperationException(
                    "RF must be OFF before power configuration.");
            }

            // Set calculated power if required
            if (setPower)
            {
                if (double.IsNaN(expectedPower) ||
                    double.IsInfinity(expectedPower) ||
                    expectedPower > maxSafePower)
                {
                    throw new InvalidOperationException(
                        "Invalid or unsafe RF power requested.");
                }

                driver.SetPower(expectedPower);

                log($"[V2][POWER] Set: {expectedPower:F2} dBm");
            }
            else
            {
                log("[V2][POWER] Keep state power.");
            }

            CheckCancellation();

            // Read current generator power
            double actualPower = driver.GetPower();

            log($"[V2][POWER] Actual: {actualPower:F2} dBm");

            // Validate power
            if (double.IsNaN(actualPower) ||
                double.IsInfinity(actualPower))
            {
                throw new InvalidOperationException(
                    "Invalid RF power response.");
            }

            // Safety check
            if (actualPower > maxSafePower)
            {
                throw new InvalidOperationException(
                    $"Unsafe RF power: {actualPower:F2} dBm.");
            }

            return actualPower;
        }
        internal void PrepareRx(PortMapping mapping)
        {
            CheckCancellation();

            bbu.SwitchGroup(
                mapping.XRanIndex.ToString(),
                true);

            log($"[V2] Port={mapping.Port}, " +
                $"Xran={mapping.XRanIndex}, " +
                $"Stream={mapping.StreamIndex}");
        }
        internal double ReadSensitivity(
      string bandwidth,
      string rbOffset,
      int stream)
        {
            CheckCancellation();

            Exception measurementError = null;

            try
            {
                log("[V2][OAM] Starting RXSENS_V2...");
                RxStartRequested = true;
                bool started = bbu.STR_RXSENS_V2(
                    bandwidth,
                    rbOffset,
                    stream);

                if (!started)
                {
                    throw new Exception(
                        "Cannot start RXSENS_V2.");
                }

                // OAM.STR_RXSENS_V2 already waits 45 seconds
                CheckCancellation();

                bbu.RXSENS_V2(out string response);

                if (!double.TryParse(
                    response,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double tp) ||
                    double.IsNaN(tp) ||
                    tp < 0 || tp > 100)
                {
                    throw new Exception(
                        "Invalid throughput: " + response);
                }

                CheckCancellation();

                log($"[V2][OAM] TP = {tp:F2}%");

                return tp;
            }
            catch (Exception ex)
            {
                measurementError = ex;
                throw;
            }
            finally
            {
                try
                {
                    bbu.STOP_L1TESTMAC(true);
                }
                catch (Exception ex)
                {
                    logError("[V2][OAM] Stop failed: " +
                        ex.Message);

                    if (measurementError == null)
                        throw;
                }
            }
        }

        internal double ReadDynamicRange(
    string bandwidth,
    string rbOffset,
    int stream)
        {
            log("[V2][DYN] Using RXSENS_V2.");

            return ReadSensitivity(
                bandwidth,
                rbOffset,
                stream);
        }
    }
}