using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

using BWNSDataset;
using BWNSDB;

///
///     Number  Date        Developer   Update
///     1       1/14/2013  Andy         check if the logo is exist in Application.StartupPath folder,if not,then copy
///
namespace BWNSLWDSurface
{
    public partial class BWLogPrint : Form
    {
        private BWGraphViewLog gvLog;
        private BWLogConfig logConfig;

        private static String[] scaleList = {
                                         "1:100 (1cm=1m)",
                                         "1:200 (1cm=2m)",
                                         "1:500 (1cm=5m)",
                                         "1:1000 (1cm=10m)",
                                         "1:120 (1in=10ft)",
                                         "1:240 (1in=20ft)",
                                         "1:600 (1in=50ft)",
                                         "1:1200 (1in=100ft)"
                                     };
        private static bool isMetric = true;
        private static int getScale(int index)
        {
            if (index < 0 || index >= 8) return 100;
            if (index < 4)
            {
                isMetric = true;
                if (index == 0) return 100;
                else if (index == 1) return 200;
                else if (index == 2) return 500;
                else if (index == 3) return 1000;
            }
            else
            {
                isMetric = false;
                if (index == 4) return 120;
                else if (index == 5) return 240;
                else if (index == 6) return 600;
                else if (index == 7) return 1200;
            }

            return 100;
        }

        public BWLogPrint()
        {
            InitializeComponent();

            gvLog = null;
            logConfig = null;
        }

        private void BWLogPrint_Load(object sender, EventArgs e)
        {
            //if (checkLicense() == false) return;

            gvLog = new BWGraphViewLog(this.panelCurves);
            logConfig = new BWLogConfig();

            if(! copyLogo()) return;

            comboBoxScale.Items.AddRange(scaleList);
            comboBoxScale.SelectedIndex = 2;
        }

        //private bool checkLicense()
        //{
        //    String name = "BWLogPrint";
        //    String version = "1.0";
        //    int nDays = -1;

        //    bool valid = SWNSLicense.SWLicense.CheckOutLicense(name, version, ref nDays);

        //    String licenseInfo = String.Empty;
        //    if (valid == true)
        //    {
        //        licenseInfo = String.Format("{0} license is valid in {1} day(s)", name, nDays);
        //    }
        //    else
        //    {
        //        licenseInfo = String.Format("{0} license is expired!", name);
        //    }

        //    BWLicenseInfoDlg dlg = new BWLicenseInfoDlg();
        //    dlg.LicenseInfo = licenseInfo;
        //    if (dlg.ShowDialog() == DialogResult.OK)
        //    {
        //    }

        //    return valid;
        //}

        // form
        private void BWLogPrint_Resize(object sender, System.EventArgs e)
        {
            if (gvLog != null) gvLog.Resize();
        }

        private void panelCurves_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (gvLog != null) gvLog.RefreshPlots();
        }

        private void panelCurves_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (gvLog != null) gvLog.PtMouseStart = e.Location;
        }

        private void contextMenuStrip1_Click(object sender, System.EventArgs e)
        {
            //MouseEventArgs me = (MouseEventArgs)e;
            //gvLog.PtMouseStart = me.Location;
            //Control c = (Control)sender;
            //gvLog.PtMouseStart = c.Location;
            gvLog.ShowPlotSettingDialog();
        }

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
            logConfig.StartDepth = las.Start;
            logConfig.EndDepth = las.Stop;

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
                else if (String.Compare(dataset.Name, "GA", true) == 0||String.Compare(dataset.Name,"GA_BC",true)==0) dataset.DataType = BWDataType.typeDataGamma;
                else dataset.DataType = BWDataType.typeDataMwd;
            }

            gvLog.DatasetList = datasetList;

            return true;
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (gvLog != null)
            {
                BWPrintImage print = new BWPrintImage();
                print.GvLog = gvLog;
                print.LogConfig = logConfig;
                print.IsMetric = isMetric;
                print.Scale = getScale(comboBoxScale.SelectedIndex);

                print.Print();
                //print.PrintPreview();
            }
        }

        private void buttonPrintPreview_Click(object sender, EventArgs e)
        {
            if (gvLog != null)
            {
                BWPrintImage print = new BWPrintImage();
                print.GvLog = gvLog;
                print.LogConfig = logConfig;
                print.IsMetric = isMetric;
                print.Scale = getScale(comboBoxScale.SelectedIndex);

                //print.Print();
                print.PrintPreview();
            }
        }

        private void buttonConfig_Click(object sender, EventArgs e)
        {
            BWLogConfigDlg dlg = new BWLogConfigDlg();
            dlg.GvLog = gvLog;
            dlg.LogConfig = logConfig;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
            }
        }

        private void buttonLasFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "LAS File(*.las)|*.las";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                textBoxLasFile.Text = dlg.FileName;

                if (loadLas(dlg.FileName) == true)
                {
                    gvLog.Load();
                    gvLog.FullView();
                }
            }
        }

        private void comboBoxScale_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvLog.RefreshPlots();
        }

        private bool copyLogo()
        {
            bool flg = false;
            try
            {
                string[] imgPath = new string[] { "GWDC.jpg", "Logo.jpg" };
                string toPath = Application.StartupPath + "\\";
                string fromPath = @"..\..\BWLogPrint\";

                foreach (string img in imgPath)
                {
                    if (!File.Exists(Path.Combine(toPath, img)))
                    {
                        File.Copy(Path.Combine(fromPath, img), Path.Combine(toPath, img));
                    }
                }

                flg = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return flg;
        }
    }
}
