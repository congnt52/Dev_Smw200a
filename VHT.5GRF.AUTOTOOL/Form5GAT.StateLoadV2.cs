using System;
using System.Drawing;
using System.Windows.Forms;
using _5GAutoTool.V2.Vsg;
using _5GAutoTool.V2.Measurements;

namespace _5GAutoTool
{
    public partial class Form5GAT
    {
        //====================================
        // STATE LOAD MODE
        //====================================

        private enum StateLoadModeV2
        {
            Manual,
            Auto
        }

        private StateLoadModeV2 stateLoadModeForRunV2;

        private Panel stateModePanelV2;

        private RadioButton rbManualStateV2;
        private RadioButton rbAutoStateV2;

        //====================================
        // MEASUREMENT V2
        //====================================

        private MeasurementV2 measurementForRunV2;

        private string statePathForRunV2 = "";

        //====================================
        // INITIALIZE GUI
        //====================================

        private void InitializeStateLoadV2()
        {
            if (stateModePanelV2 != null)
                return;

            stateModePanelV2 = new Panel
            {
                Location = new Point(96, 87),
                Size = new Size(190, 24)
            };

            rbManualStateV2 = new RadioButton
            {
                Text = "Manual Popup",
                AutoSize = true,
                Location = new Point(0, 2),
                Checked = true
            };

            rbAutoStateV2 = new RadioButton
            {
                Text = "Auto",
                AutoSize = true,
                Location = new Point(112, 2)
            };

            stateModePanelV2.Controls.Add(rbManualStateV2);
            stateModePanelV2.Controls.Add(rbAutoStateV2);

            grpControl.Controls.Add(stateModePanelV2);

            stateModePanelV2.BringToFront();
        }

        //====================================
        // CAPTURE STATE LOAD MODE
        //====================================

        private void CaptureStateLoadModeV2()
        {
            stateLoadModeForRunV2 =
                rbManualStateV2.Checked
                ? StateLoadModeV2.Manual
                : StateLoadModeV2.Auto;

            stateModePanelV2.Enabled = false;

            Log($"[STATE MODE] {stateLoadModeForRunV2}");

            if (UseVsgV2)
                Log("[STATE MODE] Pilot: P-SENS / SMW200A.");
        }

        //====================================
        // SET P-SENS STATE PATH
        //====================================

       

        //====================================
        // MANUAL POPUP
        //====================================

        private bool ConfirmStateLoadV2(string description)
        {
            DialogResult confirm =
                (DialogResult)Invoke(
                    new Func<DialogResult>(() =>
                        MessageBox.Show(
                            this,
                            description +
                            "\n\nHãy LOAD state và để RF OFF." +
                            "\n\nYES: Tiếp tục đo." +
                            "\nNO: Dừng đo.",
                            "XÁC NHẬN TRƯỚC KHI ĐO - V2",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2)));

            return confirm == DialogResult.Yes;
        }

        //====================================
        // PREPARE MEASUREMENT V2
        //====================================

        private void PrepareMeasurementV2()
        {
            // 1. Check BBU/OAM
            if (!flagConnectedtoOAM)
            {
                throw new Exception(
                    "BBU/OAM is not connected.");
            }

            // 2. Check testcase
            if (testingMode != "RX" ||
                TestcasePending.Count != 1 ||
                TestcasePending[0].Text !=
                    "Reference Sensitivity Level")
            {
                throw new Exception(
                    "V2 pilot supports P-SENS only.");
            }

            // 3. Check measuring port
            PopulateTestingPortList();

            if (testingPortList.Count != 1)
            {
                throw new Exception(
                    "Please select only one measuring port.");
            }

            // 4. Check VSG connection

            IVsg vsg1 = GetVsgV2(0);

            if (vsg1.Model != "SMW200A" ||
                vsg1.Source != 1)
            {
                throw new Exception(
                    "Pilot requires SMW200A Source 1.");
            }

            if (VsgDriversV2[2] != null)
            {
                throw new Exception(
                    "VSG3 is not required.");
            }

            // Create driver list for current measurement
            IVsg[] runDrivers =
                (IVsg[])VsgDriversV2.Clone();

            if (VsgDriversV2[1] == null)
            {
                // Use Source 2 from existing VISA session
                runDrivers[1] = VsgFactory.Create(
                    vsg1.Model,
                    VsgConnectionsV2[0],
                    2);

                Log("[V2] Source 2 reserved for RF OFF control.");
            }
            else
            {
                IVsg vsg2 = GetVsgV2(1);

                if (vsg2.Model != "SMW200A" ||
                    vsg2.Source != 2 ||
                    !ReferenceEquals(
                        VsgConnectionsV2[0],
                        VsgConnectionsV2[1]))
                {
                    throw new Exception(
                        "Incorrect SMW200A Source 2 configuration.");
                }
            }

            // 5. Check Step
            string strStep = ReadValueByHeader(
                TestcasePending[0].Parameters,
                "Step (dB)");

            if (!double.TryParse(
                strStep, out double step) ||
                step != 0)
            {
                throw new Exception(
                    "Set Step (dB) = 0.");
            }

            // 6. Check MultiMeas
            string multiMeas = ReadValueByHeader(
                TestcasePending[0].Parameters,
                "MultiMeas");

            if (!string.Equals(
                multiMeas,
                "FALSE",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Set MultiMeas = FALSE.");
            }

            // 7. Check Auto state path
            // 7. Get state path from configuration

            statePathForRunV2 = "";

            if (!rbManualStateV2.Checked)
            {
                statePathForRunV2 = StateLoadV2.GetStatePath(
                    vsg1.Model,
                    setBandwidth.ToString(),
                    "PSEN");

                Log("[V2][STATE] Config: " +
                    StateLoadV2.ConfigFilePath);

                Log("[V2][STATE] Selected path: " +
                    statePathForRunV2);
            }

            // 8. Create measurement context
            // 8. Create measurement context

            measurementForRunV2 = new MeasurementV2(
                BBU,
                runDrivers,
                ipBBU,
                port,
                () => measurementBackgroundWorker
                    .CancellationPending,
                message => Log(message),
                message => Log(message, LogLevel.ERROR));
            Log("[V2] Measurement ready.");
        }
    }
}