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
    bool manual)
        {
            CheckCancellation();

            if (driver.GetRF())
            {
                throw new Exception(
                    "RF must be OFF before configuring power.");
            }

            if (!manual)
            {
                if (double.IsNaN(expectedPower) ||
                    double.IsInfinity(expectedPower))
                {
                    throw new Exception(
                        "Invalid expected RF power.");
                }

                driver.SetPower(expectedPower);

                log($"[V2][POWER] Auto SET: " +
                    $"{expectedPower:F2} dBm");
            }
            else
            {
                log("[V2][POWER] Manual - Keep state power.");
            }

            CheckCancellation();

            double actualPower = driver.GetPower();

            if (double.IsNaN(actualPower) ||
                double.IsInfinity(actualPower))
            {
                throw new Exception(
                    "Invalid RF power readback.");
            }

            log($"[V2][POWER] Actual: " +
                $"{actualPower:F2} dBm");

            if (!manual &&
                Math.Abs(actualPower - expectedPower) > 0.1)
            {
                throw new Exception(
                    "Incorrect auto RF power.");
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
    }
}