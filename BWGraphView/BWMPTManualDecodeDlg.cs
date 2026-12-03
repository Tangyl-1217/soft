using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSXYPlot;
using BWNSDataset;
using BWNSUtility;
using BWNSDecodeSettings;

namespace BWNSMPTDecode
{
    public enum BWEnumManualDecodeOption
    {
        MoveTimeSlots,
        AdjustMinPulseHeight,
        ManualSet,
    }

    public partial class BWMPTManualDecodeDlg : Form
    {
        private BWXYPlotMudPulse xyPlot;
        private List<BWDataset> datasetList;
        // original decodePlot's plotSettings, carries curve display property, YAxis viewMin and viewMax
        // do not make any change to it
        public BWXYPlotSetting XYPlotSettings;

        private BWMPTDecode mptDecode;

        private BWEnumDecodeDataType dataType;
        private BWUftData uftData;
        private List<BWDecodeResult> decodeResultList;
        private double currentPosition;
        private int currentDecodeResultIndex;
        private BWDecodeResult currentDecodeResult;

        private BWEnumManualDecodeOption decodeOption;
        private double timeSlot;
        private double shift;
        private double minPulseHeight;

        public BWMPTManualDecodeDlg(List<BWDataset> datasetListIn, BWMPTDecode mptDecodeIn)
        {
            InitializeComponent();

            datasetList = datasetListIn;

            if (mptDecodeIn != null)
            {
                mptDecode = mptDecodeIn;
                dataType = mptDecode.CurrentDataType;
                uftData = mptDecode.CurrentUftData;
                decodeResultList = mptDecode.DecodeResultList;
                currentPosition = mptDecode.CurrentPosition;
                timeSlot = mptDecode.TimeSlot;
                shift = timeSlot / 10;
                minPulseHeight = mptDecode.DecodeSettings.MinPulseHeight;
            }

            Control parentControl = this.splitContainer1.Panel1;
            Graphics g = null;
            Rectangle rect = parentControl.ClientRectangle;
            xyPlot = new BWXYPlotMudPulse(g, parentControl, rect);
            xyPlot.DatasetList = datasetList;
        }

        private void BWMPTManualDecodeDlg_Load(object sender, EventArgs e)
        {
            currentDecodeResultIndex = findDecodeResultIndex(currentPosition);
            if (currentDecodeResultIndex >= 0) currentDecodeResult = decodeResultList[currentDecodeResultIndex];

            // initial plot
            BWXYPlotSetting plotSettings = xyPlot.XYPlotSettings;
            plotSettings.XAxis.ViewMin = currentDecodeResult.StartTime - 10;
            plotSettings.XAxis.ViewMax = currentDecodeResult.EndTime + 10;
            plotSettings.YAxis.ViewMin = XYPlotSettings.YAxis.ViewMin;
            plotSettings.YAxis.ViewMax = XYPlotSettings.YAxis.ViewMax;
            plotSettings.ShowMinorGrid = false;

            xyPlot.SetDecodeData(mptDecode.DataEncoded, mptDecode.CurrentPosition, mptDecode.DataRateSignals, mptDecode.TimeSyncSignals,
                mptDecode.DataRateSignalWindowSize, mptDecode.TimeSlot, mptDecode.DecodeResultList);

            BWDisplayProperty dp = XYPlotSettings.GetDisplaySetting("Correlated Data Orig");
            //dp.Display = true;
            //dp.TempAxisOverWrite = true;
            //dp.TempAxisIsLog = false;
            //dp.TempAxisViewMin = 0;
            //dp.TempAxisViewMax = 100;
            //dp.TempAxisReversedScale = false;
            plotSettings.DisplayPropertyList.Add(dp);
            dp = XYPlotSettings.GetDisplaySetting("Raw Data");
            plotSettings.DisplayPropertyList.Add(dp);

            this.groupBox1.Text = currentDecodeResult.Name;
            refreshDecodeResult();

            buttonLeftShift.Enabled = true;
            buttonRightShift.Enabled = true;
            numericUpDownPulseHeight.Enabled = false;

            numericUpDownPulseHeight.Value = (decimal)minPulseHeight;
        }

        private void Panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (xyPlot == null) return;

            xyPlot.Graphics = e.Graphics;

            xyPlot.DrawManualDecoding(mptDecode.CurrentPosition, currentDecodeResult.EndTime - currentDecodeResult.StartTime, (int)dataType, currentDecodeResult);
        }

        private void radioButtonMoveTimeSlots_CheckedChanged(object sender, EventArgs e)
        {
            buttonLeftShift.Enabled = true;
            buttonRightShift.Enabled = true;
            numericUpDownPulseHeight.Enabled = false;

            decodeOption = BWEnumManualDecodeOption.MoveTimeSlots;
        }

        private void radioButtonAdjustMinPulseHeight_CheckedChanged(object sender, EventArgs e)
        {
            buttonLeftShift.Enabled = false;
            buttonRightShift.Enabled = false;
            numericUpDownPulseHeight.Enabled = true;

            decodeOption = BWEnumManualDecodeOption.AdjustMinPulseHeight;
        }

        private void radioButtonManuallySet_CheckedChanged(object sender, EventArgs e)
        {
            buttonLeftShift.Enabled = false;
            buttonRightShift.Enabled = false;
            numericUpDownPulseHeight.Enabled = false;

            decodeOption = BWEnumManualDecodeOption.ManualSet;
        }

        private void buttonLeftShift_Click(object sender, EventArgs e)
        {
            if (currentPosition > mptDecode.CurrentPosition - timeSlot) currentPosition -= shift;
            decode();
        }

        private void buttonRightShift_Click(object sender, EventArgs e)
        {
            if (currentPosition < mptDecode.CurrentPosition + timeSlot) currentPosition += shift;
            decode();
        }

        private void numericUpDownPulseHeight_ValueChanged(object sender, EventArgs e)
        {
            minPulseHeight = (double)(numericUpDownPulseHeight.Value);
            decode();
        }

        private bool decode()
        {
            bool success = false;
            if (mptDecode.CurrentDataType == BWEnumDecodeDataType.DataRate)
            {
                success = mptDecode.DetectDataRateSignals(mptDecode.DataEncoded);
            }
            else if (mptDecode.CurrentDataType == BWEnumDecodeDataType.TimeSync)
            {
                success = mptDecode.DetectTimeSyncSiganals(mptDecode.DataEncoded);
            }
            else if (mptDecode.CurrentDataType == BWEnumDecodeDataType.Fid)
            {
                success = BWMPTDecode.DetectFid(mptDecode.DataEncoded, ref currentPosition, timeSlot, minPulseHeight, ref currentDecodeResult);
            }
            else
            {
                Parity parity = Parity.None;
                if (String.Compare(currentDecodeResult.Parity, "Even", true) == 0) parity = Parity.Even;
                else if (String.Compare(currentDecodeResult.Parity, "Odd", true) == 0) parity = Parity.Odd;

                success = BWMPTDecode.DetectDataOnFixedTimeWindow(mptDecode.DataEncoded, mptDecode.CurrentUftData, parity, currentPosition, timeSlot, minPulseHeight, ref currentDecodeResult);
            }

            refreshDecodeResult();

            return success;
        }

        private int findDecodeResultIndex(double position)
        {
            if (decodeResultList == null || decodeResultList.Count == 0) return -1;

            for (int i = 0; i < decodeResultList.Count; i++)
            {
                if (Math.Abs(mptDecode.CurrentPosition - decodeResultList[i].StartTime) < timeSlot)
                {
                    return i;
                }
            }

            return -1;
        }

        private void refreshDecodeResult()
        {
            if (decodeResultList == null || decodeResultList.Count == 0) return;

            String str = currentDecodeResult.Value.ToString("G3");
            this.textBoxValue.Text = currentDecodeResult.Value.ToString("G3");
            this.textBoxQuality.Text = currentDecodeResult.Quality ? "Good" : "Bad";
            this.textBoxMinN.Text = currentDecodeResult.M + "/" + currentDecodeResult.N;
            str = String.Empty;
            if (currentDecodeResult.PulseLocations != null)
            {
                for (int j = 0; j < currentDecodeResult.PulseLocations.Length; j++)
                {
                    if (j == 0 && currentDecodeResult.IsFid == true) str += currentDecodeResult.PulseLocations[j];
                    else str += currentDecodeResult.PulseLocations[j] + 1;

                    if (j < currentDecodeResult.PulseLocations.Length - 1) str += ", ";
                }
                this.textBoxPulseLocations.Text = str;
            }
            this.textBoxRawValue.Text = currentDecodeResult.RawValue.ToString();
            str = String.Empty;
            if (currentDecodeResult.PulseOffsets != null)
            {
                for (int j = 0; j < currentDecodeResult.PulseOffsets.Length; j++)
                {
                    str += currentDecodeResult.PulseOffsets[j].ToString("F2");
                    if (j < currentDecodeResult.PulseOffsets.Length - 1) str += ", ";
                }
                this.textBoxPulseOffsets.Text = str;
            }

            // refresh plot
            this.splitContainer1.Panel1.Invalidate();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (currentDecodeResultIndex >= 0 && currentDecodeResultIndex < decodeResultList.Count)
            //if (dataType == BWEnumDecodeDataType.Fid || dataType == BWEnumDecodeDataType.Data)
            {
                decodeResultList.RemoveAt(currentDecodeResultIndex);
                decodeResultList.Insert(currentDecodeResultIndex, currentDecodeResult);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
