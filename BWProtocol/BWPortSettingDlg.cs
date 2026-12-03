using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
//using System.Management;

namespace BWNSProtocol
{
    public partial class BWPortSettingDlg : Form
    {
        public SerialPort SerialPort;

        public BWPortSettingDlg()
        {
            InitializeComponent();
        }

        private void BWPortSettingDlg_Load(object sender, EventArgs e)
        {
            if (SerialPort == null) return;

            comboBoxPort.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());

            int index = comboBoxPort.Items.IndexOf(SerialPort.PortName);
            //comboBoxPort.SelectedIndex = (index >= 0) ? index : 0;
            index = comboBoxBaudRate.Items.IndexOf(SerialPort.BaudRate.ToString());
            comboBoxBaudRate.SelectedIndex = (index >= 0) ? index : 0;
            index = comboBoxDataBits.Items.IndexOf(SerialPort.DataBits.ToString());
            comboBoxDataBits.SelectedIndex = (index >= 0) ? index : 0;
            index = comboBoxParity.Items.IndexOf(SerialPort.Parity.ToString());
            comboBoxParity.SelectedIndex = (index >= 0) ? index : 0;
            String stopBits = SerialPort.StopBits.ToString();
            if (stopBits == "One") stopBits = "1";
            else if (stopBits == "OnePointFive") stopBits = "1.5";
            else if (stopBits == "Two") stopBits = "2";
            index = comboBoxStopBits.Items.IndexOf(stopBits);
            comboBoxStopBits.SelectedIndex = (index >= 0) ? index : 0;
        }

        private bool save()
        {
            if (SerialPort.IsOpen) SerialPort.Close();

            String selectedText = comboBoxPort.Items[comboBoxPort.SelectedIndex].ToString();
            SerialPort.PortName = selectedText;
            selectedText = comboBoxBaudRate.Items[comboBoxBaudRate.SelectedIndex].ToString();
            SerialPort.BaudRate = int.Parse(selectedText);
            selectedText = comboBoxDataBits.Items[comboBoxDataBits.SelectedIndex].ToString();
            SerialPort.DataBits = int.Parse(selectedText);
            selectedText = comboBoxParity.Items[comboBoxParity.SelectedIndex].ToString();
            switch (selectedText)
            {
                case "None": SerialPort.Parity = System.IO.Ports.Parity.None; break;
                case "Odd": SerialPort.Parity = System.IO.Ports.Parity.Odd; break;
                case "Even": SerialPort.Parity = System.IO.Ports.Parity.Even; break;
                case "Mark": SerialPort.Parity = System.IO.Ports.Parity.Mark; break;
                case "Space": SerialPort.Parity = System.IO.Ports.Parity.Space; break;
                default: SerialPort.Parity = System.IO.Ports.Parity.None; break;
            }
            selectedText = comboBoxStopBits.Items[comboBoxStopBits.SelectedIndex].ToString();
            switch (selectedText)
            {
                case "None": SerialPort.StopBits = System.IO.Ports.StopBits.None; break;
                case "1": SerialPort.StopBits = System.IO.Ports.StopBits.One; break;
                case "1.5": SerialPort.StopBits = System.IO.Ports.StopBits.OnePointFive; break;
                case "2": SerialPort.StopBits = System.IO.Ports.StopBits.Two; break;
                default: SerialPort.StopBits = System.IO.Ports.StopBits.One; break;
            }

            SerialPort.Open();

            return true;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (save() == false) return;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        //// may serve as an example for ...
        //private void SetPort_NotWork()
        //{
        //    string[] portNames = SerialPort.GetPortNames();
        //    string sInstanceName = string.Empty;
        //    string sPortName = string.Empty;

        //    try
        //    {
        //        ConnectionOptions options = new ConnectionOptions();
        //        options.Username = "username";
        //        options.Password = "password";
        //        //options.Authority = "ntlmdomain:NAMEOFDOMAIN";

        //        ManagementScope scope = new ManagementScope("root\\WMI", options);
        //        scope.Connect();

        //        SelectQuery query = new SelectQuery("SELECT * FROM MSSerial_PortName");

        //        ManagementObjectSearcher searcher = new ManagementObjectSearcher(scope, query);

        //        ManagementObjectCollection queryCollection = searcher.Get();

        //        foreach (ManagementObject queryObj in queryCollection)
        //        {
        //            sInstanceName = queryObj["InstanceName"].ToString();

        //            if (sInstanceName.IndexOf("BWToolsSerialPort") > -1)
        //            {
        //                sPortName = queryObj["PortName"].ToString();
        //                SerialPort = new SerialPort(sPortName, 9600, Parity.None, 8, StopBits.One);
        //                break;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        MessageBox.Show(e.Message);
        //    }
        //}

        //public static bool SetPort(SerialPort serialPort)
        //{
        //    if (serialPort.IsOpen) serialPort.Close();

        //    string[] portNames = SerialPort.GetPortNames();
        //    string caption = string.Empty;
        //    string sPortName = string.Empty;

        //    try
        //    {
        //        SelectQuery query = new SelectQuery("SELECT * FROM WIN32_SerialPort");

        //        ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

        //        ManagementObjectCollection queryCollection = searcher.Get();

        //        bool found = false;
        //        foreach (ManagementObject queryObj in queryCollection)
        //        {
        //            caption = queryObj["Caption"].ToString();

        //            if (caption.IndexOf("Bitswave USB") > -1)
        //            {
        //                sPortName = queryObj["DeviceID"].ToString();
        //                //serialPort = new SerialPort(sPortName, 115200, Parity.None, 8, StopBits.One);
        //                serialPort.PortName = sPortName;

        //                found = true;
        //                break;
        //            }
        //        }

        //        if (found == false) return false;
        //    }
        //    catch (Exception e)
        //    {
        //        //MessageBox.Show(e.Message);
        //        return false;
        //    }

        //    return true;
        //}
    }
}
