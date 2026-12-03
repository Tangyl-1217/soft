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
///     1       11/26/2012  SW          Use struct BWStandpipeSettings

namespace BWNSLWDSurface
{
    public partial class BWRealtimeSetupStandPipeDlg : Form
    {
        //public BWRealtimeDlg RealtimeDlg;
        public BWRealtime Realtime;
        public double CurVolts
        {
            get { return double.Parse(textBoxCurrentVolts.Text); }
            set { textBoxCurrentVolts.Text = value.ToString("F2"); }
        }

        public BWStandpipeSettings StandpipeSettings;
        //public double LowVolts;
        //public double HighVolts;
        //public double LowValue;
        //public double HighValue;
        ////public double Threshold;

        public BWRealtimeSetupStandPipeDlg()
        {
            InitializeComponent();
        }

        private void BWRealtimeSetupStandPipeDlg_Load(object sender, EventArgs e)
        {
            //textBoxCurrentVolts.Text = CurVolts.ToString("F2");
            textBoxLowVolts.Text = StandpipeSettings.SPLowVolts.ToString("F2");
            textBoxHighVolts.Text = StandpipeSettings.SPHighVolts.ToString("F2");
            textBoxLowValue.Text = StandpipeSettings.SPLowValue.ToString("F2");
            textBoxHighValue.Text = StandpipeSettings.SPHighValue.ToString("F2");
            //textBoxThreshold.Text = Threshold.ToString("F2");
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (save() == false) return;
            if (Realtime != null)
            {
                Realtime.MudPressureObj.StandpipeSettings = StandpipeSettings;
                //Realtime.Project.RealtimeSettings.StandpipeSettings = StandpipeSettings;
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
                BWUtility.ValidateFloatingNumberTextControl("High value", textBoxHighValue.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false) return false;

            StandpipeSettings.SPLowVolts = double.Parse(textBoxLowVolts.Text);
            StandpipeSettings.SPHighVolts = double.Parse(textBoxHighVolts.Text);
            StandpipeSettings.SPLowValue = double.Parse(textBoxLowValue.Text);
            StandpipeSettings.SPHighValue = double.Parse(textBoxHighValue.Text);
            //Threshold = double.Parse(textBoxThreshold.Text);

            if (StandpipeSettings.SPLowVolts >= StandpipeSettings.SPHighVolts)
            {
                //MessageBox.Show("Low volts should be less than high volts!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Low_volts_should_be_less_than_high_volts");
                String msg = MyStrings.String_Low_volts_should_be_less_than_high_volts;
                MessageBox.Show(msg);
                return false;
            }

            if (StandpipeSettings.SPLowValue >= StandpipeSettings.SPHighValue)
            {
                //MessageBox.Show("Low value should be less than high value!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Low_value_should_be_less_than_high_value");
                String msg = MyStrings.String_Low_value_should_be_less_than_high_value;
                MessageBox.Show(msg);
                return false;
            }

            //if (LowValue > Threshold || Threshold > HighValue)
            //{
            //    MessageBox.Show("Threshold value should be between low and high values!");
            //    return false;
            //}

            return true;
        }

        private void buttonSetLowVolts_Click(object sender, EventArgs e)
        {
            StandpipeSettings.SPLowVolts = CurVolts;
            textBoxLowVolts.Text = StandpipeSettings.SPLowVolts.ToString("F2");
        }

        private void buttonSetHighVolts_Click(object sender, EventArgs e)
        {
            StandpipeSettings.SPHighVolts = CurVolts;
            textBoxHighVolts.Text = StandpipeSettings.SPHighVolts.ToString("F2");
        }
    }
}
