using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;

using BWNSDataset;
using BWNSDB;
using BWNSUtility;
using BWNSDecodeSettings;
//using BWNSProtocol;

namespace BWNSProject
{
    [Serializable]
    public class BWProject
    {
        public BWProjectSettings ProjectSettings;
        public BWDecodeSettings DecodeSettings;
        public BWRealtimeSettings RealtimeSettings;

        public String ProjectFileName
        {
            get { return Path.Combine(ProjectSettings.CurrentWorkingDirectory, ProjectSettings.ProjectName) + ".lwdprj"; }
        }

        private BWDataset timePulseDataset;
        private BWDataset timeDepthDataset;

        // contains, for each run, decoded mwd, apr, and gamma time/depth-based datasets
        private List<BWDataset> timeDatasetList;
        private List<BWDataset> depthDatasetList;

        private BWDataset mergedTimeDepthDataset;
        // contains merged, decoded, and depth-based datasets
        private List<BWDataset> mergedDepthDatasetList;

        private BWRealtimeData realtimeData;
        private BWMemoryData memoryData;

        public BWDataset TimePulseDataset
        {
            get { return timePulseDataset; }
            set { timePulseDataset = value; }
        }
        public BWDataset TimeDepthDataset
        {
            get { return timeDepthDataset; }
            set { timeDepthDataset = value; }
        }
        public List<BWDataset> TimeDatasetList
        {
            get { return timeDatasetList; }
            set { timeDatasetList = value; }
        }
        public List<BWDataset> DepthDatasetList
        {
            get { return depthDatasetList; }
            set { depthDatasetList = value; }
        }
        public BWDataset MergedTimeDepthDataset
        {
            get { return mergedTimeDepthDataset; }
            set { mergedTimeDepthDataset = value; }
        }
        public List<BWDataset> MergedDepthDatasetList
        {
            get { return mergedDepthDatasetList; }
            set { mergedDepthDatasetList = value; }
        }
        public BWRealtimeData RealtimeData
        {
            get { return realtimeData; }
            set { realtimeData = value; }
        }
        public BWMemoryData MemoryData
        {
            get { return memoryData; }
            set { memoryData = value; }
        }

        public BWDataset MergedTemperatureDataset
        {
            get
            {
                if (mergedDepthDatasetList == null || mergedDepthDatasetList.Count == 0) return null;

                foreach (BWDataset dataset in mergedDepthDatasetList)
                {
                    if (String.Compare(dataset.Name, "TEMP", true) == 0) return dataset;
                }

                return null;
            }
        }

        public BWProject(String prjName, String cwd)
        {
            ProjectSettings = new BWProjectSettings();
            ProjectSettings.ProjectName = prjName;
            ProjectSettings.CurrentWorkingDirectory = cwd;

            timePulseDataset = null;
            timeDepthDataset = null;
            timeDatasetList = null;
            depthDatasetList = null;
            mergedTimeDepthDataset = null;
            mergedDepthDatasetList = null;

            realtimeData = new BWRealtimeData();
            memoryData = new BWMemoryData();
        }

        public bool Load()
        {
            if (ProjectSettings == null) ProjectSettings = new BWProjectSettings();

            if (timeDatasetList == null) timeDatasetList = new List<BWDataset>();
            timeDatasetList.Clear();
            if (depthDatasetList == null) depthDatasetList = new List<BWDataset>();
            depthDatasetList.Clear();

            if (mergedDepthDatasetList == null) mergedDepthDatasetList = new List<BWDataset>();
            //mergedDepthDatasetList.Clear();

            if (ProjectSettings.IsRealTime == false)
            {
                loadRawData();
                loadTimeDepthDataset();
            }
            else
            {
                timePulseDataset = new BWDataset();
                timePulseDataset.Name = "Raw Data";

                timeDepthDataset = new BWDataset();
                timeDepthDataset.Name = "Time Depth";

                mergedTimeDepthDataset = new BWDataset();
                mergedTimeDepthDataset.Name = "Merged Time Depth";
            }

            return true;
        }

        /// <summary>
        /// raw data file contains 2 columns: time and pressure
        /// time: seconds from 01/01/1970 to certain time
        /// pressure: from mud pump sensor, usually in kPa
        /// </summary>
        /// <returns></returns>
        private bool loadRawData()
        {
            // raw data
            if (ProjectSettings.RawDataFileFullName != null && ProjectSettings.RawDataFileFullName != String.Empty)
            {
                if (BWFile.FileExists(ProjectSettings.CurrentWorkingDirectory, ref ProjectSettings.RawDataFileFullName) == false)
                {
                    String debugMsg = "Error: BWProject::loadRawData(): " + "Raw Data file doesn't exist!";
                    debugMsg += String.Format(" CurrentWorkingDirectory={0}, RawDataFileFullName={1}",
                        ProjectSettings.CurrentWorkingDirectory, ProjectSettings.RawDataFileFullName);

                    if (ProjectSettings.IsRealTime == false)
                    {
                        BWUtility.DebugLog(debugMsg);
                        MessageBox.Show(debugMsg);
                    }
                    return false;
                }

                timePulseDataset = new BWDataset();
                timePulseDataset.Name = "Raw Data";
                int totalColumns = 2;
                double[] rawData = BWFile.ReadDataFromFile(ProjectSettings.RawDataFileFullName, out totalColumns);
                if (rawData != null)
                {
                    int totalRawDataRecords = rawData.Length / 2;
                    timePulseDataset.SetData(totalRawDataRecords, rawData);
                    String debugMsg = "Info: BWProject::loadRawData(): " + "Read Raw Data file successful!" + " number of points = " + totalRawDataRecords.ToString();
                    if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                    //MessageBox.Show(debugMsg);
                }
                else
                {
                    String debugMsg = "Error: BWProject::loadRawData(): " + "Fail to read Raw Data file!";
                    if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                    MessageBox.Show(debugMsg);
                }
            }
            else
            {
                String debugMsg = "Error: BWProject::loadRawData(): " + "Invalid Raw Data file name!";
                if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                MessageBox.Show(debugMsg);
            }

            return true;
        }
        /// <summary>
        /// time depth dataset file contains 2 columns: time and depth
        /// time: seconds from 01/01/1970 to certain time
        /// depth: just the depth, usually in meter
        /// </summary>
        /// <returns></returns>
        private bool loadTimeDepthDataset()
        {
            // time depth dataset
            if (ProjectSettings.TimeDepthFileFullName != null && ProjectSettings.TimeDepthFileFullName != String.Empty)
            {
                if (BWFile.FileExists(ProjectSettings.CurrentWorkingDirectory, ref ProjectSettings.TimeDepthFileFullName) == false)
                {
                    String debugMsg = "Error: BWProject::loadTimeDepthDataset(): " + "Time Depth file doesn't exist!";
                    debugMsg += String.Format(" CurrentWorkingDirectory={0}, TimeDepthFileFullName={1}",
                        ProjectSettings.CurrentWorkingDirectory, ProjectSettings.TimeDepthFileFullName);
                    if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                    //MessageBox.Show(debugMsg);
                    return false;
                }

                timeDepthDataset = new BWDataset();
                timeDepthDataset.Name = "Time Depth";
                int totalColumns = 2;
                double[] timeDepthData = BWFile.ReadDataFromFile(ProjectSettings.TimeDepthFileFullName, out totalColumns);
                if (timeDepthData != null)
                {
                    int totalRecords = timeDepthData.Length / 2;
                    timeDepthDataset.SetData(totalRecords, timeDepthData);
                    String debugMsg = "Info: BWProject::loadTimeDepthDataset(): " + "Read Time Depth file successful!" + " number of points = " + totalRecords.ToString();
                    if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                    //MessageBox.Show(debugMsg);
                }
                else
                {
                    String debugMsg = "Error: BWProject::loadTimeDepthDataset(): " + "Fail to read Time Depth file!";
                    if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                    if (ProjectSettings.IsRealTime == false) MessageBox.Show(debugMsg);
                }
            }
            else
            {
                String debugMsg = "Error: BWProject::loadTimeDepthDataset(): " + "Invalid Time Depth file name!";
                if (ProjectSettings.IsRealTime == false) BWUtility.DebugLog(debugMsg);
                if (ProjectSettings.IsRealTime == false) MessageBox.Show(debugMsg);
            }

            return true;
        }
        /// <summary>
        /// use old date time format
        //  711.57	Dec 06 2010	1:46:45
        //  711.57	Dec 06 2010	1:47:00
        //  711.57	Dec 06 2010	1:47:15
        //  711.57	Dec 06 2010	1:47:30
        //  711.57	Dec 06 2010	1:47:45
        //  711.57	Dec 06 2010	1:48:00 
        /// </summary>
        /// <returns></returns>
        private bool loadTimeDepthDataset_old()
        {
            // time depth dataset
            if (ProjectSettings.TimeDepthFileFullName != null && ProjectSettings.TimeDepthFileFullName != String.Empty)
            {
                if (BWFile.FileExists(ProjectSettings.CurrentWorkingDirectory, ref ProjectSettings.TimeDepthFileFullName) == false)
                {
                    String debugMsg = "Error: BWProject::loadTimeDepthDataset(): " + "Time Depth file doesn't exist!";
                    debugMsg += String.Format(" CurrentWorkingDirectory={0}, TimeDepthFileFullName={1}",
                        ProjectSettings.CurrentWorkingDirectory, ProjectSettings.TimeDepthFileFullName);
                    BWUtility.DebugLog(debugMsg);
                    //MessageBox.Show(debugMsg);
                    return false;
                }

                timeDepthDataset = new BWDataset();
                timeDepthDataset.Name = "Time Depth";

                List<BWDataPoint> timeDepthPointList = new List<BWDataPoint>();

                // read file with 3 cols: depth, date, time
                StreamReader sr = new StreamReader(ProjectSettings.TimeDepthFileFullName);
                String line = sr.ReadLine();
                int lineNum = 1;
                double[] depth = new double[2];
                while (line != null)
                {
                    String[] temp = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (temp == null || temp.Length < 5)
                    {
                        line = sr.ReadLine();
                        lineNum++;
                        continue;
                    }

                    DateTime dateTime = DateTime.MinValue;
                    if (DateTime.TryParse(temp[1] + " " + temp[2] + " " + temp[3] + " " + temp[4], out dateTime) == false)
                    {
                        line = sr.ReadLine();
                        lineNum++;
                        continue;
                    }

                    if (double.TryParse(temp[0], out depth[1]) == false)
                    {
                        line = sr.ReadLine();
                        lineNum++;
                        continue;
                    }

                    DateTime initDateTime = new DateTime(1970, 1, 1);
                    TimeSpan ts = dateTime - initDateTime;
                    depth[0] = ts.TotalSeconds;

                    timeDepthPointList.Add(new BWDataPoint(depth));
                    line = sr.ReadLine();
                    lineNum++;
                }
                sr.Close();

                if (timeDepthPointList != null && timeDepthPointList.Count > 0)
                {
                    timeDepthDataset.SetData(timeDepthPointList);
                }
            }
            else
            {
                String debugMsg = "Error: BWProject::loadTimeDepthDataset(): " + "Invalid Time Depth file name!";
                BWUtility.DebugLog(debugMsg);
                //MessageBox.Show(debugMsg);
            }

            return true;
        }

        //public void StartRealtime(DateTime dateTime)
        //{
        //    if (realtimeData.RealtimeDataRunList == null) realtimeData.RealtimeDataRunList = new List<BWRealtimeDataOneRun>();

        //    int n = realtimeData.RealtimeDataRunList.Count;
        //    BWRealtimeDataOneRun rt1r = new BWRealtimeDataOneRun();
        //    rt1r.RunNumber = n + 1;
        //    TimeSpan ts = dateTime - new DateTime(1970, 1, 1);
        //    rt1r.StartTime = (uint)(ts.TotalSeconds);
        //    rt1r.EndTime = rt1r.StartTime;
        //    rt1r.RawDataset = timePulseDataset;
        //    rt1r.TimeDepthDataset = timeDepthDataset;

        //    realtimeData.RealtimeDataRunList.Add(rt1r);
        //}

        public void PumpOn(DateTime dateTime)
        {
            if (realtimeData.RealtimeDataRunList == null) realtimeData.RealtimeDataRunList = new List<BWRealtimeDataOneRun>();

            int n = realtimeData.RealtimeDataRunList.Count;
            if (realtimeData.RealtimeDataRunList.Count == 0) n = 0;
            else
            {
                n = realtimeData.RealtimeDataRunList[n - 1].RunNumber;
            }

            BWRealtimeDataOneRun rt1r = new BWRealtimeDataOneRun();
            rt1r.RunNumber = n + 1;
            TimeSpan ts = dateTime - new DateTime(1970, 1, 1);
            rt1r.StartTime = (uint)(ts.TotalSeconds);
            rt1r.EndTime = rt1r.StartTime;

            String debugMsg = "Info: BWProject::PumpOn(): " + BWConverter.SecondsToLongTime(ts.TotalSeconds, false, true);
            BWUtility.DebugLog(debugMsg);

            if (timePulseDataset != null)
            {
                timePulseDataset.ClearData();
                rt1r.RawDataset = timePulseDataset;
            }
            if (timeDepthDataset != null)
            {
                timeDepthDataset.ClearData();
                rt1r.TimeDepthDataset = timeDepthDataset;
            }

            realtimeData.RealtimeDataRunList.Add(rt1r);
        }

        public void PumpOff(DateTime dateTime)
        {
            if (realtimeData.RealtimeDataRunList == null || realtimeData.RealtimeDataRunList.Count == 0) return;

            int n = realtimeData.RealtimeDataRunList.Count;
            BWRealtimeDataOneRun rt1r = realtimeData.RealtimeDataRunList[n - 1];
            TimeSpan ts = dateTime - new DateTime(1970, 1, 1);
            rt1r.EndTime = (uint)(ts.TotalSeconds);

            String debugMsg = "Info: BWProject::PumpOff(): " + BWConverter.SecondsToLongTime(ts.TotalSeconds, false, true);
            BWUtility.DebugLog(debugMsg);

            rt1r.RawDataset = new BWDataset(timePulseDataset);
            rt1r.TimeDepthDataset = new BWDataset(timeDepthDataset);
            foreach (BWDataset dataset in timeDatasetList)
            {
                if (rt1r.TimeDatasetList == null) rt1r.TimeDatasetList = new List<BWDataset>();
                rt1r.TimeDatasetList.Add(new BWDataset(dataset));
            }
            foreach (BWDataset dataset in depthDatasetList)
            {
                if (rt1r.DepthDatasetList == null) rt1r.DepthDatasetList = new List<BWDataset>();
                rt1r.DepthDatasetList.Add(new BWDataset(dataset));
            }
            realtimeData.RealtimeDataRunList[n - 1] = rt1r;

            realtimeData.MergedDepthDatasetList = MergedDepthDatasetList;
        }

        public void ExportRealtimeData()
        {
            if (RealtimeData.RealtimeDataRunList == null ||
                RealtimeData.RealtimeDataRunList.Count == 0) return;

            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String realtimeDir = Path.Combine(projectDir, "Realtime");
            Directory.CreateDirectory(realtimeDir);

            foreach (BWRealtimeDataOneRun rt1r in RealtimeData.RealtimeDataRunList)
            {
                String startTime = BWConverter.SecondsToLongTime(rt1r.StartTime, false, true);
                String[] temp = startTime.Split(new Char[] { '/', ':', ' '});
                if (temp != null && temp.Length >= 6)
                {
                    startTime = temp[2] + temp[0] + temp[1] + " " + temp[3] + temp[4] + temp[5];
                }
                String runDir = Path.Combine(realtimeDir, "Run " + rt1r.RunNumber.ToString() + " " + startTime);

                // create run dir
                Directory.CreateDirectory(runDir);

                // raw data and time depth
                saveDatasetToFile(rt1r.RawDataset, runDir);
                saveDatasetToFile(rt1r.TimeDepthDataset, runDir);

                // time curve
                if (rt1r.TimeDatasetList != null && rt1r.TimeDatasetList.Count > 0)
                {
                    String timeDir = Path.Combine(runDir, "Time Curves");
                    Directory.CreateDirectory(timeDir);
                    foreach (BWDataset dataset in rt1r.TimeDatasetList)
                    {
                        saveDatasetToFile(dataset, timeDir);
                    }
                }

                // depth curve
                if (rt1r.DepthDatasetList != null && rt1r.DepthDatasetList.Count > 0)
                {
                    String depthDir = Path.Combine(runDir, "Depth Curves");
                    Directory.CreateDirectory(depthDir);
                    foreach (BWDataset dataset in rt1r.DepthDatasetList)
                    {
                        saveDatasetToFile(dataset, depthDir);
                    }
                }
            }

            // merged depth curves
            if (RealtimeData.MergedDepthDatasetList != null && RealtimeData.MergedDepthDatasetList.Count > 0)
            {
                String mergedDepthDir = Path.Combine(realtimeDir, "Depth Curves");
                Directory.CreateDirectory(mergedDepthDir);
                foreach (BWDataset dataset in RealtimeData.MergedDepthDatasetList)
                {
                    saveDatasetToFile(dataset, mergedDepthDir);
                }
            }

            RealtimeData.CleanData();
        }

        public void ExportMemoryData()
        {
            if (MemoryData.MemoryDataRunList == null ||
                MemoryData.MemoryDataRunList.Count == 0) return;

            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String memoryDir = Path.Combine(projectDir, "Memory");
            Directory.CreateDirectory(memoryDir);

            foreach (BWMemoryDataOneRun mem1r in MemoryData.MemoryDataRunList)
            {
                String startTime = BWConverter.SecondsToLongTime(mem1r.StartTime, false, true);
                String[] temp = startTime.Split(new Char[] { '/', ':', ' ' });
                if (temp != null && temp.Length >= 6)
                {
                    startTime = temp[2] + temp[0] + temp[1] + " " + temp[3] + temp[4] + temp[5];
                }

                String runDir = Path.Combine(memoryDir, "Run " + mem1r.RunNumber.ToString() + " " + startTime);

                // create run dir
                Directory.CreateDirectory(runDir);

                // time curve
                if (mem1r.TimeDatasetList != null && mem1r.TimeDatasetList.Count > 0)
                {
                    String timeDir = Path.Combine(runDir, "Time Curves");
                    Directory.CreateDirectory(timeDir);
                    foreach (BWDataset dataset in mem1r.TimeDatasetList)
                    {
                        saveDatasetToFile(dataset, timeDir);
                    }
                }

                // depth curve
                if (mem1r.DepthDatasetList != null && mem1r.DepthDatasetList.Count > 0)
                {
                    String depthDir = Path.Combine(runDir, "Depth Curves");
                    Directory.CreateDirectory(depthDir);
                    foreach (BWDataset dataset in mem1r.DepthDatasetList)
                    {
                        saveDatasetToFile(dataset, depthDir);
                    }
                }
            }

            // merged depth curve
            if (MemoryData.MergedDepthDatasetList != null && MemoryData.MergedDepthDatasetList.Count > 0)
            {
                String mergedDepthDir = Path.Combine(memoryDir, "Depth Curves");
                Directory.CreateDirectory(mergedDepthDir);
                foreach (BWDataset dataset in MemoryData.MergedDepthDatasetList)
                {
                    saveDatasetToFile(dataset, mergedDepthDir);
                }
            }

            MemoryData.CleanData();
        }

        public void ImportRealtimeData()
        {
            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String realtimeDir = Path.Combine(projectDir, "Realtime");
            DirectoryInfo realtimeDirInfo = new DirectoryInfo(realtimeDir);
            if (realtimeDirInfo.Exists == false) return;

            DirectoryInfo[] runDirs = realtimeDirInfo.GetDirectories("Run*", SearchOption.TopDirectoryOnly);
            if (runDirs != null && runDirs.Length > 0)
            {
                foreach (DirectoryInfo runDir in runDirs)
                {
                    String[] temp = runDir.Name.Split(new Char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    // temp.Length = 2 or 4: Run 3 or Run 3 20110802 015331
                    if (temp == null || temp.Length < 2) continue;
                    
                    // run number
                    int runNumber = -1;
                    if (int.TryParse(temp[1], out runNumber) == false) continue;
                    if (runNumber < 1) continue;    // runNumber start from 1

                    BWRealtimeDataOneRun rt1r = new BWRealtimeDataOneRun();
                    rt1r.RunNumber = runNumber;

                    // start time
                    rt1r.StartTime = 0;
                    rt1r.EndTime = (uint)BWConverter.DateTimeToSeconds(DateTime.Now);
                    if (temp.Length >= 4 && temp[2].Length == 8 && temp[3].Length == 6)
                    {   // get the run start time
                        try
                        {
                            int year = int.Parse(temp[2].Substring(0, 4));
                            int month = int.Parse(temp[2].Substring(4, 2));
                            int day = int.Parse(temp[2].Substring(6, 2));
                            int hour = int.Parse(temp[3].Substring(0, 2));
                            int minute = int.Parse(temp[3].Substring(2, 2));
                            int second = int.Parse(temp[3].Substring(4, 2));
                            DateTime startTime = new DateTime(year, month, day, hour, minute, second);
                            rt1r.StartTime = (uint)BWConverter.DateTimeToSeconds(startTime);
                        }
                        catch { }
                    }

                    rt1r.TimeDatasetList = new List<BWDataset>();
                    rt1r.DepthDatasetList = new List<BWDataset>();
                    rt1r.TimeDepthDataset = null;

                    // time depth dataset
                    String fileFullName = Path.Combine(runDir.Name, "Time Depth.txt");
                    readDatasetFromFile(out rt1r.TimeDepthDataset, fileFullName);

                    // time curves
                    String timeCurvesDir = Path.Combine(runDir.Name, "Time Curves");
                    DirectoryInfo timeCurvesDirInfo = new DirectoryInfo(timeCurvesDir);
                    if (timeCurvesDirInfo.Exists == true)
                    {
                        FileInfo[] timeCurvesFileInfos = timeCurvesDirInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
                        if (timeCurvesFileInfos != null && timeCurvesFileInfos.Length > 0)
                        {
                            foreach (FileInfo fileInfo in timeCurvesFileInfos)
                            {
                                BWDataset dataset = null;
                                readDatasetFromFile(out dataset, fileInfo.FullName);
                                if (dataset != null) rt1r.TimeDatasetList.Add(dataset);
                            }
                        }
                    }

                    // depth curves
                    String depthCurvesDir = Path.Combine(runDir.Name, "Depth Curves");
                    DirectoryInfo depthCurvesDirInfo = new DirectoryInfo(depthCurvesDir);
                    if (depthCurvesDirInfo.Exists == true)
                    {
                        FileInfo[] depthCurvesFileInfos = depthCurvesDirInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
                        if (depthCurvesFileInfos != null && depthCurvesFileInfos.Length > 0)
                        {
                            foreach (FileInfo fileInfo in depthCurvesFileInfos)
                            {
                                BWDataset dataset = null;
                                readDatasetFromFile(out dataset, fileInfo.FullName);
                                if (dataset != null) rt1r.DepthDatasetList.Add(dataset);
                            }
                        }
                    }

                    realtimeData.RealtimeDataRunList.Add(rt1r);
                }
            }

            // merged depth curves
            String mergedDepthCurvesDir = Path.Combine(realtimeDir, "Depth Curves");
            DirectoryInfo mergedDepthCurvesDirInfo = new DirectoryInfo(mergedDepthCurvesDir);
            FileInfo[] mergedDepthCurvesFileInfos = mergedDepthCurvesDirInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
            if (mergedDepthCurvesFileInfos != null && mergedDepthCurvesFileInfos.Length > 0)
            {
                foreach (FileInfo fileInfo in mergedDepthCurvesFileInfos)
                {
                    BWDataset dataset = null;
                    readDatasetFromFile(out dataset, fileInfo.FullName);
                    if (dataset != null) realtimeData.MergedDepthDatasetList.Add(dataset);
                }
            }

            MergedDepthDatasetList = realtimeData.MergedDepthDatasetList;
        }

        public void ImportMemoryData()
        {
            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String memoryDir = Path.Combine(projectDir, "Memory");
            DirectoryInfo memoryDirInfo = new DirectoryInfo(memoryDir);
            if (memoryDirInfo.Exists == false) return;

            DirectoryInfo[] runDirs = memoryDirInfo.GetDirectories("Run*", SearchOption.TopDirectoryOnly);
            if (runDirs != null && runDirs.Length > 0)
            {
                foreach (DirectoryInfo runDir in runDirs)
                {
                    String[] temp = runDir.Name.Split(new Char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    // temp.Length = 2 or 4: Run 3 or Run 3 20110802 015331
                    if (temp == null || temp.Length < 2) continue;

                    // run number
                    int runNumber = -1;
                    if (int.TryParse(temp[1], out runNumber) == false) continue;
                    if (runNumber < 1) continue;    // runNumber start from 1

                    BWMemoryDataOneRun mem1r = new BWMemoryDataOneRun();
                    mem1r.RunNumber = runNumber;

                    // start time
                    mem1r.StartTime = 0;
                    mem1r.EndTime = (uint)BWConverter.DateTimeToSeconds(DateTime.Now);
                    if (temp.Length >= 4 && temp[2].Length == 8 && temp[3].Length == 6)
                    {   // get the run start time
                        try
                        {
                            int year = int.Parse(temp[2].Substring(0, 4));
                            int month = int.Parse(temp[2].Substring(4, 2));
                            int day = int.Parse(temp[2].Substring(6, 2));
                            int hour = int.Parse(temp[3].Substring(0, 2));
                            int minute = int.Parse(temp[3].Substring(2, 2));
                            int second = int.Parse(temp[3].Substring(4, 2));
                            DateTime startTime = new DateTime(year, month, day, hour, minute, second);
                            mem1r.StartTime = (uint)BWConverter.DateTimeToSeconds(startTime);
                        }
                        catch { }
                    }

                    mem1r.TimeDatasetList = new List<BWDataset>();
                    mem1r.DepthDatasetList = new List<BWDataset>();

                    // time curves
                    String timeCurvesDir = Path.Combine(runDir.Name, "Time Curves");
                    DirectoryInfo timeCurvesDirInfo = new DirectoryInfo(timeCurvesDir);
                    if (timeCurvesDirInfo.Exists == true)
                    {
                        FileInfo[] timeCurvesFileInfos = timeCurvesDirInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
                        if (timeCurvesFileInfos != null && timeCurvesFileInfos.Length > 0)
                        {
                            foreach (FileInfo fileInfo in timeCurvesFileInfos)
                            {
                                BWDataset dataset = null;
                                readDatasetFromFile(out dataset, fileInfo.FullName);
                                if (dataset != null) mem1r.TimeDatasetList.Add(dataset);
                            }
                        }
                    }

                    // depth curves
                    String depthCurvesDir = Path.Combine(runDir.Name, "Depth Curves");
                    DirectoryInfo depthCurvesDirInfo = new DirectoryInfo(depthCurvesDir);
                    if (depthCurvesDirInfo.Exists == false)
                    {
                        FileInfo[] depthCurvesFileInfos = depthCurvesDirInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
                        if (depthCurvesFileInfos != null && depthCurvesFileInfos.Length > 0)
                        {
                            foreach (FileInfo fileInfo in depthCurvesFileInfos)
                            {
                                BWDataset dataset = null;
                                readDatasetFromFile(out dataset, fileInfo.FullName);
                                if (dataset != null) mem1r.DepthDatasetList.Add(dataset);
                            }
                        }
                    }

                    memoryData.MemoryDataRunList.Add(mem1r);
                }
            }

            // merged depth curves
            String mergedDepthCurvesDir = Path.Combine(memoryDir, "Depth Curves");
            DirectoryInfo mergedDepthCurvesDirInfo = new DirectoryInfo(mergedDepthCurvesDir);
            FileInfo[] mergedDepthCurvesFileInfos = mergedDepthCurvesDirInfo.GetFiles("*.txt", SearchOption.TopDirectoryOnly);
            if (mergedDepthCurvesFileInfos != null && mergedDepthCurvesFileInfos.Length > 0)
            {
                foreach (FileInfo fileInfo in mergedDepthCurvesFileInfos)
                {
                    BWDataset dataset = null;
                    readDatasetFromFile(out dataset, fileInfo.FullName);
                    if (dataset != null) memoryData.MergedDepthDatasetList.Add(dataset);
                }
            }

            MergedDepthDatasetList = memoryData.MergedDepthDatasetList;
        }

        /// <summary>
        /// time formats:
        /// 1. date time depth: 20110810 14:58:00 2100
        /// </summary>
        public void ReadDateTimeDepthFile()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Time Depth Files (*.txt)|*.txt|All files (*.*)|*.*";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                // read file
                FileStream fs = null;
                StreamReader sr = null;
                List<double> dataList = new List<double>();
                try
                {
                    fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read, FileShare.Read);
                    sr = new StreamReader(fs);
                    String line = sr.ReadLine();
                    String[] temp;
                    int linesRead = 1;

                    while (line != null)
                    {
                        temp = line.Split(BWFile.Separator, StringSplitOptions.RemoveEmptyEntries);
                        if (temp == null || temp.Length == 0 || line.StartsWith("#") == true)
                        {
                            line = sr.ReadLine();
                            linesRead++;
                            continue;
                        }

                        if (temp.Length < 3)
                        {   // all lines must contain at least 3 numbers
                            line = sr.ReadLine();
                            linesRead++;
                            continue;
                        }
                        else
                        {   // line contains at least 3 numbers
                            int year = int.Parse(temp[0].Substring(0, 4));
                            int month = int.Parse(temp[0].Substring(4, 2));
                            int day = int.Parse(temp[0].Substring(6, 2));
                            int hour = int.Parse(temp[1].Substring(0, 2));
                            int minute = int.Parse(temp[1].Substring(3, 2));
                            int second = 0;
                            if (temp[1].Length >= 8) second = int.Parse(temp[1].Substring(6, 2));
                            DateTime dateTime = new DateTime(year, month, day, hour, minute, second);
                            double time = (uint)BWConverter.DateTimeToSeconds(dateTime);
                            double depth = double.Parse(temp[2]);
                            dataList.Add(time);
                            dataList.Add(depth);
                        }

                        line = sr.ReadLine();
                        linesRead++;
                    }
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Error in reading file: " + dlg.FileName + ", " + ex.Message);
                }
                finally
                {
                    if (sr != null) sr.Close();
                    if (fs != null) fs.Close();
                }

                double[] data = null;
                if (dataList != null) data = dataList.ToArray();

                if (MergedTimeDepthDataset == null)
                {
                    MergedTimeDepthDataset = new BWDataset();
                    MergedTimeDepthDataset.Name = "Merged Time Depth";
                }

                int totalRecords = data.Length / 2;
                MergedTimeDepthDataset.SetData(totalRecords, data);
            }
        }

        private static void saveDatasetToFile(BWDataset dataset, String path)
        {
            if (dataset == null) return;

            double[] data = null;
            int totalRecords = 0;
            int totalColumns = 2;

            dataset.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0) return;

            totalColumns = dataset.TotalColumns;
            String fileFullName = Path.Combine(path, dataset.Name) + ".txt";

            BWFile.SaveDataToFile(data, totalColumns, fileFullName);
        }
        private static void readDatasetFromFile(out BWDataset dataset, String path)
        {
            dataset = null;

            if (File.Exists(path) == false) return;

            String name = Path.GetFileNameWithoutExtension(path);

            double[] data = null;
            int totalRecords = 0;
            int totalColumns = 2;

            data = BWFile.ReadDataFromFile(path, out totalColumns);
            if (data == null || data.Length < 2 || totalColumns != 2) return;

            dataset = new BWDataset();
            dataset.Name = name;
            // setup data type based on curve name
            dataset.DataType = getLWDDataTypeByCurveName(name);

            dataset.SetData(totalRecords, data);

            return;
        }
        private static BWDataType getLWDDataTypeByCurveName(String curveName)
        {
            if (String.Compare(curveName, "INC", true) == 0 ||
                String.Compare(curveName, "AZI", true) == 0 ||
                String.Compare(curveName, "HTF", true) == 0 ||
                String.Compare(curveName, "MTF", true) == 0 ||
                String.Compare(curveName, "RPM", true) == 0 ||
                String.Compare(curveName, "TEM", true) == 0 ||
                String.Compare(curveName, "DIP", true) == 0) return BWDataType.typeDataMwd;
            else if (curveName.StartsWith("H12P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("H12P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("H12A", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("H34P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("H34A", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L12P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L12A", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L34P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L34A", StringComparison.OrdinalIgnoreCase) == true) return BWDataType.typeDataMwd;
            else if (String.Compare(curveName, "GA", true) == 0) return BWDataType.typeDataGamma;
            else return BWDataType.typeDataCurve;
        }
    }

    [Serializable]
    public class BWProjectSettings
    {
        public String ProjectName;
        public String CurrentWorkingDirectory;
        public String LengthUnit;
        public String SonicUnit;

        // Well info
        public String Operator;
        public String Area;
        public String Well;
        public String Wellbore;
        public String Longitude;
        public String Latitude;
        public String Engineer;
        public DateTime Date;

        // input data
        public String RawDataFileFullName;
        public String TimeDepthFileFullName;
        public bool IsRealTime;
        public bool AutoSave;
        
        public BWProjectSettings()
        {
            ProjectName = "Test";
            CurrentWorkingDirectory = "";
            LengthUnit = "feet";
            SonicUnit = "us/ft";

            Operator = "CNPC";
            Area = "Pan Jin";
            Well = "Test Well";
            Wellbore = "Test Wellbore";
            Longitude = "+086.5640";
            Latitude = "+27.5916";
            Engineer = "Tom";
            Date = DateTime.Now;

            IsRealTime = true;
            AutoSave = false;
        }
    }

    [Serializable]
    public class BWRealtimeSettings
    {
        // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
        public double hlLowVolts = -10;
        public double hlHighVolts = 10;
        public double hlLowValue = 0;      // klbf
        public double hlHighValue = 1000;  // klbf
        public double hlThreshold = 100;   // klbf

        // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
        public double spLowVolts = -10;
        public double spHighVolts = 10;
        public double spLowValue = 0;      // psi
        public double spHighValue = 1000;  // psi

        // 3. Digital sensor calibration. determines the block height based on encoder counts
        // columns: Height, Count
        // Count values are increasing
        public double[] blockHeightTable;

        // 4. initial setup
        public double initMD;
        public double initBitMD;
        public int initCount;
        public double initBlockPos;

        public void Copy(BWRealtimeSettings rtSettings)
        {
            // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
            hlLowVolts = rtSettings.hlLowVolts;
            hlHighVolts = rtSettings.hlHighVolts;
            hlLowValue = rtSettings.hlLowValue;      // klbf
            hlHighValue = rtSettings.hlHighValue;  // klbf
            hlThreshold = rtSettings.hlThreshold;   // klbf

            // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
            spLowVolts = rtSettings.spLowVolts;
            spHighVolts = rtSettings.spHighVolts;
            spLowValue = rtSettings.spLowValue;      // psi
            spHighValue = rtSettings.spHighValue;  // psi

            // 3. Digital sensor calibration. determines the block height based on encoder counts
            // columns: Height, Count
            // Count values are increasing
            if (rtSettings.blockHeightTable != null && rtSettings.blockHeightTable.Length > 0)
            {
                blockHeightTable = new double[rtSettings.blockHeightTable.Length];
                Array.Copy(rtSettings.blockHeightTable, blockHeightTable, rtSettings.blockHeightTable.Length);
            }
            else
            {
                blockHeightTable = new double[4];
                blockHeightTable[0] = 0;
                blockHeightTable[1] = 0;
                blockHeightTable[2] = 100;
                blockHeightTable[3] = 1000;
            }

            // 4. initial setup
            initMD = rtSettings.initMD;
            initBitMD = rtSettings.initBitMD;
            initCount = rtSettings.initCount;
            initBlockPos = rtSettings.initBlockPos;
        }
    }
}
