using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
//using Agilent.SA.Vsa;
using Newtonsoft.Json.Linq;

namespace _5GAutoTool
{
    public class SMA100B
    {
        Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
        Ivi.Visa.Interop.FormattedIO488 sma100b = new Ivi.Visa.Interop.FormattedIO488();

        public Form5GAT mainForm;
        public string Alias;
        public string Name = "SMA100B";
        private double currFreq = 0;
        private double currPowerLevel = 0;
        public SMA100B(Form5GAT mMainForm)
        {
            mainForm = mMainForm;
        }
        object[] tmp;
        LogAdapter log = LogAdapter.Instance;
        public void Log(string text, LogLevel logLevel = LogLevel.INFO)
        {
            log.Log(text, logLevel, Name, "SMA100B");
        }
        public void DashedLineLog(string title = "")
        {
            log.Log(title, LogLevel.DASH);
        }
        public void Connection(string IP, string Cmd, out string Manufacturer, out string Model, out string Serial)
        {
            Manufacturer = "ERROR";
            Model = "ERROR";
            Serial = "ERROR";
            try
            {
                sma100b.IO = (Ivi.Visa.Interop.IMessage)rm.Open("TCPIP::" + IP + "::INSTR", Ivi.Visa.Interop.AccessMode.NO_LOCK, 5, " ");
                sma100b.WriteString(Cmd, true);
                sma100b.IO.Timeout = 2000;
                tmp = (object[])sma100b.ReadList(Ivi.Visa.Interop.IEEEASCIIType.ASCIIType_Any, ",");
                Manufacturer = tmp[0].ToString();
                Model = tmp[1].ToString();
                Serial = tmp[2].ToString();
                if (tmp[1].ToString() == "SMA100B")
                {
                    Log("SMA100B: Connected IP: " + IP, LogLevel.SUCCESS);
                }
                else
                {
                    Log("ERROR: SMB100A Connection fail", LogLevel.ERROR);
                }
                Thread.Sleep(500);
                sma100b.WriteString("*RST;", true);
                sma100b.WriteString("*CLS;", true); // *CLS; *OPC?
                Name += $"-IP:{IP}";
            }
            catch (Exception e)
            {
                Log("ERROR:<SMA100B> Connection Request error! " + e.Message, LogLevel.ERROR);
            }
        }
        public void Disconnect()
        {
            try
            {
                if (sma100b != null)
                {
                    sma100b.IO.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR:<SMB100A> Disconnection Request error! " + e.Message);
            }

        }
        public void SendCmd(string Cmd, out string respond)
        {
            respond = null;
            try
            {
                sma100b.WriteString(Cmd, true);
                object[] tmp;
                tmp = (object[])sma100b.ReadList(Ivi.Visa.Interop.IEEEASCIIType.ASCIIType_Any, ",");
                for (int i = 0; i < tmp.GetLength(0); i++)
                {
                    respond += tmp[i].ToString();
                }
            }
            catch (Exception e)
            {
                Log("ERROR:<SMA100B> Cannot send command to device! " + e.Message, LogLevel.ERROR);
            }
        }
        public void SetFreq(string freqSet)
        {
            try
            {
                double.TryParse(freqSet, out double tmp);
                string freqGHz = (tmp / 1e9).ToString("G17",System.Globalization.CultureInfo.InvariantCulture);
                if (tmp != currFreq)
                {
                    //send command to setup frequency value and get response
                    sma100b.WriteString($":SOUR:FREQ:CW {freqGHz} GHz;*OPC?", true);

                    double response = sma100b.ReadNumber();

                    if (response == 1)
                    {
                        Log($"SMA100B: Source frequency= {tmp / 1e6} MHz");
                        currFreq = tmp;
                    }
                    else
                    {
                        Log($"SMA100B: isBusy!", LogLevel.WARN);
                    }
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR:<SMA100B> cannot set frequency! " + e.Message);
            }
        }
        public bool SendCmdStatus(string Cmd)
        {
            bool isDone = true;
            try
            {
                sma100b.WriteString(Cmd, true);
                System.Threading.Thread.Sleep(10);
                sma100b.WriteString("*OPC?", true);
                string tmp = sma100b.ReadString();
                if (tmp == "1")
                {
                    Log($"{Alias}: SMW send command: {Cmd}");
                    isDone = false;
                }
                else
                {
                    Log($"{Alias}: SMW is still busy!", LogLevel.WARN);
                }
            }
            catch (Exception e)
            {
                Log($"[SMA100B] {Alias} send command Fail! {e.Message}", LogLevel.ERROR);
            }

            return isDone;
        }
        public void SetCWSignal()
        {
            try
            {                
                string path = "/var/user/VHT-32T-n40-QC128/CW.savrcltxt";
                string cmd = $":SYST:RCL '{path}'";
                bool tmp = SendCmdStatus(cmd);
                if (tmp)
                {
                    Log($"{Alias} SMW Recall File: {path}");
                }
            }
            catch (Exception)
            {
                Log($"ERROR: {Alias} SMW load file fail", LogLevel.ERROR);
            }
        }

        public void SetPower(string setPower)
        {
            try
            {
                double.TryParse(setPower, out double tmp);
                if (tmp != currPowerLevel)
                {
                    //send command to setup frequency value and get response
                    sma100b.WriteString($":SOUR:POW:LEV:IMM:AMPL {setPower};*OPC?", true);

                    double response = sma100b.ReadNumber();

                    if (response == 1)
                    {
                        Log($"SMA100B: Source power level = {setPower} dBm");
                        currPowerLevel = tmp;
                    }
                    else
                    {
                        Log($"SMA100B: isBusy!", LogLevel.WARN);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR:<SMA100B> cannot set power level! " + e.Message);
            }
        }
        public void LogUserCorrectionSMA100B(string isPower, double sFreqChange)
        {
            try
            {
                //smb100a.WriteString(":SOUR:CORR:VAL?", true);
                double correction = 0;
                double standardPower;
                if (!double.TryParse(isPower, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out standardPower))
                {
                    Log("SMA100B: Invalid OOB standard power: " + isPower, LogLevel.WARN);
                    return;
                }
                double requiredSetPower = standardPower + correction;
                sma100b.WriteString($":SOUR:POW:LEV:IMM:AMPL {requiredSetPower}", true);

            }
            catch (Exception e)
            {
                Log("SMA100B: Cannot query current UCOR: " + e.Message, LogLevel.WARN);
            }
        }
        public void RFOnOff(int ON_OFF)
        {
            try
            {
                sma100b.WriteString($":OUTP:STAT {ON_OFF};*OPC?", true);

                double response = sma100b.ReadNumber();
                if (response == 1)
                {
                    Log($"SMA100B: RF State = {ON_OFF}");
                }
                else
                {
                    Log($"SMA100B: isBusy!", LogLevel.WARN);
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR:<SMA100B> cannot set output port ON/OFF! " + e.Message);
            }
        }
        public void LoadUserCorrectionSettingFile(string corrPath)
        {
            try
            {
                sma100b.WriteString($":SOUR:CORR:CSET '{corrPath}'", true);
                Log($"SMA100B: Load User Correction Data from Path: {corrPath}");
                //Activates user correction
                sma100b.WriteString($":SOUR:CORR:STAT ON; *OPC?", true);

                double response = sma100b.ReadNumber();
                if (response == 1)
                {
                    Log($"SMA100B: UCOR State is: ON ");
                }
                else
                {
                    Log($"SMA100B: isBusy!", LogLevel.WARN);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR:<SMA100B> cannot call User Correction Setting! " + e.Message);
            }
        }
    }
}

