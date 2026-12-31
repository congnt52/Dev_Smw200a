using System;
using System.Drawing;
using System.Windows.Forms;
using _5GAutoTool.V2.Vsg;
using _5GAutoTool.V2.Measurements;
using System.Collections.Generic;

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
        private RxCommandModeV2 selectedRxCommandV2 =
    RxCommandModeV2.RXSENS_V2;

        private string statePathForRunV2 = "";
        private bool setPowerForRunV2;
        private double maxPowerForRunV2;
        private readonly Dictionary<string,
    (
        string StatePath,
        bool SetPower,
        double MaxPower,
        string UpperStatePath,
        double MaxIsPower
    )> testcaseSettingsV2 =
    new Dictionary<string,
        (
            string StatePath,
            bool SetPower,
            double MaxPower,
            string UpperStatePath,
            double MaxIsPower
        )>();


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
        // INITIALIZE RX COMMAND MENU
        //====================================

        private void InitializeRxCommandModeV2()
        {
            var rxCommandMenu =
                new ToolStripMenuItem("RX Command Mode");

            var rxSensV2Item =
                new ToolStripMenuItem("RXSENS_V2");

            var newRxSensItem =
                new ToolStripMenuItem("NEW_RXSENS (Legacy)");

            rxSensV2Item.Checked = true;
            newRxSensItem.Checked = false;

            // Select RXSENS_V2
            rxSensV2Item.Click += (sender, e) =>
            {
                if (measurementBackgroundWorker.IsBusy)
                    return;

                selectedRxCommandV2 =
                    RxCommandModeV2.RXSENS_V2;

                rxSensV2Item.Checked = true;
                newRxSensItem.Checked = false;

                Log("[RX COMMAND] RXSENS_V2");
            };

            // Select NEW_RXSENS
            newRxSensItem.Click += (sender, e) =>
            {
                if (measurementBackgroundWorker.IsBusy)
                    return;

                selectedRxCommandV2 =
                    RxCommandModeV2.NEW_RXSENS;

                rxSensV2Item.Checked = false;
                newRxSensItem.Checked = true;

                Log("[RX COMMAND] NEW_RXSENS");
            };

            // Disable selection while measuring
            rxCommandMenu.DropDownOpening += (sender, e) =>
            {
                bool ready =
                    !measurementBackgroundWorker.IsBusy;

                rxSensV2Item.Enabled = ready;
                newRxSensItem.Enabled = ready;
            };

            rxCommandMenu.DropDownItems.Add(rxSensV2Item);
            rxCommandMenu.DropDownItems.Add(newRxSensItem);

            tOOLSToolStripMenuItem.DropDownItems.Add(
                rxCommandMenu);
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
            {
                Log("[V2] Testcase: " +
                    TestcasePending[0].Text);
            }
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

            
            // 2. Check selected testcases
            if (testingMode != "RX" ||
                TestcasePending.Count == 0)
            {
                throw new Exception(
                    "Please select at least one RX testcase.");
            }


            // 3. Check measuring ports
            PopulateTestingPortList();

            if (testingPortList.Count == 0)
            {
                throw new Exception(
                    "Please select at least one measuring port.");
            }

            Log("[V2] Selected ports: " +
                string.Join(", ", testingPortList));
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

                Log("[V2] Source 2 available for IS and RF OFF control."); Log("[V2] Source 2 reserved for RF OFF control.");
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

            // 5. Prepare settings for selected testcases

            testcaseSettingsV2.Clear();

            string model = vsg1.Model;
            string bandwidth = setBandwidth.ToString();
            bool manual = rbManualStateV2.Checked;

            foreach (var node in TestcasePending)
            {
                string testcaseKey;

                switch (node.Text)
                {
                    case "Reference Sensitivity Level":
                        testcaseKey = "PSEN";
                        break;

                    case "Dynamic Range":
                        testcaseKey = "DYN";
                        break;

                    case "In-Channel Selectivity (ICS)":
                        testcaseKey = "ICS";
                        break;

                    case "Adjacent Channel Selectivity (ACS)":
                        testcaseKey = "ACS";
                        break;

                    case "Narrow band blocking":
                        testcaseKey = "NBB";
                        break;

                    default:
                        throw new Exception(
                            "V2 does not support: " + node.Text);
                }

                bool twoSignals =
                testcaseKey == "ICS" ||
                testcaseKey == "ACS" ||
                testcaseKey == "NBB";

                // Check Step
                string strStep = ReadValueByHeader(
                    node.Parameters,
                    "Step (dB)");

                if (!double.TryParse(strStep, out double step) ||
                    step != 0)
                {
                    throw new Exception(
                        node.Text + ": Set Step (dB) = 0.");
                }

                // Check MultiMeas
                string multiMeas = ReadValueByHeader(
                    node.Parameters,
                    "MultiMeas");

                if (!string.Equals(
                        multiMeas,
                        "FALSE",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        node.Text + ": Set MultiMeas = FALSE.");
                }

                string statePath = "";
                string upperStatePath = "";

                bool setPower = false;

                double maxPower = StateLoadV2.GetMaxPower(
                    model,
                    bandwidth,
                    testcaseKey);

                double maxIsPower = 0;

                if (twoSignals)
                {
                    maxIsPower = StateLoadV2.GetMaxPower(
                        model,
                        bandwidth,
                        testcaseKey + "_IS");
                }

                // Read state paths only in Auto mode
                if (!manual)
                {
                    setPower = StateLoadV2.GetAutoSetPower(
                        model,
                        bandwidth,
                        testcaseKey);

                    if (twoSignals)
                    {
                        statePath = StateLoadV2.GetStatePath(
                            model,
                            bandwidth,
                            testcaseKey + "_LOW");

                        upperStatePath = StateLoadV2.GetStatePath(
                            model,
                            bandwidth,
                            testcaseKey + "_HIGH");
                    }
                    else
                    {
                        statePath = StateLoadV2.GetStatePath(
                            model,
                            bandwidth,
                            testcaseKey);
                    }
                }

                testcaseSettingsV2.Add(
                    node.Text,
                    (
                        statePath,
                        setPower,
                        maxPower,
                        upperStatePath,
                        maxIsPower
                    ));

                Log($"[V2][CONFIG] {testcaseKey}");

                Log($"[V2][CONFIG] SetPower = {setPower}");

                Log($"[V2][CONFIG] WS MaxPower = {maxPower}");

                if (twoSignals)
                {
                    Log($"[V2][CONFIG] IS MaxPower = {maxIsPower}");
                }

                if (!manual)
                {
                    Log($"[V2][CONFIG] State = {statePath}");

                    if (twoSignals)
                    {
                        Log($"[V2][CONFIG] Upper = {upperStatePath}");
                    }
                }
            }

            Log("[V2][STATE] Config: " +
                StateLoadV2.ConfigFilePath);
            // 8. Create measurement context

            measurementForRunV2 = new MeasurementV2(
                BBU,
                runDrivers,
                ipBBU,
                port,
                () => measurementBackgroundWorker
                    .CancellationPending,
                message => Log(message),
                message => Log(message, LogLevel.ERROR),
                selectedRxCommandV2);

            Log($"[V2][OAM] Selected command: " +
                $"{selectedRxCommandV2}");

            Log("[V2] Measurement ready.");
        }
    }
}