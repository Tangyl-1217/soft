using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSUtility;
using BWNSDataset;
using BWNSProject;

///
///     Number  Date        Developer   Update
///     1       10/25/2012  SW          Add an On Bottom to set bit md to md
///     2       11/26/2012  SW          Use struct BWCurrentDepthSettings
///

namespace BWNSLWDSurface
{
    public partial class BWRealtimeSetupDepthDlg : Form
    {
        //public BWRealtimeDlg RealtimeDlg;
        public BWRealtime Realtime;

        public BWCurrentDepthSettings CurrentDepthSettings;
        //public double CurrentMD;
        //public double CurrentBitMD;
        //public int CurrentCounts;
        //public double CurrentBlockHeight;

        public double[] BlockHeightTable;

        public BWRealtimeSetupDepthDlg()
        {
            InitializeComponent();
        }

        private void BWRealtimeSetupDepthDlg_Load(object sender, EventArgs e)
        {
            textBoxMD.Text = CurrentDepthSettings.CurrentMD.ToString("F2");
            textBoxBitMD.Text = CurrentDepthSettings.CurrentBitMD.ToString("F2");
            textBoxBlockHeight.Text = CurrentDepthSettings.CurrentBlockPos.ToString("F2");
            textBoxCounts.Text = CurrentDepthSettings.CurrentCountMe.ToString();
        }

        private void buttonOnBottom_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBoxMD.Text, out CurrentDepthSettings.CurrentMD) == false) return;
            CurrentDepthSettings.CurrentBitMD = CurrentDepthSettings.CurrentMD;
            textBoxBitMD.Text = CurrentDepthSettings.CurrentBitMD.ToString("F2");
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (save() == false) return;
            if (Realtime != null)
            {
                Realtime.TimeDepthObj.CurrentDepthSettings = CurrentDepthSettings;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void textBoxBlockHeight_TextChanged(object sender, System.EventArgs e)
        {
            if (BWUtility.ValidateFloatingNumberTextControl("Current Block height", textBoxBlockHeight.Text, 
                BWTextFormat.FloatingNumber, -1000, 1000) == false)
            {
                return;
            }

            CurrentDepthSettings.CurrentBlockPos = double.Parse(textBoxBlockHeight.Text);
            CurrentDepthSettings.CurrentCountMe = blockHeightToCount(CurrentDepthSettings.CurrentBlockPos);
            textBoxCounts.Text = CurrentDepthSettings.CurrentCountMe.ToString();
        }

        private bool save()
        {
            if (validateInput() == false) return false;

            CurrentDepthSettings.CurrentMD = double.Parse(textBoxMD.Text);
            CurrentDepthSettings.CurrentBitMD = double.Parse(textBoxBitMD.Text);
            CurrentDepthSettings.CurrentCountMe = int.Parse(textBoxCounts.Text);
            CurrentDepthSettings.CurrentBlockPos = double.Parse(textBoxBlockHeight.Text);

            if (CurrentDepthSettings.CurrentBitMD > CurrentDepthSettings.CurrentMD)
            {
                //MessageBox.Show("Bit MD can not be larger than MD!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Bit_MD_can_not_be_larger_than_MD");
                String msg = MyStrings.String_Bit_MD_can_not_be_larger_than_MD;
                MessageBox.Show(msg);
                return false;
            }

            return true;
        }

        private bool validateInput()
        {
            if (BWUtility.ValidateFloatingNumberTextControl("MD", textBoxMD.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Bit MD", textBoxBitMD.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Counts", textBoxCounts.Text, BWTextFormat.Integer, -1000000, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Block height", textBoxBlockHeight.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false) return false;

            return true;
        }

        private int blockHeightToCount(double blockHeight)
        {
            if (BlockHeightTable == null || BlockHeightTable.Length < 4) return 0;

            double count = 0;
            int lastIndex = -1;
            BWDatasetUtility.BinarySearch(BlockHeightTable, 2, BlockHeightTable.Length / 2, 0, 1, blockHeight, false, out count, ref lastIndex);

            return (int)count;
        }
    }
}
