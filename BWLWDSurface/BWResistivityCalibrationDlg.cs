using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSGraphView;
using BWNSUtility;
using BWNSRtTables;

namespace BWNSLWDSurface
{
    public partial class BWResistivityCalibrationDlg : Form
    {
        public String AprToolID;

        public double[] ResCalib;   // 16 doubles

        private double actualRes;
        private double[] measuredAPs;
        private double[] chartAPs;      // APs from chart, updated if actualRes or toolType changes

        // compensated
        private double[] airHang;

        //// a list of 9 doubles: 8 measured compensated + actualRes
        //private List<double[]> calibDataList;

        public BWResistivityCalibrationDlg(double[] airHang8)
        {
            InitializeComponent();

            airHang = airHang8;
            if (airHang == null) airHang = new double[8];

            actualRes = 0.2;
            measuredAPs = new double[8];
            chartAPs = new double[8];

            //calibDataList = new List<double[]>();
            ResCalib = new double[16];
            for (int i = 0; i < 16; i++) ResCalib[i] = (i < 8) ? 1 : 0;
        }

        private void BWResistivityCalibrationDlg_Load(object sender, EventArgs e)
        {
            comboBoxToolSize.SelectedIndex = (int)BWRtTables.ToolSize;
            actualRes = 0.2;
            textBoxActualRes.Text = actualRes.ToString();

            textBoxAirHang0.Text = airHang[0].ToString("F4");
            textBoxAirHang1.Text = airHang[1].ToString("F4");
            textBoxAirHang2.Text = airHang[2].ToString("F4");
            textBoxAirHang3.Text = airHang[3].ToString("F4");
            textBoxAirHang4.Text = airHang[4].ToString("F4");
            textBoxAirHang5.Text = airHang[5].ToString("F4");
            textBoxAirHang6.Text = airHang[6].ToString("F4");
            textBoxAirHang7.Text = airHang[7].ToString("F4");
        }

        private void buttonPaste_Click(object sender, EventArgs e)
        {
            double[] data = getClipBoardContents();
            if (data == null || data.Length < 8) return;

            //// current focus
            //if (textBoxAirHang0.Focused == true)
            //{
            //    textBoxAirHang0.Text = data[0].ToString("F4");
            //    textBoxAirHang1.Text = data[1].ToString("F4");
            //    textBoxAirHang2.Text = data[2].ToString("F4");
            //    textBoxAirHang3.Text = data[3].ToString("F4");
            //    textBoxAirHang4.Text = data[4].ToString("F4");
            //    textBoxAirHang5.Text = data[5].ToString("F4");
            //    textBoxAirHang6.Text = data[6].ToString("F4");
            //    textBoxAirHang7.Text = data[7].ToString("F4");
            //}
            //else if (textBoxH12P.Focused == true)
            {
                textBoxH12P.Text = data[0].ToString("F4");
                textBoxH34P.Text = data[1].ToString("F4");
                textBoxH12A.Text = data[2].ToString("F4");    
                textBoxH34A.Text = data[3].ToString("F4");
                textBoxL12P.Text = data[4].ToString("F4");
                textBoxL12A.Text = data[6].ToString("F4");
                textBoxL34P.Text = data[5].ToString("F4");
                textBoxL34A.Text = data[7].ToString("F4");
            }
        }
        private double[] getClipBoardContents()
        {
            char[] rowSplitter = { '\r', '\n' };
            char[] columnSplitter = { '\t' };

            int numOfRowsCB = 0;
            int numOfColsCB = 0;
            double[] dataCB = null;

            //get the text from clipboard
            IDataObject dataInClipboard = Clipboard.GetDataObject();
            string stringInClipboard = (string)dataInClipboard.GetData(DataFormats.Text);
            if (stringInClipboard == null) return null;

            //split it into lines
            string[] rowsInClipboard = stringInClipboard.Split(rowSplitter, StringSplitOptions.RemoveEmptyEntries);
            numOfRowsCB = (rowsInClipboard == null) ? 0 : rowsInClipboard.Length;
            if (numOfRowsCB >= 1)
            {
                String[] cellsInRow = rowsInClipboard[0].Split(columnSplitter, StringSplitOptions.RemoveEmptyEntries);
                numOfColsCB = (cellsInRow == null) ? 0 : cellsInRow.Length;
            }

            if (numOfRowsCB >= 1 && numOfColsCB >= 1)
            {
                dataCB = new double[numOfRowsCB * numOfColsCB];
                for (int i = 0; i < numOfRowsCB; i++)
                {
                    String[] cellsInRow = rowsInClipboard[i].Split(columnSplitter, StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < numOfColsCB; j++)
                    {
                        if (cellsInRow != null && j < cellsInRow.Length)
                        {
                            double value = BWNSDataset.BWDataset.NO_READING;
                            if (double.TryParse(cellsInRow[j], out value) == true)
                            {
                                dataCB[i * numOfColsCB + j] = value;
                            }
                            else dataCB[i * numOfColsCB + j] = BWNSDataset.BWDataset.NO_READING;
                        }
                        else dataCB[i * numOfColsCB + j] = BWNSDataset.BWDataset.NO_READING;
                    }
                }
            }

            return dataCB;
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;
            if (textBoxH12P.Text == "") measuredAPs[0] = 0;
            else
            measuredAPs[0] = double.Parse(textBoxH12P.Text);
            if (textBoxH12A.Text == "") measuredAPs[1] = 0;
            else
            measuredAPs[1] = double.Parse(textBoxH12A.Text);
            if (textBoxH34P.Text == "") measuredAPs[2] = 0;
            else
            measuredAPs[2] = double.Parse(textBoxH34P.Text);
            if (textBoxH34A.Text == "") measuredAPs[3] = 0;
            else
            measuredAPs[3] = double.Parse(textBoxH34A.Text);
            if (textBoxL12P.Text == "") measuredAPs[4] = 0;
            else
            measuredAPs[4] = double.Parse(textBoxL12P.Text);
            if (textBoxL12A.Text == "") measuredAPs[5] = 0;
            else
            measuredAPs[5] = double.Parse(textBoxL12A.Text);
            if (textBoxL34P.Text == "") measuredAPs[6] = 0;
            else
            measuredAPs[6] = double.Parse(textBoxL34P.Text);
            if (textBoxL34A.Text == "") measuredAPs[7] = 0;
            else
            measuredAPs[7] = double.Parse(textBoxL34A.Text);

            if (airHang == null) airHang = new double[8];
            airHang[0] = double.Parse(textBoxAirHang0.Text);
            airHang[1] = double.Parse(textBoxAirHang1.Text);
            airHang[2] = double.Parse(textBoxAirHang2.Text);
            airHang[3] = double.Parse(textBoxAirHang3.Text);
            airHang[4] = double.Parse(textBoxAirHang4.Text);
            airHang[5] = double.Parse(textBoxAirHang5.Text);
            airHang[6] = double.Parse(textBoxAirHang6.Text);
            airHang[7] = double.Parse(textBoxAirHang7.Text);

            for (int i = 0; i < 8; i++)
            {
                if (measuredAPs[i] > airHang[i]) ResCalib[i] = chartAPs[i] / (measuredAPs[i] - airHang[i]);
                else ResCalib[i] = BWNSDataset.BWDataset.NO_READING;
            }

            // measured
            textBoxH12P_CT.Text = chartAPs[0].ToString("F4");
            textBoxH12A_CT.Text = chartAPs[1].ToString("F4");
            textBoxH34P_CT.Text = chartAPs[2].ToString("F4");
            textBoxH34A_CT.Text = chartAPs[3].ToString("F4");
            textBoxL12P_CT.Text = chartAPs[4].ToString("F4");
            textBoxL12A_CT.Text = chartAPs[5].ToString("F4");
            textBoxL34P_CT.Text = chartAPs[6].ToString("F4");
            textBoxL34A_CT.Text = chartAPs[7].ToString("F4");

            // calibration
            if (textBoxH12P.Text == "") textBoxH12P_Ratio.Text = "";
            else
                textBoxH12P_Ratio.Text = String.Format("{0}", ResCalib[0].ToString("F4"));
            if (textBoxH12A.Text == "") textBoxH12A_Ratio.Text = "";
            else
                textBoxH12A_Ratio.Text = String.Format("{0}", ResCalib[1].ToString("F4"));
            if (textBoxH34P.Text == "") textBoxH34P_Ratio.Text = "";
            else
                textBoxH34P_Ratio.Text = String.Format("{0}", ResCalib[2].ToString("F4"));
            if (textBoxH34A.Text == "") textBoxH34A_Ratio.Text = "";
            else
                textBoxH34A_Ratio.Text = String.Format("{0}", ResCalib[3].ToString("F4"));
            if (textBoxL12P.Text == "") textBoxL12P_Ratio.Text = "";
            else
                textBoxL12P_Ratio.Text = String.Format("{0}", ResCalib[4].ToString("F4"));
            if (textBoxL12A.Text == "") textBoxL12A_Ratio.Text = "";
            else
                textBoxL12A_Ratio.Text = String.Format("{0}", ResCalib[5].ToString("F4"));
            if (textBoxL34P.Text == "") textBoxL34P_Ratio.Text = "";
            else
                textBoxL34P_Ratio.Text = String.Format("{0}", ResCalib[6].ToString("F4"));
            if (textBoxL34A.Text == "") textBoxL34A_Ratio.Text = "";
            else
                textBoxL34A_Ratio.Text = String.Format("{0}", ResCalib[7].ToString("F4"));
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool validateInput()
        {
            // actual Res
            if (BWUtility.ValidateFloatingNumberTextControl("Actual Res", textBoxActualRes.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false) return false;
            
            // measured APs
            if (ValidateFloatingNumberTextControl("Measured APs - H12P", textBoxH12P.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - H12A", textBoxH12A.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - H34P", textBoxH34P.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - H34A", textBoxH34A.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - L12P", textBoxL12P.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - L12A", textBoxL12A.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - L34P", textBoxL34P.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                ValidateFloatingNumberTextControl("Measured APs - L34A", textBoxL34A.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false) return false;

            // air hang
            if (BWUtility.ValidateFloatingNumberTextControl("AirHang - H12P", textBoxAirHang0.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - H12A", textBoxAirHang1.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - H34P", textBoxAirHang2.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - H34A", textBoxAirHang3.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - L12P", textBoxAirHang4.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - L12A", textBoxAirHang5.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - L34P", textBoxAirHang6.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("AirHang - L34A", textBoxAirHang7.Text, BWTextFormat.FloatingNumber, -1000, 1000) == false) return false;

            return true;
        }
        private static bool ValidateFloatingNumberTextControl(String label, String text, BWTextFormat type,
           double min, double max)
        {
            if (text == String.Empty)
            {
                //MessageBox.Show(label + ": please enter a floating number!");
                //return false;
                text = "0";
            }

            try
            {
                double dValue = -1;
                if (double.TryParse(text, out dValue) == false)
                {
                    MessageBox.Show(label + ": incorrect format!");
                    return false;
                }

                if (type == BWTextFormat.PositiveFloatingNumber && dValue <= 0)
                {
                    MessageBox.Show(label + ": please enter a positive floating number!");
                    return false;
                }
                if (type == BWTextFormat.NonNegativeFloatingNumber && dValue < 0)
                {
                    MessageBox.Show(label + ": please enter a non-negative floating number!");
                    return false;
                }
                if (dValue < min || dValue > max)
                {
                    MessageBox.Show(label + ": please enter a floating number between " + min + " and " + max + "!");
                    return false;
                }
            }
            catch (ArgumentException ae)
            {
                MessageBox.Show(label + ": " + ae.Message);
                return false;
            }

            return true;
        }
        private void comboBoxToolType_SelectedIndexChanged(object sender, EventArgs e)
        {
            refreshChartAPs();
        }
        private void textBoxActualRes_TextChanged(object sender, EventArgs e)
        {
            refreshChartAPs();
        }
        private void refreshChartAPs()
        {
            if (double.TryParse(textBoxActualRes.Text, out actualRes) == false) return;
            BWRtTables.ToolSize = (BWEnumResToolSize)comboBoxToolSize.SelectedIndex;

            for (int i = 0; i < 8; i++)
            {
                chartAPs[i] = BWRtTables.GetPAValue(actualRes, (BWEnumResCurves)i);
            }

            textBoxH12P_CT.Text = chartAPs[0].ToString("F4");
            textBoxH12A_CT.Text = chartAPs[1].ToString("F4");
            textBoxH34P_CT.Text = chartAPs[2].ToString("F4");
            textBoxH34A_CT.Text = chartAPs[3].ToString("F4");
            textBoxL12P_CT.Text = chartAPs[4].ToString("F4");
            textBoxL12A_CT.Text = chartAPs[5].ToString("F4");
            textBoxL34P_CT.Text = chartAPs[6].ToString("F4");
            textBoxL34A_CT.Text = chartAPs[7].ToString("F4");
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 8; i++) sb.AppendFormat("{0}\t", ResCalib[i].ToString("F4"));

            DataObject dataObj = new DataObject();
            dataObj.SetData((object)sb.ToString());

            // Place the data in the Clipboard    
            Clipboard.SetDataObject(dataObj);
        }
    }
}
