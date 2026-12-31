using System;
using System.Globalization;
using System.Threading;
using _5GAutoTool.Measurements;
using _5GAutoTool.V2.Vsg;

namespace _5GAutoTool.V2.Measurements
{
    internal enum RxCommandModeV2
    {
        RXSENS_V2,
        NEW_RXSENS
    }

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
        internal TwoVsgV2 TwoVsg { get; }
        internal bool RxStartRequested { get; private set; }
        internal RxCommandModeV2 RxCommand { get; }
        internal MeasurementV2(
            BBU bbu,
            IVsg[] drivers,
            string oamHost,
            int oamPort,
            Func<bool> cancellationPending,
            Action<string> log,
            Action<string> logError,
            RxCommandModeV2 rxCommand =
                RxCommandModeV2.RXSENS_V2)
        {
            this.bbu = bbu;
            this.drivers = (IVsg[])drivers.Clone();

            this.oamHost = oamHost;
            this.oamPort = oamPort;

            this.cancellationPending = cancellationPending;
            this.log = log;
            this.logError = logError;
            RxCommand = rxCommand;

            OneVsg = new OneVsgV2(this);
            TwoVsg = new TwoVsgV2(this);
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
        internal double PrepareCw(
    IVsg driver,
    double frequencyHz,
    double targetPower,
    double attenuation,
    bool manual,
    double maxPower)
        {
            CheckCancellation();

            if (driver.GetRF())
            {
                throw new InvalidOperationException(
                    "CW RF must be OFF before configuration.");
            }

            if (!manual)
            {
                driver.SetFrequency(frequencyHz);
            }

            double actualFrequency = driver.GetFrequency();

            Log($"[V2][CW] Expected Frequency = " +
                $"{frequencyHz / 1e6:F6} MHz");

            Log($"[V2][CW] Actual Frequency = " +
                $"{actualFrequency / 1e6:F6} MHz");

            if (double.IsNaN(actualFrequency) ||
                double.IsInfinity(actualFrequency) ||
                Math.Abs(actualFrequency - frequencyHz) > 1)
            {
                throw new InvalidOperationException(
                    "Incorrect CW frequency.");
            }

            double expectedPower = targetPower + attenuation;

            Log($"[V2][CW] Att = {attenuation:F2} dB");

            Log($"[V2][CW] Expected Power = " +
                $"{expectedPower:F2} dBm");

            double actualPower = PreparePower(
                driver,
                expectedPower,
                !manual,
                maxPower);

            double inputPower = actualPower - attenuation;

            Log($"[V2][CW] Input Level = " +
                $"{inputPower:F2} dBm");

            return inputPower;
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

            string response = "";
            Exception measurementError = null;

            log($"[V2][OAM] Command Mode = {RxCommand}");
            log($"[V2][OAM] Bandwidth = {bandwidth} MHz");
            log($"[V2][OAM] RB Offset = {rbOffset}");
            log($"[V2][OAM] Stream = {stream}");

            try
            {
                switch (RxCommand)
                {
                    //====================================
                    // RXSENS_V2
                    //====================================

                    case RxCommandModeV2.RXSENS_V2:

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

                        // STR_RXSENS_V2 already waits 45s
                        CheckCancellation();

                        bbu.RXSENS_V2(out response);

                        break;

                    //====================================
                    // NEW_RXSENS
                    //====================================

                    case RxCommandModeV2.NEW_RXSENS:

                        log("[V2][OAM] Starting TST RXSENS...");

                        RxStartRequested = true;

                        bbu.NEW_RXSENS1(
                            bandwidth,
                            rbOffset,
                            stream,
                            out response);

                        break;

                    default:

                        throw new NotSupportedException(
                            "Unsupported RX command.");
                }

                CheckCancellation();

                //====================================
                // COMMON THROUGHPUT VALIDATION
                //====================================

                log($"[V2][OAM] TP Response = {response}");

                string tpText =
                    (response ?? "").Replace("%", "").Trim();

                if (!double.TryParse(
                        tpText,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double tp) ||
                    double.IsNaN(tp) ||
                    double.IsInfinity(tp) ||
                    tp < 0 ||
                    tp > 100)
                {
                    throw new Exception(
                        $"Invalid throughput from {RxCommand}: " +
                        response);
                }

                log($"[V2][OAM][{RxCommand}] TP = {tp:F2}%");

                return tp;
            }
            catch (Exception ex)
            {
                measurementError = ex;
                throw;
            }
            finally
            {
                // Only RXSENS_V2 requires STP RXSENS_V2
                if (RxCommand == RxCommandModeV2.RXSENS_V2)
                {
                    try
                    {
                        bbu.STOP_L1TESTMAC(true);
                    }
                    catch (Exception ex)
                    {
                        logError(
                            "[V2][OAM] Stop failed: " +
                            ex.Message);

                        if (measurementError == null)
                            throw;
                    }
                }
            }
        }

        //====================================
        // READ SENSITIVITY SWEEP
        //====================================

        internal double ReadSensitivitySweep(
            string bandwidth,
            string wsRbOffset,
            int stream,
            int[] isRbOffsets,
            Action<int> setIsRbOffset,
            Action<int, double> recordPoint)
        {
            if (isRbOffsets == null ||
                isRbOffsets.Length == 0)
            {
                throw new ArgumentException(
                    "IS RB Offset list is empty.");
            }

            CheckCancellation();

            double minTP = 100.0;

            bool startRequested = false;

            Exception measurementError = null;

            try
            {
                log($"[V2][SWEEP] Command = {RxCommand}");

                // Start TestMAC once for RXSENS_V2
                if (RxCommand == RxCommandModeV2.RXSENS_V2)
                {
                    RxStartRequested = true;
                    startRequested = true;

                    bool started = bbu.STR_RXSENS_V2(
                        bandwidth,
                        wsRbOffset,
                        stream);

                    if (!started)
                    {
                        throw new Exception(
                            "Cannot start RXSENS_V2 sweep.");
                    }
                }

                // Sweep IS RB Offset
                for (int i = 0; i < isRbOffsets.Length; i++)
                {
                    CheckCancellation();

                    int rbOffset = isRbOffsets[i];

                    // First offset is configured before RF ON
                    if (i > 0)
                    {
                        setIsRbOffset(rbOffset);
                    }

                    log($"[V2][SWEEP] IS RB Offset = {rbOffset}");

                    // Wait for signal and TP stabilization
                    for (int waited = 0;
                         waited < 10000;
                         waited += 500)
                    {
                        CheckCancellation();

                        System.Threading.Thread.Sleep(500);
                    }

                    double pointTP;

                    if (RxCommand == RxCommandModeV2.RXSENS_V2)
                    {
                        bbu.RXSENS_V2(out string response);

                        string tpText =
                            (response ?? "")
                            .Replace("%", "")
                            .Trim();

                        if (!double.TryParse(
                                tpText,
                                NumberStyles.Float,
                                CultureInfo.InvariantCulture,
                                out pointTP) ||
                            double.IsNaN(pointTP) ||
                            double.IsInfinity(pointTP) ||
                            pointTP < 0 ||
                            pointTP > 100)
                        {
                            throw new Exception(
                                $"Invalid TP at RB Offset {rbOffset}: " +
                                response);
                        }
                    }
                    else if (
                        RxCommand == RxCommandModeV2.NEW_RXSENS)
                    {
                        // TST RXSENS for each RB Offset
                        pointTP = ReadSensitivity(
                            bandwidth,
                            wsRbOffset,
                            stream);
                    }
                    else
                    {
                        throw new NotSupportedException(
                            "Unsupported RX Command Mode.");
                    }

                    CheckCancellation();

                    minTP = Math.Min(minTP, pointTP);

                    log($"[V2][SWEEP] RB={rbOffset}, " +
                        $"TP={pointTP:F2}%, " +
                        $"MinTP={minTP:F2}%");

                    recordPoint?.Invoke(rbOffset, pointTP);
                }

                return minTP;
            }
            catch (Exception ex)
            {
                measurementError = ex;
                throw;
            }
            finally
            {
                // Stop TestMAC once after completing the sweep
                if (startRequested)
                {
                    try
                    {
                        bbu.STOP_L1TESTMAC(true);
                    }
                    catch (Exception ex)
                    {
                        logError("[V2][SWEEP] Stop failed: " +
                            ex.Message);

                        if (measurementError == null)
                            throw;
                    }
                }
            }
        }

        internal double ReadDynamicRange(
            string bandwidth,
            string rbOffset,
            int stream)
        {
            log($"[V2][DYN] Using {RxCommand}.");

            return ReadSensitivity(
                bandwidth,
                rbOffset,
                stream);
        }
    }
}