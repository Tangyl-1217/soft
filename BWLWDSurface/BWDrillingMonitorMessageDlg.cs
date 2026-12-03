using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BWNSUtility;

namespace BWNSLWDSurface
{
    public partial class BWDrillingMonitorMessageDlg : Form
    {
        public BWRealtime Realtime;

        private bool isChinese;

        public BWDrillingMonitorMessageDlg()
        {
            InitializeComponent();

            isChinese = true;
        }

        private void radioButtonChinese_CheckedChanged(object sender, EventArgs e)
        {
            isChinese = radioButtonChinese.Checked;
            labelEnglishMessage.Visible = !isChinese;
            textBoxEnglishMessage.Visible = !isChinese;

            groupBoxChinese.Visible = isChinese;
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;

            BWOldDrillingMonitorData dmData = new BWOldDrillingMonitorData();

            dmData.UpdateLanguage = 1;
            dmData.UpdateTF = 0;
            dmData.UpdateMsg = 1;
            dmData.Language = (byte)(isChinese ? 0 : 1);

            if (isChinese)
            {
                dmData.MsgID = (byte)(comboBoxChineseMessage.SelectedIndex);
                dmData.MsgType = getMsgType(dmData.MsgID);
                if (dmData.MsgType == 1)
                {
                    dmData.MsgData = BWConverter.FloatToBytes(float.Parse(textBoxN.Text));
                }
                else if (dmData.MsgType == 0)
                {
                    dmData.MsgData = BWConverter.IntToBytes(int.Parse(textBoxN.Text));
                }
            }
            else
            {
                //byte[] msg = new byte[60];
                String hexString = BWConverter.ASCStringToHEXString(textBoxEnglishMessage.Text);
                byte[] msgInput = BWConverter.HEXStringToBytes(hexString);
                if (msgInput != null && msgInput.Length > 0)
                {
                    int length = (msgInput.Length <= 60) ? msgInput.Length : 60;
                    Array.Copy(msgInput, 0, dmData.Msg, 0, length);
                    //Array.Copy(msgInput, 0, msg, 0, length);
                }
            }

            if (Realtime != null) Realtime.UpdateDrillingMonitor(dmData);
        }

        private bool validateInput()
        {            
            if (isChinese == true)
            {   // comboBoxChineseMessage
                if (comboBoxChineseMessage.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a message!");
                    return false;
                }

                byte msgID = (byte)(comboBoxChineseMessage.SelectedIndex);
                byte msgType = getMsgType(msgID);
                
                // textBoxN
                if (msgType == 0)
                {
                    if (BWUtility.ValidateIntegerTextControl("N", textBoxN.Text, BWTextFormat.Integer, 0, 1000000) == false) return false;
                }
                else if (msgType == 1)
                {
                    if (BWUtility.ValidateFloatingNumberTextControl("N", textBoxN.Text, BWTextFormat.FloatingNumber, 0, 1000000) == false) return false;
                }
            }
            else
            {   // textBoxMessage
                if (BWUtility.ValidateStringTextControl("Message", textBoxEnglishMessage.Text, 60) == false) return false;
            }

            return true;
        }

        private byte getMsgType(byte msgID)
        {
            // msgType = 0 -> N integer
            // msgType = 1 -> N floating
            // other -> no N
            switch (msgID)
            {
                case 3:
                case 4:
                case 6:
                case 8:
                case 12:
                case 16:
                case 24:
                case 26:
                case 27:
                    return 0;
                case 7:
                case 23:
                case 25:
                case 28:
                case 29:
                case 30:
                    return 1;
                default:
                    return 2;   // invalid
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void comboBoxChineseMessage_SelectedIndexChanged(object sender, EventArgs e)
        {
            byte msgID = (byte)(comboBoxChineseMessage.SelectedIndex);
            byte msgType = getMsgType(msgID);

            bool showN = (msgType == 0 || msgType == 1);
            labelN.Visible = showN;
            textBoxN.Visible = showN;
        }
    }
}
