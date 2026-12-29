using CsvHelper.Configuration;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;

namespace _5GAutoTool
{
    public enum VSGAlias : uint
    {
        WS,
        NRIS,
        CW,
        AWGN
    }
    public class VSG : IInstrument
    {
        //TODO: MINHNT59 - define VSG's Properties
        public string Name;  //Wanted Signal, Interference Signal, CW Signal
        public string IpAddress;
        public string Model;
        public int Port;
        public string Manufacturer;
        public string Serial;
        public bool IsConnected;
        public string Status;
        public double SetFrequencyValue;
        public double SetPowerValue;
        public string VSGConfigurationPath;
        public string AttenuatorCSVpath;
        public double AttenuatorLevel;
        public List<double> Attenuators = new List<double>();
        public string TypeOfSignal;
        private double currentSetFrequency;
        public string Alias;
        public double TriggerDelay = 0;


        public N5182B N5182b;
        public N5172B N5172b;
        public N5173B N5173b;
        public CMW100 cmw100;
        private SMW200A smw200a;
        private SMBV100B smbv100b;
        private SMB100A smb100a;
        private SGS100A sgs100a;
        public M9410a m9410a;
        public SMA100B sma100b;
        string instrumentVSG = "0";
        public Form5GAT mainForm;
        public VSG(Form5GAT mMainForm)
        {
            mainForm = mMainForm;
            N5182b = new N5182B(mainForm);
            N5172b = new N5172B(mainForm);
            N5173b = new N5173B(mainForm);
            cmw100 = new CMW100(mainForm);
            sgs100a = new SGS100A(mainForm);
            smb100a = new SMB100A(mainForm);
            smw200a = new SMW200A(mainForm);
            smbv100b = new SMBV100B(mainForm);
            sma100b = new SMA100B(mainForm);
            m9410a = new M9410a(mainForm);
        }

        /// <summary>
        /// Log Adapter
        /// </summary>
        LogAdapter log = LogAdapter.Instance;
        public void Log(string text, LogLevel logLevel = LogLevel.INFO)
        {
            log.Log(text, logLevel, Name, "VSG");
        }
        public void DashedLineLog(string title = "")
        {
            log.Log(title, LogLevel.DASH);
        }
        //==============

        // Lua chon loai may VSG (Bat buoc)
        /*
            - N5182B : Agilent Technologies N5182B 
        */
        public void Instrument(string instrument)
        {
            instrumentVSG = instrument;
        }
        public void Instr(out string instrument)
        {
            instrument = instrumentVSG;
        }
        public void Connection(string ip, string cmd, out string manufacturer, out string model, out string serial)
        {
            manufacturer = "ERROR";
            model = "ERROR";
            serial = "ERROR";

            if (instrumentVSG == "N5182B")
            {
                N5182b.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "N5182B";
            }
            if (instrumentVSG == "N5172B")
            {
                N5172b.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "N5172B";
            }
            if (instrumentVSG == "N5173B")
            {
                N5173b.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "N5173B";
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "CMW100";
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "SMW200A";
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "SMBV100B";
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "SGS100A";
            }
            else if (instrumentVSG == "SMB100A")
            {
                smb100a.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "SMB100A";
            }
            else if (instrumentVSG == "SMA100B")
            {
                sma100b.Connection(ip, cmd, out manufacturer, out model, out serial);
                Model = "SMA100B";
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.Connect(ip, cmd, out manufacturer, out model, out serial);
                Model = "M9410A";
            }
            //TODO: Minhnt59 - VSG Connection 
            IpAddress = ip;
            Manufacturer = manufacturer;
            Model = model;
            Serial = serial;
            bool connected =
    manufacturer != "ERROR" &&
    model != "ERROR";

            Status = connected ? "Connected" : "Disconnected";
            IsConnected = connected;
            Name += $"-IP:{IpAddress}";

        }
        public string GetIDNumber()
        {
            string tmp = "";
            if (instrumentVSG == "N5182B")
            {
                N5182b.SendCmd("*IDN?", out tmp);
            }
            if (instrumentVSG == "N5172B")
            {
                N5172b.SendCmd("*IDN?", out tmp);
            }
            if (instrumentVSG == "N5173B")
            {
                N5173b.SendCmd("*IDN?", out tmp);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.SendCmd("*IDN?", out tmp);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SendCmd("*IDN?", out tmp);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.SendCmd("*IDN?", out tmp);
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.SendCmd("*IDN?", out tmp);
            }
            else if (instrumentVSG == "SMB100A")
            {
                smb100a.SendCmd("*IDN?", out tmp);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SendCmd("*IDN?", out tmp);
            }

            return tmp;
        }
        public void Disconnect()
        {
            if (instrumentVSG == "N5182B")
            {
                N5182b.Disconnect();
            }
            if (instrumentVSG == "N5172B")
            {
                N5172b.Disconnect();
            }
            if (instrumentVSG == "N5173B")
            {
                N5173b.Disconnect();
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.Disconnect();
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.Disconnect();
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.Disconnect();
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.Disconnect();
            }
            else if (instrumentVSG == "SMB100A")
            {
                smb100a.Disconnect();
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.Disconnect();
            }
            //TODO: Minhnt59 - VSG Disconnect
            Status = "No connection";
            IsConnected = false;
        }

        public void Reset()
        {
            //RF, IQ out change to OFF            

        }
        public void SendCmd(string Cmd, out string respond)
        {
            respond = "";
            if (instrumentVSG == "N5182B")
            {
                N5182b.SendCmd(Cmd, out respond);
            }
            if (instrumentVSG == "N5172B")
            {
                N5172b.SendCmd(Cmd, out respond);
            }
            if (instrumentVSG == "N5173B")
            {
                N5173b.SendCmd(Cmd, out respond);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.SendCmd(Cmd, out respond);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SendCmd(Cmd, out respond);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.SendCmd(Cmd, out respond);
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.SendCmd(Cmd, out respond);
            }
            else if (instrumentVSG == "SMB100A")
            {
                smb100a.SendCmd(Cmd, out respond);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SendCmd(Cmd, out respond);
            }
        }
        public void SetFreq(string freqSet)
        {
            if (instrumentVSG == "N5182B")
            {
                N5182b.SetFreq(freqSet);
            }
            if (instrumentVSG == "N5172B")
            {
                N5172b.SetFreq(freqSet);
            }
            if (instrumentVSG == "N5173B")
            {
                N5173b.SetFreq(freqSet);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.SetFreq(freqSet);
            }
            else if (instrumentVSG == "SMW200A")
            {
               // smw200a.SetFreq(1, freqSet);
                smw200a.SetFreq(2, freqSet);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.SetFreq(1, freqSet);
                //smw200a.SetFreq(2, freqSet);
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.SetFreq(freqSet);
            }
            else if (instrumentVSG == "SMB100A")
            {
                smb100a.SetFreq(freqSet);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetFreq(freqSet);
            }
            //TODO: Minhnt59 - setfrequency
            double.TryParse(freqSet, out SetFrequencyValue);
        }


        public void SetPower(string powerSet)
        {

            if (instrumentVSG == "N5182B")
            {
                N5182b.SetPower(powerSet);
                N5182b.Alias = Name;
            }
            if (instrumentVSG == "N5172B")
            {
                N5172b.SetPower(powerSet);
                N5172b.Alias = Name;
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.SetPower(powerSet);
                cmw100.Alias = Name;
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetPower(1, powerSet);
                smw200a.Alias = Name;
            }
            else if (instrumentVSG == "SMBV100B")
            {
              //  smbv100b.SetPower(1, powerSet);
                smbv100b.Alias = Name;
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.SetPower(powerSet);
                sgs100a.Alias = Name;
            }
            else if (instrumentVSG == "SMB100A")
            {
                smb100a.SetPower(powerSet);
                smb100a.Alias = Name;
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetPower(powerSet);
            }
        }


        public bool LoadOOBUserCorrection(
            string sgsCorrectionPath,
            string smwCorrectionPath)
        {
            if (instrumentVSG == "SGS100A")
            {
                sgs100a.LoadUserCorrectionSettingFile(
                    sgsCorrectionPath);

                Log("[OOB] SGS100A: UCOR load requested.");
                return true;
            }

            if (instrumentVSG == "SMBV100B")
            {
                return smbv100b.LoadUserCorrectionSettingFile(
                    2, smwCorrectionPath);
            }

            Log(
                "[OOB] User Correction not supported for: " +
                instrumentVSG,
                LogLevel.ERROR);

            return false;
        }
        public bool LoadOOBUserCorrectionSMB(
    string sgsCorrectionPath,
    string smbvCorrectionPath)
        {
            if (instrumentVSG == "SMB100A")
            {
                smb100a.LoadUserCorrectionSettingFile(
                    sgsCorrectionPath);

                Log("[OOB] SGS100A: UCOR load requested.");
                return true;
            }

            if (instrumentVSG == "SMBV100B")
            {
                return smbv100b.LoadUserCorrectionSettingFile(
                    2, smbvCorrectionPath);
            }

            Log(
                "[OOB] User Correction not supported for: " +
                instrumentVSG,
                LogLevel.ERROR);

            return false;
        }
    //    public bool LoadOOBUserCorrectionSMB(
    //string smbCorrectionPath,
    //string smbvCorrectionPath)
    //    {
    //        if (instrumentVSG == "SGS100A")
    //        {
    //            sgs100a.LoadUserCorrectionSettingFile(
    //                smbCorrectionPath);

    //            Log("[OOB] SGS100A: UCOR load requested.");
    //            return true;
    //        }

    //        if (instrumentVSG == "SMBV100B")
    //        {
    //            return smbv100b.LoadUserCorrectionSettingFile(
    //                2, smbCorrectionPath);
    //        }

    //        Log(
    //            "[OOB] User Correction not supported for: " +
    //            instrumentVSG,
    //            LogLevel.ERROR);

    //        return false;
    //    }

        public void setParameter(int source, string powerSet, string freqSet,double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                //N5182b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                //System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            if (instrumentVSG == "N5173B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5173b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5173b.MODOnOff(1);
                N5173b.RFOnOff(1);
            }
            else if (instrumentVSG == "CMW100")
            {
                //cmw100.RFOnOff("OFF");
                //System.Threading.Thread.Sleep(500);
                cmw100.SetFreq(freqSet);
                cmw100.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                cmw100.RFOnOff("ON");
            }
            else if (instrumentVSG == "SMW200A")
            {
                //smw200a.IQOnOff(source, 0);
                //smw200a.RFOnOff(source, 0);
                //System.Threading.Thread.Sleep(500);
                smw200a.SetFreq(source, freqSet);
               // smw200a.SetPower(source, powerSet);
                //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                System.Threading.Thread.Sleep(200);  //8.4.2024 - tam thoi de thoi gian tang len
                //smw200a.IQOnOff(source, 1);
                //System.Threading.Thread.Sleep(200);
                //smw200a.RFOnOff(source, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                //smw200a.IQOnOff(source, 0);
                //smw200a.RFOnOff(source, 0);
                //System.Threading.Thread.Sleep(500);
               smbv100b.SetFreq(source, freqSet);
             //   smbv100b.SetPower(source, powerSet);
             //   smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                System.Threading.Thread.Sleep(200);  //8.4.2024 - tam thoi de thoi gian tang len
              //  smbv100b.IQOnOff(source, 1);
             //   smbv100b.RFOnOff(source, 1);
            }
            else if (instrumentVSG == "SGS100A")
            {
                //sgs100a.RFOnOff(0);
                System.Threading.Thread.Sleep(500);
                sgs100a.SetFreq(freqSet);
                sgs100a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                sgs100a.RFOnOff(1);
            }
            else if (instrumentVSG == "SMB100A")
            {
                //sgs100a.RFOnOff(0);
                System.Threading.Thread.Sleep(500);
                smb100a.SetFreq(freqSet);
                smb100a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                smb100a.RFOnOff(1);
            }
            else if (instrumentVSG == "M9410A")
            {
                //m9410a.RFOnOff(0);
                System.Threading.Thread.Sleep(2000);
                m9410a.SetFreq(freqSet);
                System.Threading.Thread.Sleep(2000);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(2000);
                m9410a.RFOnOff(1);
                m9410a.MODOnOff(1);
            }
        }
        /// <summary>
        /// Setup bài đo Reference sensitivity
        /// </summary>
        /// <param name="powerSet"></param>
        /// <param name="freqSet"></param>
        public void SetPsenWaveform(string powerSet, string freqSet)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(1000);
                //N5182b.SetFreq(freqSet);
                N5182b.LoadGFR1A15(freqSet);
                N5182b.SetPower(powerSet);

                System.Threading.Thread.Sleep(1000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.LoadGFR1A15(freqSet);
                cmw100.SetFreq(freqSet);
                cmw100.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                cmw100.RFOnOff("ON");
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(500);
                smw200a.RFOnOff(1, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(500);
                smbv100b.RFOnOff(1, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                string filename = "FRC-A1-5-51rb_7d1s2u_oran";
                m9410a.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                m9410a.SetFreq(freqSet);
                System.Threading.Thread.Sleep(2000);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(2000);
                m9410a.RFOnOff(1);
            }
        }

        public void SetTriggerDelay(double delay)
        {
            if (instrumentVSG == "N5182B")
            {
                N5182b.TriggerDelay = delay;
            }
            else if (instrumentVSG == "CMW100")
            {


                cmw100.TriggerDelay = delay;
            }
            else if (instrumentVSG == "SMW200A")
            {


                smw200a.TriggerDelay = delay;
            }
            else if (instrumentVSG == "SMBV100B")
            {


                smbv100b.TriggerDelay = delay;
            }
        }

        public void SetPsenWaveform(string powerSet, string freqSet, string RBOffset)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(1000);                               
                N5182b.LoadGFR1A15(freqSet, RBOffset);
                //N5182b.SetFreq(freqSet); 
                N5182b.SetPower(powerSet);

                System.Threading.Thread.Sleep(1000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.LoadGFR1A15(freqSet, RBOffset);
                cmw100.SetFreq(freqSet);
                cmw100.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                cmw100.RFOnOff("ON");
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(500);
                smw200a.RFOnOff(1, 1);
                System.Threading.Thread.Sleep(500);
                smw200a.IQOnOff(1, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetPower(1, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smbv100b.RFOnOff(1, 1);
                System.Threading.Thread.Sleep(500);
                smbv100b.IQOnOff(1, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                string filename = "FRC-A1-5-51rb_7d1s2u_oran.state";
                m9410a.LoadGFR1A15(freqSet);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.RFOnOff(1);
            }
        }

        public void SetPsenWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(1000);                               
                N5182b.LoadGFR1A15(freqSet, RBOffset, BW);
                System.Threading.Thread.Sleep(1000);   
                //N5182b.SetFreq(freqSet); 
                N5182b.SetPower(powerSet);

                System.Threading.Thread.Sleep(1000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.LoadGFR1A15(freqSet, RBOffset);
                cmw100.SetFreq(freqSet);
                cmw100.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                cmw100.RFOnOff("ON");
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetRFTrigger(1, 1, TriggerDelay);
                System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(500);
                smw200a.RFOnOff(1, 1);
            }
            //else if (instrumentVSG == "SMW200A")
            //{
            //    // V2.04A - Manual / Auto State Load
            //    if (mainForm == null ||
            //        !mainForm.SkipPsenRecallV2(this))
            //    {
            //        Log("[STATE] Auto Recall P-SENS.");

            //        smw200a.LoadGFR1A15(freqSet);

            //        System.Threading.Thread.Sleep(2000);
            //    }
            //    else
            //    {
            //        Log("[STATE] Manual State loaded by user.");
            //    }

            //    // Keep existing measurement parameters
            //    smw200a.SetFreq(1, freqSet);

            //    System.Threading.Thread.Sleep(2000);

            //    smw200a.SetRFTrigger(1, 1, TriggerDelay);

            //    System.Threading.Thread.Sleep(2000);

            //    //smw200a.SetPower(1, powerSet);

            //    System.Threading.Thread.Sleep(500);

            //    smw200a.RFOnOff(1, 1);
            //}
            else if (instrumentVSG == "SMBV100B")
            {
                //smbv100b.LoadGFR1A15(freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
               // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
              //  System.Threading.Thread.Sleep(2000);
              //  smbv100b.SetPower(1, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smbv100b.RFOnOff(1, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.LoadGFR1A15(freqSet, RBOffset, BW);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.RFOnOff(1);
            }
        }
        // TODO: Load test vector Dynamic Range
        public void SetDRWaveform(string powerSet, string freqSet)
        {
            if (instrumentVSG == "N5182B")
            {
                ////N5182b.MODOnOff(0);
                ////N5182b.RFOnOff(0);
                ////System.Threading.Thread.Sleep(500);
                //N5182b.LoadGRFA25(freqSet);
                //N5182b.SetPower(powerSet);
                //System.Threading.Thread.Sleep(500);
                //N5182b.MODOnOff(1);
                //N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "CMW100")
            {
                Log($"CMW100 not supported", LogLevel.WARN);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.LoadGFR1A25(freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(500);
                smw200a.RFOnOff(1, 1);
            }
        }

        public void SetDRWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //ystem.Threading.Thread.Sleep(500);
                N5182b.LoadGRFA25(freqSet, RBOffset, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.LoadGFR1A25(freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetRFTrigger(1, 1, TriggerDelay);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.RFOnOff(1, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.LoadGFR1A25(freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
             //   smbv100b.SetRFTrigger(1, 1, TriggerDelay);
               // System.Threading.Thread.Sleep(2000);
              //  smbv100b.SetPower(1, powerSet);
                //System.Threading.Thread.Sleep(2000);
                //smbv100b.RFOnOff(1, 1);
            }
            else if (instrumentVSG == "CMW100")
            {
                Log($"CMW100 not supported", LogLevel.WARN);
            }
        }
        // Load test vector In-channel selectivity
        public void SetICSLowerWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetICSInterferenceSignalLower(RBOffset);
                System.Threading.Thread.Sleep(4000);
                smw200a.SetFreq(2, freqSet);
                System.Threading.Thread.Sleep(4000);
                smw200a.SetPower(2, powerSet);
                System.Threading.Thread.Sleep(4000);
                smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.SetICSInterferenceSignalLower(RBOffset);
                System.Threading.Thread.Sleep(4000);
                smbv100b.SetFreq(2, freqSet);
                System.Threading.Thread.Sleep(4000);
                smbv100b.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(4000);
                //smbv100b.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        public void SetICSUpperWaveform(string powerSet, string freqSet, string RBOffset)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetICSInterferenceSignal(freqSet, RBOffset);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetICSInterferenceSignalUpper(RBOffset);
                System.Threading.Thread.Sleep(4000);
                smw200a.SetFreq(2, freqSet);
                System.Threading.Thread.Sleep(4000);
                smw200a.SetPower(2, powerSet);
                System.Threading.Thread.Sleep(4000);
                smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.SetICSInterferenceSignalUpper(RBOffset);
                System.Threading.Thread.Sleep(4000);
                smbv100b.SetFreq(2, freqSet);
                System.Threading.Thread.Sleep(4000);
                smbv100b.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(4000);
                //smbv100b.RFOnOff(2, 1);
            }

        }
        // Load test vector In-channel selectivity
        public void SetICSWaveform(string powerSet, string freqSet, string RBOffset, string BW,double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5172b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 66)
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetICSInterferenceSignalLower(RBOffset);
                    
                }
                else
                {
                  //  smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetICSInterferenceSignalUpper(RBOffset);
                }
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 66)
                {
                   // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    //smbv100b.SetICSInterferenceSignalLower(RBOffset);
                    //smbv100b.SetRbOffset("1",RBOffset);
                }
                else
                {
                   // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                   // smbv100b.SetICSInterferenceSignalUpper(RBOffset);
                   // smbv100b.SetRbOffset("1", RBOffset);
                }
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetICSUpperWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5172b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetICSInterferenceSignalUpper(RBOffset);
                //int.TryParse(RBOffset, out int intRBOffset);
                //if (intRBOffset < 66)
                //{
                //    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetICSInterferenceSignalLower(RBOffset);

                //}
                //else
                //{
                //    //  smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetICSInterferenceSignalUpper(RBOffset);
                //}
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 66)
                {
                    // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    //smbv100b.SetICSInterferenceSignalLower(RBOffset);
                    //smbv100b.SetRbOffset("1",RBOffset);
                }
                else
                {
                    // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    // smbv100b.SetICSInterferenceSignalUpper(RBOffset);
                    // smbv100b.SetRbOffset("1", RBOffset);
                }
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetICSLowerWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5172b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetICSInterferenceSignalLower(RBOffset);
                //int.TryParse(RBOffset, out int intRBOffset);
                //if (intRBOffset < 66)
                //{
                //    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetICSInterferenceSignalLower(RBOffset);

                //}
                //else
                //{
                //    //  smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetICSInterferenceSignalUpper(RBOffset);
                //}
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 66)
                {
                    // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    //smbv100b.SetICSInterferenceSignalLower(RBOffset);
                    //smbv100b.SetRbOffset("1",RBOffset);
                }
                else
                {
                    // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    // smbv100b.SetICSInterferenceSignalUpper(RBOffset);
                    // smbv100b.SetRbOffset("1", RBOffset);
                }
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetWSICSWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 66)
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetICSInterferenceSignalLower(RBOffset);

                }
                else
                {
                    //  smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetICSInterferenceSignalUpper(RBOffset);
                }
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 66)
                {
                    // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetICSInterferenceSignalLower(RBOffset);
                    //smbv100b.SetRbOffset("1",RBOffset);
                }
                else
                {
                    // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetICSInterferenceSignalUpper(RBOffset);
                    // smbv100b.SetRbOffset("1", RBOffset);
                }
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetICSInterferenceSignal(freqSet, RBOffset, BW);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetOOBWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    
                    smw200a.SetOOBLower(RBOffset);
                //    smw200a.SetRFTrigger(1, 1, TriggerDelay);
                }
                else
                {

                    smw200a.SetOOBHigher(RBOffset); 
                   // smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {

                    smbv100b.SetOOBLower(RBOffset);
                   // smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                }
                else
                {

                    smbv100b.SetOOBHigher(RBOffset);
                //    smbv100b.SetRFTrigger(1, 1, TriggerDelay);

                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        // Load test vector Adjacent Channel Selectivity
        public void SetWSACSWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        public void SetWSIMD(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetIMD0(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetIMD82(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        public void SetWSACSWaveform(string powerSet, string freqSet, string RBOffset, string BW,double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    smbv100b.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        public void SetACSWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetACSInterferenceSignal(freqSet, BW);
                //N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(2000);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                   // smbv100b.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                   // smbv100b.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetACSUpperWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetACSInterferenceSignal(freqSet, BW);
                //N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(2000);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetACSInterferenceSignalUpper(RBOffset);
                //int.TryParse(RBOffset, out int intRBOffset);
                //if (intRBOffset < 82)
                //{
                //    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetACSInterferenceSignalLower(RBOffset);
                //}
                //else
                //{
                //    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetACSInterferenceSignalUpper(RBOffset);
                //}
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    // smbv100b.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    // smbv100b.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetACSLowerWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(4000);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.SetACSInterferenceSignal(freqSet, BW);
                //N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(2000);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetACSInterferenceSignalLower(RBOffset);
                //int.TryParse(RBOffset, out int intRBOffset);
                //if (intRBOffset < 82)
                //{
                //    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetACSInterferenceSignalLower(RBOffset);
                //}
                //else
                //{
                //    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                //    smw200a.SetACSInterferenceSignalUpper(RBOffset);
                //}
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    // smbv100b.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    // smbv100b.SetACSInterferenceSignalUpper(RBOffset);
                }
                //smw200a.SetACSInterferenceSignal();
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetACSWaveform(string powerSet, string freqSet, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.SetACSInterferenceSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetACSInterferenceSignal();
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(2, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetPower(2, powerSet);
                System.Threading.Thread.Sleep(500);
                smw200a.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "SMBV100B")
            {
                smbv100b.SetACSInterferenceSignal();
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetFreq(2, freqSet);
                System.Threading.Thread.Sleep(2000);
                smbv100b.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smbv100b.RFOnOff(2, 1);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.SetACSInterferenceSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        // Load test vector inband blocking
        //public void SetIBBWaveform(string powerSet, string freqSet, string BW)
        //{
        //    if (instrumentVSG == "N5182B")
        //    {
        //        //N5182b.MODOnOff(0);
        //        //N5182b.RFOnOff(0);
        //        //System.Threading.Thread.Sleep(500);
        //        N5182b.InbandBlockingSignal(freqSet, BW);
        //        N5182b.SetPower(powerSet);
        //        System.Threading.Thread.Sleep(500);
        //        N5182b.MODOnOff(1);
        //        N5182b.RFOnOff(1);
        //    }
        //    else if (instrumentVSG == "SMW200A")
        //    {
        //        int.TryParse(RBOffset, out int intRBOffset);
        //        if (intRBOffset < 82)
        //        {
        //            smw200a.SetRFTrigger(1, 1, TriggerDelay);
        //            smw200a.SetACSInterferenceSignalLower(RBOffset);
        //        }
        //        else
        //        {
        //            smw200a.SetRFTrigger(1, 1, TriggerDelay);

        //            smw200a.SetFreq(2, freqSet);
        //        System.Threading.Thread.Sleep(2000);
        //        smw200a.SetPower(2, powerSet);
        //        System.Threading.Thread.Sleep(500);
        //        smw200a.RFOnOff(2, 1);
        //    }
        //    else if ((instrumentVSG == "M9410A"))
        //    {
        //        m9410a.InbandBlockingSignal(freqSet, BW);
        //        m9410a.SetPower(powerSet);
        //        System.Threading.Thread.Sleep(500);
        //        m9410a.MODOnOff(1);
        //        m9410a.RFOnOff(1);
        //    }
        //}
        public void SetIBBWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.InbandBlockingSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.InbandBlockingSignal(freqSet, BW);
              //  N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetInbandBlockingSignalLower();
                }
                else
                {
                    smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    smw200a.SetInbandBlockingSignalUpper();
                    smw200a.SetFreq(2, freqSet);
                    System.Threading.Thread.Sleep(2000);
                    smw200a.SetPower(2, powerSet);
                    System.Threading.Thread.Sleep(500);
                    smw200a.RFOnOff(2, 1);
                }
            }


            else if ((instrumentVSG == "M9410A"))
            {
                m9410a.InbandBlockingSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
            
        }
        public void SetIBBWaveform(string powerSet, string freqSet, string RBOffset, string BW, double TriggerDelay)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.InbandBlockingSignal(freqSet, BW);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    smw200a.SetInbandBlockingSignalLower();
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);

                    
                }
                else
                {
                    smw200a.SetInbandBlockingSignalUpper();
                    //smw200a.SetRFTrigger(1, 1, TriggerDelay);
                    
                    //smw200a.SetFreq(2, freqSet);
                   // System.Threading.Thread.Sleep(2000);
                    //smw200a.SetPower(2, powerSet);
                    //System.Threading.Thread.Sleep(500);
                    //smw200a.RFOnOff(2, 1);
                }
            }
            else if (instrumentVSG == "SMBV100A")
            {
                int.TryParse(RBOffset, out int intRBOffset);
                if (intRBOffset < 82)
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    //smbv100b.SetACSInterferenceSignalLower(RBOffset);
                }
                else
                {
                    //smbv100b.SetRFTrigger(1, 1, TriggerDelay);
                    //smbv100b.SetACSInterferenceSignalUpper(RBOffset);
                }
            }


            else if ((instrumentVSG == "M9410A"))
            {
                m9410a.InbandBlockingSignal(freqSet, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }

        }
        public void SetNBBLowerWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.NarrowbandBlockingSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.NarrowbandLowerBlockingSignal(RBOffset);
                //System.Threading.Thread.Sleep(5000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
        }
        public void SetNBBUpperWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.NarrowbandBlockingSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.NarrowbandUpperBlockingSignal(RBOffset);
                //System.Threading.Thread.Sleep(5000);
                //smw200a.SetFreq(2, freqSet);
                //System.Threading.Thread.Sleep(2000);
                //smw200a.SetPower(2, powerSet);
                //System.Threading.Thread.Sleep(500);
                //smw200a.RFOnOff(2, 1);
            }
        }

        public void SetNBBWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.NarrowbandBlockingSignal(freqSet, RBOffset, BW);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                //N5182b.MODOnOff(1);
                //N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.NarrowbandBlockingSignal(freqSet, RBOffset, BW);
               // N5182b.SetFreq(freqSet);
               // N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                //N5182b.MODOnOff(1);
                //N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.SetRbOffset("2", RBOffset);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.NarrowbandBlockingSignal(freqSet, RBOffset, BW);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }
        public void SetNbbISRBOffset(int source, string rbOffset)
        {
            if (instrumentVSG == "SMW200A")
            {
                smw200a.SetRbOffset(
                    source.ToString(),
                    rbOffset);
            }
        }

        public void SetCWWaveform(string powerSet, string freqSet,int rfonoff)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.CWSignal();
                N5182b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                //System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(0);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5173B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                //N5173b.CWSignal();
                N5173b.SetCWFreq(freqSet);
                N5173b.SetCWPow(8);
                N5173b.SetCWRFOn(rfonoff);
                //System.Threading.Thread.Sleep(500);
                //N5173b.MODOnOff(0);
                //N5173b.RFOnOff(1);
            }
            else if (instrumentVSG == "SGS100A")
            {
                //sgs100a.RFOnOff(0);
                System.Threading.Thread.Sleep(1); //08.01.2024 -test chu ky 100ms
                sgs100a.SetFreq(freqSet);
                sgs100a.SetPower("-15");
                //sgs100a.RFOnOff(1);
            }
            else if (instrumentVSG == "SMB100A")
            {
                //sgs100a.RFOnOff(0);
                System.Threading.Thread.Sleep(1); //08.01.2024 -test chu ky 100ms
                //smb100a.SetCWSignal();
                smb100a.SetFreq(freqSet);
                // sgs100a.SetPower(powerSet);
                //sgs100a.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                //smw200a.CWSignal(freqSet);
            }
            else if (instrumentVSG == "SMA100B")
            {
                System.Threading.Thread.Sleep(10);                
                sma100b.SetFreq(freqSet);                
            }
        }
        public void LogUserCorrectionSGS100A(string isPower, double sFreqChange)
        {
            if (instrumentVSG == "SGS100A")
            {
                sgs100a.LogUserCorrectionSGS100A(isPower, sFreqChange);
            }
        }

        public void LogUserCorrectionSMB100A(string isPower, double sFreqChange)
        {
            if (instrumentVSG == "SMB100A")
            {
                smb100a.LogUserCorrectionSMB100A(isPower, sFreqChange);
            }
        }

        public void LogUserCorrectionSMA100B(string isPower, double sFreqChange)
        {
            sma100b.LogUserCorrectionSMA100B(isPower, sFreqChange);           
        }
        public void SetGeneralIMDWaveformLower(string powerSet, string freqSet, string Bw)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.GeneralIMDSignal(Bw);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.GeneralIMDSignal(Bw);
                N5172b.SetFreq(freqSet);
          //      N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5172b.MODOnOff(1);
                N5172b.RFOnOff(1);
            }
            //else if (instrumentVSG == "SMW200A")
            //{
            //    smw200a.GeneralIMDSignalLower();
            //    System.Threading.Thread.Sleep(2000);
            //    //System.Threading.Thread.Sleep(4000);
            //    smw200a.SetFreq(2, freqSet);
            //    System.Threading.Thread.Sleep(4000);
            //    //smw200a.SetPower(2, powerSet);
            //    //System.Threading.Thread.Sleep(4000);
            //   // smw200a.RFOnOff(2, 1);
            //}
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.GeneralIMDSignalLower();

                System.Threading.Thread.Sleep(2000);

                smw200a.SetFreq(2, freqSet);

                System.Threading.Thread.Sleep(4000);
            }

            //smw200a.SetFreq(2, freqSet);
            //System.Threading.Thread.Sleep(2000);
            //smw200a.SetPower(2, powerSet);
            //System.Threading.Thread.Sleep(500);
            //smw200a.RFOnOff(2, 1);
        }
        public void SetIMDWantedWaveform(
    string powerSet, string freqSet,
    string RBOffset, string BW)
        {
            if (Model == "SMBV100B")
            {
                smbv100b.LoadIMDState();
                //smbv100b.SetRBOffset(RBOffset);
               // smbv100b.SetFreq(1, freqSet);
                //smbv100b.SetPower(1, powerSet);
            }
        }
        public void SetGeneralIMDWaveformUpper(string powerSet, string freqSet, string Bw)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.GeneralIMDSignal(Bw);
                System.Threading.Thread.Sleep(500);
                N5182b.SetFreq(freqSet);
                System.Threading.Thread.Sleep(500);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                //N5182b.MODOnOff(1);
                //N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.GeneralIMDSignal(Bw);
                System.Threading.Thread.Sleep(500);
                N5172b.SetFreq(freqSet);
               // N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
               // N5172b.MODOnOff(1);
               // N5172b.RFOnOff(1);
            }
            //else if (instrumentVSG == "SMW200A")
            //{
            //    smw200a.GeneralIMDSignalUpper();
            //    System.Threading.Thread.Sleep(2000);
            //    //smw200a.SetFreq(2, freqSet);
            //    //System.Threading.Thread.Sleep(2000);
            //    //smw200a.SetPower(2, powerSet);
            //    //System.Threading.Thread.Sleep(500);
            //    //smw200a.RFOnOff(2, 1);
            //}

            else if (instrumentVSG == "SMW200A")
            {
                smw200a.GeneralIMDSignalUpper();

                System.Threading.Thread.Sleep(2000);

                smw200a.SetFreq(2, freqSet);

                System.Threading.Thread.Sleep(4000);
            }
            else if (instrumentVSG == "SMBV100B")
            {

            }

        }
        public void LoadIMDUpper()
        {
            //if (Model == "SMBV100B")
            //    smbv100b.LoadIMDUpper();
            //else
            //    throw new NotSupportedException("VSG1 is not SMBV100B");
        }

        public void LoadIMDLower()
        {
            //if (Model == "SMBV100B")
            //    smbv100b.LoadIMDLower();
            //else
            //    throw new NotSupportedException("VSG1 is not SMBV100B");
        }

        public void SetNBUpperIMDWaveform(string powerSet, string freqSet, string RBOffset, string Bw)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.NarrowBandUpperIMDSignal(RBOffset, Bw);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.NarrowBandUpperIMDSignal(RBOffset, Bw);
                System.Threading.Thread.Sleep(500);
                N5172b.SetFreq(freqSet);
               // N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                //N5172b.MODOnOff(1);
                //N5172b.RFOnOff(1);
            }
            //else if (instrumentVSG == "SMW200A")
            //{

            //    System.Threading.Thread.Sleep(2000);
            //    //smw200a.SetFreq(2, freqSet);
            //    //System.Threading.Thread.Sleep(2000);
            //    //smw200a.SetPower(2, powerSet);
            //    //System.Threading.Thread.Sleep(500);
            //    //smw200a.RFOnOff(2, 1);
            //}

            else if (instrumentVSG == "SMW200A")
            {
                smw200a.NarrowBandUpperIMDSignal();

                System.Threading.Thread.Sleep(2000);

                smw200a.SetFreq(2, freqSet);

                smw200a.SetRbOffset("2", RBOffset);

                System.Threading.Thread.Sleep(4000);
            }

            else if ((instrumentVSG == "M9410A"))
            {
                m9410a.NarrowBandUpperIMDSignal(Bw);
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetNBLowerIMDWaveform(string powerSet, string freqSet, string RBOffset, string BW)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.NarrowBandLowerIMDSignal(RBOffset, BW);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            if (instrumentVSG == "N5172B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5172b.NarrowBandLowerIMDSignal(RBOffset, BW);
                System.Threading.Thread.Sleep(500);
                N5172b.SetFreq(freqSet);
                //N5172b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                //N5172b.MODOnOff(1);
               // N5172b.RFOnOff(1);
            }

            //else if (instrumentVSG == "SMW200A")
            //{
            //    smw200a.NarrowBandLowerIMDSignal();
            //    System.Threading.Thread.Sleep(2000);
            //    //smw200a.SetFreq(2, freqSet);
            //    //System.Threading.Thread.Sleep(2000);
            //    //smw200a.SetPower(2, powerSet);
            //    //System.Threading.Thread.Sleep(500);
            //    //smw200a.RFOnOff(2, 1);
            //}

            else if (instrumentVSG == "SMW200A")
            {
                smw200a.NarrowBandLowerIMDSignal();

                System.Threading.Thread.Sleep(2000);

                smw200a.SetFreq(2, freqSet);

                smw200a.SetRbOffset("2", RBOffset);

                System.Threading.Thread.Sleep(4000);
            }

        }
        // tin hieu TX IMD 10Mhz
        public void SetTXIMDWaveform(string powerSet, string freqSet)
        {
            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.TXIMDSignal();
                System.Threading.Thread.Sleep(500);
                N5182b.SetFreq(freqSet);
                N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.RFOnOff(1, 0);
                smw200a.TXIMDSignal();
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                smw200a.SetPower(1, powerSet);
                smw200a.RFOnOff(1, 1);
                System.Threading.Thread.Sleep(500);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.TXIMDSignal();
                m9410a.SetFreq(freqSet);
                m9410a.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                m9410a.MODOnOff(1);
                m9410a.RFOnOff(1);
            }
        }

        public void SetNRTM11FDD(string powerSet, string freqSet)
        {


            if (instrumentVSG == "N5182B")
            {
                //N5182b.MODOnOff(0);
                //N5182b.RFOnOff(0);
                //System.Threading.Thread.Sleep(500);
                N5182b.FR1_NRTM11_FDD(freqSet);
                //N5182b.SetFreq(freqSet);
                //N5182b.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "CMW100")
            {
                cmw100.FR1_NRTM11_FDD();
                cmw100.SetFreq(freqSet);
                cmw100.SetPower(powerSet);
                System.Threading.Thread.Sleep(500);
                cmw100.RFOnOff("ON");
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.FR1_NRTM11_FDD();
                System.Threading.Thread.Sleep(2000);
                smw200a.SetFreq(1, freqSet);
                System.Threading.Thread.Sleep(2000);
                smw200a.SetPower(1, powerSet);
                System.Threading.Thread.Sleep(500);
                smw200a.RFOnOff(1, 1);
            }
        }

        public void OffSignal(int index = 1)
        {
            if (instrumentVSG == "N5182B")
            {
                N5182b.MODOnOff(0);
                N5182b.RFOnOff(0);
            }
            else if (instrumentVSG == "SMW200A")
            {
                //smw200a.IQOnOff(index, 0);
                smw200a.RFOnOff(index, 0);
            }
        }

        public void OnSignal(int index = 1)
        {
            if (instrumentVSG == "N5182B")
            {
                N5182b.MODOnOff(1);
                N5182b.RFOnOff(1);
            }
            else if (instrumentVSG == "SMW200A")
            {
                smw200a.IQOnOff(index, 1);
                smw200a.RFOnOff(index, 1);
            }
        }
        public void OnOffSignal(int OnOff)
        {
            if (instrumentVSG == "N5182B")
            {
                N5182b.RFOnOff(OnOff);
                N5182b.MODOnOff(OnOff);
            }
            else if (instrumentVSG == "CMW100")
            {
                if (OnOff == 1)
                {
                    cmw100.RFOnOff("ON");
                }
                else
                    cmw100.RFOnOff("OFF");

            }
            else if (instrumentVSG == "SMW200A")
            {
                //smw200a.RFOnOff(1, OnOff);
                //smw200a.RFOnOff(2, OnOff);
                //smw200a.IQOnOff(1, OnOff);
                //smw200a.IQOnOff(2, OnOff);
            }
            else if (instrumentVSG == "SMMBV100B")
            {
                smbv100b.RFOnOff(1, OnOff);
              //  smbv100b.RFOnOff(2, OnOff);
                smbv100b.IQOnOff(1, OnOff);
               // smbv100b.IQOnOff(2, OnOff);
            }
            else if (instrumentVSG == "SGS100A")
            {
                sgs100a.RFOnOff(OnOff);
            }
            else if (instrumentVSG == "SGS100A")
            {
                smb100a.RFOnOff(OnOff);
            }
            else if (instrumentVSG == "M9410A")
            {
                m9410a.RFOnOff(1);
            }
        }

        public void LoadUserCorrDataSGS100A(string ucorrPath)
        {
            if (instrumentVSG == "SGS100A")
            {
                sgs100a.LoadUserCorrectionSettingFile(ucorrPath);
            }
        }
        public void LoadUserCorrDataSMB100A(string ucorrPath)
        {
            if (instrumentVSG == "SMB100A")
            {
                smb100a.LoadUserCorrectionSettingFile(ucorrPath);
            }
        }

        public void ReadATTfromCSVdir(string dir, string format, double FindFreq)
        {
            if (AttenuatorCSVpath != dir || currentSetFrequency != FindFreq)
            {
                //LogDashedLine($"RRU ATTENUATORS");
                //Log($"Reading RRU attenuators: Set frequency = {FindFreq}\tSource = {dir}");
                var list = Directory.GetFiles(dir, "*.csv");
                Attenuators.Clear();
                for (int j = 1; j <= list.Count(); j++)
                {
                    string path = $@"{dir}\{format}{j}.csv";
                    Attenuators.Add(ReadATTfromCSVFile(path, FindFreq));
                }
                //update properties
                AttenuatorCSVpath = dir;
                currentSetFrequency = FindFreq;
                //SetFrequencyValue = FindFreq;
            }
        }

        public double ReadATTfromCSVFile(string path, double FindFreq)
        {
            double tempVal = 0.0;
            if (File.Exists(path))
            {
                try
                {
                    var csvConfig = new CsvConfiguration(CultureInfo.CurrentCulture)
                    {
                        HasHeaderRecord = true,
                        Comment = '#',
                        AllowComments = true,
                        Delimiter = ",",
                    };
                    var streamReader = new StreamReader(path, Encoding.UTF8);
                    var CSV = new CsvReader(streamReader, csvConfig);
                    double min = 1.0, tmp = 10.0, max = 100.0;
                    for (int i = 0; i < 3; i++)
                    {
                        if (!CSV.Read()) break;
                    }

                    while (CSV.Read())
                    {
                        double.TryParse(CSV.GetField(0), out double freq);  //first column contains range of Frequency
                        tmp = Math.Abs((FindFreq - freq) / 1000000);
                        if (tmp < min)
                        {
                            double.TryParse(CSV.GetField(1), out tempVal);
                            tempVal = Math.Abs(Math.Round(tempVal, 3));  //lay ve gia tri duong
                            break;
                        }
                        else if (tmp < max)
                        {
                            double.TryParse(CSV.GetField(1), out tempVal);
                            tempVal = Math.Abs(Math.Round(tempVal, 3));  //lay ve gia tri duong
                            max = tmp;
                        }
                    }
                    CSV.Dispose();
                }
                catch (Exception ex)
                {
                    Error(ex, $"[{Name} ReadATTfromCSVFile] Read ATT from CSVFile:{path} got error!");
                }
            }
            else Log($"[{Name} ReadATTfromCSVFile] CSVFile:{path} not exist!");

            return tempVal;
        }

        public void ShowInfoCommand()
        {
            Log($"VSG information: {Name}");
            Log($"Model:{Model}\tS/N:{Serial}\tManufacturer:{Manufacturer}");
            Log($"IP:{IpAddress}\tStatus:{Status}");
            Log($"Set Power Level:{SetPowerValue}\tSet Frequency:{SetFrequencyValue / 1000000}\tType of Signal:{TypeOfSignal}");
            Log($"RF Loss (Attenuator):{AttenuatorLevel}");
            Log($"RF Loss CSV File path:{AttenuatorCSVpath}");
        }

        public void AssignAlias(string name)
        {
            switch (instrumentVSG)
            {
                case "N5182B":
                    N5182b.Alias = name;
                    break;
                case "N5172B":
                    N5172b.Alias = name;
                    break;
                case "N5173B":
                    N5173b.Alias = name;
                    break;
                case "CMW100A":
                    cmw100.Alias = name;
                    break;
                case "SGS100A":
                    sgs100a.Alias = name;
                    break;
                case "SMW200A":
                    smw200a.Alias = name;
                    break;
                default:
                    break;
            }
            Alias = name;
        }


        //TODO: MINHNT59 - Format Log & error message
        private void Log(string message)
        {
            //Log(message);
            log.Log(message, LogLevel.INFO);
        }
        private void LogDashedLine(string message = "")
        {
            LogDashedLine(message);
        }
        private void Error(Exception ex, string message = "")
        {
            Log($"[ERROR]: {message} " + ex.ToString(), LogLevel.ERROR);
        }

        public async Task<bool> IsConnectedAsync()
        {
            bool tmp = false;
            string id = GetIDNumber();
            if (id != null || id != "")
            {
                tmp = true;
            }
            return tmp;
        }

        public void GetAttValue()
        {
            AttenuatorLevel = ReadATTfromCSVFile(AttenuatorCSVpath, SetFrequencyValue);
        }
    }
}
