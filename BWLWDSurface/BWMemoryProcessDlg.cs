using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;

using BWNSUtility;
using BWNSDataset;
using BWNSProject;
using BWNSDecodeSettings;
using BWNSGraphView;
using System.Text.RegularExpressions;

///
///     Number  Date        Developer   Update
///     1       10/23/2012  SW          Add a check box for each run, and automatically checked based on duration
///     2       10/23/2012  SW          Add duration in minutes for each run
///     3       10/23/2012  SW          process runs based on checked runs instead of selected runs
///     4       2/7/2013    SW          modify auto select runs by time depth file
///     5       6/25/2013   SW          resistivity calibration is moved from resistivity to phase/attenuation
///     6       1/23/2014   SW          allow user to specify how many minutes when auto select runs by duration
///     7       2/1/2014    SW          improve auto select runs by time depth file

namespace BWNSLWDSurface
{
    public partial class BWMemoryProcessDlg : Form
    {
        private String memoryFileName;

        private BWMemoryData memoryData;

        public BWProject Project;

        public BWGraphViewData GvData;

        public BWEvent MemoryDataChanged;

        public BWMemoryProcessDlg()
        {
            InitializeComponent();

            numericUpDownDuration.Value = 10;
            numericUpDownTimeShift.Value = 3;
            numericUpDownTolerance.Value = 1;
        }

        private void buttonMemoryFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Memory files (*.mem)|*.mem";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                memoryFileName = dlg.FileName;
                textBoxMemoryFile.Text = memoryFileName;

                using (new WaitCursor())
                {
                    // Binary deserialization
                    Stream stream = new FileStream(memoryFileName, FileMode.Open);
                    BinaryFormatter formatter = new BinaryFormatter();
                    try
                    {
                        memoryData = (BWMemoryData)formatter.Deserialize(stream);
                        if (memoryData.MemoryDataRunList != null && memoryData.MemoryDataRunList.Count > 0)
                        {
                            Project.MemoryData = memoryData;
                        }

                        // load memory data
                        load();
                        //loadWithTimeCorrection();

                    }
                    catch (SerializationException se)
                    {
                        String debugMsg = "Error: BWMemoryProcessDlg::buttonFile_Click(): " + se.Message;
                        BWUtility.DebugLog(debugMsg);
                    }
                    finally
                    {
                        stream.Close();
                        stream.Dispose();
                    }
                }
            }
        }

        private void buttonTimeDepthFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.FileName = textBoxTimeDepthFile.Text;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                textBoxTimeDepthFile.Text = dlg.FileName;

                int totalColumns = 2;
                double[] data = null;
                data = BWFile.ReadDataFromFile(dlg.FileName, out totalColumns);
                if (data == null || data.Length == 0) return;

                if (Project.MergedTimeDepthDataset == null)
                {
                    Project.MergedTimeDepthDataset = new BWDataset();
                    Project.MergedTimeDepthDataset.Name = "Merged Time Depth";
                }

                int totalRecords = data.Length / totalColumns;
                Project.MergedTimeDepthDataset.SetData(totalColumns, totalRecords, data);

                if (totalColumns == 2)
                {
                    BWProject.AddColumnsToTimeDepthDataset(Project.MergedTimeDepthDataset, true, false);
                }
            }
        }

        // will automatically select runs based on duration >= x minutes, x is user specified
        private void autoSelectRunsByDuration()
        {
            if (listViewRun.Items == null || listViewRun.Items.Count == 0) return;

            int duration = (int)numericUpDownDuration.Value;
            foreach (ListViewItem item in listViewRun.Items)
            {
                if (int.Parse(item.SubItems[3].Text) >= duration) item.Checked = true;
                else item.Checked = false;
            }
        }

        // auto select runs based on time depth file
        private void autoSelectRunsByTimeDepthFile()
        {
            float timeShift = (float)(numericUpDownTimeShift.Value * 60);      // seconds
            DataTable runsTable = createRunsByTimeDepthCurve(timeShift);
            int match = matchRuns(runsTable);

            //int bestTS = 0;
            //int bestMatch = 0;            
            //for (int tS = -30; tS < 30; tS++)
            //{
            //    timeShift = tS * 60;
            //    DataTable runsTable = createRunsByTimeDepthCurve(timeShift);
            //    int match = matchRuns(runsTable);

            //    if (match > bestMatch)
            //    {
            //        bestTS = tS;
            //        bestMatch = match;
            //    }
            //}

            //numericUpDownTimeShift.Value = bestTS;
            //DataTable bestRunsTable = createRunsByTimeDepthCurve(bestTS*60);
            //bestMatch = matchRuns(bestRunsTable);
        }

        private DataTable createRunsByTimeDepthCurve(float timeShift)
        {
            if (Project == null || Project.MergedTimeDepthDataset == null || Project.MergedTimeDepthDataset.TotalRecords == 0) return null;

            DataTable runsTable = new DataTable();
            runsTable.Columns.Add("StartTime", typeof(double));
            runsTable.Columns.Add("EndTime", typeof(double));
            runsTable.Columns.Add("Duration", typeof(double));
            runsTable.Columns.Add("OnBottom", typeof(double));

            int totalRecords = 0;
            double[] data = null;
            Project.MergedTimeDepthDataset.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0) return runsTable;

            int totalColumns = Project.MergedTimeDepthDataset.TotalColumns;
            for (int i = 0; i < totalRecords - 1; i++)
            {
                double startTime = data[i * totalColumns];
                int onBottomCount = 0;  // counts how many records are on bottom
                for (int j = i + 1; j < totalRecords; j++)
                {
                    if (data[j * totalColumns] - data[(j-1) * totalColumns] >= 20)
                    {
                        double endTime = data[(j - 1) * totalColumns];
                        DataRow dr = runsTable.NewRow();
                        dr["StartTime"] = startTime - timeShift;
                        dr["EndTime"] = endTime - timeShift;
                        dr["Duration"] = endTime - startTime;
                        dr["OnBottom"] = (double)onBottomCount / (j - i);
                        onBottomCount = 0;
                        runsTable.Rows.Add(dr);
                        i = j-1;
                        break;
                    }

                    double v = data[j * totalColumns + 2];
                    if (Math.Abs(v-1) < 0.5) onBottomCount++;
                }
            }

            int count = 1;
            foreach (DataRow row in runsTable.Rows)
            {
                String line = String.Format("{0}\t{1}\t{2}\t{3}\t{4}", count, row["StartTime"], row["EndTime"], row["Duration"], ((double)row["OnBottom"]).ToString("F2"));
                System.Diagnostics.Debug.WriteLine(line);
                count++;
            }

            return runsTable;
        }

        private int matchRuns(DataTable runsTable)
        {
            if (listViewRun.Items == null || listViewRun.Items.Count == 0) return 0;
            if (runsTable == null) return 0;

            float tolerance = (float)numericUpDownTolerance.Value * 60;      // seconds
            int match = 0;
            foreach (ListViewItem item in listViewRun.Items)
            {
                double startTime = BWConverter.DateTimeToSeconds(DateTime.Parse(item.SubItems[1].Text));
                double endTime = BWConverter.DateTimeToSeconds(DateTime.Parse(item.SubItems[2].Text));
                int duration = int.Parse(item.SubItems[3].Text) * 60;

                item.Checked = false;
                foreach (DataRow row in runsTable.Rows)
                {
                    if (Math.Abs(startTime - (double)row["StartTime"]) < tolerance || 
                        Math.Abs(endTime - (double)row["EndTime"]) < tolerance)
                    {
                        if ((double)row["OnBottom"] > 0.30)
                        {
                            item.Checked = true;
                            match++;
                            break;
                        }
                    }
                }

                double endtime = BWConverter.DateTimeToSeconds(DateTime.Parse(item.SubItems[2].Text));
                String line = String.Format("{0} {1} {2}", (int)startTime, (int)endtime, duration);
                System.Diagnostics.Debug.WriteLine(line);
            }

            return match;
        }

        private void buttonProcess_Click(object sender, EventArgs e)
        {
            processMemoryData();

            //this.DialogResult = DialogResult.OK;
            //this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void load()
        {
            if (memoryData.MemoryDataRunList == null ||
                memoryData.MemoryDataRunList.Count == 0) return;

            listViewRun.Items.Clear();
            int count = 1;

            foreach (BWMemoryDataOneRun md1r in memoryData.MemoryDataRunList)
            {
                //ListViewItem item = new ListViewItem(count.ToString());
                ListViewItem item = new ListViewItem(md1r.RunNumber.ToString());
                item.SubItems.Add(BWConverter.SecondsToLongTime(md1r.StartTime, false, true));
                item.SubItems.Add(BWConverter.SecondsToLongTime(md1r.EndTime, false, true));
                int duration = (int)(md1r.EndTime - md1r.StartTime);
                if (duration >= 0) duration = duration / 60;      // minutes
                item.SubItems.Add(duration.ToString());
                listViewRun.Items.Add(item);
                count++;
            }
            
            autoSelectRunsByDuration();
        }

        //// only used for well ci 42-68 old pipe, memory dump. The memory 2's clock didn't work
        //private void loadWithTimeCorrection()
        //{
        //    if (memoryData.MemoryDataRunList == null ||
        //        memoryData.MemoryDataRunList.Count == 0) return;

        //    listViewRun.Items.Clear();
        //    int count = 1;

        //    int[] timeCorr = {
        //        1312635119,
        //        1312637210,
        //        1312637443,
        //        1312647226,
        //        1312647252,
        //        1312647275,
        //        1312647298,
        //        1312647322,
        //        1312647345,
        //        1312651398,
        //        1312651421,
        //        1312651445,
        //        1312652146,
        //        1312652290,
        //        1312652724,
        //        1312652983,
        //        1312653200,
        //        1312653812,
        //        1312654075,
        //        1312654495,
        //        1312654875,
        //        1312655516,
        //        1312655643,
        //        1312655687,
        //        1312655764,
        //        1312656689,
        //        1312657363,
        //        1312657738,
        //        1312660539,
        //        1312661224,
        //        1312661494,
        //        1312662127,
        //        1312662456,
        //        1312668182,
        //        1312668590,
        //        1312669147,
        //        1312675011,
        //        1312676657,
        //        1312677410,
        //        1312683818,
        //        1312692366,
        //        1312692930,
        //        1312699876,
        //        1312705930,
        //        1312706294,
        //        1312707007,
        //        1312710100,
        //        1312717458,
        //        1312721919,
        //        1312722296,
        //        1312722755,
        //        1312723313,
        //        1312730794,
        //        1312737370,
        //        1312737628,
        //        1312738323,
        //        1312745040,
        //        1312745239,
        //        1312752651,
        //        1312753335,
        //        1312754009,
        //        1312754223,
        //        1312762787,
        //        1312769711,
        //        1312770541,
        //        1312780144,
        //        1312786370,
        //        1312787067,
        //        1312797310,
        //        1312804602,
        //        1312805396,
        //        1312810598,
        //        1312819092,
        //        1312865302
        //                     };

        //    for (int i = 0; i < memoryData.MemoryDataRunList.Count; i++)
        //    {
        //        BWMemoryDataOneRun md1r = memoryData.MemoryDataRunList[i];
        //        int delta = timeCorr[i] - (int)(md1r.StartTime);
        //        md1r.StartTime += (uint)delta;
        //        md1r.EndTime += (uint)delta;
        //        for (int j = 0; j < md1r.TimeDatasetList.Count; j++)
        //        {
        //            BWDataset dataset = md1r.TimeDatasetList[j];
        //            List<BWDataPoint> dpList = md1r.TimeDatasetList[j].GetData();
        //            List<BWDataPoint> newDpList = new List<BWDataPoint>();
        //            foreach (BWDataPoint dp in dpList)
        //            {
        //                dp[0] += delta;
        //                if (dp[0] > 1350000000)
        //                {
        //                    int stop = 1;
        //                }
        //                else
        //                {
        //                    newDpList.Add(dp);
        //                }
        //            }

        //            md1r.TimeDatasetList[j].SetData(newDpList);
        //        }

        //        memoryData.MemoryDataRunList[i] = md1r;
        //    }

        //    foreach (BWMemoryDataOneRun md1r in memoryData.MemoryDataRunList)
        //    {
        //        //ListViewItem item = new ListViewItem(count.ToString());
        //        ListViewItem item = new ListViewItem(md1r.RunNumber.ToString());
        //        item.SubItems.Add(BWConverter.SecondsToLongTime(md1r.StartTime, false, true));
        //        item.SubItems.Add(BWConverter.SecondsToLongTime(md1r.EndTime, false, true));
        //        listViewRun.Items.Add(item);
        //        count++;
        //    }

        //    saveMemoryDataToFile(memoryData.MemoryDataRunList);
        //}

        private void listViewRun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewRun.SelectedIndices == null || listViewRun.SelectedIndices.Count == 0 || listViewRun.SelectedIndices.Count > 1) return;

            int index = listViewRun.SelectedIndices[0];
            if (index < 0 || index >= memoryData.MemoryDataRunList.Count) return;

            BWMemoryDataOneRun md1r = memoryData.MemoryDataRunList[index];
            if (md1r.TimeDatasetList == null || md1r.TimeDatasetList.Count == 0) return;

            //DateTime dt1 = new DateTime(1970, 1, 1);
            //DateTime dt2 = new DateTime(2011, 8, 1, 0, 0, 0);
            //TimeSpan ts = dt2 - dt1;

            //double seconds = ts.TotalSeconds;


            listViewCurves.Items.Clear();
            foreach (BWDataset dataset in md1r.TimeDatasetList)
            {
                if (dataset == null) continue;
                dataset.CalculateDerivedProperties();
                ListViewItem item = new ListViewItem(dataset.Name);
                if (dataset.DataType == BWDataType.typeDataGamma) item.ForeColor = Color.Red;
                else if (dataset.DataType == BWDataType.typeDataResistivity) item.ForeColor = Color.Green;
                else if (dataset.DataType == BWDataType.typeDataMwd) item.ForeColor = Color.Black;
                item.SubItems.Add(dataset.TotalRecords.ToString());
                //item.SubItems.Add(dataset.StartDepth.ToString());
                //item.SubItems.Add(dataset.EndDepth.ToString());
                item.SubItems.Add(BWConverter.SecondsToLongTime(dataset.StartDepth));
                item.SubItems.Add(BWConverter.SecondsToLongTime(dataset.EndDepth));
                item.SubItems.Add(dataset.MinValue.ToString("F4"));
                item.SubItems.Add(dataset.MaxValue.ToString("F4"));
                listViewCurves.Items.Add(item);
            }
        }

        private void processMemoryData()
        {
            if (Project == null) return;
            if (Project.MergedTimeDepthDataset == null || Project.MergedTimeDepthDataset.TotalRecords == 0)
            {
                String msg = MyStrings.String_No_time_depth_conversion_information;
                MessageBox.Show(msg);
                return;
            }

            //if (listViewRun.SelectedIndices == null || listViewRun.SelectedIndices.Count == 0)
            if (listViewRun.CheckedIndices == null || listViewRun.CheckedIndices.Count == 0)
            {
                String msg = MyStrings.String_Please_select_data_to_process;
                MessageBox.Show(msg);
                return;
            }

            if (memoryData.MergedDepthDatasetList == null) memoryData.MergedDepthDatasetList = new List<BWDataset>();
            memoryData.MergedDepthDatasetList.Clear();

            Project.ProcessTimeDepthDataset(Project.MergedTimeDepthDataset);

            // ApplyDepth
            int count = 0;
            foreach (int ind in listViewRun.CheckedIndices)
            {
                BWMemoryDataOneRun memData1r = memoryData.MemoryDataRunList[ind];
                memData1r.DepthDatasetList = BWGraphViewData.ApplyDepthSystem(memData1r.TimeDatasetList, Project.MergedTimeDepthDataset, Project.DecodeSettings);
                memoryData.MemoryDataRunList[ind] = memData1r;
                //BWDatasetUtility.Merge(Project.MergedDepthDatasetList, memData1r.DepthDatasetList, BWDataMergeOption.append);
                BWDatasetUtility.Merge(memoryData.MergedDepthDatasetList, memData1r.DepthDatasetList, BWDataMergeOption.append);
                count++;
            }

            if (GvData != null)
            {
                // process resistivity data
                // air hang correction and apply conversion chart
                double[] airHang = Project.DecodeSettings.ToolSettings.AirHangData8;
                BWNSRtTables.BWRtTables.ToolSize = Project.DecodeSettings.ToolSettings.ToolSize;
                BWGraphViewData.AirHangCorrectionAndApplyConversionChart(memoryData.MergedDepthDatasetList, airHang, Project.DecodeSettings.ResCali);

                // borehole correction
                BWSurfaceSettings surfaceSettings = Project.DecodeSettings.SurfaceSettings;
                GvData.CreateBoreholeCorrectionObject();
                GvData.BoreholeCorrection(memoryData.MergedDepthDatasetList, Project.MergedTemperatureDataset, airHang, Project.DecodeSettings.ResCali);

                // Mwd (Inc, Azi) correction
                BWGraphViewData.MwdCorrection(memoryData.MergedDepthDatasetList, surfaceSettings);

                // resistivity calibration is moved from resistivity to phase/attenuation
                //BWGraphViewData.ResistivityCalibration(memoryData.MergedDepthDatasetList, surfaceSettings);
                BWGraphViewData.GammaCorrection(memoryData.MergedDepthDatasetList, Project.DecodeSettings);
            }
            Project.MemoryData = memoryData;
            Project.MergedDepthDatasetList = memoryData.MergedDepthDatasetList;

            BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
            if (MemoryDataChanged != null)
            {
                MemoryDataChanged(this, be);
            }
        }

        //// not used
        //private bool saveMemoryDataToFile(List<BWMemoryDataOneRun> memoryDataRunList)
        //{
        //    if (memoryDataRunList == null || memoryDataRunList.Count == 0) return false;

        //    SaveFileDialog dlg = new SaveFileDialog();
        //    dlg.Filter = "Memory files (*.mem)|*.mem|All files (*.*)|*.*";
        //    if (dlg.ShowDialog() == DialogResult.OK)
        //    {
        //        memoryFileName = dlg.FileName;
        //    }

        //    BWMemoryData memoryData = new BWMemoryData();
        //    memoryData.MemoryDataRunList = memoryDataRunList;

        //    // Binary Serialization
        //    Stream stream = new FileStream(memoryFileName, FileMode.Create);
        //    BinaryFormatter formatter = new BinaryFormatter();
        //    try
        //    {
        //        formatter.Serialize(stream, memoryData);
        //    }
        //    catch (SerializationException se)
        //    {
        //        String debugMsg = "Error: BWMemoryProcessDlg::saveMemoryDataToFile(): " + se.Message;
        //        BWUtility.DebugLog(debugMsg);
        //        return false;
        //    }
        //    finally
        //    {
        //        stream.Close();
        //        stream.Dispose();
        //    }

        //    return true;
        //}

        private void radioButtonByTimeDepthFile_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonByDuration.Checked == true)
            {
                labelTimeShift.Visible = false;
                labelTolerance.Visible = false;
                numericUpDownTimeShift.Visible = false;
                numericUpDownTolerance.Visible = false;
                labelTimeShiftUnit.Visible = false;
                labelToleranceUnit.Visible = false;

                labelDuration.Visible = true;
                numericUpDownDuration.Visible = true;
                labelDurationUnit.Visible = true;

                autoSelectRunsByDuration();
            }
            else
            {
                labelTimeShift.Visible = true;
                labelTolerance.Visible = true;
                numericUpDownTimeShift.Visible = true;
                numericUpDownTolerance.Visible = true;
                labelTimeShiftUnit.Visible = true;
                labelToleranceUnit.Visible = true;

                labelDuration.Visible = false;
                numericUpDownDuration.Visible = false;
                labelDurationUnit.Visible = false;

                autoSelectRunsByTimeDepthFile();
            }
        }

        private void numericUpDownTimeShift_ValueChanged(object sender, EventArgs e)
        {
            autoSelectRunsByTimeDepthFile();
        }

        private void numericUpDownTolerance_ValueChanged(object sender, EventArgs e)
        {
            autoSelectRunsByTimeDepthFile();
        }

        private void numericUpDownDuration_ValueChanged(object sender, EventArgs e)
        {
            autoSelectRunsByDuration();
        }

    }
}
