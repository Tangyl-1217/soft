using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;

using BWNSDataset;
using BWNSDB;
using BWNSUtility;
using BWNSDecodeSettings;
//using BWNSRtTables;//**--

///
///     Number  Date        Developer   Update
///     1       1/16/2013   Andy        add variable UseNewDrillingMonitor in BWProjectSettings to control if use the DrillingMonitorMessageBitmap or not
///     2       1/21/2013   Andy        modify ExportToRealtimeDatabase(), insert data into database while there is no table named L12P_BC when dataset name is L12P_BC/L34P_BC
///     3       2/12/2013   SW          add a ROP dataset
///     4       4/10/2013   SW          update AddColumnsToDepthDatasetList() to handle multiple columns (> 2) DirRes data
///     5       8/12/2013   SW          add a get temperature() function for directional resistivity
///     6       11/17/2013  SW          handle directional resistivity datasets when import from realtime data
///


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
        private List<BWToolParameters> toolParametersList;
        [NonSerialized]
        private BWRealtimeData realtimeData;
        [NonSerialized]
        private BWMemoryData memoryData;

        private List<BasicSurvey> surveyList;
        private BWDataset mdTvdTable;
        private BWTieIn tieIn;

        private String lwdWellDBFileFullName
        {
            get
            {
                return Path.Combine(ProjectSettings.CurrentWorkingDirectory, "realtime.mdb");
            }
        }
        private String lwdProjectDBFileFullName
        {
            get
            {
                string fileFullName = Path.Combine(ProjectSettings.CurrentWorkingDirectory, ProjectSettings.ProjectName) + ".lwddb";
                return fileFullName;
            }
        }

        [NonSerialized]
        private BWAccessLWDWellDB lwdWellDB;
        private BWAccessLWDProjectDB lwdProjectDB;

        private BWDataset ropDataset;

        // set in PumpOn(), same as BWMPTDecode.SignalStartTime
        // reset to 0 in PumpOff()
        private uint currentRunStartTime;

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
        public uint CurrentRunStartTime
        {
            get { return currentRunStartTime; }
            set { currentRunStartTime = value; }
        }

        public List<BasicSurvey> SurveyList
        {
            get { return surveyList; }
            set { surveyList = value; }
        }
        /// <summary>
        /// Md, Tvd, North, East
        /// </summary>
        public BWDataset MdTvdTable
        {
            get { return mdTvdTable; }
            set { mdTvdTable = value; }
        }
        public BWTieIn TieIn
        {
            get { return tieIn; }
            set { tieIn = value; }
        }

        public BWAccessLWDWellDB LwdWellDB
        {
            get { return lwdWellDB; }
            set { lwdWellDB = value; }
        }

        public BWAccessLWDProjectDB LwdProjectDB
        {
            get { return lwdProjectDB; }
            set { lwdProjectDB = value; }
        }

        public BWDataset MergedTemperatureDataset
        {
            get
            {
                if (mergedDepthDatasetList == null || mergedDepthDatasetList.Count == 0) return null;

                foreach (BWDataset dataset in mergedDepthDatasetList)
                {
                    if (String.Compare(dataset.Name, "TEM", true) == 0) return dataset;
                }

                return null;
            }
        }

        public BWDataset ROPDataset
        {
            get
            {
                if (ropDataset == null)
                {
                    ropDataset = new BWDataset();
                    ropDataset.Name = "ROP";
                    ropDataset.DataType = BWDataType.typeDataCurve;
                    ropDataset.DepthType = BWDepthType.typeDepthMD;
                    ropDataset.DepthUnit = "m";
                    ropDataset.ValueUnit = "min/m";
                }

                return ropDataset;
            }
        }

        [NonSerialized]
        //public BWTCPIP WitsTcpIp;
        public BWWits Wits;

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

            lwdWellDB = null;
        }

        public bool Load()
        {
            if (ProjectSettings == null) ProjectSettings = new BWProjectSettings();

            // change RT res curve names
            if (DecodeSettings != null && DecodeSettings.ToolSettings != null)
            {
                DecodeSettings.ToolSettings.ChangeRTResCurveNames();
            }
            if (DecodeSettings.ToolSettings.ToolParamList == null) DecodeSettings.ToolSettings.ToolParamList = new List<BWToolParameters>();
            // realtime settings
            if (RealtimeSettings == null) RealtimeSettings = new BWRealtimeSettings();
            if (ProjectSettings.ProjectVersion == 0.0)
            {   // load old project's realtime settings to new structs
                RealtimeSettings.HookloadSettings = new BWHookloadSettings();
                RealtimeSettings.HookloadSettings.HLLowVolts = RealtimeSettings.hlLowVolts;
                RealtimeSettings.HookloadSettings.HLLowValue = RealtimeSettings.hlLowValue;
                RealtimeSettings.HookloadSettings.HLHighVolts = RealtimeSettings.hlHighVolts;
                RealtimeSettings.HookloadSettings.HLHighValue = RealtimeSettings.hlHighValue;
                RealtimeSettings.HookloadSettings.HLThreshold = RealtimeSettings.hlThreshold;

                RealtimeSettings.StandpipeSettings = new BWStandpipeSettings();
                RealtimeSettings.StandpipeSettings.SPLowVolts = RealtimeSettings.spLowVolts;
                RealtimeSettings.StandpipeSettings.SPLowValue = RealtimeSettings.spLowValue;
                RealtimeSettings.StandpipeSettings.SPHighVolts = RealtimeSettings.spHighVolts;
                RealtimeSettings.StandpipeSettings.SPHighValue = RealtimeSettings.spHighValue;

                RealtimeSettings.EncoderSettings = new BWEncoderSettings();
                RealtimeSettings.EncoderSettings.BlockHeightTable = RealtimeSettings.blockHeightTable;

                RealtimeSettings.InitialDepthSettings = new BWInitialDepthSettings();
                RealtimeSettings.InitialDepthSettings.InitMD = RealtimeSettings.initMD;
                RealtimeSettings.InitialDepthSettings.InitBitMD = RealtimeSettings.initBitMD;
                RealtimeSettings.InitialDepthSettings.InitCount = RealtimeSettings.initCount;
                RealtimeSettings.InitialDepthSettings.InitBlockPos = RealtimeSettings.initBlockPos;
            }

            // timeDatasetList, depthDatasetList, mergedDepthDatasetList
            if (timeDatasetList == null) timeDatasetList = new List<BWDataset>();
            timeDatasetList.Clear();
            if (depthDatasetList == null) depthDatasetList = new List<BWDataset>();
            depthDatasetList.Clear();

            if (mergedDepthDatasetList == null) mergedDepthDatasetList = new List<BWDataset>();
            //mergedDepthDatasetList.Clear();

            // timePulseDataset and timeDepthDataset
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

                if (mergedTimeDepthDataset == null)
                {
                    mergedTimeDepthDataset = new BWDataset();
                    mergedTimeDepthDataset.Name = "Merged Time Depth";
                }
            }

            // convert mergedTimeDepthDataset to 4 columns
            mergedTimeDepthDataset = AddColumnsToTimeDepthDataset(mergedTimeDepthDataset, true, false);
            // convert mergedDepthDatasetList to a list of datasets with 4 columns
            mergedDepthDatasetList = AddColumnsToDepthDatasetList(mergedDepthDatasetList, true, false);

            // surveyList and mdTvdTable
            if (surveyList == null)
            {
                surveyList = new List<BasicSurvey>();
                surveyList.Add(new BasicSurvey(0, 0, 0, 0));
                surveyList.Add(new BasicSurvey(1000, 0, 0, 0));
            }

            if (mdTvdTable == null)
            {
                mdTvdTable = new BWDataset();
                mdTvdTable.Name = "MdTvdTable";
                mdTvdTable.TotalColumns = 4;        // md, tvd, north, east
                mdTvdTable.AppendData(new BWDataPoint(new double[] { 0, 0, 0, 0 }));
                mdTvdTable.AppendData(new BWDataPoint(new double[] { 1000, 1000, 0, 0 }));
            }

            // realtime database
            if (lwdWellDB == null)
            {
                if (File.Exists(lwdWellDBFileFullName) == false)
                {
                    BWAccessLWDWellDB.CreateWellDB(lwdWellDBFileFullName, ProjectSettings.LengthUnit);
                }

                lwdWellDB = new BWAccessLWDWellDB(lwdWellDBFileFullName);
                lwdWellDB.Open();
            }

            return true;
        }

        public bool LoadFromDB(String lwdProjectDBFileFullName)
        {
            // project database
            if (lwdProjectDB == null)
            {
                lwdProjectDB = new BWAccessLWDProjectDB(lwdProjectDBFileFullName);
                if (File.Exists(lwdProjectDBFileFullName) == false) lwdProjectDB.New();
                lwdProjectDB.Open();
            }
            //DBVersion = lwdProjectDB.GetDBVersion();
            ProjectSettings = LoadProjectSettings();
            //set the currentWorkingDirectory as the project's directory
            string currentWorkingDirectory = null;
            currentWorkingDirectory = Path.GetDirectoryName(lwdProjectDBFileFullName);
            if (ProjectSettings.CurrentWorkingDirectory != currentWorkingDirectory)
            {
                ProjectSettings.CurrentWorkingDirectory = currentWorkingDirectory;
            }
            DecodeSettings = LoadDecodeSettings();
            RealtimeSettings = LoadRealtimeSettings();

            // surveyList and mdTvdTable
            SurveyList = LoadSurvey();
            MdTvdTable = LoadMDTvdTable();
            TieIn = LoadTieIn();

            MergedTimeDepthDataset = LoadMergedTimeDepthDataset();
            MergedDepthDatasetList = LoadMergedDepthDatasetList();
            if (ProjectSettings.ProjectVersion == 3.0f)
                DecodeSettings.ToolSettings.ToolParamList = LoadToolParameters();
            // change RT res curve names
            if (DecodeSettings != null && DecodeSettings.ToolSettings != null)
            {
                DecodeSettings.ToolSettings.ChangeRTResCurveNames();
            }

            // timeDatasetList, depthDatasetList, mergedDepthDatasetList
            if (timeDatasetList == null) timeDatasetList = new List<BWDataset>();
            timeDatasetList.Clear();
            if (depthDatasetList == null) depthDatasetList = new List<BWDataset>();
            depthDatasetList.Clear();

            if (mergedDepthDatasetList == null) mergedDepthDatasetList = new List<BWDataset>();
            //mergedDepthDatasetList.Clear();

            // timePulseDataset and timeDepthDataset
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

                if (mergedTimeDepthDataset == null)
                {
                    mergedTimeDepthDataset = new BWDataset();
                    mergedTimeDepthDataset.Name = "Merged Time Depth";
                }
            }
            // convert mergedTimeDepthDataset to 4 columns
            mergedTimeDepthDataset = AddColumnsToTimeDepthDataset(mergedTimeDepthDataset, true, false);
            // convert mergedDepthDatasetList to a list of datasets with 4 columns
            mergedDepthDatasetList = AddColumnsToDepthDatasetList(mergedDepthDatasetList, true, false);
            // surveyList and mdTvdTable
            if (surveyList == null)
            {
                surveyList = new List<BasicSurvey>();
                surveyList.Add(new BasicSurvey(0, 0, 0, 0));
                surveyList.Add(new BasicSurvey(1000, 0, 0, 0));
            }

            if (mdTvdTable == null)
            {
                mdTvdTable = new BWDataset();
                mdTvdTable.Name = "MdTvdTable";
                mdTvdTable.TotalColumns = 4;        // md, tvd, north, east
                mdTvdTable.AppendData(new BWDataPoint(new double[] { 0, 0, 0, 0 }));
                mdTvdTable.AppendData(new BWDataPoint(new double[] { 1000, 1000, 0, 0 }));
            }
            // realtime database
            if (lwdWellDB == null)
            {
                if (File.Exists(lwdWellDBFileFullName) == false)
                {
                    BWAccessLWDWellDB.CreateWellDB(lwdWellDBFileFullName, ProjectSettings.LengthUnit);
                }

                lwdWellDB = new BWAccessLWDWellDB(lwdWellDBFileFullName);
                lwdWellDB.Open();
            }

            return true;
        }

        public bool SaveToDB()
        {
            if (lwdProjectDB == null)
            {
                lwdProjectDB = new BWAccessLWDProjectDB(lwdProjectDBFileFullName);
                if (File.Exists(lwdProjectDBFileFullName) == false) lwdProjectDB.New();

            }
            if (ProjectSettings.ProjectVersion != 3.0f)
            {
                bool value = lwdProjectDB.New();
                if (value == false) return value;
                ProjectSettings.ProjectVersion = 3.0f;
                //DBVersion = 3.0;
                //lwdProjectDB.UpdateRecordInDBAttributeTable("Project", DBVersion.ToString());
            }
            lwdProjectDB.Open();
            SaveProjectSettings();
            SaveRealtimeSettings();
            SaveDecodeSettings();
            SaveSurvey();
            SaveMDTvdTable();
            SaveTieIn();
            SaveMergedTimeDepthDataset();
            SaveMergedDepthDatasetList();
            SaveToolParametersList();
            //SaveROPDataset();
            return true;
        }

        # region Database Load and Save

        public BWProjectSettings LoadProjectSettings()
        {
            string qryName = "qryProjectSettings";
            DataTable dt = lwdProjectDB.ExecuteSelectQuery(qryName);
            if (dt.Rows.Count != 0)
            {
                try
                {
                    ProjectSettings.ProjectName = dt.Rows[dt.Rows.Count - 1][1].ToString();
                    ProjectSettings.CurrentWorkingDirectory = dt.Rows[dt.Rows.Count - 1][2].ToString();
                    ProjectSettings.LengthUnit = dt.Rows[dt.Rows.Count - 1][3].ToString();
                    ProjectSettings.ProjectVersion = float.Parse(dt.Rows[dt.Rows.Count - 1][4].ToString());
                    ProjectSettings.Operator = dt.Rows[dt.Rows.Count - 1][5].ToString();
                    ProjectSettings.Area = dt.Rows[dt.Rows.Count - 1][6].ToString();
                    ProjectSettings.Well = dt.Rows[dt.Rows.Count - 1][7].ToString();
                    ProjectSettings.Wellbore = dt.Rows[dt.Rows.Count - 1][8].ToString();
                    ProjectSettings.Longitude = dt.Rows[dt.Rows.Count - 1][9].ToString();
                    ProjectSettings.Latitude = dt.Rows[dt.Rows.Count - 1][10].ToString();
                    ProjectSettings.Engineer = dt.Rows[dt.Rows.Count - 1][11].ToString();
                    ProjectSettings.Date = (System.DateTime)dt.Rows[dt.Rows.Count - 1][12];
                    ProjectSettings.RawDataFileFullName = dt.Rows[dt.Rows.Count - 1][14].ToString();
                    ProjectSettings.TimeDepthFileFullName = dt.Rows[dt.Rows.Count - 1][15].ToString();
                    ProjectSettings.IsRealTime = (bool)dt.Rows[dt.Rows.Count - 1][16];
                    ProjectSettings.AutoSave = (bool)dt.Rows[dt.Rows.Count - 1][17];
                    if (dt.Columns.Count > 18)
                    ProjectSettings.UseNewTransmissionFormat = (bool)dt.Rows[dt.Rows.Count - 1][18];
                    if (ProjectSettings.ProjectVersion == 3.0f && dt.Columns.Count > 19)
                        ProjectSettings.UseNewPhaseLimit = (bool)dt.Rows[dt.Rows.Count - 1][19];
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            return ProjectSettings;
        }
        public BWDecodeSettings LoadDecodeSettings()
        {
            //loadToolSettings()
            string qryToolSettings = "qryToolSettings";
            DataTable dtToolSettings = lwdProjectDB.ExecuteSelectQuery(qryToolSettings);
            if (DecodeSettings == null)
            {
                BWToolSettings toolSettings = new BWToolSettings();
                BWSurfaceSettings surfaceSettings = new BWSurfaceSettings();
                DecodeSettings = new BWDecodeSettings(toolSettings, surfaceSettings);
            }
            if (dtToolSettings.Rows.Count != 0)
            {
               // DecodeSettings.ToolSettings.ToolSize = (BWEnumResToolSize)int.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][1].ToString());//**--
                DecodeSettings.ToolSettings.PulseWidth = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][2].ToString());
                DecodeSettings.ToolSettings.InitTimeDelay = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][3].ToString());
                DecodeSettings.ToolSettings.TimeSyncSignalDelay = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][4].ToString());
                DecodeSettings.ToolSettings.TelFileName = dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][5].ToString();
                DecodeSettings.ToolSettings.AprDist2Bit = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][6].ToString());
                DecodeSettings.ToolSettings.GaDist2Bit = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][7].ToString());
                DecodeSettings.ToolSettings.MwdDist2Bit = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][8].ToString());
                DecodeSettings.ToolSettings.IntHTFDiff = float.Parse(dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][9].ToString());

                string fidSequence = null;
                int numOfFids = 0;
                BWEnumFid[] fidArray;
                int[] repeatArray;
                int loopStartIndex = 0;
                //提取旋转测量序列
                fidSequence = dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][10].ToString();
                getFidSequence(fidSequence, out numOfFids, out fidArray, out repeatArray, out loopStartIndex);
                DecodeSettings.ToolSettings.FidSequence.RotatingFids.NumOfFids = numOfFids;
                DecodeSettings.ToolSettings.FidSequence.RotatingFids.FidArray = fidArray;
                DecodeSettings.ToolSettings.FidSequence.RotatingFids.RepeatArray = repeatArray;
                DecodeSettings.ToolSettings.FidSequence.RotatingFids.LoopStartIndex = loopStartIndex;
                //提取非旋转测量序列（低井斜）
                fidSequence = dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][11].ToString();
                getFidSequence(fidSequence, out numOfFids, out fidArray, out repeatArray, out loopStartIndex);
                DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.NumOfFids = numOfFids;
                DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.FidArray = fidArray;
                DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.RepeatArray = repeatArray;
                DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.LoopStartIndex = loopStartIndex;
                //提取非旋转测量序列（高井斜）
                fidSequence = dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][12].ToString();
                getFidSequence(fidSequence, out numOfFids, out fidArray, out repeatArray, out loopStartIndex);
                DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.NumOfFids = numOfFids;
                DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.FidArray = fidArray;
                DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.RepeatArray = repeatArray;
                DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.LoopStartIndex = loopStartIndex;
                //提取AirHang数据
                byte[] airHangData = (byte[])dtToolSettings.Rows[dtToolSettings.Rows.Count - 1][13];
                string data = Encoding.Unicode.GetString(airHangData);
                string[] airHang = Regex.Split(data, ",", RegexOptions.IgnoreCase);
                double[] airHangData1 = new double[32];
                for (int i = 0; i < 32; i++)
                {
                    airHangData1[i] = double.Parse(airHang[i].ToString());
                }
                DecodeSettings.ToolSettings.AirHangData32 = airHangData1;
                if (airHang.Length - 1 > 32)
                {
                    double[] airHangData8 = new double[8];
                    int k = 32;
                    for (int j = 0; j < 8; j++)
                    {
                        airHangData8[j] = double.Parse(airHang[k].ToString());
                        k++;
                    }
                    DecodeSettings.ToolSettings.AirHangData8 = airHangData8;
                }
                else
                {
                    DecodeSettings.ToolSettings.CalculateCompensatedData();
                }
            }
            //loadSurfaceSettings()
            string qrySurfaceSettings = "qrySurfaceSettings";
            DataTable dtSurfaceSettings = lwdProjectDB.ExecuteSelectQuery(qrySurfaceSettings);
            if (dtSurfaceSettings.Rows.Count != 0)
            {
                DecodeSettings.SurfaceSettings.PumpOnThreshold = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][1].ToString());
                DecodeSettings.SurfaceSettings.MinPulseHeight = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][2].ToString());
                DecodeSettings.SurfaceSettings.BaselinePressure = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][3].ToString());
                DecodeSettings.SurfaceSettings.ExtDistance = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][4].ToString());
                DecodeSettings.SurfaceSettings.ExtHTFDiff = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][5].ToString());
                DecodeSettings.SurfaceSettings.MudResistivity = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][6].ToString());
                DecodeSettings.SurfaceSettings.SurfaceTemperature = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][7].ToString());
                DecodeSettings.SurfaceSettings.Holesize = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][8].ToString());
                DecodeSettings.SurfaceSettings.EnableDCC = (bool)dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][9];
                DecodeSettings.SurfaceSettings.TimeShiftOption = Convert.ToInt32(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][10].ToString());
                DecodeSettings.SurfaceSettings.AziCorr = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][11].ToString());
                DecodeSettings.SurfaceSettings.IncCorr = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][12].ToString());
                string resCali = dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][13].ToString();
                string[] resCali1 = Regex.Split(resCali, ",", RegexOptions.IgnoreCase);
                double[] resCali2 = new double[resCali1.Length - 1];
                for (int i = 0; i < resCali1.Length - 1; i++)
                {
                    resCali2[i] = double.Parse(resCali1[i].ToString());
                }
                DecodeSettings.SurfaceSettings.ResCali = resCali2;
                DecodeSettings.SurfaceSettings.GaCali = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][14].ToString());
                DecodeSettings.SurfaceSettings.MudWeight = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][15].ToString());
                DecodeSettings.SurfaceSettings.MudKCL = double.Parse(dtSurfaceSettings.Rows[dtSurfaceSettings.Rows.Count - 1][16].ToString());

            }
            DecodeSettings.Initial();
            return DecodeSettings;
        }
        public BWRealtimeSettings LoadRealtimeSettings()
        {
            string qryHookloadSettings = "qryHookloadSettings";
            DataTable dtHookloadSettings = lwdProjectDB.ExecuteSelectQuery(qryHookloadSettings);
            if (RealtimeSettings == null)
                RealtimeSettings = new BWRealtimeSettings();
            if (dtHookloadSettings.Rows.Count != 0)
            {
                RealtimeSettings.HookloadSettings.HLLowVolts = double.Parse(dtHookloadSettings.Rows[dtHookloadSettings.Rows.Count - 1][1].ToString());
                RealtimeSettings.HookloadSettings.HLLowValue = double.Parse(dtHookloadSettings.Rows[dtHookloadSettings.Rows.Count - 1][2].ToString());
                RealtimeSettings.HookloadSettings.HLHighVolts = double.Parse(dtHookloadSettings.Rows[dtHookloadSettings.Rows.Count - 1][3].ToString());
                RealtimeSettings.HookloadSettings.HLHighValue = double.Parse(dtHookloadSettings.Rows[dtHookloadSettings.Rows.Count - 1][4].ToString());
                RealtimeSettings.HookloadSettings.HLThreshold = double.Parse(dtHookloadSettings.Rows[dtHookloadSettings.Rows.Count - 1][5].ToString());
            }
            string qryStandpipeSettings = "qryStandpipeSettings";
            DataTable dtStandpipeSettings = lwdProjectDB.ExecuteSelectQuery(qryStandpipeSettings);
            if (dtStandpipeSettings.Rows.Count != 0)
            {
                RealtimeSettings.StandpipeSettings.SPLowVolts = double.Parse(dtStandpipeSettings.Rows[dtStandpipeSettings.Rows.Count - 1][1].ToString());
                RealtimeSettings.StandpipeSettings.SPLowValue = double.Parse(dtStandpipeSettings.Rows[dtStandpipeSettings.Rows.Count - 1][2].ToString());
                RealtimeSettings.StandpipeSettings.SPHighVolts = double.Parse(dtStandpipeSettings.Rows[dtStandpipeSettings.Rows.Count - 1][3].ToString());
                RealtimeSettings.StandpipeSettings.SPHighValue = double.Parse(dtStandpipeSettings.Rows[dtStandpipeSettings.Rows.Count - 1][4].ToString());
            }
            string qryEncoderSettings = "qryEncoderSettings";
            double[] blockHeightTable = null;
            DataTable dtEncoderSettings = lwdProjectDB.ExecuteSelectQuery(qryEncoderSettings);
            if (dtEncoderSettings.Rows.Count != 0)
            {
                blockHeightTable = new double[dtEncoderSettings.Rows.Count * 2];
                int k = 0;
                for (int i = 0; i < dtEncoderSettings.Rows.Count; i++)
                {
                    for (int j = 0; j < dtEncoderSettings.Columns.Count; j++)
                    {
                        blockHeightTable[k] = double.Parse(dtEncoderSettings.Rows[i][j].ToString());
                        k++;

                    }

                }
                RealtimeSettings.EncoderSettings.BlockHeightTable = blockHeightTable;
            }

            return RealtimeSettings;
        }
        public List<BasicSurvey> LoadSurvey()
        {
            string qryName = "qrySurvey";

            DataTable dtSurvey = lwdProjectDB.ExecuteSelectQuery(qryName);
            if (dtSurvey.Rows.Count != 0)
            {
                BasicSurvey survey = new BasicSurvey();
                if (surveyList == null)
                    surveyList = new List<BasicSurvey>();
                for (int i = 0; i < dtSurvey.Rows.Count; i++)
                {
                    survey.Md = double.Parse(dtSurvey.Rows[i][0].ToString());
                    survey.Incl = double.Parse(dtSurvey.Rows[i][1].ToString());
                    survey.Azim = double.Parse(dtSurvey.Rows[i][2].ToString());
                    survey.Type = (BWSurveyType)(Convert.ToByte(dtSurvey.Rows[i][3]));
                    surveyList.Add(survey);
                }
            }
            return surveyList;
        }
        public BWDataset LoadMDTvdTable()
        {
            string qryName = "qryMDTvd";

            DataTable dtMDTvd = lwdProjectDB.ExecuteSelectQuery(qryName);
            if (dtMDTvd.Rows.Count != 0)
            {
                //Survey survey = new Survey();
                if (mdTvdTable == null)
                    mdTvdTable = new BWDataset();
                mdTvdTable.TotalColumns = 4;
                double[] data = new double[dtMDTvd.Rows.Count * mdTvdTable.TotalColumns];
                for (int i = 0; i < dtMDTvd.Rows.Count; i++)
                {
                    data[mdTvdTable.TotalColumns * i + 0] = double.Parse(dtMDTvd.Rows[i][0].ToString());
                    data[mdTvdTable.TotalColumns * i + 1] = double.Parse(dtMDTvd.Rows[i][1].ToString());
                    data[mdTvdTable.TotalColumns * i + 2] = double.Parse(dtMDTvd.Rows[i][2].ToString());
                    data[mdTvdTable.TotalColumns * i + 3] = double.Parse(dtMDTvd.Rows[i][3].ToString());
                }
                mdTvdTable.SetData(4, dtMDTvd.Rows.Count, data);
            }
            return mdTvdTable;

        }
        public BWTieIn LoadTieIn()
        {
            string qryName = "qryTieIn";
            DataTable dt = lwdProjectDB.ExecuteSelectQuery(qryName);
            if (dt.Rows.Count != 0)
            {
                tieIn.TVD = double.Parse(dt.Rows[dt.Rows.Count - 1][1].ToString());
                tieIn.NS = double.Parse(dt.Rows[dt.Rows.Count - 1][2].ToString());
                tieIn.EW = double.Parse(dt.Rows[dt.Rows.Count - 1][3].ToString());
            }
            return tieIn;
        }
        public BWDataset LoadMergedTimeDepthDataset()
        {
            //string qryName = "qryTimeDepth";
            //DataTable dt = lwdProjectDB.ExecuteSelectQuery(qryName);

            ////mergedTimeDepthDataset.Name = "Merged Time Depth";
            //if (dt.Rows.Count != 0)
            //{
            //    int j = 0;
            //    int totalRecords = 0;
            //    double[] timeDepthdata = null;
            //    totalRecords = dt.Rows.Count;
            //    int totalColumns = 2;
            //    timeDepthdata = new double[totalRecords * 2];
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {

            //        timeDepthdata[j] = double.Parse(dt.Rows[i][0].ToString());
            //        j++;
            //        timeDepthdata[j] = double.Parse(dt.Rows[i][1].ToString());
            //        j++;
            //    }
            if (mergedTimeDepthDataset == null)
                mergedTimeDepthDataset = new BWDataset();
            string tableName = "TimeDepth";
            double[] timeDepthdata = null;
            timeDepthdata = lwdProjectDB.GetAllRecordsFromTimeDepthTable(tableName);
            //if (timeDepthdata == null || timeDepthdata.Length == 0)
            //{
            //    mergedTimeDepthDataset.TotalColumns = 4;
            //    //mergedTimeDepthDataset.Name = "Merged Time Depth";
            //    mergedTimeDepthDataset.ColumnNames = new string[] { "Time", "Depth", "OnBottom", "IsBad" };

            //}
            if (timeDepthdata != null)
            {
                mergedTimeDepthDataset.TotalColumns = 4;
                int totalRecords = timeDepthdata.Length / mergedTimeDepthDataset.TotalColumns;
                mergedTimeDepthDataset.Name = "Merged Time Depth";
                mergedTimeDepthDataset.ColumnNames = new string[] { "Time", "Depth", "OnBottom", "IsBad" };
                mergedTimeDepthDataset.SetData(totalRecords, timeDepthdata);
                return mergedTimeDepthDataset;
            }
            else
                return null;

        }
        public List<BWDataset> LoadMergedDepthDatasetList()
        {
            string qryName = null;
            if (mergedDepthDatasetList == null)
                mergedDepthDatasetList = new List<BWDataset>();
            if (ProjectSettings != null && ProjectSettings.IsRealTime == true)
            {
                qryName = "qryRTDataset";
            }
            else
                qryName = "qryMemDataset";
            DataTable dt = lwdProjectDB.ExecuteSelectQuery(qryName);

            if (dt.Rows.Count != 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    BWDataset ds = new BWDataset();
                    ds.Name = dt.Rows[i][0].ToString();
                    //ds.DataType = (BWDataType)Enum.Parse(typeof(BWDataType), dt.Rows[i][1].ToString());
                    ds.DataType = BWDatasetUtility.GetDataType(dt.Rows[i][1].ToString());
                    //ds.DepthType = (BWDepthType)Enum.Parse(typeof(BWDepthType), dt.Rows[i][2].ToString());
                    ds.DepthType = BWDatasetUtility.GetDepthType(dt.Rows[i][2].ToString());
                    ds.DepthUnit = dt.Rows[i][3].ToString();
                    ds.ValueUnit = dt.Rows[i][4].ToString();
                    ds.TotalColumns = Convert.ToInt32(dt.Rows[i][5].ToString());
                    string columnNames = dt.Rows[i][6].ToString();
                    string[] columnName = Regex.Split(columnNames, ",", RegexOptions.IgnoreCase);
                    ds.ColumnNames = columnName;
                    int totalRecords = 0;

                    totalRecords = Convert.ToInt32(dt.Rows[i][7].ToString());
                    ds.DataID = Convert.ToInt32(dt.Rows[i][8].ToString());
                    int dataSize = Convert.ToInt32(dt.Rows[i][9].ToString());
                    byte[] byteData = null;
                    if (dataSize > 0)
                    {
                        byteData = new byte[dataSize];
                        byteData = (byte[])dt.Rows[i][10];
                        dataSize = totalRecords * ds.TotalColumns * sizeof(double);
                        byteData = Zip.Decompress(byteData);
                        double[] dData = new double[dataSize / sizeof(double) + sizeof(double)];
                        Buffer.BlockCopy(byteData, 0, dData, 0, dataSize);
                        ds.SetData(totalRecords, dData);
                    }
                    ds.StartDepth = double.Parse(dt.Rows[i][11].ToString());
                    ds.EndDepth = double.Parse(dt.Rows[i][12].ToString());
                    ds.Step = double.Parse(dt.Rows[i][13].ToString());
                    ds.InterpolateFlag = (BWInterpolateFlag)Convert.ToByte(dt.Rows[i][14].ToString());
                    ds.Comment = dt.Rows[i][15].ToString();
                    mergedDepthDatasetList.Add(ds);
                }
            }
            return mergedDepthDatasetList;
        }
        public List<BWToolParameters> LoadToolParameters()
        {
            if (toolParametersList == null) toolParametersList = new List<BWToolParameters>();
            string qryName = "qryToolParameters";

            DataTable dtToolParameters = lwdProjectDB.ExecuteSelectQuery(qryName);
            if (dtToolParameters.Rows.Count != 0)
            {
                BWToolParameters toolParameters = new BWToolParameters();
                for (int i = 0; i < dtToolParameters.Rows.Count; i++)
                {
                    toolParameters.Type = Enum.GetName(typeof(BWEnumToolType), dtToolParameters.Rows[i][0]);
                    toolParameters.SerialNumber = dtToolParameters.Rows[i][1].ToString();
                    //get toolParameters
                    byte[] toolParameter = (byte[])(dtToolParameters.Rows[i][2]);
                    string parameterData = Encoding.Unicode.GetString(toolParameter);
                    string[] toolParameterData = Regex.Split(parameterData, ",", RegexOptions.IgnoreCase);
                    double[] toolParametersData = new double[toolParameterData.Length - 1];
                    for (int j = 0; j < toolParameterData.Length - 1; j++)
                    {
                        toolParametersData[j] = double.Parse(toolParameterData[j].ToString());
                    }
                    toolParameters.Parameters = toolParametersData;
                    toolParametersList.Add(toolParameters);
                }
            }
            return toolParametersList;
        }
        public bool SaveProjectSettings()
        {
            if (projectSettingsValidateInput() == false) return false;
            string qryName = "qryInsertProjectSettings";
            bool success = false;
            success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteProjectSettings");
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters = setProjectSettingsParameters();
            success = lwdProjectDB.ExecuteQuery(qryName, parameters);
            return success;

        }
        public bool SaveDecodeSettings()
        {

            if (DecodeSettings == null) return false;
            string qryToolSettings = "qryInsertToolSettings";
            if (saveToolSettings(qryToolSettings) == false)
            {
                MessageBox.Show("false in saveToolSettings()");
                return false;
            }
            string qrySurfaceSettings = "qryInsertSurfaceSettings";
            if (saveSurfaceSettings(qrySurfaceSettings) == false)
            {
                MessageBox.Show("false in saveSurfaceSettings()");
                return false;
            }
            return true;

        }
        public bool SaveRealtimeSettings()
        {

            if (realTimeSettingsValidateInput() == false) return false;
            string qryHookloadSettings = "qryInsertHookloadSettings";
            if (saveHookloadSettings(qryHookloadSettings) == false)
            {
                MessageBox.Show("false in saveHookloadSettings()");
                return false;
            }
            string qryStandpipeSettings = "qryInsertStandpipeSettings";
            if (saveStandpipeSettings(qryStandpipeSettings) == false)
            {
                MessageBox.Show("false in saveStandpipeSettings()");
                return false;
            }
            string qryEncoderSettings = "qryInsertEncoderSettings";
            if (saveEncoderSettings(qryEncoderSettings) == false)
            {
                MessageBox.Show("false in saveEncoderSettings()");
                return false;
            }
            return true;
        }
        public bool SaveSurvey()
        {

            string qryName = "qryInsertSurvey";
            bool success = false;
            if (surveyList == null) return false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteSurvey");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                foreach (BasicSurvey newSurvey in surveyList)
                {
                    parameters.Add(new OleDbParameter("@", newSurvey.Md));
                    parameters.Add(new OleDbParameter("@", newSurvey.Incl));
                    parameters.Add(new OleDbParameter("@", newSurvey.Azim));
                    parameters.Add(new OleDbParameter("@", newSurvey.Type));
                    success = lwdProjectDB.ExecuteQuery(qryName, parameters);
                    parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;
        }
        public bool SaveMDTvdTable()
        {
            string qryName = "qryInsertMDTvd";
            bool success = false;
            if (mdTvdTable == null) return false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteMDTvd");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                int totalRecords = 0;
                double[] data = null;
                mdTvdTable.GetData(out totalRecords, out data);
                for (int i = 0; i < totalRecords; i++)
                {
                    parameters.Add(new OleDbParameter("@", data[mdTvdTable.TotalColumns * i + 0]));
                    parameters.Add(new OleDbParameter("@", data[mdTvdTable.TotalColumns * i + 1]));
                    parameters.Add(new OleDbParameter("@", data[mdTvdTable.TotalColumns * i + 2]));
                    parameters.Add(new OleDbParameter("@", data[mdTvdTable.TotalColumns * i + 3]));
                    success = lwdProjectDB.ExecuteQuery(qryName, parameters);
                    parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;

        }
        public bool SaveTieIn()
        {
            string qryName = "qryInsertTieIn";
            bool success = false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteTieIn");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                parameters.Add(new OleDbParameter("@", tieIn.TVD));
                parameters.Add(new OleDbParameter("@", tieIn.NS));
                parameters.Add(new OleDbParameter("@", tieIn.EW));
                success = lwdProjectDB.ExecuteQuery(qryName, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;
        }
        public bool SaveMergedTimeDepthDataset()
        {
            //string qryName = "qryInsertTimeDepth";
            //bool success = false;

            //List<OleDbParameter> parameters = new List<OleDbParameter>();
            //double[] data = null;
            //int totalRecords = 0;
            //mergedTimeDepthDataset.GetData(out totalRecords, out data);
            //for (int i = 0; i < data.Length; )
            //{
            //    //parameters.Add(new OleDbParameter("@", Convert.ToDateTime(BWConverter.SecondsToLongTime(data[i], true, true))));
            //    parameters.Add(new OleDbParameter("@", data[i]));
            //    parameters.Add(new OleDbParameter("@", data[i + 1]));
            //    success = lwdProjectDB.ExecuteQuery(qryName, parameters);
            //    parameters.Clear();
            //    i = i + 2;
            //}

            if (mergedTimeDepthDataset == null || mergedDepthDatasetList.Count == 0) return false;
            int totalRecords = 0;
            double[] data = null;
            bool success = false;
            try
            {
                mergedTimeDepthDataset.GetData(out totalRecords, out data);

                DateTime dt1 = DateTime.Now;
                success = lwdProjectDB.InsertRecordsIntoTimeDepthTable("TimeDepth", mergedTimeDepthDataset.TotalColumns, data);
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2 - dt1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //bool success = lwdProjectDB.SaveMergedTimeDepthDataset(mergedTimeDepthDataset);

            return success;

        }
        public bool SaveROPDataset()
        {
            if (ropDataset == null || ropDataset.TotalRecords == 0) return false;
            int totalRecords = 0;
            double[] data = null;
            bool success = false;
            try
            {
                ropDataset.GetData(out totalRecords, out data);
                success = lwdProjectDB.InsertRecordsIntoTable("ROP", ropDataset.TotalColumns, data);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //bool success = lwdProjectDB.SaveMergedTimeDepthDataset(mergedTimeDepthDataset);

            return success;
        }
        public bool SaveMergedDepthDatasetList()
        {
            bool success = false;
            string qryName = null;
            if (mergedDepthDatasetList == null) return false;
            if (ProjectSettings != null && ProjectSettings.IsRealTime == true)
            {
                qryName = "qryInsertRTDataset";
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteAllRTDataset");
            }
            else
            {
                qryName = "qryInsertMemDataset";
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteAllMemDataset");
            }
            try
            {
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                foreach (BWDataset ds in mergedDepthDatasetList)
                {
                    parameters = setMergedDepthDatasetListParameters(ds);
                    if (parameters == null)
                        continue;
                    else
                        success = lwdProjectDB.ExecuteQuery(qryName, parameters);
                    parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;
        }
        public bool SaveToolParametersList()
        {
            if (DecodeSettings == null || DecodeSettings.ToolSettings == null || DecodeSettings.ToolSettings.ToolParamList == null || DecodeSettings.ToolSettings.ToolParamList.Count == 0) return false;
            bool success = false;
            success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteToolParameters");
            string qryName = "qryInsertToolParameters";
            toolParametersList = DecodeSettings.ToolSettings.ToolParamList;
            try
            {
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                foreach (BWToolParameters pa in toolParametersList)
                {
                    parameters = setToolParameters(pa);
                    if (parameters == null)
                        continue;
                    else
                        success = lwdProjectDB.ExecuteQuery(qryName, parameters);
                    parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;

        }
        //set the parameters
        private List<OleDbParameter> setToolParameters(BWToolParameters pa)
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("@", Enum.Parse(typeof(BWEnumToolType), pa.Type)));
            parameters.Add(new OleDbParameter("@", pa.SerialNumber));
            //set the toolParameters
            string toolParametersData = null;
            for (int k = 0; k < pa.Parameters.Length; k++)
            {
                toolParametersData += pa.Parameters[k] + ",";
            }
            parameters.Add(new OleDbParameter("@", toolParametersData));
            return parameters;
        }
        private List<OleDbParameter> setProjectSettingsParameters()
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();

            parameters.Add(new OleDbParameter("@", ProjectSettings.ProjectName));
            parameters.Add(new OleDbParameter("@", ProjectSettings.CurrentWorkingDirectory));
            parameters.Add(new OleDbParameter("@", ProjectSettings.LengthUnit));
            parameters.Add(new OleDbParameter("@", ProjectSettings.ProjectVersion));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Operator));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Area));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Well));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Wellbore));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Longitude));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Latitude));
            parameters.Add(new OleDbParameter("@", ProjectSettings.Engineer));
            //parameters.Add(new OleDbParameter("@", OleDbType.Date, 50));
            //parameters[11].Value = ProjectSettings.Date;
            parameters.Add(new OleDbParameter("@", ProjectSettings.Date.ToShortDateString()));
            parameters.Add(new OleDbParameter("@", new DateTime(1970, 1, 1).ToShortDateString()));
            if (ProjectSettings.RawDataFileFullName == null)
                parameters.Add(new OleDbParameter("@", ""));
            else
                parameters.Add(new OleDbParameter("@", ProjectSettings.RawDataFileFullName));
            if (ProjectSettings.TimeDepthFileFullName == null)
                parameters.Add(new OleDbParameter("@", ""));
            else
                parameters.Add(new OleDbParameter("@", ProjectSettings.TimeDepthFileFullName));
            parameters.Add(new OleDbParameter("@", ProjectSettings.IsRealTime));
            parameters.Add(new OleDbParameter("@", ProjectSettings.AutoSave));
            parameters.Add(new OleDbParameter("@", ProjectSettings.UseNewTransmissionFormat));
            parameters.Add(new OleDbParameter("@", ProjectSettings.UseNewPhaseLimit));
            return parameters;
        }
        private List<OleDbParameter> setMergedDepthDatasetListParameters(BWDataset ds)
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            if (ds.TotalRecords == 0)
                return null;
            parameters.Add(new OleDbParameter("@", ds.Name));
            parameters.Add(new OleDbParameter("@", BWDatasetUtility.GetDataTypeName(ds.DataType)));
            parameters.Add(new OleDbParameter("@", BWDatasetUtility.GetDepthTypeName(ds.DepthType)));
            parameters.Add(new OleDbParameter("@", ds.DepthUnit.ToString()));
            parameters.Add(new OleDbParameter("@", ds.ValueUnit.ToString()));
            parameters.Add(new OleDbParameter("@", ds.TotalColumns));
            string columnNamesString = null;
            if (ds.ColumnNames == null || ds.ColumnNames.Length < 4)
                parameters.Add(new OleDbParameter("@", "Depth," + ds.Name + "," + "OnBottom," + "IsBad,"));
            else
            {
                for (int j = 0; j < ds.ColumnNames.Length; j++)
                {
                    columnNamesString += ds.ColumnNames[j] + ",";
                }
                parameters.Add(new OleDbParameter("@", columnNamesString));
            }
            parameters.Add(new OleDbParameter("@", ds.TotalRecords));
            parameters.Add(new OleDbParameter("@", ds.DataID));
            int dataSize = 0;
            double[] data = null;
            int totalRecords = 0;
            ds.GetData(out totalRecords, out data);
            dataSize = ds.TotalColumns * totalRecords * sizeof(double);
            byte[] byteData = new byte[dataSize];
            Buffer.BlockCopy(data, 0, byteData, 0, dataSize);
            byteData = Zip.Compress(byteData);
            dataSize = byteData.Length;
            parameters.Add(new OleDbParameter("@", dataSize));
            parameters.Add(new OleDbParameter("@", OleDbType.VarBinary, byteData.Length,
            ParameterDirection.Input, true, 0, 0, null, DataRowVersion.Current, byteData));
            parameters.Add(new OleDbParameter("@", ds.StartDepth));
            parameters.Add(new OleDbParameter("@", ds.EndDepth));
            parameters.Add(new OleDbParameter("@", ds.Step));
            parameters.Add(new OleDbParameter("@", (int)ds.InterpolateFlag));
            if (ds.Comment != null)
                parameters.Add(new OleDbParameter("@", ds.Comment.ToString()));
            else
                parameters.Add(new OleDbParameter("@", ""));
            return parameters;
        }
        private bool saveToolSettings(string qry)
        {
            if (DecodeSettings.ToolSettings == null) return false;
            bool success = false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteToolSettings");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                parameters = setToolSettingsParameters();
                success = lwdProjectDB.ExecuteQuery(qry, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;
        }
        private List<OleDbParameter> setToolSettingsParameters()
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();
           // parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.ToolSize));//**--
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.PulseWidth));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.InitTimeDelay));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.TimeSyncSignalDelay));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.TelFileName));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.AprDist2Bit));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.GaDist2Bit));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.MwdDist2Bit));
            parameters.Add(new OleDbParameter("@", DecodeSettings.ToolSettings.IntHTFDiff));
            //设置旋转测量序列参数
            int numOfFids = DecodeSettings.ToolSettings.FidSequence.RotatingFids.NumOfFids;
            BWEnumFid[] fidArray = DecodeSettings.ToolSettings.FidSequence.RotatingFids.FidArray;
            int[] repeatArray = DecodeSettings.ToolSettings.FidSequence.RotatingFids.RepeatArray;
            int loopStartIndex = DecodeSettings.ToolSettings.FidSequence.RotatingFids.LoopStartIndex + 1;
            string rotatingFidSequence = null;
            string rotatingFids = null;
            for (int i = 0; i < numOfFids; i++)
            {
                rotatingFidSequence += (int)fidArray[i] + "," + repeatArray[i] + ",";
            }
            rotatingFids = numOfFids + "," + rotatingFidSequence + loopStartIndex;
            parameters.Add(new OleDbParameter("@", rotatingFids));
            //设置非旋转测量序列（低井斜）参数
            int numOfNRLowIncFids = DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.NumOfFids;
            BWEnumFid[] NRLowIncFidArray = DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.FidArray;
            int[] NRLowIncRepeatArray = DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.RepeatArray;
            int NRLowIncLoopStartIndex = DecodeSettings.ToolSettings.FidSequence.NRLowIncFids.LoopStartIndex + 1;
            string nrLowIncFidSequence = null;
            string nrLowIncFids = null;
            for (int j = 0; j < numOfNRLowIncFids; j++)
            {
                nrLowIncFidSequence += (int)NRLowIncFidArray[j] + "," + NRLowIncRepeatArray[j] + ",";
            }
            nrLowIncFids = numOfNRLowIncFids + "," + nrLowIncFidSequence + NRLowIncLoopStartIndex;
            parameters.Add(new OleDbParameter("@", nrLowIncFids));
            //设置非旋转测量序列（高井斜）参数
            int numOfNRHighIncFids = DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.NumOfFids;
            BWEnumFid[] NRHighIncFidArray = DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.FidArray;
            int[] NRHighIncRepeatArray = DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.RepeatArray;
            int NRHighIncLoopStartIndex = DecodeSettings.ToolSettings.FidSequence.NRHighIncFids.LoopStartIndex + 1;
            string nrHighIncFidSequence = null;
            string nrHighIncFids = null;
            for (int j = 0; j < numOfNRHighIncFids; j++)
            {
                nrHighIncFidSequence += (int)NRHighIncFidArray[j] + "," + NRHighIncRepeatArray[j] + ",";
            }
            nrHighIncFids = numOfNRHighIncFids + "," + nrHighIncFidSequence + NRHighIncLoopStartIndex;
            parameters.Add(new OleDbParameter("@", nrHighIncFids));
            //设置AirHang参数
            string airHangData = null;
            for (int k = 0; k < DecodeSettings.ToolSettings.AirHangData32.Length; k++)
            {
                airHangData += DecodeSettings.ToolSettings.AirHangData32[k] + ",";
            }
            string airHangData8 = null;
            for (int kk = 0; kk < DecodeSettings.ToolSettings.AirHangData8.Length; kk++)
            {
                airHangData8 += DecodeSettings.ToolSettings.AirHangData8[kk] + ",";
            }
            airHangData += airHangData8;
            parameters.Add(new OleDbParameter("@", airHangData));
            return parameters;
        }
        private bool saveSurfaceSettings(string qry)
        {
            if (surfaceSettingsValidateInput() == false) return false;
            bool success = false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteSurfaceSettings");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                parameters = setSurfaceSettingsParameters();
                success = lwdProjectDB.ExecuteQuery(qry, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;
        }
        private List<OleDbParameter> setSurfaceSettingsParameters()
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.PumpOnThreshold));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.MinPulseHeight));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.BaselinePressure));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.ExtDistance));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.ExtHTFDiff));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.MudResistivity));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.SurfaceTemperature));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.Holesize));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.EnableDCC));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.TimeShiftOption));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.AziCorr));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.IncCorr));
            string resCali = null;
            if (DecodeSettings.SurfaceSettings.ResCali != null)
            {
                for (int i = 0; i < DecodeSettings.SurfaceSettings.ResCali.Length; i++)
                {
                    resCali += DecodeSettings.SurfaceSettings.ResCali[i] + ",";
                }
                parameters.Add(new OleDbParameter("@", resCali));
            }
            else
                parameters.Add(new OleDbParameter("@", "1,1,1,1,1,1,1,1,"));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.GaCali));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.MudWeight));
            parameters.Add(new OleDbParameter("@", DecodeSettings.SurfaceSettings.MudKCL));
            return parameters;
        }
        private bool saveHookloadSettings(string qry)
        {
            bool success = false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteHookloadSettings");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                parameters = setHookloadSettingsParameters();
                success = lwdProjectDB.ExecuteQuery(qry, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;

        }
        private List<OleDbParameter> setHookloadSettingsParameters()
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("@", RealtimeSettings.HookloadSettings.HLLowVolts));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.HookloadSettings.HLLowValue));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.HookloadSettings.HLHighVolts));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.HookloadSettings.HLHighValue));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.HookloadSettings.HLThreshold));
            return parameters;
        }
        private bool saveStandpipeSettings(string qry)
        {
            bool success = false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteStandpipeSettings");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                parameters = setStandpipeSettingsParameters();
                success = lwdProjectDB.ExecuteQuery(qry, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;

        }
        private List<OleDbParameter> setStandpipeSettingsParameters()
        {
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("@", RealtimeSettings.StandpipeSettings.SPLowVolts));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.StandpipeSettings.SPLowValue));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.StandpipeSettings.SPHighVolts));
            parameters.Add(new OleDbParameter("@", RealtimeSettings.StandpipeSettings.SPHighValue));
            return parameters;
        }
        private bool saveEncoderSettings(string qry)
        {
            bool success = false;
            try
            {
                success = lwdProjectDB.ClearAllRecordsFromTable("qryDeleteEncoderSettings");
                List<OleDbParameter> parameters = new List<OleDbParameter>();
                for (int i = 0; i < RealtimeSettings.EncoderSettings.BlockHeightTable.Length; )
                {
                    parameters.Add(new OleDbParameter("@", RealtimeSettings.EncoderSettings.BlockHeightTable[i]));
                    parameters.Add(new OleDbParameter("@", RealtimeSettings.EncoderSettings.BlockHeightTable[i + 1]));
                    success = lwdProjectDB.ExecuteQuery(qry, parameters);
                    parameters.Clear();
                    i = i + 2;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return success;
        }
        private void getFidSequence(string fidSequence, out int numOfFids, out BWEnumFid[] fidArray, out int[] repeatArray, out int loopStartIndex)
        {
            string[] fidData = null;
            if (fidSequence != null)
            {
                fidData = Regex.Split(fidSequence, ",", RegexOptions.IgnoreCase);
            }
            numOfFids = int.Parse(fidData[0]);
            int Index = 1;
            fidArray = new BWEnumFid[numOfFids];
            repeatArray = new int[numOfFids];
            for (int i = 0; i < numOfFids; i++)
            {
                fidArray[i] = (BWEnumFid)Enum.Parse(typeof(BWEnumFid), fidData[Index].ToString());
                Index++;
                repeatArray[i] = int.Parse(fidData[Index]);
                Index++;

            }
            loopStartIndex = int.Parse(fidData[fidData.Length - 1]) - 1;
        }
        //validateInput()
        private bool projectSettingsValidateInput()
        {
            if (ProjectSettings == null)
            {
                string message = MyStrings.String_ProjectSettings_is_null;
                MessageBox.Show(message);
                return false;

            }
            if (ProjectSettings.Longitude.Length > 32)
            {
                string message = MyStrings.String_The_length_0f_longitude_should_be_less_than_32;
                MessageBox.Show(message);
                return false;
            }
            if (ProjectSettings.ProjectName.Length > 32)
            {
                string message = MyStrings.String_The_length_0f_projectName_should_be_less_than_32;
                MessageBox.Show(message);
                return false;
            }
            //if (ProjectSettings.Date > System.DateTime.Now)
            //{
            //    string message = MyStrings.String_StartDate_should_be_less_than_EndDate;
            //    MessageBox.Show(message);
            //    return false;
            //}
            if (ProjectSettings.RawDataFileFullName != null && ProjectSettings.RawDataFileFullName.Length > 255)
            {
                string message = MyStrings.String_The_length_of_rawDataFileFullName_should_be_less_than_255;
                MessageBox.Show(message);
                return false;
            }
            if (ProjectSettings.TimeDepthFileFullName != null && ProjectSettings.TimeDepthFileFullName.Length > 255)
            {
                string message = MyStrings.String_The_length_of_timeDepthFileFullName_should_be_less_than_255;
                MessageBox.Show(message);
                return false;
            }

            return true;
        }
        private bool decodeSettingsValidateInput()
        {
            if (DecodeSettings == null)
            {
                string message = MyStrings.String_SurfaceSettings_is_null;
                MessageBox.Show(message);
                return false;
            }
            return true;
        }
        private bool toolSettingsValidateInput()
        {
            if (DecodeSettings.ToolSettings == null)
            {
                string message = MyStrings.String_ToolSettings_is_null;
                MessageBox.Show(message);
                return false;
            }
            return true;
        }
        private bool surfaceSettingsValidateInput()
        {
            if (DecodeSettings.SurfaceSettings == null)
            {
                string message = MyStrings.String_SurfaceSettings_is_null;
                MessageBox.Show(message);
                return false;
            }
            string resCali = null;
            if (DecodeSettings.SurfaceSettings.ResCali != null)
            {
                for (int i = 0; i < DecodeSettings.SurfaceSettings.ResCali.Length; i++)
                {
                    resCali += DecodeSettings.SurfaceSettings.ResCali[i] + ",";
                }
                if (resCali.Length > 255)
                {
                    string message = MyStrings.String_The_length_of_resCali_should_be_less_than_255;
                    MessageBox.Show(message);
                    return false;
                }
            }
            return true;

        }
        private bool realTimeSettingsValidateInput()
        {
            if (RealtimeSettings == null)
            {
                string message = MyStrings.String_RealtimeSettings_is_null;
                MessageBox.Show(message);
                return false;
            }
            return true;
        }
        private bool HookloadSettingsValidateInput()
        {

            //if (RealtimeSettings.HookloadSettings.HLLowVolts >= RealtimeSettings.HookloadSettings.HLHighVolts)
            //{
            //       String msg = MyStrings.String_Low_volts_should_be_less_than_high_volts;
            //    MessageBox.Show(msg);
            //    return false;
            //}

            //if (RealtimeSettings.HookloadSettings.HLLowValue >= RealtimeSettings.HookloadSettings.HLHighValue)
            //{
            //     String msg = MyStrings.String_Low_value_should_be_less_than_high_value;
            //    MessageBox.Show(msg);
            //    return false;
            //}

            //if (RealtimeSettings.HookloadSettings.HLLowValue > RealtimeSettings.HookloadSettings.HLThreshold || RealtimeSettings.HookloadSettings.HLThreshold > HookloadSettings.HLHighValue)
            //{
            //      String msg = MyStrings.String_Threshold_value_should_be_between_low_and_high_values;
            //    MessageBox.Show(msg);
            //    return false;
            //}
            return true;
        }
        private bool standpipeSettingsValidateInput()
        {

            return true;
        }
        private bool encoderSettingsValidateInput()
        {

            return true;
        }
        private bool mergedTimeDepthDatasetValidateInput()
        {
            foreach (BWDataset ds in mergedDepthDatasetList)
            {

            }
            return true;
        }
        # endregion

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
                    int totalRecords = timeDepthData.Length / totalColumns;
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

            currentRunStartTime = rt1r.StartTime;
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

            // make copies of RawDataset, TimeDepthDataset, TimeDatasetList, and DepthDatasetList from project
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

            currentRunStartTime = 0;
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
                //String startTime = BWConverter.SecondsToLongTime(rt1r.StartTime, false, true);
                //String[] temp = startTime.Split(new Char[] { '/', ':', ' ' });
                //if (temp != null && temp.Length >= 6)
                //{
                //    startTime = temp[2] + temp[0] + temp[1] + " " + temp[3] + temp[4] + temp[5];
                //}
                String startTime = BWConverter.SecondsToLongTime2(rt1r.StartTime);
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
                //String startTime = BWConverter.SecondsToLongTime(mem1r.StartTime, false, true);
                //String[] temp = startTime.Split(new Char[] { '/', ':', ' ' });
                //if (temp != null && temp.Length >= 6)
                //{
                //    startTime = temp[2] + temp[0] + temp[1] + " " + temp[3] + temp[4] + temp[5];
                //}
                String startTime = BWConverter.SecondsToLongTime2(mem1r.StartTime);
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

        public void ExportTimeDepth()
        {
            if (mergedTimeDepthDataset == null ||
                mergedTimeDepthDataset.TotalRecords == 0) return;

            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String realtimeDir = Path.Combine(projectDir, "Realtime");
            Directory.CreateDirectory(realtimeDir);

            saveDatasetToFile(mergedTimeDepthDataset, realtimeDir);
        }

        public void ImportRealtimeData()
        {
            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String realtimeDir = Path.Combine(projectDir, "Realtime");
            DirectoryInfo realtimeDirInfo = new DirectoryInfo(realtimeDir);
            if (realtimeDirInfo.Exists == false) return;


            realtimeData.RealtimeDataRunList = new List<BWRealtimeDataOneRun>();
            realtimeData.MergedDepthDatasetList = new List<BWDataset>();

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
                    String runDirFullPath = Path.Combine(realtimeDir, runDir.Name);
                    String fileFullName = Path.Combine(runDirFullPath, "Time Depth.txt");
                    readDatasetFromFile(out rt1r.TimeDepthDataset, fileFullName);

                    // time curves
                    String timeCurvesDir = Path.Combine(runDirFullPath, "Time Curves");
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
                    String depthCurvesDir = Path.Combine(runDirFullPath, "Depth Curves");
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

                    // insert in order of run number
                    int index = 0;
                    for (int i = 0; i < realtimeData.RealtimeDataRunList.Count; i++)
                    {
                        if (runNumber <= realtimeData.RealtimeDataRunList[i].RunNumber) break;
                        index++;
                    }
                    realtimeData.RealtimeDataRunList.Insert(index, rt1r);
                }
            }

            // merged time depth dataset
            MergedTimeDepthDataset = realtimeData.MergeTimeDepthDataset();

            // merged depth curves
            String mergedDepthCurvesDir = Path.Combine(realtimeDir, "Depth Curves");
            DirectoryInfo mergedDepthCurvesDirInfo = new DirectoryInfo(mergedDepthCurvesDir);
            if (mergedDepthCurvesDirInfo.Exists == true)
            {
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
            }
            MergedDepthDatasetList = realtimeData.MergedDepthDatasetList;
        }

        public void ImportMemoryData()
        {
            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String memoryDir = Path.Combine(projectDir, "Memory");
            DirectoryInfo memoryDirInfo = new DirectoryInfo(memoryDir);
            if (memoryDirInfo.Exists == false) return;

            memoryData.MemoryDataRunList = new List<BWMemoryDataOneRun>();
            memoryData.MergedDepthDatasetList = new List<BWDataset>();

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
                    String runDirFullPath = Path.Combine(memoryDir, runDir.Name);
                    String timeCurvesDir = Path.Combine(runDirFullPath, "Time Curves");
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
                    String depthCurvesDir = Path.Combine(runDirFullPath, "Depth Curves");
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
                                if (dataset != null) mem1r.DepthDatasetList.Add(dataset);
                            }
                        }
                    }

                    // insert in order of run number
                    int index = 0;
                    for (int i = 0; i < memoryData.MemoryDataRunList.Count; i++)
                    {
                        if (runNumber >= memoryData.MemoryDataRunList[i].RunNumber) break;
                        index++;
                    }
                    memoryData.MemoryDataRunList.Insert(index, mem1r);
                }
            }

            // merged depth curves
            String mergedDepthCurvesDir = Path.Combine(memoryDir, "Depth Curves");
            DirectoryInfo mergedDepthCurvesDirInfo = new DirectoryInfo(mergedDepthCurvesDir);
            if (mergedDepthCurvesDirInfo.Exists == true)
            {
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
            }
            MergedDepthDatasetList = memoryData.MergedDepthDatasetList;
        }

        public void ImportTimeDepth()
        {
            String projectDir = ProjectSettings.CurrentWorkingDirectory;
            String realtimeDir = Path.Combine(projectDir, "Realtime");
            DirectoryInfo realtimeDirInfo = new DirectoryInfo(realtimeDir);
            if (realtimeDirInfo.Exists == false) return;

            // time depth dataset
            String fileFullName = Path.Combine(realtimeDir, "Merged Time Depth.txt");
            readDatasetFromFile(out mergedTimeDepthDataset, fileFullName);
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

        public BWDataset ProcessTimeDepthDataset(BWDataset timeDepthDS)
        {
            int totalRecords = 0;
            double[] data = null;
            timeDepthDS.GetData(out totalRecords, out data);
            int totalColumns = timeDepthDS.TotalColumns;
            if (totalRecords == 0 || data == null || totalColumns < 2) return timeDepthDS;

            List<BWDataPoint> dpList = new List<BWDataPoint>();
            double[] temp = new double[totalColumns];
            for (int j = 0; j < totalColumns; j++) temp[j] = data[j];
            double curTime = data[0];
            double curDepth = data[1];
            dpList.Add(new BWDataPoint(temp));

            for (int i = 1; i < totalRecords; i++)
            {
                double time = data[i * totalColumns + 0];
                double depth = data[i * totalColumns + 1];
                if (depth - curDepth < -0.25 ||     // lifted too much
                    depth - curDepth < 0.05) continue;      // too close
                else
                {
                    temp[0] = time;
                    temp[1] = depth;
                    if (totalColumns == 4)
                    {
                        temp[2] = data[i * totalColumns + 2];
                        temp[3] = data[i * totalColumns + 3];
                    }
                    dpList.Add(new BWDataPoint(temp));
                    curTime = time;
                    curDepth = depth;
                }
            }

            timeDepthDS.SetData(dpList);

            return timeDepthDS;
        }

        /// <summary>
        /// get temperature from temperature's dataset at given depth
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        public double GetTemperature(double depth)
        {
            double temperature = 25;    // default to 25 degree C

            if (MergedTemperatureDataset == null || MergedTemperatureDataset.TotalRecords == 0) return temperature;

            int totalRecords = 0;
            double[] data = null;
            MergedTemperatureDataset.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0) return temperature;

            int totalColumns = MergedTemperatureDataset.TotalColumns;
            int lastIndex = -1;
            BWDatasetUtility.BinarySearch(data, totalColumns, totalRecords, 0, 1, depth, false, out temperature, ref lastIndex, BWInterpolateFlag.flagInterpolateLine);

            return temperature;
        }

        public double Md2Tvd(double md)
        {
            if (mdTvdTable == null || mdTvdTable.TotalRecords == 0) return md;

            mdTvdTable.Sort(0, true);

            double[] data = null;
            int totalRecords = 0;
            mdTvdTable.GetData(out totalRecords, out data);

            if (data == null || totalRecords == 0) return md;

            double tvd = 0;
            int lastIndex = -1;
            BWDatasetUtility.BinarySearch(data, mdTvdTable.TotalColumns, totalRecords, 0, 1, md, false, out tvd, ref lastIndex);

            return tvd;
        }
        public void Md2Tvd(BWDataset dataset)
        {
            if (dataset == null || dataset.GetData() == null ||
                mdTvdTable == null || mdTvdTable.TotalRecords == 0) return;
            mdTvdTable.Sort(0, true);

            double[] data = null;
            int totalRecords = 0;
            mdTvdTable.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0) return;

            List<BWDataPoint> dpList = dataset.GetData();
            foreach (BWDataPoint dp in dpList)
            {
                dp[0] = Md2Tvd(dp[0]);
            }

            dataset.DepthType = BWDepthType.typeDepthTVD;
        }

        public double Tvd2Md(double tvd)
        {
            if (mdTvdTable == null || mdTvdTable.TotalRecords == 0) return tvd;

            mdTvdTable.Sort(1, true);

            double[] data = null;
            int totalRecords = 0;
            mdTvdTable.GetData(out totalRecords, out data);

            if (data == null || totalRecords == 0) return tvd;

            double md = 0;
            int lastIndex = -1;
            BWDatasetUtility.BinarySearch(data, mdTvdTable.TotalColumns, totalRecords, 1, 0, tvd, false, out md, ref lastIndex);

            return md;
        }
        public void Tvd2Md(BWDataset dataset)
        {
            if (dataset == null || dataset.GetData() == null ||
                mdTvdTable == null || mdTvdTable.TotalRecords == 0) return;
            mdTvdTable.Sort(1, true);

            double[] data = null;
            int totalRecords = 0;
            mdTvdTable.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0) return;

            List<BWDataPoint> dpList = dataset.GetData();
            foreach (BWDataPoint dp in dpList)
            {
                dp[0] = Tvd2Md(dp[0]);
            }

            dataset.DepthType = BWDepthType.typeDepthMD;
        }

        public void ExportToRealtimeDatabase(List<BWDataset> depthDatasetList)
        {
            if (depthDatasetList == null || depthDatasetList.Count == 0) return;

            foreach (BWDataset dataset in depthDatasetList)
            {
                if (dataset == null || dataset.TotalRecords == 0) continue;
                if (String.Compare(dataset.Name, "Inc", true) == 0 ||
                    String.Compare(dataset.Name, "Azi", true) == 0 ||
                    String.Compare(dataset.Name, "GA", true) == 0)
                {
                    List<BWDataPoint> dpList = dataset.GetData();
                    foreach (BWDataPoint dp in dpList)
                    {
                        if (dp == null || dp.DataPoint == null || dp.DataPoint.Length < 2) continue;
                        InsertDataIntoDatabase(dp[0], dp[1], dataset.Name);
                    }
                }
                else if (String.Compare(dataset.Name, BWUftTelMemData.RTResCurveName1 + "_BC", true) == 0 ||
                    String.Compare(dataset.Name, BWUftTelMemData.RTResCurveName2 + "_BC", true) == 0)
                {
                    List<BWDataPoint> dpList = dataset.GetData();
                    foreach (BWDataPoint dp in dpList)
                    {
                        if (dp == null || dp.DataPoint == null || dp.DataPoint.Length < 2) continue;
                        InsertDataIntoDatabase(dp[0], dp[1], dataset.Name.Substring(0, 4));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MD"></param>
        /// <param name="value"></param>
        /// <param name="curveName">Inc, Azi, BWUftTelMemData.RTResCurveName1, BWUftTelMemData.RTResCurveName2, GA</param>
        /// <returns></returns>
        public bool InsertDataIntoDatabase(double MD, double value, String curveName)
        {
            if (lwdWellDB == null)
            {
                String depthUnit = ProjectSettings.LengthUnit;
                if (BWAccessLWDWellDB.CreateWellDB(lwdWellDBFileFullName, depthUnit) == false) return false;

                lwdWellDB = new BWAccessLWDWellDB(lwdWellDBFileFullName);
                lwdWellDB.Open();
            }

            bool success = false;
            //switch (curveName.ToUpper())
            //{
            //    case "INC":
            //        success = lwdWellDB.InsertRecordIntoIncTable(MD, value);
            //        break;
            //    case "AZI":
            //        success = lwdWellDB.InsertRecordIntoAziTable(MD, value);
            //        break;
            //    case BWUftTelMemData.RTResCurveName1 + "_BC":
            //        success = lwdWellDB.InsertRecordIntoRes1Table(MD, value);
            //        break;
            //    case BWUftTelMemData.RTResCurveName2 + "_BC":
            //        success = lwdWellDB.InsertRecordIntoRes2Table(MD, value);
            //        break;
            //    case "GA":
            //        success = lwdWellDB.InsertRecordIntoGATable(MD, value);
            //        break;
            //    default:
            //        break;
            //}

            success = lwdWellDB.InsertRecordIntoTable(curveName, MD, value);

            return success;
        }
        public void WitsExport(double bitMD, List<BWDataset> depthDatasetList)
        {
            if (depthDatasetList == null || depthDatasetList.Count == 0) return;
            if (Wits == null) Wits = new BWWits();

            if (MergedTimeDepthDataset != null && MergedTimeDepthDataset.TotalRecords > 0)
            {
                double[] data = null;
                int totalRecords = 0;
                MergedTimeDepthDataset.GetData(out totalRecords, out data);
                if (data != null && totalRecords > 0)
                {
                    double lastWitsMD = data[MergedTimeDepthDataset.TotalColumns * (totalRecords - 1) + 1];
                    if (bitMD > lastWitsMD) return;
                }
            }

            foreach (BWDataset dataset in depthDatasetList)
            {
                if (dataset == null || dataset.TotalRecords == 0) continue;
                int witsIndex = BWWitsDataRecord.GetWitsDataIndex(dataset.Name);
                if (witsIndex >= (int)BWEnumWitsData.FirstSurveyItem && witsIndex <= (int)BWEnumWitsData.LastSurveyItem ||
                    witsIndex >= (int)BWEnumWitsData.FirstFormationItem && witsIndex <= (int)BWEnumWitsData.LastFormationItem)
                {
                    List<BWDataPoint> dpList = dataset.GetData();
                    foreach (BWDataPoint dp in dpList)
                    {
                        if (dp == null || dp.DataPoint == null || dp.DataPoint.Length < 2) continue;

                        if (witsIndex >= (int)BWEnumWitsData.FirstSurveyItem && witsIndex <= (int)BWEnumWitsData.LastSurveyItem)
                        {
                            BWWitsDataRecord witsRecord7 = new BWWitsDataRecord7(DateTime.Now, dataset.Name.ToUpper(), bitMD, dp[0], dp[1]);
                            Wits.Export(witsRecord7);
                        }
                        else if (witsIndex >= (int)BWEnumWitsData.FirstFormationItem && witsIndex <= (int)BWEnumWitsData.LastFormationItem)
                        {
                            BWWitsDataRecord witsRecord8 = new BWWitsDataRecord8(DateTime.Now, dataset.Name.ToUpper(), bitMD, dp[0], dp[1]);
                            Wits.Export(witsRecord8);
                        }
                    }
                }
            }
        }
        public void WitsExportSensorData(BWWitsSensorData sensorData)
        {
            if (Wits == null) Wits = new BWWits();

            // separate one sensor data into two data records
            BWWitsDataRecord1 record1 = new BWWitsDataRecord1(sensorData.DataTime, sensorData.BitMD, sensorData.BlockPos, sensorData.SPP, sensorData.Hookload);
            Wits.Export(record1);
            BWWitsDataRecord2 record2 = new BWWitsDataRecord2(sensorData.DataTime, sensorData.MD, sensorData.ROP);
            Wits.Export(record2);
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
            if (data == null || data.Length < 2 || totalColumns < 2) return;
            totalRecords = data.Length / totalColumns;
            dataset = new BWDataset();
            dataset.Name = name;
            if (totalColumns == 4)
            {
                if (dataset.Name == "Merged Time Depth")
                    dataset.ColumnNames = new string[] { "Time", "Depth", "OnBottom", "IsBad" };
                else
                    dataset.ColumnNames = new string[] { "Depth", "Value", "OnBottom", "IsBad" };
            }
            else if (totalColumns == 11)
            {
                if (dataset.Name.StartsWith("IDirRes", StringComparison.OrdinalIgnoreCase) == true)
                {
                    dataset.ColumnNames = new string[] { "Depth", "DirRes0", "DirRes1", "DirRes2", "DirRes3", "DirRes4", "DirRes5", "DirRes6", "DirRes7", "Theta", "Distance" };
                }
            }

            // setup data type based on curve name
            dataset.DataType = getLWDDataTypeByCurveName(name);

            dataset.SetData(totalColumns, totalRecords, data);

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
                curveName.StartsWith("H12A", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("H34P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("H34A", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L12P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L12A", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L34P", StringComparison.OrdinalIgnoreCase) == true ||
                curveName.StartsWith("L34A", StringComparison.OrdinalIgnoreCase) == true) return BWDataType.typeDataResistivity;
            else if (String.Compare(curveName, "GA", true) == 0) return BWDataType.typeDataGamma;
            else if (curveName.StartsWith("IDirRes", StringComparison.OrdinalIgnoreCase) == true) return BWDataType.typeDataDirRes;
            else return BWDataType.typeDataCurve;
        }
        /// <summary>
        /// converts mergedTimeDepthDataset to a dataset with 4 columns: 
        /// Time, Depth, OnBottom, IsBad
        /// </summary>
        /// <param name="dataset"></param>
        /// <returns></returns>
        public static BWDataset AddColumnsToTimeDepthDataset(BWDataset dataset, bool onBottom, bool isBad)
        {
            //if (dataset == null || dataset.TotalColumns == 4) return dataset;
            // some dataset, whose TotalColumns = 4, but ColumnNames.Length = 2, and dataPoints[0].Length = 2
            if (dataset == null) return dataset;
            if (dataset.TotalColumns == 4)
            {
                if (dataset.TotalRecords > 0 && dataset.GetData()[0].DataPoint.Length == 2) dataset.TotalColumns = 2;
                else return dataset;
            }

            int totalRecords = 0;
            double[] data = null;
            int totalColumns = dataset.TotalColumns;

            dataset.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0)
            {
                dataset.TotalColumns = 4;
                dataset.ColumnNames = new String[] { "Time", "Depth", "OnBottom", "IsBad" };
                return dataset;
            }

            int totalColumnsNew = 4;
            double[] dataNew = new double[totalRecords * totalColumnsNew];
            for (int i = 0; i < totalRecords; i++)
            {
                dataNew[i * totalColumnsNew + 0] = data[i * totalColumns + 0];
                dataNew[i * totalColumnsNew + 1] = data[i * totalColumns + 1];
                dataNew[i * totalColumnsNew + 2] = onBottom ? 1 : 0;
                dataNew[i * totalColumnsNew + 3] = isBad ? 1 : 0;
            }

            dataset.SetData(totalColumnsNew, totalRecords, dataNew);
            dataset.ColumnNames = new String[] { "Time", "Depth", "OnBottom", "IsBad" };

            return dataset;
        }
        /// <summary>
        /// converts mergedDepthDatasetList to a list of datasets with 2 more extra columns: 
        /// Depth, v1, ..., vn, OnBottom, IsBad
        /// </summary>
        /// <param name="datasetList"></param>
        /// <returns></returns>
        public static List<BWDataset> AddColumnsToDepthDatasetList(List<BWDataset> datasetList, bool onBottom, bool isBad)
        {
            if (datasetList == null || datasetList.Count == 0) return datasetList;

            foreach (BWDataset dataset in datasetList)
            {
                //if (dataset == null) continue;
                //if (dataset.DataType != BWDataType.typeDataDirRes && dataset.TotalColumns == 4) continue;
                // some dataset, whose TotalColumns = 4, but ColumnNames.Length = 2, and dataPoints[0].Length = 2
                if (dataset == null) continue;
                if (dataset.DataType != BWDataType.typeDataDirRes && dataset.TotalColumns == 4)
                {
                    if (dataset.TotalRecords > 0 && dataset.GetData()[0].DataPoint.Length == 2) dataset.TotalColumns = 2;
                    else continue;
                }
                if (dataset.DataType == BWDataType.typeDataDirRes && dataset.TotalColumns == 11)
                {
                    //if (dataset.TotalRecords > 0 && dataset.GetData()[0].DataPoint.Length == 9) dataset.TotalColumns = 9;
                    //else continue;
                    continue;   // DirRes: do not add IsBottom and IsBad

                }

                // temperary fix for projects having imported realtime data with IDirRes
                if (dataset.Name.StartsWith("IDirRes", StringComparison.OrdinalIgnoreCase) == true)
                {
                    dataset.DataType = BWDataType.typeDataDirRes;
                    dataset.ColumnNames = new string[] { "Depth", "DirRes0", "DirRes1", "DirRes2", "DirRes3", "DirRes4", "DirRes5", "DirRes6", "DirRes7", "Theta", "Distance" };
                    continue;
                }

                int totalRecords = 0;
                double[] data = null;
                int totalColumns = dataset.TotalColumns;

                dataset.GetData(out totalRecords, out data);
                if (data == null || totalRecords == 0)
                {
                    dataset.TotalColumns = totalColumns + 2;
                    dataset.ColumnNames = new String[] { "Depth", dataset.Name, "OnBottom", "IsBad" };
                    continue;
                }

                int totalColumnsNew = totalColumns + 2;
                double[] dataNew = new double[totalRecords * totalColumnsNew];
                for (int i = 0; i < totalRecords; i++)
                {
                    for (int j = 0; j < totalColumns; j++)
                    {
                        dataNew[i * totalColumnsNew + j] = data[i * totalColumns + j];
                    }
                    dataNew[i * totalColumnsNew + totalColumnsNew - 2] = onBottom ? 1 : 0;
                    dataNew[i * totalColumnsNew + totalColumnsNew - 1] = isBad ? 1 : 0;
                }

                dataset.SetData(totalColumnsNew, totalRecords, dataNew);
                if (dataset.ColumnNames == null)
                {   // some datasets in old projects, ColumnNames == null
                    dataset.ColumnNames = new String[] { "Depth", dataset.Name, "OnBottom", "IsBad" };
                }
                else
                {
                    String[] colNamesNew = new string[totalColumnsNew];
                    for (int j = 0; j < totalColumns; j++) colNamesNew[j] = dataset.ColumnNames[j];
                    colNamesNew[totalColumnsNew - 2] = "OnBottom";
                    colNamesNew[totalColumnsNew - 1] = "IsBad";
                    dataset.ColumnNames = colNamesNew;
                }
            }

            return datasetList;
        }
    }

    [Serializable]
    public class BWProjectSettings
    {
        public String ProjectName;
        public String CurrentWorkingDirectory;
        public String LengthUnit;
        public String SonicUnit;
        public float ProjectVersion;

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
        //public bool UseNewDrillingMonitor;
        public bool UseNewTransmissionFormat;           // SYSERRX uses 3 bits instead of 2 bits
        public bool UseNewPhaseLimit;                   // RT phase limit: old: [-0.4985, 103.73], new: [-2, 50]

        public bool IsDepthUnitFeet
        {
            get
            {
                if (ProjectVersion <= 2.0) return false;    // project version <= 2.0 should be all in meters

                Unit unit = new Unit(LengthUnit);
                if (unit == EnumUnit.FEET)
                {
                    return true;
                }
                else return false;
            }
        }

        public BWProjectSettings()
        {
            ProjectName = "Test";
            CurrentWorkingDirectory = "";
            LengthUnit = "feet";
            SonicUnit = "us/ft";
            ProjectVersion = 1.0f;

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
            //UseNewDrillingMonitor = true;
        }
    }

    [Serializable]
    public struct BWHookloadSettings
    {
        // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
        public double HLLowVolts;
        public double HLHighVolts;
        public double HLLowValue;      // klbf
        public double HLHighValue;  // klbf
        public double HLThreshold;   // klbf

        public void Initial()
        {
            HLLowVolts = -10;
            HLHighVolts = 10;
            HLLowValue = 0;      // klbf
            HLHighValue = 1000;  // klbf
            HLThreshold = 100;   // klbf
        }
    }
    [Serializable]
    public struct BWStandpipeSettings
    {
        // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
        public double SPLowVolts;
        public double SPHighVolts;
        public double SPLowValue;      // psi
        public double SPHighValue;  // psi

        public void Initial()
        {
            SPLowVolts = -10;
            SPHighVolts = 10;
            SPLowValue = 0;      // psi
            SPHighValue = 1000;  // psi
        }
    }
    [Serializable]
    public struct BWEncoderSettings
    {
        // 3. Digital sensor calibration. determines the block height based on encoder counts
        // columns: Height, Count
        // Count values are increasing
        private double[] blockHeightTable;
        public double[] BlockHeightTable
        {
            get
            {   // prevent blockHeightTable from null
                if (blockHeightTable != null) return blockHeightTable;
                else
                {
                    Initial();
                    return blockHeightTable;
                }
            }

            set { blockHeightTable = value; }
        }

        public void Initial()
        {
            blockHeightTable = new double[2 * 2];
            blockHeightTable[2 * 0] = 0;
            blockHeightTable[2 * 0 + 1] = -10000;
            blockHeightTable[2 * 1] = 100;
            blockHeightTable[2 * 1 + 1] = 10000;
        }
    }
    [Serializable]
    public struct BWInitialDepthSettings
    {
        // 4. initial setup
        public double InitMD;
        public double InitBitMD;
        public int InitCount;
        public double InitBlockPos;

        public void Initial()
        {
            InitMD = 0;
            InitBitMD = 0;
            InitCount = 0;
            InitBlockPos = 0;
        }
    }
    [Serializable]
    public struct BWCurrentDepthSettings
    {
        public double CurrentMD;
        public double CurrentBitMD;
        public int CurrentCountMe;
        public double CurrentBlockPos;

        public void Initial()
        {
            CurrentMD = 0;
            CurrentBitMD = 0;
            CurrentCountMe = 0;
            CurrentBlockPos = 0;
        }
    }
    [Serializable]
    public class BWRealtimeSettings
    {
        // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
        public BWHookloadSettings HookloadSettings;
        // keep these variables for loading old project's realtime settings, till 12/31/2013
        public double hlLowVolts = -10;
        public double hlHighVolts = 10;
        public double hlLowValue = 0;      // klbf
        public double hlHighValue = 1000;  // klbf
        public double hlThreshold = 100;   // klbf

        // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
        public BWStandpipeSettings StandpipeSettings;
        // keep these variables for loading old project's realtime settings, till 12/31/2013
        public double spLowVolts = -10;
        public double spHighVolts = 10;
        public double spLowValue = 0;      // psi
        public double spHighValue = 1000;  // psi

        // 3. Digital sensor calibration. determines the block height based on encoder counts
        public BWEncoderSettings EncoderSettings;
        // keep these variables for loading old project's realtime settings, till 12/31/2013
        // columns: Height, Count
        // Count values are increasing
        public double[] blockHeightTable;

        // 4. initial setup
        public BWInitialDepthSettings InitialDepthSettings;
        // keep these variables for loading old project's realtime settings, till 12/31/2013
        public double initMD;
        public double initBitMD;
        public int initCount;
        public double initBlockPos;

        //public void Copy(BWRealtimeSettings rtSettings)
        //{
        //    // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
        //    HookloadSettings = rtSettings.HookloadSettings;
        //    //hlLowVolts = rtSettings.hlLowVolts;
        //    //hlHighVolts = rtSettings.hlHighVolts;
        //    //hlLowValue = rtSettings.hlLowValue;      // klbf
        //    //hlHighValue = rtSettings.hlHighValue;  // klbf
        //    //hlThreshold = rtSettings.hlThreshold;   // klbf

        //    // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
        //    StandpipeSettings = rtSettings.StandpipeSettings;
        //    //spLowVolts = rtSettings.spLowVolts;
        //    //spHighVolts = rtSettings.spHighVolts;
        //    //spLowValue = rtSettings.spLowValue;      // psi
        //    //spHighValue = rtSettings.spHighValue;  // psi

        //    // 3. Digital sensor calibration. determines the block height based on encoder counts
        //    // columns: Height, Count
        //    // Count values are increasing
        //    if (rtSettings.blockHeightTable != null && rtSettings.blockHeightTable.Length > 0)
        //    {
        //        blockHeightTable = new double[rtSettings.blockHeightTable.Length];
        //        Array.Copy(rtSettings.blockHeightTable, blockHeightTable, rtSettings.blockHeightTable.Length);
        //    }
        //    else
        //    {
        //        blockHeightTable = new double[4];
        //        blockHeightTable[0] = 0;
        //        blockHeightTable[1] = 0;
        //        blockHeightTable[2] = 100;
        //        blockHeightTable[3] = 1000;
        //    }

        //    // 4. initial setup
        //    initMD = rtSettings.initMD;
        //    initBitMD = rtSettings.initBitMD;
        //    initCount = rtSettings.initCount;
        //    initBlockPos = rtSettings.initBlockPos;
        //}
    }
}
