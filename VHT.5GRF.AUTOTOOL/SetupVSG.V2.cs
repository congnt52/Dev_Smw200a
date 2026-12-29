
using System;
using System.Drawing;
using System.Windows.Forms;
using _5GAutoTool.V2.Communication;
using _5GAutoTool.V2.Instruments;
using System.Globalization;
using _5GAutoTool.V2.Vsg;

namespace _5GAutoTool
{
    public partial class SetupVSG
    {
        private InstrumentManager managerV2
        {
            get { return mainForm.VsgManagerV2; }
        }

        private ScpiConnection[] connectionsV2
        {
            get { return mainForm.VsgConnectionsV2; }
        }

        private IVsg[] vsgDriversV2
        {
            get { return mainForm.VsgDriversV2; }
        }

        private bool isV2Connected
        {
            get { return mainForm.VsgConnectionAttemptV2; }

            set { mainForm.VsgConnectionAttemptV2 = value; }
        }

        private bool useV2Test
        {
            get
            {
                return mainForm != null && mainForm.UseVsgV2;
            }

            set
            {
                if (mainForm != null)
                    mainForm.UseVsgV2 = value;
            }
        }

        private string[] originalIPs;

        private string[] originalModels;

        // Initialize V2 events
        private void InitializeV2()
        {
            chkUseV2.CheckedChanged += chkUseV2_CheckedChanged;

          //  this.FormClosing += SetupVSG_V2_FormClosing;
        }

        // Select Legacy or V2
        private void chkUseV2_CheckedChanged(
            object sender, EventArgs e)
        {
            if (chkUseV2.Checked)
            {
                if (mainForm == null ||
                    mainForm.measurementBackgroundWorker.IsBusy)
                {
                    chkUseV2.Checked = false;

                    MessageBox.Show(
                        "Stop measurement before using V2.");

                    return;
                }

                if (connectionSTT1 == "VSG1_Connected" ||
                    connectionSTT2 == "VSG2_Connected" ||
                    connectionSTT3 == "VSG3_Connected")
                {
                    chkUseV2.Checked = false;

                    MessageBox.Show(
                        "Disconnect Legacy instruments first.");

                    return;
                }

                originalIPs = new string[]
                {
                    cboIP1.Text,
                    cboIP2.Text,
                    cboIP3.Text
                };

                originalModels = new string[]
                {
                    cboVSGList1.Text,
                    cboVSGList2.Text,
                    cboVSGList3.Text
                };

                useV2Test = true;

                this.Text = "VSG SET UP - V2";

                btnSend.Enabled = false;
            }
            else
            {
                if (useV2Test)
                {
                    DisconnectV2();

                    RestoreLegacyConfiguration();

                    useV2Test = false;
                }

                this.Text = "VSG SET UP";
            }
        }

        // Connect selected instruments
        private void ConnectV2()
        {
            if (isV2Connected)
            {
                MessageBox.Show(
                    "Disconnect V2 before connecting again.");

                return;
            }

            int count = SL_3VSG.Checked ? 3 :
                        SL_2VSG.Checked ? 2 : 1;

            ComboBox[] ipControls =
            {
                cboIP1, cboIP2, cboIP3
            };

            ComboBox[] modelControls =
            {
                cboVSGList1, cboVSGList2, cboVSGList3
            };

            int connectedCount = 0;

            for (int i = 0; i < 3; i++)
            {
                SetV2Status(i, null, "Not Connected");
            }

            for (int i = 0; i < count; i++)
            {
                string ipAddress =
                    ipControls[i].Text.Trim();

                string expectedModel =
                    modelControls[i].Text.Trim();

                try
                {
                    if (string.IsNullOrWhiteSpace(ipAddress))
                    {
                        throw new Exception(
                            "IP address is empty.");
                    }

                    InstrumentInfo info =
                        managerV2.GetInstrumentInfo(ipAddress);

                    if (!string.Equals(
                        expectedModel,
                        info.Model,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        SetV2Status(
                            i, info, "Model Mismatch");

                        txtRespond.Text =
                            "VSG" + (i + 1) +
                            ": Expected " + expectedModel +
                            ", detected " + info.Model;

                        continue;
                    }

                    connectionsV2[i] =
                        managerV2.Connect(ipAddress);
                    CreateVsgDriverV2(i, info.Model);

                    SetV2Status(i, info, "V2 Connected");

                    connectedCount++;
                }
                catch (Exception ex)
                {
                    connectionsV2[i] = null;
                    vsgDriversV2[i] = null;

                    SetV2Status(i, null, "V2 Error");

                    txtRespond.Text =
                        "VSG" + (i + 1) +
                        ": " + ex.Message;
                }
            }

            // Lock configuration until Disconnect,
            // including when a connection attempt fails.
            isV2Connected = true;

            btnSend.Enabled = connectedCount > 0;

            SetV2ConfigurationEnabled(false);

            //MessageBox.Show(
            //    "V2 connection result: " +
            //    connectedCount + "/" + count,
            //    "V2 Connection Test");

            string result =
                "V2 connection result: " +
                connectedCount + "/" + count;

            int sessionCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (connectionsV2[i] == null)
                    continue;

                int sessionId = i + 1;
                bool sharedSession = false;

                for (int j = 0; j < i; j++)
                {
                    if (ReferenceEquals(
                        connectionsV2[i],
                        connectionsV2[j]))
                    {
                        sessionId = j + 1;
                        sharedSession = true;
                        break;
                    }
                }

                if (!sharedSession)
                    sessionCount++;

                result += "\r\nVSG" + (i + 1) +
                          " - Session " + sessionId;
            }

            result += "\r\n\r\nTotal VISA Sessions: " +
                      sessionCount;

            MessageBox.Show(
                result,
                "V2 Connection Test");

        }
        private void SelectSourceV2(int index, int source)
        {
            IVsg driver = vsgDriversV2[index];

            for (int i = 0; i < vsgDriversV2.Length; i++)
            {
                if (i == index || vsgDriversV2[i] == null)
                    continue;

                if (ReferenceEquals(
                        connectionsV2[i],
                        connectionsV2[index]) &&
                    vsgDriversV2[i].Source == source)
                {
                    throw new Exception(
                        $"Source {source} is used by VSG{i + 1}.");
                }
            }

            vsgDriversV2[index] = VsgFactory.Create(
                driver.Model,
                connectionsV2[index],
                source);
        }

        // Update instrument information on GUI
        private void SetV2Status(
            int index,
            InstrumentInfo info,
            string status)
        {
            Label[] manufacturers =
            {
                lblMfrName1,
                lblMfrName2,
                lblMfrName3
            };

            Label[] models =
            {
                lbSearialNumber1,
                lbSearialNumber2,
                lbSearialNumber3
            };

            Label[] serials =
            {
                lblModel1,
                lblModel2,
                lblModel3
            };

            Label[] statuses =
            {
                lblStatus1,
                lblStatus2,
                lblStatus3
            };

            manufacturers[index].Text =
                info == null ? "*****" : info.Manufacturer;

            models[index].Text =
                info == null ? "*****" : info.Model;

            serials[index].Text =
                info == null ? "*****" : info.SerialNumber;

            statuses[index].Text = status;

            statuses[index].ForeColor =
                status == "V2 Connected"
                ? Color.Green
                : Color.Red;
        }

        // Verify connection using IDN query
        private void SendCommandV2()
        {
            try
            {
                int index;

                switch (cboVSG.Text.Trim().ToUpperInvariant())
                {
                    case "VSG1": index = 0; break;
                    case "VSG2": index = 1; break;
                    case "VSG3": index = 2; break;

                    default:
                        throw new Exception("Select VSG first.");
                }

                ScpiConnection connection = connectionsV2[index];

                if (connection == null || !connection.IsConnected)
                {
                    throw new Exception("VSG is not connected.");
                }

                // V2.03A - Preserve original file path
                string rawCommand = cboCmd.Text.Trim();

                string command = rawCommand.ToUpperInvariant();

                // Connection test
                if (command == "*IDN?")
                {
                    txtRespond.Text = connection.Query("*IDN?");
                    return;
                }

                IVsg driver = vsgDriversV2[index];

                if (driver == null)
                {
                    throw new Exception("VSG driver unavailable.");
                }
                
                // Read-only commands
                switch (command)
                {
                    case "GET ALL":

                        txtRespond.Text = ReadVsgStatusV2(driver);
                        return;

                    case "GET FREQ":

                        txtRespond.Text =
                            $"{driver.GetFrequency()} Hz";
                        return;

                    case "GET POWER":

                        txtRespond.Text =
                            $"{driver.GetPower()} dBm";
                        return;

                    case "GET RF":

                        txtRespond.Text =
                            driver.GetRF() ? "RF ON" : "RF OFF";
                        return;

                    case "SOURCE 1":
                    case "SOURCE 2":

                        int source = command == "SOURCE 1" ? 1 : 2;

                        SelectSourceV2(index, source);

                        txtRespond.Text =
                            $"VSG{index + 1}: Source {source} selected.";

                        return;
                }

                // Check Legacy connection
                if (mainForm == null ||
                    mainForm.measurementBackgroundWorker.IsBusy ||
                    (mainForm.VSG1 != null &&
                     mainForm.VSG1.IsConnected) ||
                    (mainForm.VSG2 != null &&
                     mainForm.VSG2.IsConnected) ||
                    (mainForm.VSG3 != null &&
                     mainForm.VSG3.IsConnected))
                {
                    throw new Exception(
                        "Stop measurement and disconnect Legacy first.");
                }

                // ======================================
                // V2.03A - RECALL STATE
                // ======================================

                if (command.StartsWith("RECALL "))
                {
                    string path = rawCommand.Substring(7).Trim();

                    RecallStateV2(index, path);

                    return;
                }

                // ======================================
                // RF CONTROL
                // ======================================

                if (command == "RF OFF")
                {
                    driver.SetRF(false);

                    txtRespond.Text = ReadVsgStatusV2(driver);

                    return;
                }

                if (command == "RF ON")
                {
                    double power = driver.GetPower();

                    double frequency = driver.GetFrequency();

                    driver.GetRF();

                    DialogResult result = MessageBox.Show(
                        $"{driver.Model} - Source {driver.Source}\n" +
                        $"Frequency: {frequency / 1e6} MHz\n" +
                        $"Power: {power} dBm\n\n" +
                        "Confirm safe RF connection before enabling.",
                        "Confirm RF ON",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (result != DialogResult.Yes)
                        return;

                    driver.SetRF(true);

                    txtRespond.Text = ReadVsgStatusV2(driver);

                    return;
                }

                // ======================================
                // SET FREQUENCY / POWER
                // ======================================

                string[] parts = command.Split(
                    new[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 3 &&
                    parts[0] == "SET" &&
                    (parts[1] == "FREQ" || parts[1] == "POWER"))
                {
                    double value = double.Parse(
                        parts[2],
                        CultureInfo.InvariantCulture);

                    if (driver.GetRF())
                    {
                        throw new Exception(
                            "Turn RF OFF before changing parameters.");
                    }

                    if (parts[1] == "FREQ")
                        driver.SetFrequency(value);

                    else
                        driver.SetPower(value);

                    txtRespond.Text =
                        $"Requested: {value}\r\n" +
                        ReadVsgStatusV2(driver);

                    return;
                }

                throw new Exception("Unsupported V2 command.");
            }
            catch (Exception ex)
            {
                txtRespond.Text = "ERROR: " + ex.Message;
            }
        }

        private string ReadVsgStatusV2(IVsg driver)
        {
            return
                $"Model: {driver.Model}\r\n" +
                $"IP: {driver.IpAddress}\r\n" +
                $"Source: {driver.Source}\r\n" +
                $"Frequency: {driver.GetFrequency() / 1e6} MHz\r\n" +
                $"Power: {driver.GetPower()} dBm\r\n" +
                $"RF: {(driver.GetRF() ? "ON" : "OFF")}";
        }
        private void RecallStateV2(int index, string path)
        {
            RsVsg driver = vsgDriversV2[index] as RsVsg;

            if (driver == null ||
                (driver.Model != "SMW200A" &&
                 driver.Model != "SMBV100B"))
            {
                throw new NotSupportedException(
                    "Recall State is not supported by this driver.");
            }

            ScpiConnection connection = connectionsV2[index];

            // Check shared instrument
            for (int i = 0; i < index; i++)
            {
                if (vsgDriversV2[i] != null &&
                    ReferenceEquals(connectionsV2[i], connection))
                {
                    throw new Exception(
                        $"Shared instrument. Recall using VSG{i + 1}.");
                }
            }

            // Confirm before recall
            DialogResult result = MessageBox.Show(
                $"{driver.Model} - {driver.IpAddress}\n\n" +
                $"Recall: {path}\n\n" +
                "Recall may change all RF paths and enable RF output.\n" +
                "Confirm all RF connections are safe.",
                "Confirm Recall State",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            int oldTimeout = connection.Timeout;

            bool recallCompleted = false;

            var watch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                // Increase timeout for recall
                connection.Timeout = 60000;

                driver.RecallState(path);

                watch.Stop();

                recallCompleted = true;

                connection.Timeout = oldTimeout;

                string response =
                    "RECALL COMPLETED\r\n" +
                    $"File: {path}\r\n" +
                    $"Time: {watch.ElapsedMilliseconds} ms\r\n";

                // Read all VSGs sharing this connection
                for (int i = 0; i < vsgDriversV2.Length; i++)
                {
                    if (vsgDriversV2[i] != null &&
                        ReferenceEquals(
                            connectionsV2[i], connection))
                    {
                        response +=
                            $"\r\n--- VSG{i + 1} ---\r\n" +
                            ReadVsgStatusV2(vsgDriversV2[i]) +
                            "\r\n";
                    }
                }

                txtRespond.Text = response;
            }
            catch (Exception ex)
            {
                DisconnectV2();

                string status = recallCompleted
                    ? "Recall completed, but readback failed."
                    : "Recall not confirmed.";

                throw new Exception(
                    status + "\r\n" +
                    ex.Message + "\r\n" +
                    "Check instrument and RF status before reconnecting.",
                    ex);
            }
            finally
            {
                connection.Timeout = oldTimeout;
            }
        }

        // Disconnect all V2 instruments
        private void DisconnectV2()
        {
            try
            {
                managerV2.DisconnectAll();

                txtRespond.Text =
                    "All V2 sessions closed.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "V2 Disconnect Error");
            }
            finally
            {
                for (int i = 0; i < 3; i++)
                {
                    connectionsV2[i] = null;
                    vsgDriversV2[i] = null;
                    SetV2Status(
                        i, null, "Disconnected");
                }

                isV2Connected = false;

                btnSend.Enabled = false;

                SetV2ConfigurationEnabled(true);
            }
        }

        // Lock or unlock instrument configuration
        private void SetV2ConfigurationEnabled(
            bool enabled)
        {
            SL_1VSG.Enabled = enabled;
            SL_2VSG.Enabled = enabled;
            SL_3VSG.Enabled = enabled;

            cboIP1.Enabled = enabled;
            cboVSGList1.Enabled = enabled;

            cboIP2.Enabled =
                enabled && !SL_1VSG.Checked;

            cboVSGList2.Enabled =
                enabled && !SL_1VSG.Checked;

            cboIP3.Enabled =
                enabled && SL_3VSG.Checked;

            cboVSGList3.Enabled =
                enabled && SL_3VSG.Checked;

            chkUseV2.Enabled = enabled;

            btnCheckInf.Enabled = enabled;
        }

        // Keep Legacy configuration unchanged
        private void RestoreLegacyConfiguration()
        {
            if (originalIPs == null ||
                originalModels == null)
                return;

            cboIP1.Text = originalIPs[0];
            cboIP2.Text = originalIPs[1];
            cboIP3.Text = originalIPs[2];

            cboVSGList1.Text = originalModels[0];
            cboVSGList2.Text = originalModels[1];
            cboVSGList3.Text = originalModels[2];

            originalIPs = null;
            originalModels = null;
        }

        //// Close V2 sessions before closing GUI
        //private void SetupVSG_V2_FormClosing(
        //    object sender, FormClosingEventArgs e)
        //{
        //    if (useV2Test)
        //    {
        //        chkUseV2.Checked = false;
        //    }
        //}
        private void CreateVsgDriverV2(int index, string model)
        {
            int source = 1;

            ScpiConnection connection = connectionsV2[index];

            for (int i = 0; i < index; i++)
            {
                if (ReferenceEquals(connectionsV2[i], connection) &&
                    vsgDriversV2[i] != null)
                {
                    source++;
                }
            }

            try
            {
                vsgDriversV2[index] = VsgFactory.Create(
                    model,
                    connection,
                    source);
            }
            catch (Exception ex)
            {
                vsgDriversV2[index] = null;

                MessageBox.Show(
                    $"VSG{index + 1}: Driver unavailable.\n" +
                    ex.Message);
            }
        }
    }

}
