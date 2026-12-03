using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSDataset;
using BWNSDB;
using BWNSUtility;

namespace BWNSLWDSurface
{
    public partial class BWLogConfigDlg : Form
    {
        BWGraphViewLog gvLog;
        BWLogConfig logConfig;

        public BWGraphViewLog GvLog
        {
            get { return gvLog; }
            set { gvLog = value; }
        }
        public BWLogConfig LogConfig
        {
            get { return logConfig; }
            set { logConfig = value; }
        }

        //private enum BWEnumPlotType
        //{
        //    Res = 0,
        //    Gam = 1
        //}

        public BWLogConfigDlg()
        {
            InitializeComponent();         
        }

        private void BWLogConfigDlg_Load(object sender, EventArgs e)
        {
            // Line
            String[] lineStyleList = BWLineStyle.GetLineStyleList();
            comboBoxResLine1.Items.AddRange(lineStyleList);
            comboBoxResLine2.Items.AddRange(lineStyleList);
            comboBoxResLine3.Items.AddRange(lineStyleList);
            comboBoxResLine4.Items.AddRange(lineStyleList);

            comboBoxGaLine1.Items.AddRange(lineStyleList);
            comboBoxGaLine2.Items.AddRange(lineStyleList);

            // Point
            String[] symbolList = addEmptyEntry(BWSymbol.GetSymbolList());

            comboBoxResPoint1.Items.AddRange(symbolList);
            comboBoxResPoint2.Items.AddRange(symbolList);
            comboBoxResPoint3.Items.AddRange(symbolList);
            comboBoxResPoint4.Items.AddRange(symbolList);

            comboBoxGaPoint1.Items.AddRange(symbolList);
            comboBoxGaPoint2.Items.AddRange(symbolList);

            // Min
            textBoxResMin1.Text = "0.2";
            textBoxResMin2.Text = "0.2";
            textBoxResMin3.Text = "0.2";
            textBoxResMin4.Text = "0.2";
            textBoxGaMin1.Text = "0";
            textBoxGaMin2.Text = "0";

            textBoxResMax1.Text = "200";
            textBoxResMax2.Text = "200";
            textBoxResMax3.Text = "200";
            textBoxResMax4.Text = "200";
            textBoxGaMax1.Text = "200";
            textBoxGaMax2.Text = "200";

            // unit
            String[] unitList = new String[1];
            unitList[0] = "Ohmm";
            comboBoxResUnit1.Items.AddRange(unitList);
            comboBoxResUnit2.Items.AddRange(unitList);
            comboBoxResUnit3.Items.AddRange(unitList);
            comboBoxResUnit4.Items.AddRange(unitList);
            unitList[0] = "CPS";
            comboBoxGaUnit1.Items.AddRange(unitList);
            comboBoxGaUnit2.Items.AddRange(unitList);
            
            // color, do nothing

            // width, do nothing

            fillCurveDropDownList();
            loadSettings();
        }

        private void buttonResColor1_Click(object sender, EventArgs e)
        {
            OnChangeColor(sender);
        }
        private void buttonResColor2_Click(object sender, EventArgs e)
        {
            OnChangeColor(sender);
        }
        private void buttonResColor3_Click(object sender, EventArgs e)
        {
            OnChangeColor(sender);
        }
        private void buttonResColor4_Click(object sender, EventArgs e)
        {
            OnChangeColor(sender);
        }
        private void buttonGaColor1_Click(object sender, EventArgs e)
        {
            OnChangeColor(sender);
        }
        private void buttonGaColor2_Click(object sender, EventArgs e)
        {
            OnChangeColor(sender);
        }
        private void OnChangeColor(object sender)
        {
            Button b = (Button)sender;
            if (b == null) return;

            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                b.BackColor = dlg.Color;
            }
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;
            saveSettings();

            gvLog.RefreshPlots();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool validateInput()
        {
            return true;
        }

        // moved to main form
        private bool loadLas(String fileName)
        {
            if (gvLog == null) return false;

            BWLas las = new BWLas(fileName);
            if (las.LoadFile() == false)
            {
                MessageBox.Show("Fail to load LAS file!");
                return false;
            }

            List<BWDataset> datasetList = new List<BWDataset>();
            BWDBConversion.CurveDataListToDatasetList(las.CurveDataList, las.CurveInfoList, datasetList);

            // set data type by dataset name
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) continue;

                if (dataset.Name.StartsWith("H12P", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("H12A", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("H34P", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("H34A", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("L12P", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("L12A", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("L34P", StringComparison.OrdinalIgnoreCase) == true ||
                    dataset.Name.StartsWith("L34A", StringComparison.OrdinalIgnoreCase) == true) dataset.DataType = BWDataType.typeDataResistivity;
                else if (String.Compare(dataset.Name, "GA", true) == 0) dataset.DataType = BWDataType.typeDataGamma;
                else dataset.DataType = BWDataType.typeDataMwd;
            }

            gvLog.DatasetList = datasetList;

            return true;
        }

        // fills up res and ga curve dropdown list
        private void fillCurveDropDownList()
        {
            if (gvLog == null || gvLog.DatasetList == null) return;

            List<String> resCurveNameList = new List<string>();
            List<String> gaCurveNameList = new List<string>();
            resCurveNameList.Add("");
            gaCurveNameList.Add("");

            foreach (BWDataset ds in gvLog.DatasetList)
            {
                if (ds.DataType == BWDataType.typeDataResistivity) resCurveNameList.Add(ds.Name);
                if (ds.DataType == BWDataType.typeDataGamma) gaCurveNameList.Add(ds.Name);
            }

            comboBoxResCurve1.Items.AddRange(resCurveNameList.ToArray());
            comboBoxResCurve2.Items.AddRange(resCurveNameList.ToArray());
            comboBoxResCurve3.Items.AddRange(resCurveNameList.ToArray());
            comboBoxResCurve4.Items.AddRange(resCurveNameList.ToArray());

            comboBoxGaCurve1.Items.AddRange(gaCurveNameList.ToArray());
            comboBoxGaCurve2.Items.AddRange(gaCurveNameList.ToArray());

        }
        // adds an empty entry to string array
        private String[] addEmptyEntry(String[] aList)
        {
            if (aList == null) return null;

            String[] bList = new String[aList.Length + 1];
            bList[0] = "";
            Array.Copy(aList, 0, bList, 1, aList.Length);

            return bList;
        }
        // get dataset by name

        private void loadSettings()
        {
            if (gvLog == null || gvLog.ResPlot == null || gvLog.GamPlot == null) return;

            textBoxWellName.Text = logConfig.WellName;
            textBoxWellLocation.Text = logConfig.WellLocation;

            textBoxStartDepth.Text = logConfig.StartDepth.ToString("F2");
            textBoxEndDepth.Text = logConfig.EndDepth.ToString("F2");

            loadDisplayProperty(0, 1);
            loadDisplayProperty(0, 2);
            loadDisplayProperty(0, 3);
            loadDisplayProperty(0, 4);

            loadDisplayProperty(1, 1);
            loadDisplayProperty(1, 2);
        }
        private void saveSettings()
        {
            if (gvLog == null || gvLog.ResPlot == null || gvLog.GamPlot == null) return;

            logConfig.WellName = textBoxWellName.Text;
            logConfig.WellLocation = textBoxWellLocation.Text;

            logConfig.StartDepth = double.Parse(textBoxStartDepth.Text);
            logConfig.EndDepth = double.Parse(textBoxEndDepth.Text);

            gvLog.ResPlot.XYPlotSettings.YAxis.ViewMin = logConfig.StartDepth;
            gvLog.ResPlot.XYPlotSettings.YAxis.ViewMax = logConfig.EndDepth;
            gvLog.GamPlot.XYPlotSettings.YAxis.ViewMin = logConfig.StartDepth;
            gvLog.GamPlot.XYPlotSettings.YAxis.ViewMax = logConfig.EndDepth;

            saveDisplayProperty(0, 1);
            saveDisplayProperty(0, 2);
            saveDisplayProperty(0, 3);
            saveDisplayProperty(0, 4);

            saveDisplayProperty(1, 1);
            saveDisplayProperty(1, 2);
        }

        private void loadDisplayProperty(int plot, int index)
        {
            BWXYPlotSetting plotSettings = null;
            ComboBox cbCurve = null;
            ComboBox cbStyle = null;
            ComboBox cbPoint = null;
            TextBox tbMin = null;
            TextBox tbMax = null;
            ComboBox cbUnit = null;
            Button btColor = null;
            ComboBox cbWidth = null;
            getControls(plot, index, ref plotSettings, ref cbCurve, ref cbStyle, ref cbPoint, ref tbMin, ref tbMax, ref cbUnit, ref btColor, ref cbWidth);

            BWDisplayProperty dp = getDisplayProperty(plot, index, plotSettings);
            if (dp.Display == true)
            {
                cbCurve.SelectedIndex = cbCurve.Items.IndexOf(dp.Name);
                cbStyle.SelectedIndex = cbStyle.Items.IndexOf(dp.Style);
                if (dp.ShowSymbol == true)
                {
                    cbPoint.SelectedIndex = cbPoint.Items.IndexOf(dp.Symbol);
                }
                tbMin.Text = plotSettings.XAxis.ViewMin.ToString();
                tbMax.Text = plotSettings.XAxis.ViewMax.ToString();
                btColor.BackColor = dp.Color;
                cbWidth.SelectedIndex = cbWidth.Items.IndexOf(((int)(dp.Width)).ToString());
            }

            //int n = 0;
            //String[] curveNames = null;
            //if (plot == 0)
            //{
            //    n = BWLogConfig.NumOfResCurves;
            //    curveNames = logConfig.ResCurveNames;
            //}
            //else
            //{
            //    n = BWLogConfig.NumOfGamCurves;
            //    curveNames = logConfig.GamCurveNames;
            //}

            //for (int i = 0; i < n; i++)
            //{
            //    if (curveNames[i] != "")
            //    {
            //        String name = curveNames[i];
            //        BWDisplayProperty dp = plotSettings.GetDisplaySetting(name);

            //        cbCurve.SelectedValue = dp.Name;
            //        cbStyle.SelectedValue = dp.Style;
            //        if (dp.ShowSymbol == true)
            //        {
            //            cbPoint.SelectedValue = dp.Symbol;
            //        }
            //        tbMin.Text = plotSettings.XAxis.ViewMin.ToString();
            //        tbMax.Text = plotSettings.XAxis.ViewMax.ToString();
            //        btColor.BackColor = dp.Color;
            //        cbWidth.SelectedValue = dp.Width;
            //    }
            //}
        }
        private void saveDisplayProperty(int plot, int index)
        {
            BWXYPlotSetting plotSettings = null;
            ComboBox cbCurve = null;
            ComboBox cbStyle = null;
            ComboBox cbPoint = null;
            TextBox tbMin = null;
            TextBox tbMax = null;
            ComboBox cbUnit = null;
            Button btColor = null;
            ComboBox cbWidth = null;
            getControls(plot, index, ref plotSettings, ref cbCurve, ref cbStyle, ref cbPoint, ref tbMin, ref tbMax, ref cbUnit, ref btColor, ref cbWidth);

            if (cbCurve.Text != "")
            {
                String name = cbCurve.Text;
                BWDisplayProperty dp = new BWDisplayProperty(name);
                dp.Display = true;
                dp.Style = cbStyle.Text;
                if (cbPoint.Text != "")
                {
                    dp.ShowSymbol = true;
                    dp.Symbol = cbPoint.Text;
                }
                plotSettings.XAxis.ViewMin = double.Parse(tbMin.Text);
                plotSettings.XAxis.ViewMax = double.Parse(tbMax.Text);
                dp.Color = btColor.BackColor;
                dp.Width = float.Parse(cbWidth.Text);

                plotSettings.AddDisplayProperty(dp);

                if (plot == 0) logConfig.ResCurveNames[index-1] = name;
                else logConfig.GamCurveNames[index-1] = name;
            }
        }

        private void getControls(int plot, int index,
            ref BWXYPlotSetting plotSettings, ref ComboBox cbCurve, ref ComboBox cbStyle, ref ComboBox cbPoint,
            ref TextBox tbMin, ref TextBox tbMax, ref ComboBox cbUnit, ref Button btColor, ref ComboBox cbWidth)
        {
            if (plot == 0)
            {
                plotSettings = gvLog.ResPlot.XYPlotSettings;
                switch (index)
                {
                    case 1:
                        cbCurve = comboBoxResCurve1;
                        cbStyle = comboBoxResLine1;
                        cbPoint = comboBoxResPoint1;
                        tbMin = textBoxResMin1;
                        tbMax = textBoxResMax1;
                        cbUnit = comboBoxResUnit1;
                        btColor = buttonResColor1;
                        cbWidth = comboBoxResWidth1;
                        break;
                    case 2:
                        cbCurve = comboBoxResCurve2;
                        cbStyle = comboBoxResLine2;
                        cbPoint = comboBoxResPoint2;
                        tbMin = textBoxResMin2;
                        tbMax = textBoxResMax2;
                        cbUnit = comboBoxResUnit2;
                        btColor = buttonResColor2;
                        cbWidth = comboBoxResWidth2;
                        break;
                    case 3:
                        cbCurve = comboBoxResCurve3;
                        cbStyle = comboBoxResLine3;
                        cbPoint = comboBoxResPoint3;
                        tbMin = textBoxResMin3;
                        tbMax = textBoxResMax3;
                        cbUnit = comboBoxResUnit3;
                        btColor = buttonResColor3;
                        cbWidth = comboBoxResWidth3;
                        break;
                    case 4:
                        cbCurve = comboBoxResCurve4;
                        cbStyle = comboBoxResLine4;
                        cbPoint = comboBoxResPoint4;
                        tbMin = textBoxResMin4;
                        tbMax = textBoxResMax4;
                        cbUnit = comboBoxResUnit4;
                        btColor = buttonResColor4;
                        cbWidth = comboBoxResWidth4;
                        break;
                    default:
                        cbCurve = comboBoxResCurve1;
                        cbStyle = comboBoxResLine1;
                        cbPoint = comboBoxResPoint1;
                        tbMin = textBoxResMin1;
                        tbMax = textBoxResMax1;
                        cbUnit = comboBoxResUnit1;
                        btColor = buttonResColor1;
                        cbWidth = comboBoxResWidth1;
                        break;
                }
            }
            else
            {
                plotSettings = gvLog.GamPlot.XYPlotSettings;
                switch (index)
                {
                    case 1:
                        cbCurve = comboBoxGaCurve1;
                        cbStyle = comboBoxGaLine1;
                        cbPoint = comboBoxGaPoint1;
                        tbMin = textBoxGaMin1;
                        tbMax = textBoxGaMax1;
                        cbUnit = comboBoxGaUnit1;
                        btColor = buttonGaColor1;
                        cbWidth = comboBoxGaWidth1;
                        break;
                    case 2:
                        cbCurve = comboBoxGaCurve2;
                        cbStyle = comboBoxGaLine2;
                        cbPoint = comboBoxGaPoint2;
                        tbMin = textBoxGaMin2;
                        tbMax = textBoxGaMax2;
                        cbUnit = comboBoxGaUnit2;
                        btColor = buttonGaColor2;
                        cbWidth = comboBoxGaWidth2;
                        break;
                    default:
                        cbCurve = comboBoxGaCurve1;
                        cbStyle = comboBoxGaLine1;
                        cbPoint = comboBoxGaPoint1;
                        tbMin = textBoxGaMin1;
                        tbMax = textBoxGaMax1;
                        cbUnit = comboBoxGaUnit1;
                        btColor = buttonGaColor1;
                        cbWidth = comboBoxGaWidth1;
                        break;
                }
            }
        }

        private BWDisplayProperty getDisplayProperty(int plot, int index, BWXYPlotSetting plotSettings)
        {
            int count = 1;
            foreach (BWDisplayProperty dp in plotSettings.DisplayPropertyList)
            {
                BWDataset ds = BWDatasetUtility.FindDatasetInList(dp.Name, gvLog.DatasetList);
                if (ds == null) continue;
                if (plot == 0 && ds.DataType == BWDataType.typeDataResistivity ||
                    plot == 1 && ds.DataType == BWDataType.typeDataGamma)
                {
                    if (count == index) return dp;
                    else count++;
                }
            }

            return new BWDisplayProperty();
        }
    }

    public class BWLogConfig
    {
        public double StartDepth;
        public double EndDepth;

        //public double Scale;

        public static int NumOfResCurves = 4;
        public static int NumOfGamCurves = 2;

        public String[] ResCurveNames;
        public String[] GamCurveNames;

        public String WellName;
        public String WellLocation;

        public BWLogConfig()
        {
            StartDepth = 0;
            EndDepth = 100;
            //Scale = 500;

            ResCurveNames = new string[NumOfResCurves];
            GamCurveNames = new string[NumOfGamCurves];

            WellName = "Default Well";
            WellLocation = "Default Well Location";
        }
    }
}
