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
///     1       11/26/2012  SW          Use struct BWInitialDepthSettings
///

namespace BWNSLWDSurface
{
    public partial class BWRealtimeSetupInitialDlg : Form
    {
        public BWInitialDepthSettings InitialDepthSettings;
        //public double InitMD;
        //public double InitBitMD;
        //public int InitCounts;
        //public double InitBlockHeight;

        public double[] BlockHeightTable;

        public BWRealtimeSetupInitialDlg()
        {
            InitializeComponent();
        }

        private void BWRealtimeSetupInitialDlg_Load(object sender, EventArgs e)
        {
            textBoxMD.Text = InitialDepthSettings.InitMD.ToString("F2");
            textBoxBitMD.Text = InitialDepthSettings.InitBitMD.ToString("F2");
            textBoxBlockHeight.Text = InitialDepthSettings.InitBlockPos.ToString("F2");
            textBoxCounts.Text = InitialDepthSettings.InitCount.ToString();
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

        private void textBoxBlockHeight_TextChanged(object sender, System.EventArgs e)
        {
            if (BWUtility.ValidateFloatingNumberTextControl("Initial Block height", textBoxBlockHeight.Text, 
                BWTextFormat.NonNegativeFloatingNumber, 0, 10000) == false)
            {
                return;
            }

            InitialDepthSettings.InitBlockPos = double.Parse(textBoxBlockHeight.Text);
            InitialDepthSettings.InitCount = blockHeightToCount(InitialDepthSettings.InitBlockPos);
            textBoxCounts.Text = InitialDepthSettings.InitCount.ToString();
        }

        private bool save()
        {
            if (validateInput() == false) return false;

            InitialDepthSettings.InitMD = double.Parse(textBoxMD.Text);
            InitialDepthSettings.InitBitMD = double.Parse(textBoxBitMD.Text);
            InitialDepthSettings.InitCount = int.Parse(textBoxCounts.Text);
            InitialDepthSettings.InitBlockPos = double.Parse(textBoxBlockHeight.Text);

            if (InitialDepthSettings.InitBitMD > InitialDepthSettings.InitMD)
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
            if (BWUtility.ValidateFloatingNumberTextControl("Initial MD", textBoxMD.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Initila Bit MD", textBoxBitMD.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Initial Counts", textBoxCounts.Text, BWTextFormat.Integer, -1000000, 1000000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Initial Block height", textBoxBlockHeight.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 10000) == false) return false;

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
