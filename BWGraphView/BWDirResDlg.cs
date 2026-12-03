using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSDataset;
using BWNSXYPlot;
using BWNSUtility;
using BWNSProject;

///
///     Number  Date        Developer   Update
///     1       12/25/2013  SW          fix bug: Vx = 0 cause program crash

namespace BWNSGraphView
{
    public partial class BWDirResDlg : Form
    {
        public BWProject Project;

        private BWGraphViewDirRes gvDirRes;

        // TBD
        private BWDataset dirResDataset;
        //private static int count = 0;

        public const int TotalImageColumns = 9;

        //public static int TotalDirResRecords;

        public double MD;
        public double BitMD;
        public double SensorMD;
        public double Temperature;

        // Vx = Vx * (k * T + b) / TF * DF
        private static double[,] caliTable =
        {       // DF   // TF   // k    // b
            { 1.28e-7, 1.788, -0.00517, 1.9254},
            { 1.42e-7, 1.61, -0.005138, 1.7394}
        };

        private BWXYPlotDirResDistance xyPlot;

        public BWDirResDlg()
        {
            InitializeComponent();

            //dirResDataset = sampleImageData();

            //TotalDirResRecords = 0;
        }

        private void BWDirResDlg_Load(object sender, EventArgs e)
        {
            gvDirRes = new BWGraphViewDirRes(this.splitContainer1.Panel1);

            Graphics g = panelDistance.CreateGraphics();
            xyPlot = new BWXYPlotDirResDistance(g, panelDistance, panelDistance.ClientRectangle);

            //// in house test, TBD
            //gvDirRes.DatasetList.Add(dirResDataset);
            //gvDirRes.Load();
            //// end

            gvDirRes.AddBackgroundResistivity(checkBoxAddBackRes.Checked);

            DatasetChanged(sender, null);

            load();
        }

        public void DatasetChanged(object sender, BWEventArgs be)
        {
            //BWGraphViewDecode gvDecode = (BWGraphViewDecode)sender;
            if (gvDirRes == null) return;
            if (Project == null || Project.MergedDepthDatasetList == null) return;

            gvDirRes.DatasetList.Clear();

            foreach (BWDataset dataset in Project.MergedDepthDatasetList)
            {
                if (dataset == null) continue;

                if (dataset.DataType == BWDataType.typeDataDirRes || dataset.DataType == BWDataType.typeDataImage)
                {
                    //gvDirRes.DatasetList.Add(dataset);
                    // temperary fix: it assures "IDirRes" will always be the first image
                    gvDirRes.DatasetList.Insert(0, dataset);
                    if (String.Compare(dataset.Name, "IDirRes", true) == 0)
                    {
                        dirResDataset = dataset;
                    }
                }
                else if (dataset.DataType == BWDataType.typeDataResistivity)
                {
                    if (dataset.Name.EndsWith("_BC") == true) gvDirRes.DatasetList.Add(dataset);
                }
            }

            //// test TBD
            //dirResDataset = sampleImageData();
            //gvDirRes.DatasetList.Add(dirResDataset);

            gvDirRes.Load();

            textBoxMD.Text = MD.ToString("F2");
            textBoxBitMD.Text = BitMD.ToString("F2");
            textBoxSensorMD.Text = SensorMD.ToString("F2");
            textBoxTemperature.Text = Temperature.ToString("F2");

            showBoundary();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (save() == false) return;

            if (gvDirRes != null) gvDirRes.RefreshPlots();

            if (checkBoxAutoCalcMinMax.Checked == true)
            {
                textBoxMinValue.Text = gvDirRes.ImagePlotSettings.MinValue.ToString("F4");
                textBoxMaxValue.Text = gvDirRes.ImagePlotSettings.MaxValue.ToString("F4");
            }

            showBoundary();
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            //graphics = e.Graphics;
            //imagePlot.Graphics = graphics;
            //imagePlot.Draw();
            //curvePlot.Graphics = graphics;
            //curvePlot.Draw();

            if (gvDirRes != null) gvDirRes.Paint(sender, e);
        }

        private void Panel1_Resize(object sender, System.EventArgs e)
        {
            //if (imagePlot == null) return;
            //imagePlot.Location = parentControl.Location;
            //imagePlot.Size = new Size(parentControl.Size.Width, parentControl.Size.Height/2);
            //curvePlot.Location = new Point(parentControl.Location.X, parentControl.Location.Y + parentControl.Size.Height / 2);
            ////imagePlot.Draw();
            //parentControl.Invalidate();

            if (gvDirRes != null) gvDirRes.Resize();
        }

        private void Panel1_MouseMove(object sender, MouseEventArgs e)
        {
            //imagePlot.DrawReversibleCrossLines(lastMousePosition);
            //imagePlot.DrawReversibleCrossLines(e.Location);
            //lastMousePosition = e.Location;
            //if (imagePlot != null)
            //{
            //    double x = imagePlot.GetXValue(e.Location);
            //    double y = imagePlot.GetYValue(e.Location);

            //    String msg = String.Format("X: {0}, Y: {1}", x.ToString("F2"), y.ToString("F2"));
            //    this.toolStripStatusLabel1.Text = msg;
            //}
            if (gvDirRes == null) return;

            BWXYPlot plot = gvDirRes.GetXYPlot(e.Location);
            if (plot != null)
            {
                double x = plot.GetXValue(e.Location);
                double y = plot.GetYValue(e.Location);

                String msg = String.Format("X: {0}, Y: {1}", x.ToString("F2"), y.ToString("F2"));
                this.toolStripStatusLabel1.Text = msg;
            }
        }

        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (gvDirRes != null) gvDirRes.OnMouseDown(e);
        }

        private void Panel1_MouseUp(object sender, MouseEventArgs e)
        {
            if (gvDirRes != null) gvDirRes.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            //base.OnMouseWheel(e);

            if (gvDirRes != null) gvDirRes.OnMouseWheel(e);
        }

        private void panelDistance_Resize(object sender, System.EventArgs e)
        {
            if (xyPlot != null) xyPlot.Draw();
        }

        private void panelDistance_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (xyPlot != null) xyPlot.Draw();
        }

        //private void comboBoxIDirResCurves_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    int index = comboBoxIDirResCurves.SelectedIndex;
        //    if (gvDirRes == null || gvDirRes.DirResList == null) return;
        //    if (index < 0 || index >= gvDirRes.DirResList.Count) return;

        //    String name = (String)comboBoxIDirResCurves.Items[index];
        //    BWDirRes dirRes = new BWDirRes();
        //    foreach (BWDirRes dr in gvDirRes.DirResList)
        //    {
        //        if (String.Compare(dr.Name, name, true) == 0)
        //        {
        //            dirRes = dr;
        //            break;
        //        }
        //    }

        //    MD = dirRes.MD;
        //    BitMD = dirRes.BitMD;
        //    SensorMD = dirRes.SensorMD;

        //    gvDirRes.LowResistivity = dirRes.LowResistivity;
        //    gvDirRes.Temperature = dirRes.Temperature;
        //    gvDirRes.CaliFactor = dirRes.CaliFactor;
        //    gvDirRes.TempFactor = dirRes.TempFactor;
        //    dirResDataset = dirRes.DirResDataset;

        //    for (int i = gvDirRes.DatasetList.Count - 1; i >= 0; i--)
        //    {
        //        BWDataset dataset = gvDirRes.DatasetList[i];
        //        if (dataset != null && dataset.DataType == BWDataType.typeDataDirRes) gvDirRes.DatasetList.RemoveAt(i);
        //    }

        //    gvDirRes.DatasetList.Add(dirResDataset);

        //    textBoxMD.Text = MD.ToString("F2");
        //    textBoxBitMD.Text = BitMD.ToString("F2");
        //    textBoxSensorMD.Text = SensorMD.ToString("F2");

        //    load();

        //    gvDirRes.Load();

        //    showBoundary();
        //}

        // use Project.MergedDepthDatasetList, instead of gvDirRes.DirResList
        private void comboBoxIDirResCurves_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBoxIDirResCurves.SelectedIndex;
            if (Project == null || Project.MergedDepthDatasetList == null) return;

            String name = (String)comboBoxIDirResCurves.Items[index];
            foreach (BWDataset ds in Project.MergedDepthDatasetList)
            {
                if (String.Compare(ds.Name, name, true) == 0)
                {
                    dirResDataset = ds;
                    break;
                }
            }

            // remove all dirRes datasets
            for (int i = gvDirRes.DatasetList.Count - 1; i >= 0; i--)
            {
                BWDataset dataset = gvDirRes.DatasetList[i];
                if (dataset != null && dataset.DataType == BWDataType.typeDataDirRes) gvDirRes.DatasetList.RemoveAt(i);
            }

            // only one dirRes dataset in gvDirRes
            gvDirRes.DatasetList.Add(dirResDataset);

            // move depth interval to display the image
            if (dirResDataset != null)
            {
                double translate = 0.5 * (dirResDataset.StartDepth + dirResDataset.EndDepth) - 
                    0.5 * (gvDirRes.ImagePlotSettings.XAxis.ViewMin + gvDirRes.ImagePlotSettings.XAxis.ViewMax);
                gvDirRes.ImagePlotSettings.XAxis.ViewMin += translate;
                gvDirRes.ImagePlotSettings.XAxis.ViewMax += translate;

                gvDirRes.OnXChanged();
            }

            gvDirRes.Load();

            if (checkBoxAutoCalcMinMax.Checked == true)
            {
                textBoxMinValue.Text = gvDirRes.ImagePlotSettings.MinValue.ToString("F4");
                textBoxMaxValue.Text = gvDirRes.ImagePlotSettings.MaxValue.ToString("F4");
            }

            showBoundary();

            // when comboBoxIDirResCurves focus, mouse wheel will change selection, which we do not want to.
            buttonApply.Focus();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (Project == null || Project.MergedDepthDatasetList == null) return;
            if (dirResDataset == null) return;

            String name = "IDirRes" + (int)MD;
            // check if the curve exists
            for (int i = Project.MergedDepthDatasetList.Count - 1; i >= 0; i--)
            {
                if (String.Compare(Project.MergedDepthDatasetList[i].Name, name, true) == 0)
                {
                    String msg = "Curve with the same name exists, replace?";
                    if (MessageBox.Show(msg, "Replace", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Project.MergedDepthDatasetList.RemoveAt(i);
                    }
                    else return;
                }
            }

            // as you rename this dataset, project.MergedDepthDatasetList will create a new dataset 
            // named IDirRes when directional resistivity data continues coming
            dirResDataset.Name = name;

            int index = comboBoxIDirResCurves.SelectedIndex;
            fillInComboBoxIDirResCurves();
            comboBoxIDirResCurves.SelectedIndex = index;
        }

        private void fillInComboBoxIDirResCurves()
        {
            if (Project == null || Project.MergedDepthDatasetList == null) return;

            comboBoxIDirResCurves.Items.Clear();
            //foreach (BWDirRes dirRes in gvDirRes.DirResList)
            //{
            //    comboBoxIDirResCurves.Items.Add(dirRes.Name);
            //}

            foreach (BWDataset ds in Project.MergedDepthDatasetList)
            {
                if (ds != null && ds.DataType == BWDataType.typeDataDirRes)
                {
                    comboBoxIDirResCurves.Items.Add(ds.Name);
                }
            }
        }

        private BWDataset sampleImageData()
        {
            double[] xdata = {
                                  //-0.030910372, -0.053658277, -0.070516272, -0.080081129, -0.0750651, -0.067921118, -0.071613579, -0.062588567,
                                  //-0.106836114, -0.1154498,   -0.116232588, -0.112759123, -0.106183487, -0.096621336, -0.098713, -0.090236206,
                                  //-0.147362873, -0.158271766, -0.159998843, -0.157432784, -0.137855644, -0.120755106, -0.122071983, -0.126576799,
                                  //-0.133806391, -0.141469236, -0.1250504,   -0.101841599, -0.081190184, -0.070596328, -0.082583273, -0.102102024,
                                  //-0.26304019,  -0.288155129, -0.211935147, -0.104872323, -0.024358932, -0.005903824, -0.06099252,  -0.161007984,
                                  //-0.349605138, -0.698825129, -0.38714161,  0.047496401,  0.317090751,  0.297898176,  0.150689308,  -0.27604907

                                    //-0.474424819,-0.527693148,-0.540753684,-0.507449317,-0.446624535,-0.405950295,-0.398953579,-0.421996096,
                                    //-0.510350561,-0.569484671,-0.58647,-0.540127311,-0.477742922,-0.434650512,-0.426053,-0.449643735,
                                    //-0.55087732,-0.612306636,-0.630236254,-0.584800973,-0.509415079,-0.458784283,-0.449411983,-0.485984328,
                                    //-0.537320838,-0.595504106,-0.595287812,-0.529209788,-0.452749619,-0.408625505,-0.409923273,-0.461509554,
                                    //-0.666554637,-0.74219,-0.682172559,-0.532240511,-0.395918368,-0.343933,-0.38833252,-0.520415514,
                                    //-1.053119585,-1.15286,-0.857379022,-0.379871787,-0.054468685,-0.040131,-0.176650692,-0.635456599 
                            
                                //-0.070910372,-0.073658277,-0.070516272,-0.080081129,-0.0750651,-0.067921118,-0.071613579,-0.062588567,
                                //-0.106836114,-0.1154498,-0.116232588,-0.112759123,-0.106183487,-0.096621336,-0.098713,-0.090236206,
                                //-0.147362873,-0.158271766,-0.159998843,-0.157432784,-0.137855644,-0.120755106,-0.122071983,-0.126576799,
                                //-0.133806391,-0.141469236,-0.1250504,-0.101841599,-0.081190184,-0.070596328,-0.082583273,-0.102102024,
                                //-0.26304019,-0.288155129,-0.211935147,-0.104872323,-0.024358932,-0.005903824,-0.06099252,-0.161007984,
                                //-0.649605138,-0.698825129,-0.38714161,0.047496401,0.317090751,0.297898176,0.150689308,-0.27604907

//0.2500,	0.1768,		0.0000,	-0.1768,-0.2500,-0.1768,0.0000,	0.1768,		
//0.2500,	0.1768,		0.0000,	-0.1768,-0.2500,-0.1768,0.0000,	0.1768,		
//0.2500,	0.1768,		0.0000,	-0.1768,-0.2500,-0.1768,0.0000,	0.1768	
	
//0.1768,	0.2500,	0.1768,		0.0000,	-0.1768,-0.2500,-0.1768,0.0000,		
//0.5303,	0.7500,	0.5303,		0.0000,	-0.5303	-0.7500,-0.5303,0.0000,	
//0.8839,	1.2500,	0.8839,		0.0000,	-0.8839,-1.2500,-0.8839,0.0000,		
//1.2374,	1.7500,	1.2374,		0.0000,	-1.2374,-1.7500,-1.2374,0.0000,		
//1.5910,	2.2500,	1.5910,		0.0000,	-1.5910,-2.2500,-1.5910,0.0000,		
//1.2374,	1.7500,	1.2374,		0.0000,	-1.2374,-1.7500,-1.2374,0.0000,		
//0.8839,	1.2500,	0.8839,		0.0000,	-0.8839,-1.2500,-0.8839,0.0000,		
//0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,-0.7500,-0.5303,0.0000,		
//0.1768,	0.2500,	0.1768,		0.0000,	-0.1768,-0.2500,-0.1768,0.0000	

//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303,	
//-0.7500,-0.5303,0.0000,	0.5303,	0.7500,	0.5303,		0.0000,	-0.5303

    //0.1000,	0.0707,	0.0000,	-0.0707,    -0.1000,	-0.0707,0.0000,	0.0707,
    //0.1500,	0.1061,	0.0000,	-0.1061,    -0.1500,	-0.1061,0.0000,	0.1061,
    //0.2000,	0.1414,	0.0000,	-0.1414,    -0.2000,	-0.1414,0.0000,	0.1414,
    //0.3000,	0.2121,	0.0000,	-0.2121,    -0.3000,	-0.2121,0.0000,	0.2121,
    //0.5000,	0.3536,	0.0000,	-0.3536,    -0.5000,	-0.3536,0.0000,	0.3536,
    //0.3000,	0.2121,	0.0000,	-0.2121,    -0.3000,	-0.2121,0.0000,	0.2121,
    //0.2000,	0.1414,	0.0000,	-0.1414,    -0.2000,	-0.1414,0.0000,	0.1414,
    //0.1500,	0.1061,	0.0000,	-0.1061,    -0.1500,	-0.1061,0.0000,	0.1061,
    //0.1000,	0.0707,	0.0000,	-0.0707,    -0.1000,	-0.0707,0.0000,	0.0707

	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414,
	-0.2000,	-0.1414,0.0000,	0.1414,	0.2000,	0.1414,	0.0000,	-0.1414

                             };

            BWDataset dirResDataset = new BWDataset();
            dirResDataset.Name = "IDirRes";
            dirResDataset.DataType = BWDataType.typeDataImage;
            dirResDataset.TotalColumns = TotalImageColumns;
            dirResDataset.ColumnNames = new string[dirResDataset.TotalColumns];
            dirResDataset.ColumnNames[0] = "Depth";
            for (int j = 1; j < dirResDataset.TotalColumns; j++) dirResDataset.ColumnNames[j] = "XData" + j;

            int totalRecords = xdata.Length/8;
            double[] data = new double[dirResDataset.TotalColumns * totalRecords];
            for (int i = 0; i < totalRecords; i++)
            {
                double depth = i * 5;
                double[] values = new double[dirResDataset.TotalColumns];
                values[0] = depth;
                double avg = 0;
                for (int j = 1; j < dirResDataset.TotalColumns; j++)
                {
                    values[j] = xdata[(dirResDataset.TotalColumns-1) * i + (j - 1)] + 1;  // +1 to prevent data from being negative
                    avg += values[j];
                }
                avg /= 8;
                for (int j = 1; j < dirResDataset.TotalColumns; j++)
                {
                    //values[j] -= avg;
                    //values[j] += Math.Abs(avg);
                }

                Array.Copy(values, 0, data, dirResDataset.TotalColumns * i, dirResDataset.TotalColumns);
            }

            dirResDataset.SetData(totalRecords, data);

            double minValue = BWDataset.NO_READING;
            double maxValue = BWDataset.NO_READING;
            dirResDataset.GetMinMaxValues(1, dirResDataset.TotalColumns - 1, out minValue, out maxValue);
            if (BWDataset.IsNoReading(minValue) == false) dirResDataset.MinValue = minValue;
            if (BWDataset.IsNoReading(maxValue) == false) dirResDataset.MaxValue = maxValue;

            return dirResDataset;
        }

        //// used for testing purpose, because in house test usually does not have depth
        //// in case that depths are all the same, make them separated by 1 meter
        //private void checkDirResDatasetDepth(BWDataset dirResDataset)
        //{
        //    if (dirResDataset == null || dirResDataset.TotalRecords == 0) return;

        //    dirResDataset.Sort();
        //    double startDepth = dirResDataset[0, 0];
        //    int totalRecords = dirResDataset.TotalRecords;
        //    double endDepth = dirResDataset[totalRecords - 1, 0];

        //    if (Math.Abs(endDepth - startDepth) < 1)
        //    {
        //        for (int i = 0; i < totalRecords; i++)
        //        {
        //            double depth = startDepth + i;
        //            dirResDataset[i, 0] = depth;
        //        }
        //    }
        //}

        private void load()
        {
            if (gvDirRes == null || gvDirRes.ImagePlotSettings == null) return;
            BWXYPlotSetting plotSetting = gvDirRes.ImagePlotSettings;

            plotSetting.ShowColorBar = true;
            plotSetting.ReverseColor = true;
            plotSetting.AutoCalcMinMax = true;

            //BWXYPlotSetting plotSetting = imagePlot.XYPlotSettings;
            this.textBoxMinValue.Text = plotSetting.MinValue.ToString("F2");
            this.textBoxMaxValue.Text = plotSetting.MaxValue.ToString("F2");
            BWColorMap colorMap = new BWColorMap(plotSetting.ReverseColor);
            this.buttonMinColor.BackColor = colorMap.MinColor;
            this.buttonMaxColor.BackColor = colorMap.MaxColor;
            this.checkBoxReverseColor.Checked = plotSetting.ReverseColor;
            this.checkBoxShowColorBar.Checked = plotSetting.ShowColorBar;
            //this.comboBoxInterpolationMode.SelectedIndex = plotSetting.GetInterpModeIndex();
            this.checkBoxAutoCalcMinMax.Checked = plotSetting.AutoCalcMinMax;

            //origMinValue = plotSetting.MinValue;
            //origMaxValue = plotSetting.MaxValue;
            textBoxResistivity.Text = gvDirRes.LowResistivity.ToString("F2");
            textBoxTemperature.Text = gvDirRes.Temperature.ToString("F1");
            textBoxCaliFactor.Text = gvDirRes.CaliFactor.ToString();
            textBoxTempFactor.Text = gvDirRes.TempFactor.ToString("F4");

            comboBoxDirResTool.SelectedIndex = 0;

            fillInComboBoxIDirResCurves();
            if (comboBoxIDirResCurves.Items.Count > 0) comboBoxIDirResCurves.SelectedIndex = 0;
        }

        private bool save()
        {
            if (validateInput() == false) return false;
            if (gvDirRes == null || gvDirRes.ImagePlotSettings == null) return false;
            BWXYPlotSetting plotSetting = gvDirRes.ImagePlotSettings;

            //BWXYPlotSetting plotSetting = imagePlot.XYPlotSettings;
            plotSetting.MinValue = float.Parse(textBoxMinValue.Text);
            plotSetting.MaxValue = float.Parse(textBoxMaxValue.Text);
            plotSetting.MinColor = buttonMinColor.BackColor;
            plotSetting.MaxColor = buttonMaxColor.BackColor;
            plotSetting.ReverseColor = checkBoxReverseColor.Checked;
            plotSetting.ShowColorBar = checkBoxShowColorBar.Checked;
            //plotSetting.SetInterpMode(comboBoxInterpolationMode.SelectedIndex);
            plotSetting.AutoCalcMinMax = checkBoxAutoCalcMinMax.Checked;

            gvDirRes.LowResistivity = double.Parse(textBoxResistivity.Text);
            gvDirRes.Temperature = double.Parse(textBoxTemperature.Text);
            gvDirRes.CaliFactor = double.Parse(textBoxCaliFactor.Text);
            gvDirRes.TempFactor = double.Parse(textBoxTempFactor.Text);

            return true;
        }

        private bool validateInput()
        {
            if (BWUtility.ValidateFloatingNumberTextControl("Min value", textBoxMinValue.Text, 
                BWTextFormat.FloatingNumber, -100000, 100000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Max value", textBoxMaxValue.Text,
                BWTextFormat.FloatingNumber, -100000, 100000) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Low res.", textBoxResistivity.Text,
                BWTextFormat.FloatingNumber, 0.0, 100) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Temperature", textBoxTemperature.Text,
                BWTextFormat.FloatingNumber, -50.0, 200) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Cali. factor", textBoxCaliFactor.Text,
                BWTextFormat.FloatingNumber, 0.0, 100) == false ||
                BWUtility.ValidateFloatingNumberTextControl("Temp. factor", textBoxTempFactor.Text,
                BWTextFormat.FloatingNumber, 0.0, 100) == false) return false;

            return true;
        }

        private void plotPropertyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gvDirRes != null) gvDirRes.ShowPlotSettingDialog();
        }

        private void checkBoxReverseColor_CheckedChanged(object sender, EventArgs e)
        {
            BWColorMap colorMap = new BWColorMap(this.checkBoxReverseColor.Checked);
            this.buttonMinColor.BackColor = colorMap.MinColor;
            this.buttonMaxColor.BackColor = colorMap.MaxColor;

            //buttonApply_Click(sender, e);
        }

        private void checkBoxAddBackRes_CheckedChanged(object sender, EventArgs e)
        {
            gvDirRes.AddBackgroundResistivity(checkBoxAddBackRes.Checked);

            buttonApply_Click(sender, e);
        }

        private void checkBoxShowColorBar_CheckedChanged(object sender, EventArgs e)
        {
            //buttonApply_Click(sender, e);
        }

        private void checkBoxAutoCalcMinMax_CheckedChanged(object sender, EventArgs e)
        {
            buttonApply_Click(sender, e);
        }

        private void radioButtonHigh2Low_CheckedChanged(object sender, EventArgs e)
        {
            showBoundary();
        }

        private void radioButtonLow2High_CheckedChanged(object sender, EventArgs e)
        {
            showBoundary();
        }

        private void showBoundary()
        {
            String boundary = "No boundary has been detected!";
            if (gvDirRes == null || gvDirRes.Theta == BWDataset.NO_READING)
            {
                richTextBoxBoundary.Text = boundary;
                return;
            }

            boundary = "Low resistivity boundary is at BOTTOM (toolface = 180)";

            double toolface = gvDirRes.Theta;   // -PI <= toolface < PI
            toolface *= 180 / Math.PI;          // -180 <= toolface < 180
            toolface = 90 - toolface;                     // max of sine
            //toolface += 135;                    // X coil angle correction

            String resistivity = "";
            if (radioButtonLow2High.Checked == true)
            {
                resistivity = "High";
                toolface += 180;
            }
            else
            {
                resistivity = "Low";
            }
            toolface %= 360;                        // can be negative if toolface is negative                    
            if (toolface < 0) toolface += 360;      // 0 <= toolface < 360

            String direction = "BOTTOM";
            if (toolface >= 45 - 22.5 && toolface < 45 + 22.5) direction = "TOP RIGHT";
            else if (toolface >= 90 - 22.5 && toolface < 90 + 22.5) direction = "RIGHT";
            else if (toolface >= 135 - 22.5 && toolface < 135 + 22.5) direction = "BOTTOM RIGHT";
            else if (toolface >= 180 - 22.5 && toolface < 180 + 22.5) direction = "BOTTOM";
            else if (toolface >= 225 - 22.5 && toolface < 225 + 22.5) direction = "BOTTOM LEFT";
            else if (toolface >= 270 - 22.5 && toolface < 270 + 22.5) direction = "LEFT";
            else if (toolface >= 315 - 22.5 && toolface < 315 + 22.5) direction = "TOP LEFT";
            else direction = "TOP";

            //double formResistivity = gvDirRes.LowResistivity;
            //double caliFactor = gvDirRes.CaliFactor;
            //double tempFactor = gvDirRes.TempFactor;
            double distance = updateDistance();

            String unit = Project.ProjectSettings.IsDepthUnitFeet ? "ft" : "meter";
            boundary = String.Format("{0} resistivity boundary is at \n{1} \ntoolface = {2} \ndistance = {3} {4}", 
                resistivity, direction, toolface.ToString("F1"), distance.ToString("F1"), unit);

            richTextBoxBoundary.Text = boundary;

            if (xyPlot != null)
            {
                xyPlot.Toolface = toolface;
                xyPlot.Distance = distance;
                xyPlot.Draw();
            }
        }

        private double updateDistance()
        {
            //foreach (BWDataset dataset in Project.MergedDepthDatasetList)
            //{
            //    if (dataset == null) continue;

            //    if (dataset.DataType == BWDataType.typeDataDirRes)
            //    {
            //        dirResDataset = dataset;
            //    }
            //}

            if (dirResDataset == null) return BWDataset.NO_READING;

            int totalRecords = 0;
            double[] data = null;
            dirResDataset.GetData(out totalRecords, out data);
            if (totalRecords == 0 || data == null) return BWDataset.NO_READING;

            int totalColumns = dirResDataset.TotalColumns;
            //System.Diagnostics.Debug.Assert(totalColumns == 11);
            if (totalColumns != 11) return BWDataset.NO_READING;

            double formResistivity = gvDirRes.LowResistivity;
            double temperature = gvDirRes.Temperature;
            double caliFactor = gvDirRes.CaliFactor;
            double tempFactor = gvDirRes.TempFactor;
            double distance = BWDataset.NO_READING;
            for (int i = 0; i < totalRecords; i++)
            {
                double Vxmax = BWDataset.NO_READING;
                double Vxmin = BWDataset.NO_READING;
                for (int j = 1; j <= 8; j++)
                {
                    if (Vxmax == BWDataset.NO_READING || data[totalColumns * i + j] > Vxmax) Vxmax = data[totalColumns * i + j];
                    if (Vxmin == BWDataset.NO_READING || data[totalColumns * i + j] < Vxmin) Vxmin = data[totalColumns * i + j];
                }

                double Vx = (Vxmax - Vxmin) / 2;
                if (Vx > 0)
                {
                    distance = BWNSPhysicalTools.BWDirResTool.CalculateDistance(radioButtonHigh2Low.Checked, formResistivity, Vx, caliFactor, temperature, tempFactor);
                    if (Project.ProjectSettings.IsDepthUnitFeet == false) distance /= Unit.FT_M;
                }
                else
                {   // if Vx <= 0, log(Vx) = NaN
                    distance = 100;
                }
                data[totalColumns * i + 10] = distance;
            }

            dirResDataset.SetData(totalRecords, data);

            return distance;
        }

        private void comboBoxDirResTool_SelectedIndexChanged(object sender, EventArgs e)
        {
            int numOfTools = 2;
            int index = comboBoxDirResTool.SelectedIndex;
            if (index >= 0 && index < numOfTools)
            {
                textBoxCaliFactor.Text = caliTable[index, 0].ToString("e2");
                textBoxTempFactor.Text = caliTable[index, 1].ToString("F3");
                textBoxk.Text = caliTable[index, 2].ToString("F5");
                textBoxb.Text = caliTable[index, 3].ToString("F5");
            }
        }
    }

    public class BWXYPlotDirResDistance : BWXYPlot
    {
        public double Toolface;
        public double Distance;

        // constructors
        public BWXYPlotDirResDistance(Graphics g, Control parentControl, Rectangle rect)
            : base(g, parentControl, rect)
        {
        }

        // public methods
        public override void Draw()
        {
            Graphics = ParentControl.CreateGraphics();

            //CalculateClientRectangle();
            if (Graphics == null) return;
            // control may be minimized
            if (rectClientArea.Width < 10 || rectClientArea.Height < 10) return;

            Graphics.SetClip(rectClientArea);
            Graphics.Clear(ParentControl.BackColor);

            // center point
            int left = rectClientArea.Left;
            int right = rectClientArea.Right;
            int top = rectClientArea.Top;
            int bottom = rectClientArea.Bottom;
            Point center = new Point((left + right) / 2, (top + bottom) / 2);
            int size = Math.Min(right - left, bottom - top);

            Pen pen = new Pen(Color.LightGray, 1.0f);
            //BWXYPlot.DrawLine(Graphics, pen, new Point(left, center.Y), new Point(right, center.Y));
            //BWXYPlot.DrawLine(Graphics, pen, new Point(center.X, top), new Point(center.X, bottom));

            bool isDepthUnitFeet = false;
            int numOfCircles = 3;
            double L = 6;                       // out circle: 6 ft, middle: 4 ft, inside circle: 2 ft
            if (isDepthUnitFeet == true)
            {
            }
            else
            {
                numOfCircles = 4;
                L = 2;                          // 2, 1.5, 1, 0.5 meters
            }

            // draw 3 or 4 circles depends on depth unit in feet or meters
            double R = 0.5 * 0.8 * size;        // radius of out circle
            double[] radius = new double[numOfCircles];
            Font font = new Font(FontFamily.GenericSerif, 8);
            Brush brush = new SolidBrush(Color.Blue);
            for (int i = 1; i < numOfCircles + 1; i++)
            {
                double r = R * i / numOfCircles;
                radius[i-1] = r;
                int x = center.X - (int)(r);
                int y = center.Y - (int)(r);
                BWXYPlot.DrawEllipse(Graphics, pen, new Rectangle(x, y, (int)(r * 2), (int)(r * 2)));

                // draw distance markers
                if (i % 2 == 0)
                {
                    Point P = new Point(center.X + (int)r, center.Y);
                    String dist = (r * L / R).ToString();
                    BWXYPlot.DrawString(Graphics, dist, font, brush, P, false, StringAlignment.Center, 3);
                }
            }

            // draw markers
            int n = 8;
            pen.Width = 1;
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            for (int i = 0; i < n; i++)
            {
                double theta = i * 2 * Math.PI / n;
                Point p1 = new Point((int)(center.X + R * Math.Cos(theta)), (int)(center.Y + R * Math.Sin(theta)));
                BWXYPlot.DrawLine(Graphics, pen, p1, center);
            }
            pen.Width = 1;

            // draw 0, 90, 180, and 270
            font = new Font(FontFamily.GenericSerif, 8);
            brush = new SolidBrush(Color.Sienna);
            Point point = new Point(center.X, center.Y - (int)R);
            BWXYPlot.DrawString(Graphics, "0", font, brush, point, false, StringAlignment.Center, 7);
            point = new Point(center.X + (int)R, center.Y);
            //BWXYPlot.DrawString(Graphics, "90", font, brush, point, false, StringAlignment.Center, 3);
            point = new Point(center.X, center.Y + (int)R);
            BWXYPlot.DrawString(Graphics, "180", font, brush, point, false, StringAlignment.Center, 1);
            point = new Point(center.X - (int)R, center.Y);
            BWXYPlot.DrawString(Graphics, "270", font, brush, point, false, StringAlignment.Center, 5);

            // draw toolface and distance
            double toolface = (90 - Toolface) * Math.PI / 180;
            double R_dist = Distance * R / L;
            Point A = new Point(center.X + (int)(R_dist * Math.Cos(toolface)), (int)(center.Y - R_dist * Math.Sin(toolface)));
            int w = size;
            Point B = new Point(A.X + (int)((w / 2) * Math.Cos(toolface - Math.PI / 2)), A.Y - (int)((w / 2) * Math.Sin(toolface - Math.PI / 2)));
            Point D = new Point(A.X + (int)((w / 2) * Math.Cos(toolface + Math.PI / 2)), A.Y - (int)((w / 2) * Math.Sin(toolface + Math.PI / 2)));

            pen.Color = Color.Green;
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            pen.Width = 2;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;

            Graphics.DrawLine(pen, center, A);
            
            pen.Color = Color.Red;
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            pen.Width = 3;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.NoAnchor;
            Graphics.DrawLine(pen, B, D);
        }

        public override void CalculateClientRectangle()
        {
            rectClientArea = new Rectangle(Location, Size);
            rectPlotArea = rectClientArea;
        }
    }

}
