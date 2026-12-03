using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSUtility;
using BWNSProject;

///
///     Number  Date        Developer   Update
///     1       11/26/2012  SW          Use struct BWHookloadSettings

namespace BWNSLWDSurface
{
    public partial class BWRealtimeSetupHookloadDlg : Form
    {
        //public BWRealtimeDlg RealtimeDlg;
        public BWRealtime Realtime;
        public double CurVolts
        {
            get { return double.Parse(textBoxCurrentVolts.Text); }
            set { textBoxCurrentVolts.Text = value.ToString("F2"); }
        }

        public BWHookloadSettings HookloadSettings;
        //public double LowVolts;
        //public double HighVolts;
        //public double LowValue;
        //public double HighValue;
        //public double Threshold;

        public BWRealtimeSetupHookloadDlg()
        {
            InitializeComponent();
        }

        private void BWRealtimeSetupHookloadDlg_Load(object sender, EventArgs e)
        {
            //textBoxCurrentVolts.Text = CurVolts.ToString("F2");
            textBoxLowVolts.Text = HookloadSettings.HLLowVolts.ToString("F2");
            textBoxHighVolts.Text = HookloadSettings.HLHighVolts.ToString("F2");
            textBoxLowValue.Text = HookloadSettings.HLLowValue.ToString("F2");
            textBoxHighValue.Text = HookloadSettings.HLHighValue.ToString("F2");
            textBoxThreshold.Text = HookloadSettings.HLThreshold.ToString("F2");
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (save() == false) return;
            if (Realtime != null)
            {
                Realtime.TimeDepthObj.HookloadSettings = HookloadSettings;
                //Realtime.Project.RealtimeSettings.HookloadSettings = HookloadSettings;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool save()
        {
            if (validateInput() == false) return false;

            // all data have been saved in invalidateInput()
            return true;
        }

        private bool validateInput()
        {
            if (BWUtility.ValidateFloatingNumberTextControl("Low volts", textBoxLowVolts.Text, BWTextFormat.FloatingNumber, -10, 10) == false ||
                BWUtility.ValidateFloatingNumberTextControl("High volts", textBoxHighVolts.Text, BWTextFormat.FloatingNumber, -10, 10) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Low value", textBoxLowValue.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("High value", textBoxHighValue.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Threshold", textBoxThreshold.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false) return false;

            HookloadSettings.HLLowVolts = double.Parse(textBoxLowVolts.Text);
            HookloadSettings.HLHighVolts = double.Parse(textBoxHighVolts.Text);
            HookloadSettings.HLLowValue = double.Parse(textBoxLowValue.Text);
            HookloadSettings.HLHighValue = double.Parse(textBoxHighValue.Text);
            HookloadSettings.HLThreshold = double.Parse(textBoxThreshold.Text);

            if (HookloadSettings.HLLowVolts >= HookloadSettings.HLHighVolts)
            {
                //MessageBox.Show("Low volts should be less than high volts!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Low_volts_should_be_less_than_high_volts");
                String msg = MyStrings.String_Low_volts_should_be_less_than_high_volts;
                MessageBox.Show(msg);
                return false;
            }

            if (HookloadSettings.HLLowValue >= HookloadSettings.HLHighValue)
            {
                //MessageBox.Show("Low value should be less than high value!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Low_value_should_be_less_than_high_value");
                String msg = MyStrings.String_Low_value_should_be_less_than_high_value;
                MessageBox.Show(msg);
                return false;
            }

            if (HookloadSettings.HLLowValue > HookloadSettings.HLThreshold || HookloadSettings.HLThreshold > HookloadSettings.HLHighValue)
            {
                //MessageBox.Show("Threshold value should be between low and high values!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Threshold_value_should_be_between_low_and_high_values");
                String msg = MyStrings.String_Threshold_value_should_be_between_low_and_high_values;
                MessageBox.Show(msg);
                return false;
            }

            return true;
        }

        private void buttonSetLowVolts_Click(object sender, EventArgs e)
        {
            HookloadSettings.HLLowVolts = CurVolts;
            textBoxLowVolts.Text = HookloadSettings.HLLowVolts.ToString("F2");
        }

        private void buttonSetHighVolts_Click(object sender, EventArgs e)
        {
            HookloadSettings.HLHighVolts = CurVolts;
            textBoxHighVolts.Text = HookloadSettings.HLHighVolts.ToString("F2");
        }
    }
}
