using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Text.RegularExpressions;

using BWNSGraphView;
using BWNSUtility;
using BWNSDecodeSettings;
using BWNSProject;
using NSXYPlot;
using BWNSXYPlot;
using BWNSDataset;
using BWNSDB;
using BWNSLWDData;

///
///     Number  Date        Developer   Update
///     1       10/28/2012  SW          if decoded is "HZ", send calculated data to drilling monitor
///     2       12/18/2012  SW          OpenProject()
///     3       1/18/2013   Andy        save Encoder & Hookload & StandpipeSettings in SaveProject()
///     4       1/22/2013   lzhao       copy the database into a new database when user click the save project button in OnSaveProject() 
///     5       6/25/2013   SW          resistivity calibration is moved from resistivity to phase/attenuation

namespace BWNSLWDSurface
{
    public partial class BWLWDSurface : Form
    {
        private BWProject project;

        private BWGraphViewDecode gvDecode;
        private BWGraphViewData gvData;

        private String projectsDirectory;
        private String currentWorkingDirectory;
        private String lastProjectName;
        private BWLWDSurfaceSettings lwdSurfaceSettings;

        //private BWRealtimeDlg realtimeDlg;
        private BWMemoryProcessDlg memoryProcDlg;
        //private BWDrillingMonitorDlg drillingMonitorDlg;
        private BWSurveyDlg surveyDlg;
        private BWDirResDlg dirResDlg;

        // drilling monitor
        private BWDrillingMonitor drillingMonitor;

        // realtime
        private BWRealtime realtime;

        //private Size originalFormSize;

        public BWSerialization SerialObject;

        public BWLWDSurface()
        {
            //System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("zh-CN");
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("zh-CN");
            //ResourceManager = new System.Resources.ResourceManager(this.GetType());

            InitializeComponent();

            project = null;

            gvDecode = new BWGraphViewDecode(this.splitContainerDecode.Panel1);
            gvDecode.ListViewDecodeResult = this.listViewDecodeResults;

            //gvData = new BWGraphViewData(this.tabPageDataView);
            gvData = new BWGraphViewData(this.splitContainerDataGraphView.Panel2);

            projectsDirectory = String.Empty;
            currentWorkingDirectory = String.Empty;
            lastProjectName = String.Empty;
            lwdSurfaceSettings = new BWLWDSurfaceSettings();
        }

        private void BWLWDSurface_Load(object sender, EventArgs e)
        {
            enableMenuStripItems(false);
            //originalFormSize = this.Size;

            lwdSurfaceSettings.Load();
            currentWorkingDirectory = lwdSurfaceSettings.CurrentWorkingDirectory;
            lastProjectName = lwdSurfaceSettings.LastProjectName;

            String fileFullName = String.Empty;
            if (lwdSurfaceSettings.DocVersion == "1.0")
            {
                fileFullName = Path.Combine(currentWorkingDirectory, lastProjectName) + ".lwdprj";
            }
            else
            {
                fileFullName = Path.Combine(currentWorkingDirectory, lastProjectName) + ".lwddb";
            }

            if (File.Exists(fileFullName) == true)
            {
                OpenProject(fileFullName);
                enableMenuStripItems(true);
            }

            // Drilling Monitor
            drillingMonitor = new BWDrillingMonitor(panel3, labelMD, labelInc, labelAzi, labelPP, labelBitMD, textBoxMsg);
            drillingMonitor.Load();
            // realtime
            realtime = new BWRealtime(
                labelRTResCurve1, labelRTResCurve1_CT, labelRTResCurve1_BC, labelRTResCurve2, labelRTResCurve2_CT, labelRTResCurve2_BC,                         // 1. 6 res labels
                textBoxHookloadValue, textBoxHookloadVolts, textBoxStandPipeValue, textBoxStandPipeVolts, textBoxBlockHeightValue, textBoxEncoderCounts,        // 2. 3 sensors
                textBoxMD, textBoxBitMD, textBoxBlockPos, textBoxRPM, textBoxTemp, textBoxROP,                                                                  // 3. column 1, 6 mwd
                textBoxInc, textBoxAzi, textBoxHTF, textBoxMTF, textBoxDIP,                                                                                     // 4. column 2, 5 mwd
                textBoxRTResCurve1, textBoxRTResCurve1_CT, textBoxRTResCurve1_BC, textBoxRTResCurve2, textBoxRTResCurve2_CT, textBoxRTResCurve2_BC, textBoxGA,  // 5. column 3, 6 res + 1 ga
                textBoxGX, textBoxGY, textBoxGZ, textBoxHX, textBoxHY, textBoxHZ,                                                                               // 6. GX - HZ
                textBoxInc_Calc, textBoxAzi_Calc, textBoxHTF_Calc, textBoxMTF_Calc,                                                                             // 7. calc 1
                textBoxTGF_Calc, textBoxTMF_Calc, textBoxDIP_Calc,                                                                                              // 8. calc 2
                buttonSetupHookload, buttonSetupStandPipe, buttonSetupBlockHeight,                                                                              // 9. 3 sensor buttons
                buttonSetupCurrentDepth, buttonSetupInitialDepths,                                                                                              // 10. 2 depth buttons
                buttonDrillingMonitor, buttonCommunication,                                                                                                     // 11. DM and Comm buttons
                buttonStartRealtime, buttonPauseRealtime, buttonStopRealtime,                                                                                   // 12. 3 buttons 
                checkBoxEnableSimulation, checkBoxEnforeDrilling, groupBoxCurrentData,                                                                          // 13. 2 check boxes, 1 group box
                toolStripStatus, toolStripStatusSend, toolStripStatusReceive,                                                                                   // 14. 3 status labels
                toolStripStatusDrilling, toolStripStatusInSlip,                                                                                                 // 15. 2 status labels
                timer1, serialPort1);                                                                                                                            // 16. timer and serial port
            realtime.Project = project;
            realtime.GvData = gvData;
            realtime.LWDSurface = this;
            realtime.Load();

            realtime.RawDatasetChanged += new BWEvent(realtimeDlg_RawDatasetChanged);
            realtime.RestartRealtime += new BWEvent(realtimeDlg_RestartRealtime);
            realtime.StopRealtime += new BWEvent(realtimeDlg_StopRealtime);
            realtime.PumpOn += new BWEvent(realtimeDlg_PumpOn);
            realtime.PumpOff += new BWEvent(realtimeDlg_PumpOff);

            realtime.recentDrillerDisplayMsgs = lwdSurfaceSettings.RecentDrillerDisplayMessages;

            gvDecode.DecodedDataUpdated += new BWEvent(realtime.DecodedDataUpdated);
            gvDecode.DirResDataStarted += new BWEvent(this.openDirResDlg);

            // set gvData
            if (gvData != null)
            {
                gvData.Project = project;
                gvData.TreeViewProjectData = treeViewProjectData;
                gvData.DataGridViewProjectData = dataGridViewProjectData;
            }


            // form resize
            y = this.statusStrip1.Height;

            X = this.splitContainerRealtime.Panel2.Width;
            Y = this.splitContainerRealtime.Panel2.Height;

            setTag(this.tabPageDecode);
            //this.Load += new EventHandler(BWLWDSurface_Load);
        }

        private void enableMenuStripItems(bool enable)
        {
            //this.fileToolStripMenuItem.Enabled = enable;
            this.editToolStripMenuItem.Enabled = enable;
            this.viewToolStripMenuItem.Enabled = enable;
            this.toolsToolStripMenuItem.Enabled = enable;
            this.helpToolStripMenuItem.Enabled = enable;

            buttonStart.Enabled = enable;
        }

        private void tabControlSurface_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (tabControlSurface.SelectedTab == tabPageDataView)
            {
                if (gvData != null) gvData.OnKeyUp(e);
            }
        }

        #region tabPageDecode
        private void tabPageDecode_Enter(object sender, System.EventArgs e)
        {
            //if (gvDecode != null) gvDecode.Load();
        }
        private void Panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (gvDecode != null) gvDecode.Draw();
        }
        private void Panel1_SizeChanged(object sender, System.EventArgs e)
        {
            if (gvDecode != null) gvDecode.Resize();
        }
        private void Panel1_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            gvDecode.OnMouseMove(e);

            BWXYPlot plot = gvDecode.GetXYPlot(e.Location);
            if (plot != null)
            {
                double x = BWUtility.FormatFloatingNumber(plot.GetXValue(e.Location), 4);
                //double y = BWUtility.FormatFloatingNumber(plot.GetYValue(e.Location), 4);
                double y = BWUtility.FormatFloatingNumber(gvDecode.PixelToValue(e.Location).Y, 4);

                this.toolStripStatusXY.Text = "X: " + x + ", Y: " + y;

                //if (this.splitContainerDecode.Panel1.ClientRectangle.Contains(e.Location)) this.splitContainerDecode.Panel1.Focus();
                //else this.splitContainerResult.Focus();
            }
        }
        private void Panel1_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            gvDecode.OnMouseUp(e);

            double d = gvDecode.TwoPointDiff();
            //String text = ResourceManager.GetString("String_Pulse_Height");
            String text = MyStrings.String_Pulse_Height;
            this.toolStripStatusPulseHeight.Text = text + ": " + BWUtility.FormatFloatingNumber(d, 4);
        }
        private void Panel1_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            gvDecode.OnMouseDown(e);
        }
        //private void Panel1_MouseWheel(object sender, System.Windows.Forms.MouseEventArgs e)
        //{
        //    gvDecode.OnMouseWheel(e);
        //}
        //private void tabPageDecode_MouseWheel(object sender, System.Windows.Forms.MouseEventArgs e)
        //{
        //    gvDecode.OnMouseWheel(e);
        //}
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            //base.OnMouseWheel(e);

            if (tabControlSurface.SelectedTab == tabPageDecode)
            {
                if (gvDecode != null) gvDecode.OnMouseWheel(e);
            }
            else if (tabControlSurface.SelectedTab == tabPageDataView)
            {
                if (gvData != null) gvData.OnMouseWheel(e);
            }
        }
        private void plotPropertyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControlSurface.SelectedTab == tabPageDecode)
            {
                if (gvDecode != null)
                {
                    gvDecode.ShowPlotSettingDialog();
                }
            }
            else if (tabControlSurface.SelectedTab == tabPageDataView)
            {
                if (gvData != null)
                {
                    gvData.ShowPlotSettingDialog();
                }
            }
        }
        private void listViewDecodeResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvDecode.ListView_SelectedIndexChanged();
        }
        private void manualDecodeFidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //String fileFullName = String.Empty;
            //SaveFileDialog dlg = new SaveFileDialog();
            //dlg.Filter = "Text files (*.las)|*.las|All files (*.*)|*.*";
            //if (dlg.ShowDialog() == DialogResult.OK)
            //{
            //    fileFullName = dlg.FileName;
            //}
            //BWLas las = new BWLas(fileFullName);

            //// version, wrap
            //las.Version = 2.0f;
            //las.Wrap = false;
            //las.WellInfoList = new List<InfoSection>();
            //InfoSection infoSection = new InfoSection();

            //las.CurveDataList = null;

            //las.Version = accessDB.Version;
            //las.Wrap = accessDB.Wrap;

            //las.CurveInfoList = BWAccessWellDB.GetCurveInfoFromCurveList(project.MergedDepthDatasetList);
            //las.CurveDataList = BWAccessWellDB.

            //bool rc = accessDB.GetCurveDataList(las.CurveDataList, las.CurveInfoList, config != null, accessDB.DatasetList);

            //double start, stop, step;
            //GetStartStopStep(las.CurveDataList, out start, out stop, out step);
            //las.Start = start;
            //las.Stop = stop;
            //las.Step = step;
            //las.WellInfoList = accessDB.WellInfoList;

            ////unit conversion
            //if (config != null)
            //{
            //    las.ConvertCurveNameUnits(config);
            //}

        }

        //private void splitContainerRealtime_Resize(object sender, System.EventArgs e)
        //{
        //    //float widthRatio = (float)this.Size.Width / originalFormSize.Width;
        //    //float heightRatio = (float)this.Size.Height / originalFormSize.Height;

        //    //originalFormSize = this.Size;

        //    //SizeF scale = new SizeF(widthRatio, heightRatio);
        //    //this.splitContainerRealtime.Scale(scale);
        //    //foreach (Control control in this.splitContainerRealtime.Controls)
        //    //{
        //    //    control.Font = new Font(FontFamily.GenericSansSerif, control.Font.SizeInPoints * heightRatio * widthRatio);
        //    //}            
        //}
        #endregion

        # region tabPageDataView
        private void tabPageDataView_Enter(object sender, System.EventArgs e)
        {
            loadPageDataView();
            this.tabPageDataView_SizeChanged(sender, e);
        }
        private void treeViewProjectData_AfterSelect(object sender, System.Windows.Forms.TreeViewEventArgs e)
        {
            if (gvData != null) gvData.TreeViewProjectData_AfterSelect(sender, e);

        }
        private void loadPageDataView()
        {
            if (gvData != null) gvData.LoadPageDataView();
        }
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (gvData != null) gvData.DeleteSelectedRun();
        }
        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (gvData != null) gvData.ApplyChange();
        }
        private void checkBoxDateTime_CheckedChanged(object sender, EventArgs e)
        {
            if (gvData != null) gvData.DataGridViewProjectData.DisplayDateTime = checkBoxDateTime.Checked;
        }
        private void checkBoxTvd_CheckedChanged(object sender, EventArgs e)
        {
            if (gvData != null) gvData.ChangeDepthType(checkBoxTvd.Checked);
        }

        private void tabPageDataView_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (gvData != null) gvData.Draw();
        }
        private void tabPageDataView_SizeChanged(object sender, System.EventArgs e)
        {
            if (gvData != null) gvData.Resize();
        }
        private void tabPageDataView_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            gvData.OnMouseMove(e);

            BWXYPlot plot = gvData.GetXYPlot(e.Location);
            if (plot != null)
            {
                double x = BWUtility.FormatFloatingNumber(plot.GetXValue(e.Location), 4);
                double y = BWUtility.FormatFloatingNumber(plot.GetYValue(e.Location), 4);

                this.toolStripStatusXY.Text = "X: " + x + ", Y: " + y;

                //if (this.splitContainerDecode.Panel1.ClientRectangle.Contains(e.Location)) this.splitContainerDecode.Panel1.Focus();
                //else this.splitContainerResult.Focus();
            }
        }
        private void tabPageDataView_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            gvData.OnMouseUp(e);
        }
        private void tabPageDataView_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            gvData.OnMouseDown(e);
        }
        //private void tabPageDataView_MouseWheel(object sender, System.Windows.Forms.MouseEventArgs e)
        //{
        //    gvData.OnMouseWheel(e);
        //}
        #endregion

        # region File
        private void OnNewProject(object sender, EventArgs e)
        {
            if (project != null)
            {
                String msg = MyStrings.String_Save_current_project;
                String title = MyStrings.String_Save_Project;
                DialogResult dr = MessageBox.Show(msg, title,
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1") + "   " + MyStrings.String_Project_data_is_being_saved;
                    SaveProject();
                    //this.Text = Regex.Split(this.Text, "  ")[0].ToString();
                    this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
                }
                else if (dr == DialogResult.Cancel)
                {
                    return;
                }
            }

            BWNewProjectDlg dlg = new BWNewProjectDlg();
            dlg.ProjectFolder = projectsDirectory;
            dlg.InitialDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                String projectName = dlg.ProjectName;
                currentWorkingDirectory = dlg.ProjectFolder;
                String fullFilename = Path.Combine(currentWorkingDirectory, projectName) + ".lwddb";
                project = new BWProject(projectName, currentWorkingDirectory);
                project.ProjectSettings.LengthUnit = dlg.LengthUnit;
                project.ProjectSettings.SonicUnit = dlg.SonicUnit;
                project.ProjectSettings.ProjectVersion = 3.0f;
                Unit unit = new Unit(project.ProjectSettings.LengthUnit);
                this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
                enableMenuStripItems(true);
                realtime.TimeDepthObj.EncoderSettings.Initial();
                realtime.TimeDepthObj.HookloadSettings.Initial();
                realtime.MudPressureObj.StandpipeSettings.Initial();
                gvData = new BWGraphViewData(this.splitContainerDataGraphView.Panel2);
                gvData.Project = project;
                gvData.TreeViewProjectData = treeViewProjectData;
                gvData.DataGridViewProjectData = dataGridViewProjectData;
                dataGridViewProjectData.DataSource = null;
                SaveProject();
                OpenProject(fullFilename);
            }
        }

        private void OnOpenProject(object sender, EventArgs e)
        {
            if (project != null)
            {
                //DialogResult dr = MessageBox.Show("Save current project?", "Save Project",
                //    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                //String msg = ResourceManager.GetString("String_Save_current_project");
                //String title = ResourceManager.GetString("String_Save_Project");
                String msg = MyStrings.String_Save_current_project;
                String title = MyStrings.String_Save_Project;
                DialogResult dr = MessageBox.Show(msg, title,
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1") + "   " + MyStrings.String_Project_data_is_being_saved;
                    SaveProject();
                    this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
                    //this.Text = Regex.Split(this.Text, "  ")[0].ToString();
                }
                else if (dr == DialogResult.Cancel)
                {
                    return;
                }
            }

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.InitialDirectory = this.projectsDirectory;
            dlg.Filter = "LWD project DB files (*.lwddb)|*.lwddb|LWD project files (*.lwdprj)|*.lwdprj";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                OpenProject(dlg.FileName);

                enableMenuStripItems(true);
            }
        }

        private void OnSaveProject(object sender, EventArgs e)
        {
            if (project == null) return;
            this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1") + "   " + MyStrings.String_Project_data_is_being_saved;
            if (SaveProject() == false)
            {
                this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
                return;
            }
            currentWorkingDirectory = lwdSurfaceSettings.CurrentWorkingDirectory;
            lastProjectName = lwdSurfaceSettings.LastProjectName;
            String fileFullName = String.Empty;
            fileFullName = Path.Combine(currentWorkingDirectory, lastProjectName) + ".lwddb";

            if (File.Exists(fileFullName) == true)
            {
                File.Copy(fileFullName, currentWorkingDirectory + "\\" + lastProjectName + "-" + System.DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss") + ".lwddb");
            }
            //this.Text = Regex.Split(this.Text, "  ")[0].ToString();
            this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
            String mesge = MyStrings.String_Data_is_saved_successfully;
            MessageBox.Show(mesge, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (tabControlSurface.Visible)
            {
                //DialogResult dr = MessageBox.Show("Save project?", "Exit",
                //    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                //String msg = ResourceManager.GetString("String_Save_project2");
                //String title = ResourceManager.GetString("String_Exit");
                String msg = MyStrings.String_Save_project2;
                String title = MyStrings.String_Exit;
                DialogResult dr = MessageBox.Show(msg, title,
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    //this.OnSaveProject(this, e);
                    this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1") + "   " + MyStrings.String_Project_data_is_being_saved;
                    if (SaveProject() == false)
                    {
                        this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
                        return;
                    }
                    //this.Text = Regex.Split(this.Text, "  ")[0].ToString();
                    this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
                    String mesge = MyStrings.String_Data_is_saved_successfully;
                    MessageBox.Show(mesge, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (dr == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }

            base.OnClosing(e);
        }

        private void exportRealtimeDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ExportRealtimeData();

            if (gvData != null) gvData.LoadPageDataView();
        }

        private void exportMemoryDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ExportMemoryData();

            if (gvData != null) gvData.LoadPageDataView();
        }

        private void exportTimeDepthCurveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ExportTimeDepth();

            if (gvData != null) gvData.LoadPageDataView();
        }

        private void importRealtimeDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ImportRealtimeData();

            if (gvData != null) gvData.LoadPageDataView();
        }

        private void importMemoryDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ImportMemoryData();

            if (gvData != null) gvData.LoadPageDataView();
        }

        private void importTimeDepthCurveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ImportTimeDepth();

            if (gvData != null) gvData.LoadPageDataView();
        }

        private void exportToLASFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BWDataset dataset = processMemoryCurves(project.MergedDepthDatasetList);
            if (dataset == null || dataset.TotalRecords == 0) return;

            double[] data = null;
            int totalRecords = 0;
            dataset.GetData(out totalRecords, out data);

            SaveFileDialog dlg = new SaveFileDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                BWFile.SaveDataToFile(data, dataset.TotalColumns, dlg.FileName);
            }
        }

        private void logPrintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BWLogPrint frm = new BWLogPrint();
            frm.Show();
        }

        private BWDataset processMemoryCurves(List<BWDataset> datasetList)
        {
            if (datasetList == null || datasetList.Count == 0) return null;

            double startDepth = datasetList[0].StartDepth;
            double endDepth = datasetList[0].EndDepth;
            double step = 0.1;      // 0.1 m

            BWDataset processedDataset = new BWDataset();
            processedDataset.Name = "ProcessedMemoryCurves";
            int totalColumns = 6;              // 4 res [H12P, H34A, L12A, L34P], 1 ga, 1 depth
            processedDataset.TotalColumns = totalColumns;
            List<BWDataPoint> dpList = new List<BWDataPoint>();

            // loop through depth
            for (double depth = startDepth; depth < endDepth; depth += step)
            {
                double[] dataLine = new double[totalColumns];
                dataLine[0] = depth;
                // loop through dataset
                int colIndex = 0;
                for (int j = 0; j < datasetList.Count; j++)
                {
                    BWDataset dataset = datasetList[j];
                    if (String.Compare(dataset.Name, "H12P_CT") != 0 &&
                        String.Compare(dataset.Name, "H34A_CT") != 0 &&
                        String.Compare(dataset.Name, "L12A_CT") != 0 &&
                        String.Compare(dataset.Name, "L34P_CT") != 0 &&
                        String.Compare(dataset.Name, "GA") != 0) continue;

                    colIndex++;

                    double sum = 0;
                    int count = 0;
                    // check dataset depth, calc average
                    for (int i = 0; i < dataset.TotalRecords; i++)
                    {
                        if (dataset[i, 0] < depth - 0.001) continue;
                        else if (dataset[i, 0] > depth + 0.001) break;
                        else
                        {
                            sum += dataset[i, 1];
                            count++;
                        }
                    }

                    if (count > 0) dataLine[colIndex] = sum / count;
                    else dataLine[colIndex] = BWDataset.NO_READING;
                }

                BWDataPoint dp = new BWDataPoint(dataLine);
                dpList.Add(dp);
            }

            processedDataset.SetData(dpList);

            return processedDataset;
        }

        # endregion

        #region Edit
        private void projectSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BWProjectSettingsDlg dlg = new BWProjectSettingsDlg();
            dlg.ProjectSettings = project.ProjectSettings;
            if (dlg.ShowDialog() == DialogResult.OK)
            {   // ensure load the rawDataset and timeDepthDataset if not realtime
                if (project.ProjectSettings.IsRealTime == false)
                {
                    project.Load();

                    // refresh gvDecode
                    if (gvDecode != null)
                    {
                        //gvDecode.DecodeSettings = project.DecodeSettings;
                        gvDecode.DatasetRaw = project.TimePulseDataset;
                        gvDecode.Load();
                    }
                }
            }
        }

        private void decodeSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null) return;

            BWDecodeSettingsDlg dlg = new BWDecodeSettingsDlg();
            dlg.DecodeSettings = project.DecodeSettings;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                project.DecodeSettings = dlg.DecodeSettings;
                if (gvDecode != null)
                {
                    gvDecode.DecodeSettings = project.DecodeSettings;
                    // reset decode settings won't cause decode from beginning, only affect decoding afterward
                    //gvDecode.Load();
                }

                if (realtime != null)
                {
                    realtime.ChangeRTResCurveName();
                }
            }
        }

        private void editDataFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BWDataConfigureDlg dlg = new BWDataConfigureDlg();
            if (project != null && project.DecodeSettings != null && project.DecodeSettings.ToolSettings != null)
            {
                dlg.UftDataFileFullName = project.DecodeSettings.ToolSettings.UftFileName;
                dlg.TelFidFileFullName = project.DecodeSettings.ToolSettings.TelFileName;
            }

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                project.DecodeSettings.ToolSettings.UftFileName = dlg.UftDataFileFullName;
                project.DecodeSettings.ToolSettings.TelFileName = dlg.TelFidFileFullName;
            }
        }

        private void dataProcessingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null) return;

            BWDataProcessingDlg dlg = new BWDataProcessingDlg();
            dlg.DatasetList = project.MergedDepthDatasetList;
            dlg.GvData = gvData;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
            }
        }

        private void processResistivityDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null || project.MergedDepthDatasetList == null || gvData == null) return;
            List<BWDataset> datasetList = project.MergedDepthDatasetList;
            BWNSRtTables.BWRtTables.ToolSize = project.DecodeSettings.ToolSettings.ToolSize;
            BWGraphViewData.AirHangCorrectionAndApplyConversionChart(datasetList, project.DecodeSettings.ToolSettings.AirHangData8, project.DecodeSettings.ResCali);
            gvData.BoreholeCorrection(datasetList, project.MergedTemperatureDataset, project.DecodeSettings.ToolSettings.AirHangData8, project.DecodeSettings.ResCali);
            // resistivity calibration is moved from resistivity to phase/attenuation
            //BWGraphViewData.ResistivityCalibration(datasetList, project.DecodeSettings.SurfaceSettings);
            //BWGraphViewData.CalibrationGamma(datasetList, project.DecodeSettings.SurfaceSettings);

            gvData.RefreshPlots();
        }

        private void reProcessGammaDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null || project.MergedDepthDatasetList == null || gvData == null) return;
            List<BWDataset> depthDatasetList = project.MergedDepthDatasetList;
            double ga_avg = BWGraphViewData.GetAverageGamma(depthDatasetList, project.DecodeSettings);
            if (ga_avg > 60)
            {
                DialogResult dr = MessageBox.Show("Are you sure to restore  and re-process the Gamma ?", "",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    BWGraphViewData.RestoreGammaCorrection(depthDatasetList, project.DecodeSettings);
                    BWGraphViewData.GammaCorrection2(depthDatasetList, project.DecodeSettings);

                }
                else if (dr == DialogResult.No)
                {
                    return;
                }
            }
            else
            {
                BWGraphViewData.GammaCorrection2(depthDatasetList, project.DecodeSettings);
            }
            gvData.DatasetList = depthDatasetList;
            gvData.Load();
            gvData.RefreshPlots();

        }
        #endregion

        # region View
        private void fullViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControlSurface.SelectedTab == tabPageDecode)
            {
                if (gvDecode != null) gvDecode.FullView();
            }
            else if (tabControlSurface.SelectedTab == tabPageDataView)
            {
                if (gvData != null) gvData.FullView();
            }
        }

        //private void drillingMonitorToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    if (project == null) return;

        //    drillingMonitorDlg = new BWDrillingMonitorDlg();

        //    drillingMonitorDlg.FormClosed += new FormClosedEventHandler(drillingMonitorDlg_FormClosed);
        //    drillingMonitorDlg.Show();
        //    this.drillingMonitorToolStripMenuItem.Enabled = false;
        //}

        private void directionalResistivityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openDirResDlg(sender, new BWEventArgs(BWEventNumber.Update));
        }

        private void openDirResDlg(object sender, BWEventArgs be)
        {
            if (project == null) return;
            // if already shown, do nothing
            if (dirResDlg != null && this.directionalResistivityToolStripMenuItem.Enabled == false) return;

            if (dirResDlg == null) dirResDlg = new BWDirResDlg();
            dirResDlg.Project = project;

            dirResDlg.MD = this.realtime.CurrentMD;
            dirResDlg.BitMD = this.realtime.TimeDepthObj.CurrentDepthSettings.CurrentBitMD;
            dirResDlg.SensorMD = dirResDlg.BitMD - (project.DecodeSettings.AprDist2Bit + 0.28);
            dirResDlg.Temperature = project.GetTemperature(dirResDlg.SensorMD);

            dirResDlg.FormClosed += new FormClosedEventHandler(dirResDlg_FormClosed);
            dirResDlg.Show();
            this.directionalResistivityToolStripMenuItem.Enabled = false;

            //gvDecode.DirResDataUpdated += new BWEvent(dirResDlg.DatasetChanged);
        }
        # endregion

        # region Tools
        //private void realtimeToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    if (project == null) return;

        //    realtimeDlg = new BWRealtimeDlg();

        //    realtimeDlg.Project = project;
        //    realtimeDlg.GvData = gvData;
        //    realtimeDlg.FormClosed += new FormClosedEventHandler(realtimeDlg_FormClosed);
        //    realtimeDlg.RawDatasetChanged += new BWEvent(realtimeDlg_RawDatasetChanged);
        //    realtimeDlg.RestartRealtime += new BWEvent(realtimeDlg_RestartRealtime);
        //    realtimeDlg.StopRealtime += new BWEvent(realtimeDlg_StopRealtime);
        //    realtimeDlg.PumpOn += new BWEvent(realtimeDlg_PumpOn);
        //    realtimeDlg.PumpOff += new BWEvent(realtimeDlg_PumpOff);
        //    realtimeDlg.Show();
        //    this.realtimeToolStripMenuItem.Enabled = false;

        //    gvDecode.DecodedDataUpdated += new BWEvent(realtimeDlg.DecodedDataUpdated);
        //}

        private void memoryProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null) return;

            memoryProcDlg = new BWMemoryProcessDlg();

            memoryProcDlg.Project = project;
            memoryProcDlg.GvData = gvData;
            memoryProcDlg.FormClosed += new FormClosedEventHandler(memoryProcDlg_FormClosed);
            memoryProcDlg.MemoryDataChanged += new BWEvent(memoryProcDlg_MemoryDataChanged);
            memoryProcDlg.Show();
            this.memoryProcessToolStripMenuItem.Enabled = false;
        }

        private void surveyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null) return;

            surveyDlg = new BWSurveyDlg();

            surveyDlg.Project = project;
            surveyDlg.FormClosed += new FormClosedEventHandler(surveyDlg_FormClosed);
            //surveyDlg.SurveyDataChanged += new BWEvent(surveyDlg_SurveyDataChanged);
            surveyDlg.Show();
            this.surveyToolStripMenuItem.Enabled = false;
        }

        private void realtimeDlg_RestartRealtime(object sender, BWEventArgs e)
        {
            //DateTime startTime = DateTime.Now;

            //if (project != null)
            //{
            //    project.PumpOn(startTime);
            //}

            //if (gvDecode != null)
            //{
            //    BWGraphViewDecode.SignalStartTime = startTime;
            //    gvDecode.InitialDecode();
            //}
        }

        private void realtimeDlg_RawDatasetChanged(object sender, BWEventArgs e)
        {
            if (gvDecode != null)
            {
                gvDecode.RealtimeDecodedData.MD = e.MD;
                gvDecode.RealtimeDecodedData.PP = (e.Data == null || e.Data.Length == 0) ? BWDataset.NO_READING : e.Data[0];
                gvDecode.RealtimeDecodedData.BitMD = (e.Data == null || e.Data.Length <= 1) ? BWDataset.NO_READING : e.Data[1];
                if (BWGraphViewDecode.DecodingState == BWNSMPTDecode.BWEnumDecodingState.Start ||
                    BWGraphViewDecode.DecodingState == BWNSMPTDecode.BWEnumDecodingState.End) processRawData();

                // to prevent draw plot twice
                gvDecode.ParentControl.Invalidate();
            }
        }

        private void realtimeDlg_StopRealtime(object sender, BWEventArgs e)
        {
            //DateTime stopTime = DateTime.Now;

            //if (project != null)
            //{
            //    project.PumpOff(stopTime);
            //}
        }

        private void realtimeDlg_PumpOn(object sender, BWEventArgs e)
        {
            DateTime startTime = DateTime.Now;

            if (project != null)
            {
                project.PumpOn(startTime);
            }

            if (gvDecode != null)
            {
                BWGraphViewDecode.SignalStartTime = startTime;
                gvDecode.InitialDecode();

                // clean up gvDecode.RealtimeDecodedData
                gvDecode.RealtimeDecodedData = new BWDecodedRealtimeData();
                gvDecode.RealtimeDecodedData.Initial();

                gvDecode.RealtimeDecodedData.LastUpdateTime = (int)BWConverter.DateTimeToSeconds(startTime);
                gvDecode.RealtimeDecodedData.Message = "Pump on";
                updateDrillingMonitor();
                //gvDecode.DecodedPlot.DecodeResultList.Clear();
                //gvDecode.DecodedPlot.RemoveDataset("Filtered Data");
                //gvDecode.DecodedPlot.RemoveDataset("Correlated Data");
            }
        }

        private void realtimeDlg_PumpOff(object sender, BWEventArgs e)
        {
            DateTime stopTime = DateTime.Now;

            if (project != null)
            {
                project.PumpOff(stopTime);
            }

            if (gvDecode != null)
            {
                gvDecode.RealtimeDecodedData.Message = "Pump off";
                updateDrillingMonitor();
            }
        }

        private void memoryProcDlg_MemoryDataChanged(object sender, BWEventArgs e)
        {
            if (gvData != null)
            {
                gvData.DatasetList = project.MergedDepthDatasetList;
                gvData.Load();
                //gvData.ParentControl.Invalidate();
                gvData.Draw();
            }
        }

        private void readTimeDepthFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project != null) project.ReadDateTimeDepthFile();
        }

        private void witsSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //BWTCPIPSettingsDlg dlg = new BWTCPIPSettingsDlg();
            //if (project.WitsTcpIp != null)
            //{
            //    dlg.Server = project.WitsTcpIp.Server;
            //    dlg.Port = project.WitsTcpIp.Port;
            //}

            //if (dlg.ShowDialog() == DialogResult.OK)
            //{
            //    if (project == null) return;

            //    project.WitsTcpIp = new BWTCPIP(dlg.Server, dlg.Port);
            //}

            BWWitsSettingsDlg dlg = new BWWitsSettingsDlg();
            if (project.Wits == null) project.Wits = new BWWits();

            dlg.WitsSettings = project.Wits.WitsSettings;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                project.Wits.WitsSettings = dlg.WitsSettings;
            }
        }
        # endregion

        # region Help
        private void resistivityCalibrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (project == null ||
                project.DecodeSettings == null ||
                project.DecodeSettings.ToolSettings == null)
            {
                MessageBox.Show("Project's ToolSettings is null!");
                return;
            }

            //BWResData resData = new BWResData(project.DecodeSettings.ToolSettings.AirHangData32);
            //BWResistivityCalibrationDlg dlg = new BWResistivityCalibrationDlg(resData.Compensated);
            BWResistivityCalibrationDlg dlg = new BWResistivityCalibrationDlg(project.DecodeSettings.ToolSettings.AirHangData8);
            BWNSRtTables.BWRtTables.ToolSize = project.DecodeSettings.ToolSettings.ToolSize;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                //if (gvData != null)
                //{
                //    gvData.SetResistivityCalibration(dlg.ResCalib);
                //}
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String msg = String.Empty;
            String text = String.Empty;
            //text = ResourceManager.GetString("String_Company_Name");
            text = MyStrings.String_Company_Name;
            msg += text + ": \t\t" + Application.CompanyName;
            //text = ResourceManager.GetString("String_Product_Name");
            text = MyStrings.String_Product_Name;
            msg += "\n" + text + ": \t\t" + Application.ProductName;
            //text = ResourceManager.GetString("String_Product_Version");
            text = MyStrings.String_Product_Version;
            msg += "\n" + text + ": \t\t" + Application.ProductVersion;

            String progFileFullName = Application.ExecutablePath;
            //DateTime dt = new DateTime();
            if (File.Exists(progFileFullName) == true)
            {
                FileInfo fi = new FileInfo(progFileFullName);
                //msg += "\nProduct Creation Time: " + fi.CreationTime;
                //msg += "\nProduct Last Access Time: " + fi.LastAccessTime;
                //text = ResourceManager.GetString("String_Product_Last_Write_Time");
                text = MyStrings.String_Product_Last_Write_Time;
                msg += "\n" + text + ": \t" + fi.LastWriteTime;
            }

            MessageBox.Show(msg);
        }
        # endregion

        //private void realtimeDlg_FormClosed(object sender, FormClosedEventArgs e)
        //{
        //    gvDecode.DecodedDataUpdated -= new BWEvent(realtime.DecodedDataUpdated); 
        //    this.realtimeToolStripMenuItem.Enabled = true;
        //}
        private void memoryProcDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.memoryProcessToolStripMenuItem.Enabled = true;
        }
        //private void drillingMonitorDlg_FormClosed(object sender, FormClosedEventArgs e)
        //{
        //    this.drillingMonitorToolStripMenuItem.Enabled = true;
        //    drillingMonitorDlg = null;
        //}
        private void dirResDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            gvDecode.DirResDataUpdated -= new BWEvent(dirResDlg.DatasetChanged);
            this.directionalResistivityToolStripMenuItem.Enabled = true;
            dirResDlg = null;
        }
        private void surveyDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.surveyToolStripMenuItem.Enabled = true;
        }

        private void OpenProject_Orig(String fileFullName)
        {
            String projectName = Path.GetFileNameWithoutExtension(fileFullName);
            currentWorkingDirectory = Path.GetDirectoryName(fileFullName);

            //// XML deserialization
            //TextReader tr = new StreamReader(fileFullName);
            //XmlSerializer serializer = new XmlSerializer(typeof(BWSerialization));
            //try
            //{
            //    SerialObject = (BWSerialization)serializer.Deserialize(tr);
            //}
            //catch (SerializationException se)
            //{
            //    String debugMsg = "Error: BWLWDSurface::OpenProject(): " + se.Message;
            //    BWUtility.DebugLog(debugMsg);
            //}
            //finally
            //{
            //    tr.Close();
            //}

            // Binary deserialization
            Stream stream = new FileStream(fileFullName, FileMode.Open);
            BinaryFormatter formatter = new BinaryFormatter();

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Cursor.Show();

                //System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
                SerialObject = (BWSerialization)formatter.Deserialize(stream);
                //sw.Stop();
                //System.Diagnostics.Debug.WriteLine("Deserialize: " + sw.Elapsed);

                project = SerialObject.Project;

                // load raw data, and currently also load correlated data
                if (project.ProjectSettings == null) project.ProjectSettings = new BWProjectSettings();
                project.ProjectSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                project.ProjectSettings.ProjectName = projectName;
                project.Load();

                // link realtime with project
                if (realtime != null)
                {
                    realtime.Project = project;
                    realtime.Load();        // link realtime's time pulse dataset with project's time pulse dataset
                }

                // refresh gvDecode
                if (gvDecode != null)
                {
                    gvDecode.DecodeSettings = project.DecodeSettings;
                    gvDecode.DatasetRaw = project.TimePulseDataset;
                    gvDecode.Load();
                }

                if (gvData != null)
                {
                    gvData.Project = project;
                    gvData.Load();
                }

                //this.Text = "Bitswave LWD Data Acquisition - " + project.ProjectSettings.ProjectName;
                //this.Text = ResourceManager.GetString("String_MainWindow_Title") + project.ProjectSettings.ProjectName;
                this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                stream.Close();
                stream.Dispose();
                Cursor.Current = Cursors.Default;
                Cursor.Show();
            }
        }

        private void OpenProject(String fileFullName)
        {
            String projectName = Path.GetFileNameWithoutExtension(fileFullName);
            currentWorkingDirectory = Path.GetDirectoryName(fileFullName);
            String extension = Path.GetExtension(fileFullName);

            if (String.Compare(extension, ".lwdprj", true) == 0)
            {   // binary format
                // Binary deserialization
                Stream stream = new FileStream(fileFullName, FileMode.Open);
                BinaryFormatter formatter = new BinaryFormatter();

                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    Cursor.Show();

                    //System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
                    SerialObject = (BWSerialization)formatter.Deserialize(stream);
                    //sw.Stop();
                    //System.Diagnostics.Debug.WriteLine("Deserialize: " + sw.Elapsed);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
                finally
                {
                    stream.Close();
                    stream.Dispose();
                    Cursor.Current = Cursors.Default;
                    Cursor.Show();
                }

                project = SerialObject.Project;
                if (project.ProjectSettings == null) project.ProjectSettings = new BWProjectSettings();
                project.ProjectSettings.RawDataFileFullName = project.ProjectSettings.RawDataFileFullName == null ? "" : project.ProjectSettings.RawDataFileFullName;
                project.ProjectSettings.TimeDepthFileFullName = project.ProjectSettings.TimeDepthFileFullName == null ? "" : project.ProjectSettings.TimeDepthFileFullName;
                // load raw data, and currently also load correlated data

                project.ProjectSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                project.ProjectSettings.ProjectName = projectName;
                project.Load();
            }
            else if (String.Compare(extension, ".lwddb", true) == 0)
            {   // access db format
                project = new BWProject(projectName, currentWorkingDirectory);
                try
                {
                    project.LoadFromDB(fileFullName);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
                finally
                {
                }
                project.ProjectSettings.ProjectName = projectName;
            }
            BWUtility.UseNewTransmissionFormat = project.ProjectSettings.UseNewTransmissionFormat;
            BWUtility.UseNewPhaseLimit = project.ProjectSettings.UseNewPhaseLimit;
            // link realtime with project
            if (realtime != null)
            {
                realtime.Project = project;
                realtime.Load();        // link realtime's time pulse dataset with project's time pulse dataset
            }

            // refresh gvDecode
            if (gvDecode != null)
            {
                gvDecode.DecodeSettings = project.DecodeSettings;
                gvDecode.DatasetRaw = project.TimePulseDataset;
                gvDecode.Load();
            }

            if (gvData != null)
            {
                gvData.Project = project;
                gvData.Load();
            }

            //this.Text = "Bitswave LWD Data Acquisition - " + project.ProjectSettings.ProjectName;
            //this.Text = ResourceManager.GetString("String_MainWindow_Title") + project.ProjectSettings.ProjectName;
            this.Text = MyStrings.String_MainWindow_Title + " - " + project.ProjectSettings.ProjectName + " v" + project.ProjectSettings.ProjectVersion.ToString("F1");
        }

        private bool SaveProject_Orig()
        {
            // save current project
            if (project == null) return false;

            //// project version = 1.0
            //project.ProjectSettings.ProjectVersion = float.Parse(Application.ProductVersion);

            /// Serialization code
            SerialObject = new BWSerialization();

            SerialObject.Project = project;

            //// XML serialization
            //TextWriter tw = new StreamWriter(project.FullFileName);
            //XmlSerializer serializer = new XmlSerializer(typeof(BWSerialization));
            //try
            //{
            //    serializer.Serialize(tw, SerialObject);
            //}
            //catch (SerializationException se)
            //{
            //    String debugMsg = "Error: BWLWDSurface::OnSaveProject(): " + se.Message;
            //    BWUtility.DebugLog(debugMsg);
            //}
            //finally
            //{
            //    tw.Close();
            //}

            // Binary Serialization
            Stream stream = new FileStream(project.ProjectFileName, FileMode.Create);
            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                formatter.Serialize(stream, SerialObject);

                //String debugMsg = "Info: BWLWDSurface::SaveProject(): " + "Project saved!";
                //BWUtility.DebugLog(debugMsg);
            }
            catch (SerializationException se)
            {
                //String debugMsg = "Error: BWLWDSurface::SaveProject(): " + se.Message;
                //BWUtility.DebugLog(debugMsg);

                return false;
            }
            finally
            {
                stream.Close();
                stream.Dispose();
            }

            // save lwdSurfaceSettings
            if (lwdSurfaceSettings != null)
            {
                lwdSurfaceSettings.LastProjectName = project.ProjectSettings.ProjectName;
                lwdSurfaceSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                lwdSurfaceSettings.MainForm.Location = Location;
                lwdSurfaceSettings.MainForm.Size = Size;
                lwdSurfaceSettings.Save();
            }

            // save project's merged time depth
            project.ExportTimeDepth();

            return true;
        }

        private bool SaveProject()
        {
            // save current project
            if (project == null) return false;

            // project version = 3.0
            //project.ProjectSettings.ProjectVersion = 3.0f;
            if (project.RealtimeSettings == null)
                project.RealtimeSettings = new BWRealtimeSettings();
            project.RealtimeSettings.EncoderSettings = realtime.TimeDepthObj.EncoderSettings;
            project.RealtimeSettings.HookloadSettings = realtime.TimeDepthObj.HookloadSettings;
            project.RealtimeSettings.StandpipeSettings = realtime.MudPressureObj.StandpipeSettings;
           bool value= project.SaveToDB();
           if (value == false) return value;
            // save lwdSurfaceSettings
            if (lwdSurfaceSettings != null)
            {
                lwdSurfaceSettings.DocVersion = "2.0";
                lwdSurfaceSettings.LastProjectName = project.ProjectSettings.ProjectName;
                lwdSurfaceSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                lwdSurfaceSettings.MainForm.Location = Location;
                lwdSurfaceSettings.MainForm.Size = Size;
                lwdSurfaceSettings.RecentDrillerDisplayMessages = realtime.recentDrillerDisplayMsgs;
                lwdSurfaceSettings.Save();
            }

            // save project's merged time depth
            project.ExportTimeDepth();

            return true;
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            //test();
            //BWNSMPTDecode.CombinatorialEncoding.Test();
            //if (gvDecode.DirResDataUpdated != null)
            //{
            //    BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
            //    gvDecode.DirResDataUpdated(this, be);
            //}

            if (gvDecode == null) return;

            gvDecode.InitialDecode();

            processRawData();

            // it didn't refresh
            gvDecode.Draw();
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            if (BWGraphViewDecode.DecodingState != BWNSMPTDecode.BWEnumDecodingState.Pause)
            {
                // mptDecode's decodingState to Pause
                BWGraphViewDecode.DecodingState = BWNSMPTDecode.BWEnumDecodingState.Pause;
            }
            else
            {   // continue decoding
                if (gvDecode != null) gvDecode.Decode();
            }
        }

        private void checkBoxAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            if (gvDecode != null) gvDecode.AutoScroll = checkBoxAutoScroll.Checked;
        }

        /// <summary>
        /// includes:
        /// 0. gvDecode.Decode() and gvDecode.SeparateDecodedResults() - gets timeDatasetList, containing a few time-based data 
        /// 1. gvData.ApplyDepthSystem() - converts timeDatasetList to depthDatasetList
        /// 2. append time-depth dataset to project.MergedTimeDepthDataset
        /// 3. process resistivity data, air-hang, borehole correction
        /// 4. resistivity and gamma data calibration
        /// 5. export depthDatasetList to realtime database
        /// 6. append depthDatasetList to project.MergedDepthDatasetList
        /// 7. gvData.Load() -- display
        /// </summary>
        private void processRawData()
        {
            if (project == null || project.ProjectSettings == null) return;
            if (gvDecode == null) return;
            if (gvData == null) return;
            if (realtime == null) return;

            if (project.ProjectSettings.IsRealTime == true)
            {
                if (BWRealtime.IsPumpOn == true)
                {
                    //System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();                    

                    gvDecode.Decode();

                    //BWUtility.DebugLog("BWLWDSurface::processRawData(): 1. Decode: " + sw.ElapsedMilliseconds);

                    // separate decoded results into datasetList, which are time-based
                    List<BWDataset> timeDatasetList = gvDecode.SeparateDecodedResults();
                    BWDatasetUtility.Merge(project.TimeDatasetList, timeDatasetList, BWDataMergeOption.append);
                    updateDrillingMonitor();

                    //BWUtility.DebugLog("BWLWDSurface::processRawData(): 2. updateDrillingMonitor: " + sw.ElapsedMilliseconds);
                    if (gvData != null && project.TimeDepthDataset != null)
                    {
                        // 1. Convert time-based datasets to depth-based datasets, adjust depth shift for all datasets
                        List<BWDataset> depthDatasetList = BWGraphViewData.ApplyDepthSystem(timeDatasetList,
                            project.TimeDepthDataset, project.DecodeSettings);
                        BWDatasetUtility.Merge(project.DepthDatasetList, depthDatasetList, BWDataMergeOption.append);
                        //BWUtility.DebugLog("BWLWDSurface::processRawData(): 3. ApplyDepthSystem: " + sw.ElapsedMilliseconds);

                        // 2. append time-depth dataset to project.MergedTimeDepthDataset
                        int startTime = (int)BWConverter.DateTimeToSeconds(BWGraphViewDecode.SignalStartTime);
                        BWDataset timeDepthDataset = new BWDataset(project.TimeDepthDataset);
                        if (timeDepthDataset != null && timeDepthDataset.TotalRecords > 0)
                        {
                            List<BWDataPoint> dpList = timeDepthDataset.GetData();
                            foreach (BWDataPoint dp in dpList) dp[0] += startTime;
                        }
                        timeDepthDataset = BWProject.AddColumnsToTimeDepthDataset(timeDepthDataset, realtime.OnBottom, false);
                        BWDatasetUtility.Merge(project.MergedTimeDepthDataset, timeDepthDataset, BWDataMergeOption.append);
                        //BWUtility.DebugLog("BWLWDSurface::processRawData(): 4. append time-depth: " + sw.ElapsedMilliseconds);

                        // 3. process resistivity data
                        // 3.1. air hang correction and apply conversion chart
                        //double[] airHang = project.DecodeSettings.ToolSettings.AirHangData32;
                        double[] airHang = project.DecodeSettings.ToolSettings.AirHangData8;
                        BWNSRtTables.BWRtTables.ToolSize = project.DecodeSettings.ToolSettings.ToolSize;
                        BWGraphViewData.AirHangCorrectionAndApplyConversionChart(depthDatasetList, airHang, project.DecodeSettings.ResCali);

                        // 3.2. borehole correction
                        BWSurfaceSettings surfaceSettings = project.DecodeSettings.SurfaceSettings;
                        gvData.CreateBoreholeCorrectionObject();
                        gvData.BoreholeCorrection(depthDatasetList, project.MergedTemperatureDataset, airHang, project.DecodeSettings.ResCali);
                        //BWUtility.DebugLog("BWLWDSurface::processRawData(): 5. CT and BC: " + sw.ElapsedMilliseconds);

                        // 4. calibration gamma data, resistivity calibration is done in AirHangCorrectionAndApplyConversionChart() and BoreholeCorrection()
                        //BWGraphViewData.ResistivityCalibration(depthDatasetList, surfaceSettings);
                        BWGraphViewData.GammaCorrection2(depthDatasetList, project.DecodeSettings);

                        // 5. export to realtime database and wits export through Tcp/Ip
                        project.ExportToRealtimeDatabase(depthDatasetList);
                        double bitMD = gvDecode.RealtimeDecodedData.BitMD;
                        project.WitsExport(bitMD, depthDatasetList);
                        //BWUtility.DebugLog("BWLWDSurface::processRawData(): 6. calib and export: " + sw.ElapsedMilliseconds);

                        // 6. append the depth-based datasets to project.MergedDepthDatasetList
                        depthDatasetList = BWProject.AddColumnsToDepthDatasetList(depthDatasetList, realtime.OnBottom, false);
                        BWDatasetUtility.Merge(project.MergedDepthDatasetList, depthDatasetList, BWDataMergeOption.append);
                        //BWUtility.DebugLog("BWLWDSurface::processRawData(): 7. append depth datasets: " + sw.ElapsedMilliseconds);

                        // 7. refresh gvData datagridview and plots
                        gvData.DatasetList = project.MergedDepthDatasetList;
                        gvData.Load();
                        gvData.RefreshPlots();
                        //BWUtility.DebugLog("BWLWDSurface::processRawData(): 8. gvData load and refreshPlots: " + sw.ElapsedMilliseconds);

                        // 8. refresh DirResDlg
                        updateDirRes();
                    }

                    checkWitsStatus();
                }
                else
                {
                    updateDrillingMonitor();
                }
            }
            else
            {   // not real time. to be deleted
                gvDecode.Decode();

                // separate decoded results into datasetList, which are time-based
                List<BWDataset> timeDatasetList = gvDecode.SeparateDecodedResults();

                if (gvData != null && project.TimeDepthDataset != null)
                {
                    // Convert time-based datasets to depth-based datasets, adjust depth shift for all datasets
                    List<BWDataset> depthDatasetList = BWGraphViewData.ApplyDepthSystem(timeDatasetList,
                        project.TimeDepthDataset, project.DecodeSettings);

                    // append the depth-based datasets to project.DepthDatasetList
                    BWDatasetUtility.Merge(project.MergedDepthDatasetList, depthDatasetList, BWDataMergeOption.append);

                    // process resistivity data
                    // air hang correction and apply conversion chart
                    //double[] airHang = project.DecodeSettings.ToolSettings.AirHangData32;
                    double[] airHang = project.DecodeSettings.ToolSettings.AirHangData8;
                    BWNSRtTables.BWRtTables.ToolSize = project.DecodeSettings.ToolSettings.ToolSize;
                    BWGraphViewData.AirHangCorrectionAndApplyConversionChart(project.MergedDepthDatasetList, airHang, project.DecodeSettings.ResCali);

                    // borehole correction
                    BWSurfaceSettings surfaceSettings = project.DecodeSettings.SurfaceSettings;
                    gvData.CreateBoreholeCorrectionObject();
                    gvData.BoreholeCorrection(project.MergedDepthDatasetList, project.MergedTemperatureDataset, airHang, project.DecodeSettings.ResCali);

                    gvData.DatasetList = project.MergedDepthDatasetList;
                    gvData.Load();
                    gvData.RefreshPlots();
                }
            }
        }

        private void updateDrillingMonitor()
        {
            if (gvDecode == null) return;

            // send data to old drilling monitor
            if (drillingMonitor != null)
            {
                drillingMonitor.Update(gvDecode.RealtimeDecodedData);
                gvDecode.RealtimeDecodedData.Message = "";
            }

            // send data to new drilling monitor
            BWDrillingMonitorData dmData = new BWDrillingMonitorData();

            if (gvDecode.RealtimeDecodedData.LastUpdatedData == BWEnumLastUpdatedData.HZ)
            {   // send calculated data to drilling monitor
                dmData.MD = (float)gvDecode.RealtimeDecodedData.MD;
                dmData.Inc = (float)gvDecode.RealtimeDecodedData.INC_c;
                dmData.Azi = (float)gvDecode.RealtimeDecodedData.AZI_c;
                dmData.PP = (float)gvDecode.RealtimeDecodedData.PP;
                dmData.BitDepth = (float)gvDecode.RealtimeDecodedData.BitMD;

                if (dmData.Inc >= 5)
                {
                    dmData.UpdateTF = 1;
                    dmData.IsGTF = 1;
                    dmData.ToolFace = (float)gvDecode.RealtimeDecodedData.HTF_c;
                }
                else
                {
                    dmData.UpdateTF = 1;
                    dmData.IsGTF = 0;
                    dmData.ToolFace = (float)gvDecode.RealtimeDecodedData.MTF_c;
                }
            }
            else
            {   // send decoded data to drilling monitor
                dmData.MD = (float)gvDecode.RealtimeDecodedData.MD;
                dmData.Inc = (float)gvDecode.RealtimeDecodedData.GetValueByCurveName("INC");
                dmData.Azi = (float)gvDecode.RealtimeDecodedData.GetValueByCurveName("AZI");
                dmData.PP = (float)gvDecode.RealtimeDecodedData.PP;
                dmData.BitDepth = (float)gvDecode.RealtimeDecodedData.BitMD;

                if (gvDecode.RealtimeDecodedData.LastUpdatedData == BWEnumLastUpdatedData.HTF)
                {
                    dmData.UpdateTF = 1;
                    dmData.IsGTF = 1;
                    dmData.ToolFace = (float)gvDecode.RealtimeDecodedData.GetValueByCurveName("HTF");
                }
                else if (gvDecode.RealtimeDecodedData.LastUpdatedData == BWEnumLastUpdatedData.MTF)
                {
                    dmData.UpdateTF = 1;
                    dmData.IsGTF = 0;
                    dmData.ToolFace = (float)gvDecode.RealtimeDecodedData.GetValueByCurveName("MTF");
                }
                else
                {
                    dmData.UpdateTF = 0;
                }
            }

            if (realtime != null) realtime.UpdateDrillingMonitor(dmData);

            // prevent next update
            gvDecode.RealtimeDecodedData.LastUpdatedData = BWEnumLastUpdatedData.Other;
        }

        public void UpdateDrillingMonitorMessage(String msg)
        {
            // update msg to old drilling monitor
            if (drillingMonitor != null)
            {
                drillingMonitor.UpdateMessage(msg);
            }
        }

        private void updateDirRes()
        {
            if (directionalResistivityToolStripMenuItem.Enabled == true) return;
            if (dirResDlg == null) return;

            // check if dirRes data updated
            //BWDataset dirResDataset = null;
            //foreach (BWDataset dataset in project.MergedDepthDatasetList)
            //{
            //    if (dataset.DataType == BWDataType.typeDataDirRes && 
            //        String.Compare(dataset.Name, "IDirRes", true) == 0)
            //    {
            //        dirResDataset = dataset;
            //        break;
            //    }
            //}

            //if (dirResDataset == null || dirResDataset.TotalRecords == 0) return;
            if (gvDecode == null || gvDecode.IsDirResDataUpdated == false) return;

            dirResDlg.MD = this.realtime.CurrentMD;
            dirResDlg.BitMD = this.realtime.TimeDepthObj.CurrentDepthSettings.CurrentBitMD;
            dirResDlg.SensorMD = dirResDlg.BitMD - (project.DecodeSettings.AprDist2Bit + 0.28);
            dirResDlg.Temperature = project.GetTemperature(dirResDlg.SensorMD);

            dirResDlg.DatasetChanged(this, new BWEventArgs(BWEventNumber.Update));
            gvDecode.IsDirResDataUpdated = false;
        }

        private void timerAutoSave_Tick(object sender, EventArgs e)
        {
            Thread autoSaveThread = new Thread(new ThreadStart(autoSave));
            autoSaveThread.Start();
            //autoSave();
        }

        private void autoSave()
        {
            if (project == null || project.ProjectSettings.AutoSave == false) return;

            //String msgT = "BWLWDSurface::autoSave(): Entering autoSave()!";
            //BWUtility.DebugLog(msgT);

            if (SaveProject() == true)
            {
                String msg = "BWLWDSurface::autoSave(): Project has been saved!";
                BWUtility.DebugLog(msg);
            }
        }

        private void checkWitsStatus()
        {
            if (project == null || project.Wits == null) return;

            bool isSerialAlive = true;
            bool isTcpIPAlive = true;
            String msg = String.Empty;
            project.Wits.GetStatus(out isSerialAlive, out isTcpIPAlive, out msg);
            this.toolStripStatus.Text = msg;

            if (isSerialAlive == true)
            {
                this.toolStripStatusWitsSerialSend.Text = "1";
                this.toolStripStatusWitsSerialSend.BackColor = Color.LightGreen;
            }
            else
            {
                this.toolStripStatusWitsSerialSend.Text = "0";
                this.toolStripStatusWitsSerialSend.BackColor = Color.Red;
            }

            if (isTcpIPAlive == true)
            {
                this.toolStripStatusWitsTcpIPSend.Text = "1";
                this.toolStripStatusWitsTcpIPSend.BackColor = Color.LightGreen;
            }
            else
            {
                this.toolStripStatusWitsTcpIPSend.Text = "0";
                this.toolStripStatusWitsTcpIPSend.BackColor = Color.Red;
            }
        }

        private void testFFT()
        {
            // test fft
            int N = 32;
            double[] data = new double[2 * N];
            double s = 1;
            for (int i = 0; i < N; i++)
            {
                double x = 2 * Math.PI * i / N + s;
                data[2 * i] = Math.Sin(x) + Math.Sin(2 * x) + Math.Sin(3 * x);
                data[2 * i + 1] = 0;
            }
            double[] dataCopy = new double[2 * N];
            Array.Copy(data, dataCopy, 2 * N);

            String line = String.Empty;
            line = "Original data";
            //BWUtility.DebugLog(line);
            for (int i = 0; i < N; i++)
            {
                line = data[2 * i].ToString("F10");
                line += "\t" + data[2 * i + 1].ToString("F10");
                //BWUtility.DebugLog(line);
            }
            //BWUtility.DebugLog("");

            line = "FT";
            //BWUtility.DebugLog(line);
            DateTime t1 = DateTime.Now;
            FFT.Ft(data, N, false);
            DateTime t2 = DateTime.Now;
            TimeSpan ts = t2 - t1;

            for (int i = 0; i < N; i++)
            {
                line = data[2 * i].ToString("F10");
                line += "\t" + data[2 * i + 1].ToString("F10");
                BWUtility.DebugLog(line);
            }
            //BWUtility.DebugLog("");

            FFT.Ft(data, N, true);
            for (int i = 0; i < N; i++)
            {
                line = data[2 * i].ToString("F10");
                line += "\t" + data[2 * i + 1].ToString("F10");
                //BWUtility.DebugLog(line);
            }
            //BWUtility.DebugLog("");

            line = "FFT";
            //BWUtility.DebugLog(line);
            DateTime t3 = DateTime.Now;
            FFT.Fft(dataCopy, (uint)N, false);
            DateTime t4 = DateTime.Now;
            TimeSpan ts2 = t4 - t3;
            for (int i = 0; i < N; i++)
            {
                line = dataCopy[2 * i].ToString("F10");
                line += "\t" + dataCopy[2 * i + 1].ToString("F10");
                //BWUtility.DebugLog(line);
            }
            //BWUtility.DebugLog("");

            FFT.Fft(dataCopy, (uint)N, true);
            for (int i = 0; i < N; i++)
            {
                line = dataCopy[2 * i].ToString("F10");
                line += "\t" + dataCopy[2 * i + 1].ToString("F10");
                //BWUtility.DebugLog(line);
            }
        }

        private void test()
        {
            //// test Apr Phase and Attenuation data
            //gvData.Load();

            //xyPlotControl1.XYPlot1.DatasetList = gvData.DatasetList;
            //xyPlotControl1.XYPlot1.Draw();

            // test Combinatorial encode/decode
            //BWNSMPTDecode.CombinatorialEncoding.Test();

            //OpenFileDialog dlg = new OpenFileDialog();
            //if (dlg.ShowDialog() == DialogResult.OK)
            //{
            //}
            //FileStream fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
            //StreamReader sr = new StreamReader(fs);
            //String line = sr.ReadLine();
            //while (line != null)
            //{
            //    String[] temp = line.Split(BWFile.Separator, StringSplitOptions.RemoveEmptyEntries);
            //    for (int i = 0; i < temp.Length; i++)
            //    {
            //        System.Diagnostics.Debug.Write(temp[i] + ", ");
            //        if (i % 10 == 9) System.Diagnostics.Debug.WriteLine("");
            //    }

            //    line = sr.ReadLine();
            //}

            project.WitsExport(1000, project.DepthDatasetList);

            BWGraphViewData.Test();
        }

        // resize controls on form

        private float X;    // this.Width
        private float Y;    // this.Height
        private float y;    // status.Height

        private void setTag(Control ctrls)
        {
            foreach (Control ctrl in ctrls.Controls)
            {
                ctrl.Tag = ctrl.Width + ":" + ctrl.Height + ":" + ctrl.Left + ":" + ctrl.Top + ":" + ctrl.Font.Size;
                if (ctrl.Controls.Count > 0)
                {
                    setTag(ctrl);
                }
            }
        }

        private void setControls(float newX, float newY, Control ctrls)
        {
            if (ctrls == null) return;

            foreach (Control ctrl in ctrls.Controls)
            {
                if (ctrl == null || ctrl.Tag == null || ctrl.Tag.ToString() == String.Empty) continue;

                if (!ctrl.GetType().Name.Equals("splitContainer"))
                {
                    string[] mytag = ctrl.Tag.ToString().Split(new char[] { ':' });
                    float a = Convert.ToSingle(mytag[0]) * newX;
                    ctrl.Width = (int)a;
                    a = Convert.ToSingle(mytag[1]) * newY;
                    ctrl.Height = (int)(a);
                    a = Convert.ToSingle(mytag[2]) * newX;
                    ctrl.Left = (int)(a);
                    a = Convert.ToSingle(mytag[3]) * newY;
                    ctrl.Top = (int)(a);
                    Single currentSize = Convert.ToSingle(mytag[4]) * Math.Min(newX, newY);
                    ctrl.Font = new Font(ctrl.Font.Name, currentSize, ctrl.Font.Style, ctrl.Font.Unit);
                }
                if (ctrl.Controls != null && ctrl.Controls.Count > 0)
                {
                    setControls(newX, newY, ctrl);
                }
            }
        }

        private void splitContainerRealtime_Panel2_SizeChanged(object sender, EventArgs e)
        {
            float newX = (this.splitContainerRealtime.Panel2.Width) / X;
            float newY = (this.splitContainerRealtime.Panel2.Height - this.statusStrip1.Height) / (Y - y);

            //setControls(newX, newY, this.splitContainerRealtime.Panel2);
        }

    }

    public class BWLWDSurfaceSettings
    {
        //private XmlDocument xmlDoc;
        private String settingsFullFileName;

        // private members
        private String docVersion;
        private String projectsDirectory;
        private String currentWorkingDirectory;
        private String lastProjectName;
        private List<String> recentProjectList;
        private List<String> recentDrillerDisplayMessages;

        // public properties
        public String DefaultProjectsDirectory
        {
            get
            {
                String MyDocumentFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                return Path.Combine(MyDocumentFolder, BWUtility.BWLWDSurfaceProjectsFolder);
            }
        }
        public String DocVersion
        {
            get { return docVersion; }
            set { docVersion = value; }
        }
        public String ProjectsDirectory
        {
            get { return projectsDirectory; }
            set { projectsDirectory = value; }
        }
        public String CurrentWorkingDirectory
        {
            get { return currentWorkingDirectory; }
            set { currentWorkingDirectory = value; }
        }
        public String LastProjectName
        {
            get { return lastProjectName; }
            set { lastProjectName = value; }
        }
        public List<String> RecentProjectList
        {
            get { return recentProjectList; }
            //set { recentProjectList = value; }
        }
        public List<String> RecentDrillerDisplayMessages
        {
            get { return recentDrillerDisplayMessages; }
            set { recentDrillerDisplayMessages = value; }
        }

        public Rectangle MainForm;

        // constructor
        public BWLWDSurfaceSettings()
        {
            docVersion = "1.0";
            projectsDirectory = String.Empty;
            currentWorkingDirectory = String.Empty;
            lastProjectName = String.Empty;

            String[] args = Environment.GetCommandLineArgs();
            String programDirectory = Path.GetDirectoryName(args[0]);
            settingsFullFileName = Path.Combine(programDirectory, BWUtility.BWLWDSurfaceSettingsFileName);

            if (File.Exists(settingsFullFileName) == false)
            {
                CreateDefaultBWLWDSurfaceSettingsFile();
            }

            recentProjectList = new List<String>();
            recentDrillerDisplayMessages = new List<string>();

            MainForm = new Rectangle();
        }

        // Load()
        public bool Load()
        {
            try
            {
                using (XmlTextReader tr = new XmlTextReader(settingsFullFileName))
                {
                    String temp = String.Empty;
                    tr.WhitespaceHandling = WhitespaceHandling.Significant;
                    while (tr.Read())
                    {
                        if (tr.NodeType == XmlNodeType.Element)
                        {
                            if (tr.Name == "BWLWDSurfaceSettings") { ;}
                            if (tr.Name == "System")
                            {
                                tr.Read();
                                docVersion = tr.ReadString();
                                tr.Read();
                                projectsDirectory = tr.ReadString();
                                tr.Read();
                                currentWorkingDirectory = tr.ReadString();
                                tr.Read();
                                lastProjectName = tr.ReadString();
                            }

                            //if (tr.Name == "RealtimeView")
                            //{
                            //    tr.Read();
                            //    String LWDSurfaceviewBackColor = tr.ReadString();
                            //    tr.Read();
                            //    String LWDSurfaceviewWindowLocation = tr.ReadString();
                            //    String[] location = LWDSurfaceviewWindowLocation.Split(new Char[] { });
                            //    if (location.Length >= 2)
                            //    {
                            //        int x = int.Parse(location[0]);
                            //        int y = int.Parse(location[1]);
                            //        this.MainForm.Location = new Point(x, y);
                            //    }
                            //    tr.Read();
                            //    String LWDSurfaceviewWindowSize = tr.ReadString();
                            //    String[] size = LWDSurfaceviewWindowSize.Split(new Char[] { });
                            //    if (size.Length >= 2)
                            //    {
                            //        int x = int.Parse(size[0]);
                            //        int y = int.Parse(size[1]);
                            //        this.MainForm.Size = new Size(x, y);
                            //    }
                            //}

                            if (tr.Name == "RecentProjectList")
                            {
                                tr.Read();
                                temp = tr.ReadString();
                                int numberOfRecentProjects = int.Parse(temp);
                                for (int i = 0; i < numberOfRecentProjects; i++)
                                {
                                    tr.Read();
                                    recentProjectList.Add(tr.ReadString());
                                }
                            }

                            if (tr.Name == "DrillerDisplay")
                            {
                                tr.Read();
                                if (tr.Name == "RecentMessages")
                                {
                                    tr.Read();
                                    while (tr.Name == "Message")
                                    {
                                        recentDrillerDisplayMessages.Add(tr.ReadString());
                                        tr.Read();
                                    }
                                }
                            }
                            
                            //if (tr.Name == "Other")
                            //{
                            //    tr.Read();
                            //    String mixed = tr.ReadString();
                            //}
                        }
                    }
                }
            }
            catch (XmlException xmlEx)
            {
                MessageBox.Show(xmlEx.Message);
                return false;
            }

            return true;
        }

        // Save()
        public bool Save()
        {
            try
            {
                XmlTextWriter tw = new XmlTextWriter(settingsFullFileName, Encoding.Unicode);
                tw.Formatting = Formatting.Indented;
                tw.WriteStartDocument();

                // root node
                tw.WriteStartElement("BWLWDSurfaceSettings");
                //tw.WriteStartAttribute("xmlns", "http://www.w3.org/2000/xmlns/");

                // system node
                tw.WriteStartElement("System");
                tw.WriteElementString("Version", docVersion);
                tw.WriteElementString("ProjectsDirectory", projectsDirectory);
                tw.WriteElementString("CurrentWorkingDirectory", currentWorkingDirectory);
                tw.WriteElementString("LastProjectName", lastProjectName);
                tw.WriteEndElement();

                //// LWDSurface realtime view node
                //tw.WriteStartElement("RealtimeView");
                //tw.WriteElementString("BackGroundColor", "Black");
                //tw.WriteElementString("Location", MainForm.Location.X + " " + MainForm.Location.Y);
                //tw.WriteElementString("Size", MainForm.Size.Width + " " + MainForm.Size.Height);
                //tw.WriteEndElement();

                // recent projects node
                tw.WriteStartElement("RecentProjectList");
                tw.WriteElementString("NumberOfRecentProjects", recentProjectList.Count.ToString());
                for (int i = 0; i < recentProjectList.Count; i++)
                {
                    String projFileName = recentProjectList[i];
                    tw.WriteElementString("Project" + (i + 1).ToString(), projFileName);
                }
                tw.WriteEndElement();

                // driller display node
                tw.WriteStartElement("DrillerDisplay");
                tw.WriteStartElement("RecentMessages");
                if (recentDrillerDisplayMessages != null)
                {
                    foreach (string item in recentDrillerDisplayMessages)
                    {
                        tw.WriteElementString("Message", item);
                    }
                }
                tw.WriteEndElement();
                tw.WriteEndElement();
                //// other node
                //tw.WriteStartElement("Other");
                //tw.WriteElementString("Mixed", "");
                //tw.WriteEndElement();

                tw.WriteEndDocument();

                tw.Flush();
                tw.Close();
            }
            catch (XmlException xmlEx)
            {
                MessageBox.Show(xmlEx.Message);
                return false;
            }

            return true;
        }

        public void AddToRecentProjectList(String fileFullName)
        {
            if (recentProjectList == null) recentProjectList = new List<String>();

            // add at the begin
            recentProjectList.Insert(0, fileFullName);

            // remove all repeated files
            for (int i = recentProjectList.Count - 1; i > 0; i--)
            {
                if (recentProjectList[i] == fileFullName)
                {
                    recentProjectList.RemoveAt(i);
                }
            }

            // maximum file is 10
            while (recentProjectList.Count > 10)
            {
                recentProjectList.RemoveAt(recentProjectList.Count - 1);
            }
        }

        // private methods
        private bool CreateDefaultBWLWDSurfaceSettingsFile()
        {
            try
            {
                XmlTextWriter tw = new XmlTextWriter(settingsFullFileName, Encoding.Unicode);
                tw.Formatting = Formatting.Indented;
                tw.WriteStartDocument();

                // root node
                tw.WriteStartElement("BWLWDSurfaceSettings");
                //tw.WriteStartAttribute("xmlns", "http://www.w3.org/2000/xmlns/");

                // system node
                tw.WriteStartElement("System");
                String version = "1.0";
                tw.WriteElementString("Version", version);
                tw.WriteElementString("ProjectsDirectory", DefaultProjectsDirectory);
                tw.WriteElementString("CurrentWorkingDirectory", String.Empty);
                tw.WriteElementString("LastProjectName", String.Empty);
                tw.WriteEndElement();

                // LWDSurface realtime view node
                tw.WriteStartElement("RealtimeView");
                tw.WriteElementString("BackGroundColor", "Black");
                tw.WriteElementString("Location", MainForm.Location.X + " " + MainForm.Location.Y);
                tw.WriteElementString("Size", MainForm.Size.Width + " " + MainForm.Size.Height);
                tw.WriteEndElement();

                //// other node
                //tw.WriteStartElement("Other");
                //tw.WriteElementString("Mixed", "");
                //tw.WriteEndElement();

                tw.WriteEndDocument();

                tw.Flush();
                tw.Close();
            }
            catch (XmlException xmlEx)
            {
                MessageBox.Show(xmlEx.Message);
                return false;
            }

            return true;
        }
    }

    [Serializable]
    public class BWSerialization
    {
        public BWProject Project;
    }
}
