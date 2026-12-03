using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;

using BWNSUtility;
using BWNSDataset;
using BWNSProject;
using BWNSDecodeSettings;
using BWNSGraphView;

///
///     Number  Date        Developer   Update
///     1       10/22/2012  SW          Update frequency from 5 to 1 second
///     2       10/22/2012  SW          Add drilling state
///     3       10/23/2012  SW          timeDepthDataset contains drilling data only, change to contain pump on data on 2/6/2013
///     4       1/16/2013   Andy        use flag to choose in 2 drilling monitors 
///     5       2/6/2013    SW          Add OnBottom in BWTimeDepth and BWRealtime
///     6       6/25/2013   SW          resistivity calibration is moved from resistivity to phase/attenuation
///

namespace BWNSLWDSurface
{
    public enum BWEnumRealtimeState
    {
        NotStarted,
        Playing,
        Pause,
        Stop,
    }

    # region BWRealtimeDlg Not_Used
    //public partial class BWRealtimeDlg_NotUsed : Form
    //{
    //    public BWProject Project;
    //    public BWGraphViewData GvData;

    //    public double CurrentMD
    //    {
    //        get { return currentMD; }
    //    }
    //    public double CurrentPP
    //    {
    //        get { return currentMudPressure; }
    //    }
    //    public static bool IsPumpOn;
    //    public static bool IsDrilling;

    //    private BWSurfaceCommunicationObject commObj;
    //    private static BWEnumRealtimeState state;

    //    // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
    //    private double hlLowVolts = -10;
    //    private double hlHighVolts = 10;
    //    private double hlLowValue = 0;      // klbf
    //    private double hlHighValue = 1000;  // klbf
    //    private double hlThreshold = 100;   // klbf

    //    // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
    //    private double spLowVolts = -10;
    //    private double spHighVolts = 10;
    //    private double spLowValue = 0;      // psi
    //    private double spHighValue = 1000;  // psi

    //    // 3. Digital sensor calibration. determines the block height based on encoder counts
    //    // columns: Height, Count
    //    // Count values are increasing
    //    private double[] blockHeightTable;

    //    // 4. initial setup
    //    private double initMD;
    //    private double initBitMD;
    //    private int initCount;
    //    private double initBlockPos;

    //    // current
    //    private int lastCount;
    //    private int currentCount;
    //    private int lastCountMe;
    //    private int currentCountMe;
    //    private double currentMD;
    //    private double currentBitMD;
    //    private double currentBlockPos;
    //    private double currentHookload;
    //    private double currentHookloadVolts;
    //    private double currentMudPressure;
    //    private double currentMudPressureVolts;

    //    // ROP
    //    private int ROPUpdateInterval = 60;         // update ROP each 60 seconds
    //    private int lastROPUpdateTime = -1;
    //    private double lastROPUpdateMD = -1;

    //    private const int numberOfCurrentStatus = 13;
    //    private double[] currentStatus = new double[numberOfCurrentStatus];
    //    private const int numberOfCalculatedData = 13;
    //    private double[] calcData = new double[numberOfCalculatedData];

    //    private double lastRawDataTime;
    //    private double lastTimeDepthTime;

    //    private static int samplingRate = 32;
    //    private static int maxRecords = 1000000;

    //    // output
    //    private DateTime startTime;

    //    // 2 columns: time, value
    //    private BWDataset rawDataset;
    //    // 2 columns: time, MD
    //    private BWDataset timeDepthDataset;
    //    // 13 columns: time, MD, bitMD, Inc, Azi, HTF, MTF, DIP, RTResCurveName1, RTResCurveName2, GA, RPM, TEMP
    //    private BWDataset timeStatusDataset;

    //    // receiving data buffer
    //    private static int maxNumOfDataReceived = 32 * 60 * 1; // =1920, 1 mins
    //    private static int NumOfBytesEachPackage = 8;
    //    private int numOfDataReceived = 0;
    //    private int numOfDataProcessed = 0;
    //    private byte[] dataReceived = new byte[maxNumOfDataReceived * NumOfBytesEachPackage];

    //    // setup dialogs
    //    private BWRealtimeSetupHookloadDlg hookloadDlg;
    //    private BWRealtimeSetupStandPipeDlg standpipeDlg;
    //    private BWRealtimeSetupEncoderDlg encoderDlg;
    //    private BWRealtimeSetupDepthDlg depthDlg;
    //    private BWDrillingMonitorMessageDlg drillingMonitorMessageDlg;

    //    // save realtime data or recorded sensor data (RSD) to file (*.rsd) for later replay
    //    private StreamWriter swRSD;

    //    public event BWEvent RawDatasetChanged;
    //    public event BWEvent RestartRealtime;
    //    public event BWEvent StopRealtime;
    //    public event BWEvent PumpOn;
    //    public event BWEvent PumpOff;
    //    public const int TimeInterval = 1000;   // 1 sec

    //    public BWRealtimeDlg_NotUsed()
    //    {
    //        InitializeComponent();

    //        startTime = DateTime.MinValue;
    //        lastRawDataTime = -1;
    //        lastTimeDepthTime = -1;
    //        //lastTimeCount = -1;
    //        //lastMudPressure = 0;
    //        rawDataset = null;
    //        timeDepthDataset = null;
    //        timeStatusDataset = null;

    //        blockHeightTable = new double[2 * 2];
    //        blockHeightTable[2 * 0] = 0;
    //        blockHeightTable[2 * 0 + 1] = -10000;
    //        blockHeightTable[2 * 1] = 100;
    //        blockHeightTable[2 * 1 + 1] = 10000;

    //        state = BWEnumRealtimeState.NotStarted;

    //        swRSD = null;
    //    }

    //    private void BWRealtimeDlg_Load(object sender, EventArgs e)
    //    {
    //        if (Project == null) return;

    //        labelRTResCurve1.Text = BWUftTelMemData.RTResCurveName1;
    //        labelRTResCurve1_CT.Text = BWUftTelMemData.RTResCurveName1 + "_CT";
    //        labelRTResCurve1_BC.Text = BWUftTelMemData.RTResCurveName1 + "_BC";
    //        labelRTResCurve2.Text = BWUftTelMemData.RTResCurveName2;
    //        labelRTResCurve2_CT.Text = BWUftTelMemData.RTResCurveName2 + "_CT";
    //        labelRTResCurve2_BC.Text = BWUftTelMemData.RTResCurveName2 + "_BC";

    //        listViewTimeDepth.Columns[8].Text = BWUftTelMemData.RTResCurveName1;
    //        listViewTimeDepth.Columns[9].Text = BWUftTelMemData.RTResCurveName2;

    //        if (Project.TimePulseDataset != null && Project.TimeDepthDataset != null)
    //        {
    //            Project.TimePulseDataset.ClearData();
    //            Project.TimeDepthDataset.ClearData();
    //        }
    //        else
    //        {
    //            Project.TimePulseDataset = new BWDataset();
    //            Project.TimePulseDataset.Name = "Raw Data";
    //            Project.TimePulseDataset.TotalColumns = 2;

    //            Project.TimeDepthDataset = new BWDataset();
    //            Project.TimeDepthDataset.Name = "Time Depth";
    //            Project.TimeDepthDataset.TotalColumns = 2;
    //        }

    //        rawDataset = Project.TimePulseDataset;
    //        timeDepthDataset = Project.TimeDepthDataset;

    //        timeStatusDataset = new BWDataset();
    //        timeStatusDataset.Name = "Time Status";
    //        timeStatusDataset.TotalColumns = numberOfCurrentStatus;

    //        enableControls();

    //        loadRealtimeSettings();
    //    }

    //    private void initialSetup()
    //    {
    //        lastCountMe = initCount;
    //        currentCountMe = initCount;
    //        currentMD = initMD;
    //        currentBitMD = initBitMD;
    //        currentBlockPos = initBlockPos;
    //        currentHookload = 0;
    //        currentHookloadVolts = 0;
    //        currentMudPressure = 0;
    //        currentMudPressureVolts = 0;

    //        startTime = DateTime.MinValue;
    //        lastRawDataTime = 0;
    //        lastTimeDepthTime = 0;
    //        rawDataset.ClearData();
    //        timeDepthDataset.ClearData();
    //        timeStatusDataset.ClearData();
    //        listViewTimeDepth.Items.Clear();

    //        numOfDataReceived = 0;
    //        numOfDataProcessed = 0;
    //        BWSimulation.Enabled = checkBoxEnableSimulation.Checked;
    //        //samplingRate = BWSimulation.Enabled ? 25 : samplingRate;

    //        timer1.Interval = TimeInterval;
    //    }

    //    private void buttonCommunication_Click(object sender, EventArgs e)
    //    {
    //        if (commObj != null) commObj.Close();

    //        if (BWUtility.SetPort(serialPort1) == true)
    //        {
    //            commObj = new BWSurfaceSerialPort(serialPort1);
    //        }
    //        else
    //        {
    //            commObj = new BWSurfaceValueCan();
    //        }

    //        commObj.Open();
    //        String lastErr = commObj.GetLastError();
    //        if (lastErr != String.Empty)
    //        {
    //            this.toolStripStatus.Text = lastErr;
    //            this.toolStripStatus.BackColor = Color.Yellow;
    //        }

    //        if (BWSimulation.Enabled == true)
    //        {
    //            BWSimulation.CanObj = commObj;
    //            BWSimulation.Initial();
    //        }
    //    }

    //    private void buttonStart_Click(object sender, EventArgs e)
    //    {
    //        initialSetup();
    //        state = BWEnumRealtimeState.Playing;
    //        enableControls();
    //        timer1.Enabled = true;

    //        // notify gvDecode to clear up
    //        BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
    //        if (RestartRealtime != null)
    //        {
    //            RestartRealtime(this, be);
    //        }

    //        // start receiving
    //        Thread receivingDataThread = new Thread(new ThreadStart(Receive));
    //        receivingDataThread.Start();
    //        //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_receiving_data");
    //        String text = MyStrings.String_Start_receiving_data;
    //        this.toolStripStatusReceive.Text = text;

    //        // start sending
    //        if (BWSimulation.Enabled == true)
    //        {
    //            BWSimulation.Start();
    //            //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_sending_data");
    //            text = MyStrings.String_Start_sending_data;
    //            this.toolStripStatusReceive.Text = text;
    //            this.toolStripStatusSend.Text = text;
    //        }
    //    }

    //    private void buttonPause_Click(object sender, EventArgs e)
    //    {
    //        //if (buttonPause.Text == "Pause")
    //        if (state != BWEnumRealtimeState.Pause)
    //        {
    //            state = BWEnumRealtimeState.Pause;
    //            //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Pause_receiving_data");
    //            String text = MyStrings.String_Pause_receiving_data;
    //            this.toolStripStatusReceive.Text = text;
    //            timer1.Enabled = false;

    //            if (BWSimulation.Enabled == true)
    //            {
    //                BWSimulation.Pause();
    //                //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Pause_sending_data");
    //                text = MyStrings.String_Pause_sending_data;
    //                this.toolStripStatusSend.Text = text;
    //            }                
    //        }
    //        //else if (buttonPause.Text == "Continue")
    //        else if (state == BWEnumRealtimeState.Pause)
    //        {
    //            state = BWEnumRealtimeState.Playing;

    //            // start receiving
    //            Thread receivingDataThread = new Thread(new ThreadStart(Receive));
    //            receivingDataThread.Start();
    //            //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_receiving_data");
    //            String text = MyStrings.String_Start_receiving_data;
    //            this.toolStripStatusReceive.Text = text;
    //            timer1.Enabled = true;

    //            // start sending
    //            if (BWSimulation.Enabled == true)
    //            {
    //                BWSimulation.Continue();
    //                //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_sending_data");
    //                text = MyStrings.String_Start_sending_data;
    //                this.toolStripStatusSend.Text = text;
    //            }
    //        }
    //        enableControls();
    //    }

    //    private void buttonStop_Click(object sender, EventArgs e)
    //    {
    //        state = BWEnumRealtimeState.Stop;
    //        //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Stop_receiving_data");
    //        String text = MyStrings.String_Stop_receiving_data;
    //        this.toolStripStatusReceive.Text = text;
    //        enableControls();
    //        timer1.Enabled = false;

    //        if (BWSimulation.Enabled == true)
    //        {
    //            BWSimulation.Stop();
    //            //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Stop_sending_data");
    //            text = MyStrings.String_Stop_sending_data;
    //            this.toolStripStatusSend.Text = text;
    //        }
    //    }

    //    private void enableControls()
    //    {
    //        if (state == BWEnumRealtimeState.NotStarted)
    //        {
    //            buttonStart.Text = MyStrings.String_Start;
    //            buttonPause.Text = MyStrings.String_Pause;
    //            buttonStop.Text = MyStrings.String_Stop;
    //            buttonStart.Enabled = true;
    //            buttonPause.Enabled = false;
    //            buttonStop.Enabled = false;
    //        }
    //        else if (state == BWEnumRealtimeState.Playing)
    //        {
    //            buttonStart.Text = MyStrings.String_Start;
    //            buttonPause.Text = MyStrings.String_Pause;
    //            buttonStop.Text = MyStrings.String_Stop;
    //            buttonStart.Enabled = false;
    //            buttonPause.Enabled = true;
    //            buttonStop.Enabled = true;
    //        }
    //        else if (state == BWEnumRealtimeState.Pause)
    //        {
    //            buttonStart.Text = MyStrings.String_Restart;
    //            buttonPause.Text = MyStrings.String_Continue;
    //            buttonStop.Text = MyStrings.String_Stop;
    //            buttonStart.Enabled = true;
    //            buttonPause.Enabled = true;
    //            buttonStop.Enabled = false;
    //        }
    //        else if (state == BWEnumRealtimeState.Stop)
    //        {
    //            buttonStart.Text = MyStrings.String_Restart;
    //            buttonPause.Text = MyStrings.String_Pause;
    //            buttonStop.Text = MyStrings.String_Stop;
    //            buttonStart.Enabled = true;
    //            buttonPause.Enabled = false;
    //            buttonStop.Enabled = true;
    //        }
    //    }

    //    private void timer1_Tick(object sender, EventArgs e)
    //    {
    //        processReceivedData();
    //    }

    //    public void Receive()
    //    {
    //        if (commObj == null) return;
    //        int packetSize = 8;     // each packet is 8 bytes

    //        while (state == BWEnumRealtimeState.Playing)
    //        {
    //            byte[] data = commObj.Receive();

    //            if (data == null || data.Length < packetSize) continue;

    //            int n = data.Length / packetSize;
    //            if (numOfDataReceived + n < maxNumOfDataReceived)
    //            {
    //                Array.Copy(data, 0, dataReceived, numOfDataReceived * packetSize, n * packetSize);
    //                numOfDataReceived += n;
    //            }
    //            else
    //            {
    //                int p = numOfDataReceived + n - maxNumOfDataReceived;
    //                Array.Copy(data, 0, dataReceived, numOfDataReceived * packetSize, (n - p) * packetSize);
    //                Array.Copy(data, (n - p) * packetSize, dataReceived, 0, p * packetSize);
    //                numOfDataReceived = p;
    //            }

    //            Thread.Sleep(10);
    //        }

    //        return;
    //    }

    //    // creates a new SensorData[time].rsd file for each run when pump is on
    //    private void createRSDFile()
    //    {
    //        if (checkBoxEnableSimulation.Checked == true) return;

    //        try
    //        {
    //            if (swRSD == null)
    //            {
    //                String projectDir = Project.ProjectSettings.CurrentWorkingDirectory;
    //                String realtimeDir = Path.Combine(projectDir, "Realtime");
    //                DateTime dt = DateTime.Now;
    //                double seconds = BWConverter.DateTimeToSeconds(dt);
    //                String time = BWConverter.SecondsToLongTime2(seconds);
    //                String fileName = "SensorData" + time + ".rsd";
    //                String fileFullName = Path.Combine(realtimeDir, fileName);  // recorded sensor data
    //                swRSD = new StreamWriter(fileFullName, true);

    //                // write version, 4 bytes
    //                float version = 1.0f;
    //                byte[] dataBytes = BWConverter.FloatToBytes(version);
    //                swRSD.BaseStream.Write(dataBytes, 0, dataBytes.Length);
    //                // write start time, 4 bytes
    //                dataBytes = BWConverter.IntToBytes((int)seconds);
    //                swRSD.BaseStream.Write(dataBytes, 0, dataBytes.Length);
    //            }
    //            //swRSD.Close();
    //            //swRSD.Dispose();
    //        }
    //        catch (Exception ex)
    //        {
    //            String debugMsg = "BWRealtimeDlg::createRSDFile(): " + ex.Message;
    //            BWUtility.DebugLog(debugMsg);
    //            swRSD = null;
    //        }
    //    }
    //    // close the RSD file when pump is off
    //    private void closeRSDFile()
    //    {
    //        if (checkBoxEnableSimulation.Checked == true) return;

    //        try
    //        {
    //            if (swRSD != null)
    //            {
    //                swRSD.Close();
    //                swRSD.Dispose();
    //                swRSD = null;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            String debugMsg = "BWRealtimeDlg::closeRSDFile(): " + ex.Message;
    //            BWUtility.DebugLog(debugMsg);
    //            swRSD = null;
    //        }
    //    }
    //    // save recorded sensor data to RSD file
    //    private void saveReceivedDataToFile(byte[] buffer, int startIndex, int count)
    //    {
    //        if (checkBoxEnableSimulation.Checked == true) return;

    //        if (buffer == null || buffer.Length <= startIndex) return;
    //        if (count > buffer.Length - startIndex) count = buffer.Length - startIndex;

    //        byte[] data = new byte[count];
    //        Array.Copy(buffer, startIndex, data, 0, count);

    //        try
    //        {
    //            swRSD.BaseStream.Write(data, 0, data.Length);
    //        }
    //        catch (Exception ex)
    //        {
    //            String debugMsg = "BWRealtimeDlg::saveReceivedDataToFile(): " + ex.Message;
    //            BWUtility.DebugLog(debugMsg);
    //        }
    //    }

    //    private void processReceivedData()
    //    {
    //        int curPos = numOfDataReceived;

    //        if (numOfDataProcessed == curPos) return;

    //        byte[] data = new byte[8];
    //        if (numOfDataProcessed < curPos)
    //        {
    //            for (int i = numOfDataProcessed; i < curPos; i++)
    //            {
    //                Array.Copy(dataReceived, i * 8, data, 0, 8);
    //                processReceivedData(data);
    //            }

    //            // save received data to recorded sensor data file
    //            saveReceivedDataToFile(dataReceived, numOfDataProcessed * 8, (curPos - numOfDataProcessed) * 8);
    //        }
    //        else
    //        {
    //            for (int i = numOfDataProcessed; i < maxNumOfDataReceived; i++)
    //            {
    //                Array.Copy(dataReceived, i * 8, data, 0, 8);
    //                processReceivedData(data);
    //            }

    //            // save received data to recorded sensor data file
    //            saveReceivedDataToFile(dataReceived, numOfDataProcessed * 8, (maxNumOfDataReceived - numOfDataProcessed) * 8);

    //            for (int i = 0; i < curPos; i++)
    //            {
    //                Array.Copy(dataReceived, i * 8, data, 0, 8);
    //                processReceivedData(data);
    //            }

    //            // save received data to recorded sensor data file
    //            saveReceivedDataToFile(dataReceived, 0 * 8, curPos * 8);
    //        }

    //        numOfDataProcessed = curPos;

    //        BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
    //        // check if pump is on/off
    //        if (Project != null && Project.DecodeSettings != null)
    //        {
    //            if (CurrentPP > Project.DecodeSettings.PumpOnThreshold && IsPumpOn == false)
    //            {
    //                //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Pump_On");
    //                toolStripStatus.Text = MyStrings.String_Pump_On;
    //                toolStripStatus.BackColor = Color.Lime;
    //                IsPumpOn = true;

    //                if (PumpOn != null)
    //                {
    //                    PumpOn(this, be);
    //                }

    //                // to be test
    //                //initialSetup();
    //                startTime = DateTime.MinValue;
    //                lastRawDataTime = 0;
    //                lastTimeDepthTime = 0;
    //                rawDataset.ClearData();
    //                timeDepthDataset.ClearData();
    //                timeStatusDataset.ClearData();
    //                listViewTimeDepth.Items.Clear();

    //                numOfDataReceived = 0;
    //                numOfDataProcessed = 0;

    //                createRSDFile();
    //            }
    //            else if (CurrentPP <= Project.DecodeSettings.PumpOnThreshold && IsPumpOn == true)
    //            {
    //                //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Pump_Off");
    //                toolStripStatus.Text = MyStrings.String_Pump_Off;
    //                toolStripStatus.BackColor = Color.LightGray;
    //                IsPumpOn = false;

    //                if (PumpOff != null)
    //                {
    //                    PumpOff(this, be);
    //                }

    //                closeRSDFile();
    //            }
    //        }

    //        // check if it is in drilling state
    //        // 1. pump is on
    //        // 2. bitMD = MD,   tolerance is 0.25 meter
    //        if (checkBoxEnforceDrilling.Checked == true ||
    //            (IsPumpOn == true && currentBitMD >= currentMD - 0.25))
    //        {
    //            IsDrilling = true;
    //            toolStripStatusLabelDrilling.Text = "Drilling";
    //            toolStripStatusLabelDrilling.BackColor = Color.Red;
    //        }
    //        else
    //        {
    //            IsDrilling = false;
    //            toolStripStatusLabelDrilling.Text = "Not Drilling";
    //            toolStripStatusLabelDrilling.BackColor = Color.Gray;
    //        }

    //        // hookload
    //        //labelHookloadValue.Text = currentHookload.ToString("F2") + " ton";
    //        //labelHookloadVolts.Text = currentHookloadVolts.ToString("F2") + " volts";
    //        textBoxHookloadValue.Text = currentHookload.ToString("F2");
    //        textBoxHookloadVolts.Text = currentHookloadVolts.ToString("F2");
    //        if (hookloadDlg != null) hookloadDlg.CurVolts = currentHookloadVolts;
    //        if (currentHookload < hlThreshold)
    //        {
    //            //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_In_Slip");
    //            String text = MyStrings.String_In_Slip;
    //            toolStripStatusLabelInSlip.Text = text;
    //            toolStripStatusLabelInSlip.BackColor = Color.Red;
    //        }
    //        else
    //        {
    //            //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Not_In_Slip");
    //            String text = MyStrings.String_Not_In_Slip;
    //            toolStripStatusLabelInSlip.Text = text;
    //            toolStripStatusLabelInSlip.BackColor = Color.Green;
    //        }
    //        // stand pipe
    //        //labelStandPipeValue.Text = currentMudPressure.ToString("F2") + " MPa";
    //        //labelStandPipeVolts.Text = currentMudPressureVolts.ToString("F2") + " volts";
    //        textBoxStandPipeValue.Text = currentMudPressure.ToString("F2");
    //        textBoxStandPipeVolts.Text = currentMudPressureVolts.ToString("F2");
    //        if (standpipeDlg != null) standpipeDlg.CurVolts = currentMudPressureVolts;
    //        // block height
    //        //labelBlockHeightValue.Text = currentBlockPos.ToString("F2") + " m";
    //        //labelEncoderCounts.Text = currentCountMe.ToString() + " counts";
    //        textBoxBlockHeightValue.Text = currentBlockPos.ToString("F2");
    //        textBoxEncoderCounts.Text = currentCountMe.ToString();
    //        if (encoderDlg != null) encoderDlg.CurCounts = currentCountMe;
    //        // current depth
    //        textBoxMD.Text = formatDataDisplay(currentMD);
    //        textBoxBitMD.Text = formatDataDisplay(currentBitMD);
    //        textBoxBlockPos.Text = formatDataDisplay(currentBlockPos);

    //        // groupBoxCurrentData
    //        groupBoxCurrentData.Text = DateTime.Now.ToLongTimeString();
    //    }

    //    //private void processReceivedData(int start, int count)
    //    //{
    //    //    //lock (dataReceived)
    //    //    {
    //    //        byte[] data = new byte[8];

    //    //        int k = 0;
    //    //        int i = start;

    //    //        while (k < count)
    //    //        {
    //    //            Array.Copy(dataReceived, i * 8, data, 0, 8);
    //    //            processReceivedData(data);
    //    //            i++;
    //    //            if (i >= maxNumOfDataReceived) i = 0;
    //    //            k++;
    //    //        }
    //    //    }
    //    //}

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    /// <param name="data">8 bytes</param>
    //    private void processReceivedData(byte[] data)
    //    {
    //        if (data == null || data.Length != 8) return;

    //        //DateTime t1 = DateTime.Now;

    //        currentMudPressureVolts = BWConverter.BytesToShortReverse(data, 0);         // -32768 - 32768 <==> -10 to 10 volts
    //        currentMudPressureVolts *= 10.0 / 32786;                                    // -10 to 10 volts
    //        currentMudPressure = voltsToStandPipePressure(currentMudPressureVolts);

    //        currentHookloadVolts = BWConverter.BytesToShortReverse(data, 2);            // -32768 - 32768 <==> -10 to 10 volts
    //        currentHookloadVolts *= 10.0 / 32786;                                       // -10 to 10 volts
    //        currentHookload = voltsToHookload(currentHookloadVolts);

    //        currentCount = BWConverter.BytesToIntReverse(data, 4);                      // total accumulated counts (signed)
    //        currentCountMe = lastCountMe + currentCount - lastCount;
 
    //        DateTime dateTime = DateTime.Now;
    //        if (startTime == DateTime.MinValue) startTime = dateTime;

    //        double time = 0;
    //        double value = 0;

    //        time = lastRawDataTime + 1.0 / samplingRate;
    //        value = currentMudPressure;

    //        if (IsPumpOn == true)
    //        {
    //            rawDataset.AppendData(new BWDataPoint(new double[] { time, value }));

    //            if (rawDataset.TotalRecords > maxRecords)
    //            {   // prevent memory overflow
    //                rawDataset.DeleteData(0, 1000);
    //            }
    //        }

    //        double blockHeightDiff = countToBlockHeight(currentCountMe) - countToBlockHeight(lastCountMe);
    //        currentBlockPos += blockHeightDiff;

    //        // check if hook on drilling pipes
    //        if (currentHookload >= hlThreshold)
    //        {
    //            currentBitMD += -blockHeightDiff;
    //            if (currentBitMD > currentMD) currentMD = currentBitMD;
    //        }

    //        if (time - lastTimeDepthTime >= 5 * TimeInterval / 1000)
    //        {
    //            if (IsDrilling == true)
    //            {
    //                timeDepthDataset.AppendData(new BWDataPoint(new double[] { time, currentBitMD }));
    //                //timeStatusDataset.AppendData(new BWDataPoint(new double[] { time, currentMD, currentBitMD, currentBlockPos, currentHookload }));
    //            }

    //            if (timeDepthDataset.TotalRecords > maxRecords)
    //            {   // prevent memory overflow
    //                timeDepthDataset.DeleteData(0, 1000);
    //                //timeStatusDataset.DeleteData(0, 1000);
    //            }

    //            // BitMD, MD and PP will be sent to drilling monitor            
    //            BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
    //            be.MD = CurrentMD;
    //            be.Data = new double[2];
    //            be.Data[0] = CurrentPP;
    //            be.Data[1] = currentBitMD;
    //            if (RawDatasetChanged != null)
    //            {
    //                RawDatasetChanged(this, be);
    //            }

    //            lastTimeDepthTime = time;
    //        }

    //        lastRawDataTime = time;
    //        lastCount = currentCount;
    //        lastCountMe = currentCountMe;

    //        //DateTime t2 = DateTime.Now;
    //        //TimeSpan ts12 = t2 - t1;
    //        //String msg = String.Format("Received {0}, Processed {1}, {2}", numOfDataReceived, numOfDataProcessed, ts12.Milliseconds);
    //        //System.Diagnostics.Debug.WriteLine(msg);
    //    }

    //    private double voltsToHookload(double volts)
    //    {
    //        if (hlLowVolts == hlHighVolts) return 0;

    //        double hookload = 0;
    //        hookload = hlLowValue + (hlHighValue - hlLowValue) * (volts - hlLowVolts) / (hlHighVolts - hlLowVolts);

    //        return hookload;
    //    }
    //    private double voltsToStandPipePressure(double volts)
    //    {
    //        if (spLowVolts == spHighVolts) return 0;

    //        double spp = 0;
    //        spp = spLowValue + (spHighValue - spLowValue) * (volts - spLowVolts) / (spHighVolts - spLowVolts);

    //        return spp;
    //    }
    //    private double countToBlockHeight(int count)
    //    {
    //        if (blockHeightTable == null | blockHeightTable.Length < 4) return 0;

    //        double value = 0;
    //        int lastIndex = -1;
    //        BWDatasetUtility.BinarySearch(blockHeightTable, 2, blockHeightTable.Length / 2, 1, 0, count, false, out value, ref lastIndex);

    //        return value;
    //    }

    //    public void DecodedDataUpdated(object sender, BWEventArgs be)
    //    {
    //        BWNSGraphView.BWGraphViewDecode gvDecode = (BWNSGraphView.BWGraphViewDecode)sender;
    //        if (gvDecode == null) return;
    //        BWDecodedRealtimeData decodedData = gvDecode.RealtimeDecodedData;

    //        //if (be.Data == null) return;
    //        //decodedData.DecodedData = be.Data;

    //        currentStatus[0] = be.Time;
    //        System.Diagnostics.Debug.WriteLine(be.Time);
    //        //currentStatus[1] = currentMD;
    //        //currentStatus[2] = currentBitMD;
    //        currentStatus[3] = decodedData.INC;
    //        currentStatus[4] = decodedData.GetValueByCurveName("AZI");
    //        currentStatus[5] = decodedData.GetValueByCurveName("HTF");
    //        currentStatus[6] = decodedData.GetValueByCurveName("MTF");
    //        currentStatus[7] = decodedData.GetValueByCurveName("DIP");
    //        currentStatus[8] = decodedData.GetValueByCurveName(BWUftTelMemData.RTResCurveName1);
    //        currentStatus[9] = decodedData.GetValueByCurveName(BWUftTelMemData.RTResCurveName2);
    //        currentStatus[10] = decodedData.GetValueByCurveName("GA");
    //        currentStatus[11] = decodedData.RPM;
    //        currentStatus[12] = decodedData.GetValueByCurveName("TEM");

    //        if (decodedData.LastUpdatedData == BWEnumLastUpdatedData.AZI ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.INC ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.HTF ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.MTF ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.DIP ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.RTResCurve1 ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.RTResCurve2 ||
    //            decodedData.LastUpdatedData == BWEnumLastUpdatedData.GA)
    //        {
    //            timeStatusDataset.AppendData(new BWDataPoint(currentStatus));
    //        }

    //        calcData[0] = decodedData.GetValueByCurveName("GX");
    //        calcData[1] = decodedData.GetValueByCurveName("GY");
    //        calcData[2] = decodedData.GetValueByCurveName("GZ");
    //        calcData[3] = decodedData.GetValueByCurveName("HX");
    //        calcData[4] = decodedData.GetValueByCurveName("HY");
    //        calcData[5] = decodedData.GetValueByCurveName("HZ");
    //        calcData[6] = decodedData.INC_c;
    //        calcData[7] = decodedData.AZI_c;
    //        calcData[8] = decodedData.HTF_c;
    //        calcData[9] = decodedData.MTF_c;
    //        calcData[10] = decodedData.TGF_c;
    //        calcData[11] = decodedData.TMF_c;
    //        calcData[12] = decodedData.DIP_c;

    //        refreshDisplay();
    //    }

    //    private void refreshDisplay()
    //    {
    //        // time and depth
    //        int itemCount = listViewTimeDepth.Items.Count;
    //        if (timeStatusDataset != null && timeStatusDataset.TotalRecords > itemCount)
    //        {
    //            //groupBoxCurrentData.Text = BWConverter.SecondsToLongTime(currentStatus[0]);

    //            // current status
    //            //textBoxMD.Text = formatDataDisplay(currentStatus[1]);
    //            //textBoxBitMD.Text = formatDataDisplay(currentStatus[2]);
    //            //textBoxBlockPos.Text = formatDataDisplay(currentBlockPos);
    //            if (formatDataDisplay(currentStatus[11]) != String.Empty) textBoxRPM.Text = formatDataDisplay(currentStatus[11]);
    //            if (formatDataDisplay(currentStatus[12]) != String.Empty) textBoxTemp.Text = formatDataDisplay(currentStatus[12]);

    //            if (formatDataDisplay(currentStatus[3]) != String.Empty) textBoxInc.Text = formatDataDisplay(currentStatus[3]);
    //            if (formatDataDisplay(currentStatus[4]) != String.Empty) textBoxAzi.Text = formatDataDisplay(currentStatus[4]);
    //            if (formatDataDisplay(currentStatus[5]) != String.Empty) textBoxHTF.Text = formatDataDisplay(currentStatus[5]);
    //            if (formatDataDisplay(currentStatus[6]) != String.Empty) textBoxMTF.Text = formatDataDisplay(currentStatus[6]);
    //            if (formatDataDisplay(currentStatus[7]) != String.Empty) textBoxDIP.Text = formatDataDisplay(currentStatus[7]);

    //            if (formatDataDisplay(currentStatus[8]) != String.Empty) textBoxRTResCurve1.Text = formatDataDisplay(currentStatus[8]);
    //            if (formatDataDisplay(currentStatus[9]) != String.Empty) textBoxRTResCurve2.Text = formatDataDisplay(currentStatus[9]);
    //            if (formatDataDisplay(currentStatus[10]) != String.Empty) textBoxGA.Text = formatDataDisplay(currentStatus[10]);

    //            double Res1_CT = BWDecodedRealtimeData.NO_READING;
    //            double Res1_BC = BWDecodedRealtimeData.NO_READING;
    //            double Res2_CT = BWDecodedRealtimeData.NO_READING;
    //            double Res2_BC = BWDecodedRealtimeData.NO_READING;
    //            double GA = BWDecodedRealtimeData.NO_READING;
    //            if (currentStatus[8] != BWDecodedRealtimeData.NO_READING)
    //            {
    //                Res1_CT = BWGraphViewData.AirHangCorrectionAndApplyConversionChart(currentStatus[8], BWEnumResCurves.RTResCurve1, Project.DecodeSettings.ToolSettings.AirHangData32);
    //                if (GvData != null) Res1_BC = GvData.BoreholeCorrection(Res1_CT, BWEnumResCurves.RTResCurve1, currentStatus[12]);
    //                Res1_CT = BWGraphViewData.ResistivityCalibration(Res1_CT, BWEnumResCurves.RTResCurve1, Project.DecodeSettings.SurfaceSettings);
    //                Res1_BC = BWGraphViewData.ResistivityCalibration(Res1_BC, BWEnumResCurves.RTResCurve1, Project.DecodeSettings.SurfaceSettings);

    //                textBoxRTResCurve1_CT.Text = formatDataDisplay(Res1_CT);
    //                textBoxRTResCurve1_BC.Text = formatDataDisplay(Res1_BC);
    //            }
    //            if (currentStatus[9] != BWDecodedRealtimeData.NO_READING)
    //            {
    //                Res2_CT = BWGraphViewData.AirHangCorrectionAndApplyConversionChart(currentStatus[9], BWEnumResCurves.RTResCurve2, Project.DecodeSettings.ToolSettings.AirHangData32);
    //                if (GvData != null) Res2_BC = GvData.BoreholeCorrection(Res2_CT, BWEnumResCurves.RTResCurve2, currentStatus[12]);
    //                Res2_CT = BWGraphViewData.ResistivityCalibration(Res2_CT, BWEnumResCurves.RTResCurve2, Project.DecodeSettings.SurfaceSettings);
    //                Res2_BC = BWGraphViewData.ResistivityCalibration(Res2_BC, BWEnumResCurves.RTResCurve2, Project.DecodeSettings.SurfaceSettings);

    //                textBoxRTResCurve2_CT.Text = formatDataDisplay(Res2_CT);
    //                textBoxRTResCurve2_BC.Text = formatDataDisplay(Res2_BC);
    //            }
    //            if (currentStatus[10] != BWDecodedRealtimeData.NO_READING)
    //            {
    //                GA = BWGraphViewData.GammaCorrection(currentStatus[10], Project.DecodeSettings);

    //                textBoxGA.Text = formatDataDisplay(GA);
    //            }

    //            // list view
    //            for (int i = itemCount; i < timeStatusDataset.TotalRecords; i++)
    //            {
    //                double time = timeStatusDataset[i, 0];
    //                double md = currentMD;  // timeStatusDataset[i, 1];
    //                double bitmd = currentBitMD;    // timeStatusDataset[i, 2];
    //                double inc = timeStatusDataset[i, 3];
    //                double azi = timeStatusDataset[i, 4];
    //                double htf = timeStatusDataset[i, 5];
    //                double mtf = timeStatusDataset[i, 6];
    //                double dip = timeStatusDataset[i, 7];
    //                double res1 = timeStatusDataset[i, 8];
    //                double res2 = timeStatusDataset[i, 9];
    //                double ga = timeStatusDataset[i, 10];

    //                ListViewItem item = new ListViewItem(BWConverter.SecondsToLongTime(time));
    //                item.SubItems.Add(formatDataDisplay(md));
    //                item.SubItems.Add(formatDataDisplay(bitmd));
    //                item.SubItems.Add(formatDataDisplay(inc));
    //                item.SubItems.Add(formatDataDisplay(azi));
    //                item.SubItems.Add(formatDataDisplay(htf));
    //                item.SubItems.Add(formatDataDisplay(mtf));
    //                item.SubItems.Add(formatDataDisplay(dip));
    //                item.SubItems.Add(formatDataDisplay(res1));
    //                item.SubItems.Add(formatDataDisplay(res2));
    //                item.SubItems.Add(formatDataDisplay(ga));

    //                listViewTimeDepth.Items.Add(item);
    //                listViewTimeDepth.EnsureVisible(listViewTimeDepth.Items.Count - 1);
    //            }
    //        }
    //        //listViewRawData.MultiSelect = false;
    //        //listViewRawData.Items[listViewRawData.Items.Count - 1].Selected;
 
    //        // calculated data
    //        textBoxGX.Text = formatDataDisplay(calcData[0]);
    //        textBoxGY.Text = formatDataDisplay(calcData[1]);
    //        textBoxGZ.Text = formatDataDisplay(calcData[2]);
    //        textBoxHX.Text = formatDataDisplay(calcData[3]);
    //        textBoxHY.Text = formatDataDisplay(calcData[4]);
    //        textBoxHZ.Text = formatDataDisplay(calcData[5]);
    //        textBoxInc_Calc.Text = formatDataDisplay(calcData[6]);
    //        textBoxAzi_Calc.Text = formatDataDisplay(calcData[7]);
    //        textBoxHTF_Calc.Text = formatDataDisplay(calcData[8]);
    //        textBoxMTF_Calc.Text = formatDataDisplay(calcData[9]);
    //        textBoxTGF_Calc.Text = formatDataDisplay(calcData[10]);
    //        textBoxTMF_Calc.Text = formatDataDisplay(calcData[11]);
    //        textBoxDIP_Calc.Text = formatDataDisplay(calcData[12]);

    //        // raw data
    //        //itemCount = listViewRawData.Items.Count;
    //        //if (rawDataset != null && rawDataset.TotalRecords > itemCount)
    //        //{
    //        //    for (int i = itemCount; i < rawDataset.TotalRecords; i++)
    //        //    {
    //        //        double time = rawDataset[i, 0];
    //        //        double value = rawDataset[i, 1];
    //        //        //int seconds = (int)(time / 1000);
    //        //        //int ms = (int)time % 1000;
    //        //        //DateTime dateTime = new DateTime(1970, 1, 1);
    //        //        //dateTime += TimeSpan.FromMilliseconds(time);
    //        //        //String dtStr = dateTime.ToLongTimeString();
    //        //        //dtStr = dtStr.Substring(0, dtStr.Length - 2);
    //        //        //dtStr += ms;
    //        //        String dtStr = time.ToString("F3");

    //        //        ListViewItem item = new ListViewItem(dtStr);
    //        //        item.SubItems.Add(value.ToString("F2"));
    //        //        listViewRawData.Items.Add(item);

    //        //        listViewRawData.EnsureVisible(listViewRawData.Items.Count - 1); 
    //        //    }
    //        //}

    //        // update ROP if time passed ROP updateInterval
    //        updateROP();
    //    }

    //    private String formatDataDisplay(double value)
    //    {
    //        String display = String.Empty;

    //       if (BWDataset.IsNoReading(value) == false)
    //        {
    //            display = value.ToString("F2");
    //        }

    //        return display;
    //    }

    //    private void updateROP()
    //    {
    //        DateTime dateTime = DateTime.Now;
    //        int totalSeconds = (int)(BWConverter.DateTimeToSeconds(dateTime));
    //        if (totalSeconds - lastROPUpdateTime >= ROPUpdateInterval)
    //        {
    //            double rop = 0;
    //            if (currentMD - lastROPUpdateMD < 1.0e-3) rop = 0;
    //            else
    //            {
    //                rop = (totalSeconds - lastROPUpdateTime) / (currentMD - lastROPUpdateMD) / 60;
    //            }

    //            if (rop > 0 && rop < 30)
    //            {   // normally less than 60 minute / meter
    //                textBoxROP.Text = formatDataDisplay(rop);
    //            }
    //            else textBoxROP.Text = "N/A";
    //            lastROPUpdateMD = currentMD;
    //            lastROPUpdateTime = totalSeconds;
    //        }
    //    }

    //    public void UpdateDrillingMonitor(BWDrillingMonitorData dmData)
    //    {
    //        byte[] dataPacket = dmData.GenerateDataPacket();

    //        if (commObj != null && dataPacket != null)
    //        {
    //            commObj.Send2(dataPacket);
    //        }
    //        else
    //        {
    //            this.toolStripStatus.Text = "Can is not open!";
    //            this.toolStripStatus.BackColor = Color.Yellow;
    //        }
    //    }

    //    // realtime setup
    //    private void buttonSetupHookload_Click(object sender, EventArgs e)
    //    {
    //        hookloadDlg = new BWRealtimeSetupHookloadDlg();

    //        BWRealtimeSetupHookloadDlg dlg = hookloadDlg;
    //        dlg.RealtimeDlg = this;
    //        dlg.CurVolts = currentHookloadVolts;
    //        dlg.LowVolts = hlLowVolts;
    //        dlg.HighVolts = hlHighVolts;
    //        dlg.LowValue = hlLowValue;
    //        dlg.HighValue = hlHighValue;
    //        dlg.Threshold = hlThreshold;

    //        dlg.Show();

    //        buttonSetupHookload.Enabled = false;
    //        hookloadDlg.FormClosed += new FormClosedEventHandler(hookloadDlg_FormClosed);
    //    }
    //    private void buttonSetupStandPipe_Click(object sender, EventArgs e)
    //    {
    //        standpipeDlg = new BWRealtimeSetupStandPipeDlg();

    //        BWRealtimeSetupStandPipeDlg dlg = standpipeDlg;
    //        dlg.RealtimeDlg = this;
    //        dlg.CurVolts = currentMudPressureVolts;
    //        dlg.LowVolts = spLowVolts;
    //        dlg.HighVolts = spHighVolts;
    //        dlg.LowValue = spLowValue;
    //        dlg.HighValue = spHighValue;

    //        dlg.Show();

    //        buttonSetupStandPipe.Enabled = false;
    //        standpipeDlg.FormClosed += new FormClosedEventHandler(standpipeDlg_FormClosed);
    //    }
    //    private void buttonSetupBlockHeight_Click(object sender, EventArgs e)
    //    {
    //        encoderDlg = new BWRealtimeSetupEncoderDlg();

    //        BWRealtimeSetupEncoderDlg dlg = encoderDlg;
    //        dlg.RealtimeDlg = this;
    //        dlg.CurCounts = currentCountMe;
    //        dlg.BlockHeightTable = blockHeightTable;

    //        dlg.Show();
    //        buttonSetupBlockHeight.Enabled = false;
    //        encoderDlg.FormClosed += new FormClosedEventHandler(encoderDlg_FormClosed);
    //    }
    //    private void buttonSetupCurrentDepth_Click(object sender, EventArgs e)
    //    {
    //        depthDlg = new BWRealtimeSetupDepthDlg();

    //        BWRealtimeSetupDepthDlg dlg = depthDlg;
    //        dlg.RealtimeDlg = this;
    //        dlg.CurrentMD = currentMD;
    //        dlg.CurrentBitMD = currentBitMD;
    //        dlg.CurrentCounts = currentCountMe;
    //        dlg.CurrentBlockHeight = currentBlockPos;
    //        dlg.BlockHeightTable = blockHeightTable;

    //        dlg.Show();
    //        buttonSetupCurrentDepth.Enabled = false;
    //        depthDlg.FormClosed += new FormClosedEventHandler(currentDepthDlg_FormClosed);
    //    }

    //    private void buttonSetupInitialDepths_Click(object sender, EventArgs e)
    //    {
    //        BWRealtimeSetupInitialDlg dlg = new BWRealtimeSetupInitialDlg();
    //        dlg.InitMD = initMD;
    //        dlg.InitBitMD = initBitMD;
    //        dlg.InitCounts = initCount;
    //        dlg.InitBlockHeight = initBlockPos;
    //        dlg.BlockHeightTable = blockHeightTable;

    //        if (dlg.ShowDialog(this) == DialogResult.OK)
    //        {
    //            initMD = dlg.InitMD;
    //            initBitMD = dlg.InitBitMD;
    //            initCount = dlg.InitCounts;
    //            initBlockPos = dlg.InitBlockHeight;
    //        }
    //    }

    //    private void buttonDrillingMonitor_Click(object sender, EventArgs e)
    //    {
    //        drillingMonitorMessageDlg = new BWDrillingMonitorMessageDlg();
    //        drillingMonitorMessageDlg.RealtimeDlg = this;
    //        drillingMonitorMessageDlg.FormClosed += new FormClosedEventHandler(drillingMonitorMessageDlg_FormClosed);
    //        drillingMonitorMessageDlg.Show();
    //        buttonDrillingMonitor.Enabled = false;
    //    }

    //    private void hookloadDlg_FormClosed(object sender, FormClosedEventArgs e)
    //    {
    //        buttonSetupHookload.Enabled = true;
    //    }
    //    private void standpipeDlg_FormClosed(object sender, FormClosedEventArgs e)
    //    {
    //        buttonSetupStandPipe.Enabled = true;
    //    }
    //    private void encoderDlg_FormClosed(object sender, FormClosedEventArgs e)
    //    {
    //        buttonSetupBlockHeight.Enabled = true;
    //    }
    //    private void currentDepthDlg_FormClosed(object sender, FormClosedEventArgs e)
    //    {
    //        buttonSetupCurrentDepth.Enabled = true;
    //    }

    //    private void drillingMonitorMessageDlg_FormClosed(object sender, FormClosedEventArgs e)
    //    {
    //        buttonDrillingMonitor.Enabled = true;
    //        drillingMonitorMessageDlg = null;
    //    }

    //    public void SetHookloadSettings(double lowVolts, double highVolts, double lowValue, double highValue, double threshold)
    //    {
    //        hlLowVolts = lowVolts;
    //        hlHighVolts = highVolts;
    //        hlLowValue = lowValue;
    //        hlHighValue = highValue;
    //        hlThreshold = threshold;
    //    }
    //    public void SetStandpipeSettings(double lowVolts, double highVolts, double lowValue, double highValue)
    //    {
    //        spLowVolts = lowVolts;
    //        spHighVolts = highVolts;
    //        spLowValue = lowValue;
    //        spHighValue = highValue;
    //    }
    //    public void SetEncoderSettings(double[] blockHeightT)
    //    {
    //        blockHeightTable = blockHeightT;
    //    }
    //    public void SetCurrentDepthSettings(double MD, double bitMD, int count, double blockHeight)
    //    {
    //        currentMD = MD;
    //        currentBitMD = bitMD;
    //        lastCountMe = count;
    //        currentCountMe = count;
    //        currentBlockPos = blockHeight;

    //        textBoxMD.Text = formatDataDisplay(currentMD);
    //        textBoxBitMD.Text = formatDataDisplay(currentBitMD);
    //        textBoxBlockPos.Text = formatDataDisplay(currentBlockPos);
    //    }

    //    private void buttonSaveMudPulseData_Click_NotUsed(object sender, EventArgs e)
    //    {
    //        SaveFileDialog dlg = new SaveFileDialog();
    //        dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
    //        double[] data = null;
    //        int totalRecords = 0;

    //        if (rawDataset != null && rawDataset.TotalRecords > 0)
    //        {
    //            dlg.Title = "Save Realtime Mud Pulser Data to File";
    //            if (dlg.ShowDialog() == DialogResult.OK)
    //            {
    //                rawDataset.GetData(out totalRecords, out data);
    //                BWFile.SaveDataToFile(data, rawDataset.TotalColumns, dlg.FileName);
    //            }
    //        }
    //    }
    //    private void buttonSaveTimeDepthData_Click_NotUsed(object sender, EventArgs e)
    //    {
    //        SaveFileDialog dlg = new SaveFileDialog();
    //        dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
    //        double[] data = null;
    //        int totalRecords = 0;

    //        if (timeDepthDataset != null && timeDepthDataset.TotalRecords > 0)
    //        {
    //            dlg.Title = "Save Time Depth Data to File";
    //            if (dlg.ShowDialog() == DialogResult.OK)
    //            {
    //                timeDepthDataset.GetData(out totalRecords, out data);
    //                BWFile.SaveDataToFile(data, timeDepthDataset.TotalColumns, dlg.FileName);
    //            }
    //        }
    //    }

    //    private void buttonCancel_Click(object sender, EventArgs e)
    //    {
    //        this.DialogResult = DialogResult.Cancel;
    //        this.Close();
    //    }

    //    protected override void  OnFormClosing(FormClosingEventArgs e)
    //    {
    //        //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Do_you_want_to_close_Realtime_process");
    //        //String caption = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Closing_Realtime");
    //        String msg = MyStrings.String_Do_you_want_to_close_Realtime_process;
    //        String caption = MyStrings.String_Closing_Realtime;
    //        DialogResult dr = MessageBox.Show(msg, caption,
    //            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
    //        if (dr == DialogResult.Yes)
    //        {
    //            if (commObj != null) commObj.Close();

    //            // save realtime settings
    //            saveRealtimeSettings();
    //        }
    //        else
    //        {
    //            e.Cancel = true;
    //        }
            
    //        base.OnFormClosing(e);
    //    }

    //    // load realtime settings from project
    //    private void loadRealtimeSettings()
    //    {
    //        if (Project == null || Project.RealtimeSettings == null) return;

    //        // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
    //        hlLowVolts = Project.RealtimeSettings.hlLowVolts;
    //        hlHighVolts = Project.RealtimeSettings.hlHighVolts;
    //        hlLowValue = Project.RealtimeSettings.hlLowValue;      
    //        hlHighValue = Project.RealtimeSettings.hlHighValue;  
    //        hlThreshold = Project.RealtimeSettings.hlThreshold;  

    //        // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
    //        spLowVolts = Project.RealtimeSettings.spLowVolts;
    //        spHighVolts = Project.RealtimeSettings.spHighVolts;
    //        spLowValue = Project.RealtimeSettings.spLowValue;     
    //        spHighValue = Project.RealtimeSettings.spHighValue; 

    //        // 3. Digital sensor calibration. determines the block height based on encoder counts
    //        // columns: Height, Count
    //        // Count values are increasing
    //        if (Project.RealtimeSettings.blockHeightTable != null && Project.RealtimeSettings.blockHeightTable.Length > 0)
    //        {
    //            blockHeightTable = new double[Project.RealtimeSettings.blockHeightTable.Length];
    //            Array.Copy(Project.RealtimeSettings.blockHeightTable, blockHeightTable, Project.RealtimeSettings.blockHeightTable.Length);
    //        }
    //        else
    //        {
    //            blockHeightTable = new double[4];
    //            blockHeightTable[0] = 0;
    //            blockHeightTable[1] = 0;
    //            blockHeightTable[2] = 100;
    //            blockHeightTable[3] = 1000;
    //        }

    //        // 4. initial setup
    //        initMD = Project.RealtimeSettings.initMD;
    //        initBitMD = Project.RealtimeSettings.initBitMD;
    //        initCount = Project.RealtimeSettings.initCount;
    //        initBlockPos = Project.RealtimeSettings.initBlockPos;
    //    }
    //    // save realtime settings to project
    //    private void saveRealtimeSettings()
    //    {
    //        if (Project == null) return;
        
    //        if (Project.RealtimeSettings == null)
    //        {
    //            Project.RealtimeSettings = new BWRealtimeSettings();
    //        }

    //        // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
    //        Project.RealtimeSettings.hlLowVolts = hlLowVolts;
    //        Project.RealtimeSettings.hlHighVolts = hlHighVolts;
    //        Project.RealtimeSettings.hlLowValue = hlLowValue;      // klbf
    //        Project.RealtimeSettings.hlHighValue = hlHighValue;  // klbf
    //        Project.RealtimeSettings.hlThreshold = hlThreshold;   // klbf

    //        // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
    //        Project.RealtimeSettings.spLowVolts = spLowVolts;
    //        Project.RealtimeSettings.spHighVolts = spHighVolts;
    //        Project.RealtimeSettings.spLowValue = spLowValue;      // psi
    //        Project.RealtimeSettings.spHighValue = spHighValue;  // psi

    //        // 3. Digital sensor calibration. determines the block height based on encoder counts
    //        // columns: Height, Count
    //        // Count values are increasing
    //        if (blockHeightTable != null && blockHeightTable.Length > 0)
    //        {
    //            Project.RealtimeSettings.blockHeightTable = new double[blockHeightTable.Length];
    //            Array.Copy(blockHeightTable, Project.RealtimeSettings.blockHeightTable, blockHeightTable.Length);
    //        }
    //        else
    //        {
    //            Project.RealtimeSettings.blockHeightTable = new double[4];
    //            Project.RealtimeSettings.blockHeightTable[0] = 0;
    //            Project.RealtimeSettings.blockHeightTable[1] = -10000;
    //            Project.RealtimeSettings.blockHeightTable[2] = 100;
    //            Project.RealtimeSettings.blockHeightTable[3] = 10000;
    //        }

    //        // 4. initial setup
    //        Project.RealtimeSettings.initMD = initMD;
    //        Project.RealtimeSettings.initBitMD = initBitMD;
    //        Project.RealtimeSettings.initCount = initCount;
    //        Project.RealtimeSettings.initBlockPos = initBlockPos;
    //    }

    //    private void checkBoxEnableSimulation_CheckedChanged(object sender, EventArgs e)
    //    {
    //        BWSimulation.Enabled = checkBoxEnableSimulation.Checked;
    //        if (checkBoxEnableSimulation.Checked == true)
    //        {
    //            OpenFileDialog dlg = new OpenFileDialog();
    //            dlg.Title = "Open Simulation Data File";
    //            dlg.Filter = "Rsd files (*.rsd)|*.rsd|Text files (*.txt)|*.txt|All files (*.*)|*.*";
    //            dlg.FilterIndex = 0;
    //            if (dlg.ShowDialog() == DialogResult.OK)
    //            {
    //                BWSimulation.RawDataFileName = dlg.FileName;
    //                if (commObj != null) BWSimulation.CanObj = commObj;
    //                BWSimulation.Initial();
    //            }
    //        }
    //    }

    //    private void checkBoxEnforceDrilling_CheckedChanged(object sender, EventArgs e)
    //    {
    //        if (checkBoxEnforceDrilling.Checked == true)
    //        {
    //            IsDrilling = true;
    //            toolStripStatusLabelDrilling.Text = "Drilling";
    //            toolStripStatusLabelDrilling.BackColor = Color.Red;
    //        }
    //        else
    //        {
    //            //IsDrilling = false;
    //            //toolStripStatusLabelDrilling.Text = "Not Drilling";
    //            //toolStripStatusLabelDrilling.BackColor = Color.Gray;
    //        }
    //    }
    //}
    # endregion

    public class BWSimulation
    {
        public static bool Enabled = false;

        public static BWSurfaceCommunicationObject CanObj = null;

        private static int samplingRate = 32;
        private static System.Windows.Forms.Timer timerSend;
        private static byte[] data;
        private static short mudPulser = 0;
        private static short hookloadVolts = 0;
        private static int encoderCounts = 0;
        private static BWDataset timePulseDataset = null;
        public static String RawDataFileName = String.Empty;
        private static int curIndex = 0;

        // for *.rsd file
        private static bool isRsd = false;
        private static byte[] dataBytes = null;

        public static void Initial()
        {
            timerSend = new System.Windows.Forms.Timer();
            timerSend.Interval = 1000 / 100;     // 1 ms
            timerSend.Tick += new EventHandler(timerSend_Tick);

            if (System.IO.File.Exists(RawDataFileName) == false)
            {
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Raw_data_file_doesnt_exist");
                String msg = MyStrings.String_Raw_data_file_doesnt_exist;
                MessageBox.Show(msg);
                return;
            }

            data = new byte[8];

            String ext = Path.GetExtension(RawDataFileName);
            if (String.Compare(ext, ".rsd", true) == 0) isRsd = true;
            else isRsd = false;

            if (isRsd == false)
            {
                timePulseDataset = new BWDataset();
                timePulseDataset.Name = "Raw Data";
                int totalColumns = 2;
                double[] rawData = BWFile.ReadDataFromFile(RawDataFileName, out totalColumns);
                if (rawData != null)
                {
                    int totalRawDataRecords = rawData.Length / 2;
                    timePulseDataset.SetData(totalRawDataRecords, rawData);
                    timePulseDataset.ReSamplingData(1.0 / samplingRate);
                }
            }
            else
            {
                dataBytes = ReadReceivedDataFile(RawDataFileName);
            }

            curIndex = 0;
        }

        public static byte[] ReadReceivedDataFile(String fileName)
        {
            byte[] dataBytes = null;
            try
            {
                FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                if (fs.Length == 0) return null;

                dataBytes = new byte[fs.Length];
                fs.Read(dataBytes, 0, (int)fs.Length);
            }
            catch (IOException ioe)
            {
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Fail_to_read_raw_data_file");
                String msg = MyStrings.String_Fail_to_read_raw_data_file;
                MessageBox.Show(msg);
            }

            return dataBytes;
        }

        public static void Start()
        {
            timerSend.Enabled = true;
            curIndex = 0;
            encoderCounts = 0;
        }
        public static void Pause()
        {
            timerSend.Enabled = false;
        }
        public static void Continue()
        {
            timerSend.Enabled = true;
        }
        public static void Stop()
        {
            timerSend.Enabled = false;
        }
        private static void timerSend_Tick(object sender, EventArgs e)
        {
            if (timerSend.Enabled == false) return;

            if (isRsd == false) send();
            else send2();
        }
        private static void send()
        {
            if (Enabled == false) return;

            if (curIndex < timePulseDataset.TotalRecords)
            {
                mudPulser = (short)(timePulseDataset[curIndex, 1] / 5000 * 32768);
            }
            else if (curIndex < timePulseDataset.TotalRecords + 1000)
            {
                mudPulser = (short)(timePulseDataset[timePulseDataset.TotalRecords - 1, 1] / 5000 * 32768);
            }
            else
            {
                curIndex = -1;
            }
            curIndex++;

            //mudPulser =(float)(curIndex);

            hookloadVolts = (short)(5.0 / 10 * 32768);
            encoderCounts -= 1;
            byte[] temp = BWConverter.ShortToBytesReversed(mudPulser);
            Array.Copy(temp, 0, data, 0, 2);
            temp = BWConverter.ShortToBytesReversed(hookloadVolts);
            Array.Copy(temp, 0, data, 2, 2);
            temp = BWConverter.IntToBytesReversed(encoderCounts);
            Array.Copy(temp, 0, data, 4, 4);

            if (CanObj != null) CanObj.Send(data);
        }
        private static void send2()
        {
            if (Enabled == false) return;
            if (dataBytes == null || dataBytes.Length == 0) return;

            if (curIndex == 0)
            {
                float ver = BWConverter.BytesToFloat(dataBytes, curIndex);
                curIndex += 4;
                int seconds = BWConverter.BytesToInt(dataBytes, curIndex);
                curIndex += 4;
            }

            if (curIndex < dataBytes.Length)
            {
                Array.Copy(dataBytes, curIndex, data, 0, 8);
                curIndex += 8;

                if (CanObj != null) CanObj.Send(data);
            }
        }
    }

    public class BWDrillingMonitorData
    {
        public const int NumOfBytes = 30;

        public byte UpdateTF;       // 1: update, 0: not update
        public byte IsGTF;          // 1: GTF, 0: MTF

        public int RealtimeClock;
        public float MD;
        public float Inc;
        public float Azi;
        public float PP;
        public float BitDepth;
        public float ToolFace;

        public BWDrillingMonitorData()
        {
            UpdateTF = 0;
            IsGTF = 1;

            RealtimeClock = (int)BWConverter.DateTimeToSeconds(DateTime.Now);
        }

        public byte[] GetData()
        {
            byte[] data = new byte[NumOfBytes];

            data[0] = UpdateTF;
            data[1] = IsGTF;
            //data[2] = UpdateMsg;
            //data[3] = MsgID;
            //data[4] = MsgType;

            //data[5] = UpdateLanguage;
            //data[6] = Language;

            // drilling display has problem to display numbers <= 0
            if (MD <= 0) MD = 0.01f;
            if (Inc <= 0) Inc = 0.01f;
            if (Azi <= 0) Azi = 0.01f;
            if (PP <= 0) PP = 0.01f;
            if (BitDepth <= 0) BitDepth = 0.01f;

            byte[] temp = null;
            temp = BWConverter.FloatToBytes(MD);
            Array.Copy(temp, 0, data, 2, 4);
            temp = BWConverter.FloatToBytes(Inc);
            Array.Copy(temp, 0, data, 6, 4);
            temp = BWConverter.FloatToBytes(Azi);
            Array.Copy(temp, 0, data, 10, 4);
            temp = BWConverter.FloatToBytes(PP);
            Array.Copy(temp, 0, data, 14, 4);
            temp = BWConverter.FloatToBytes(BitDepth);
            Array.Copy(temp, 0, data, 18, 4);
            temp = BWConverter.FloatToBytes(ToolFace);
            Array.Copy(temp, 0, data, 22, 4);
            temp = BWConverter.IntToBytes(RealtimeClock);
            Array.Copy(temp, 0, data, 26, 4);

            return data;
        }

        public byte[] GenerateDataPacket()
        {
            // DstAddr  SrcAddr PayLoad  Command Data       CRC
            // 1 byte   1 byte  2 bytes  2-65529 bytes      2 bytes
            byte dst = 0x0A;        // drilling monitor CAN ID
            byte src = 0x0E;        // surface computer
            ushort length = 8 + NumOfBytes;
            byte[] payLoad = BWConverter.UShortToBytes(length);
            // 16 bits
            // Response Reserve Object  Parameter   Return
            // 1 bit    2 bits  5 bits  4 bits      4 bits
            byte[] header = new byte[2];
            header[0] = 0x0B;       
            header[1] = 0x00;
            byte[] data = GetData();

            byte[] dataCrc = new byte[length - 2];
            dataCrc[0] = dst;
            dataCrc[1] = src;
            Array.Copy(payLoad, 0, dataCrc, 2, 2);
            Array.Copy(header, 0, dataCrc, 4, 2);
            Array.Copy(data, 0, dataCrc, 6, NumOfBytes);
            byte[] crc = new Crc16().ComputeChecksumBytes(dataCrc);

            byte[] dataPacket = new byte[length];
            Array.Copy(dataCrc, 0, dataPacket, 0, length - 2);
            Array.Copy(crc, 0, dataPacket, length - 2, 2);

            return dataPacket;
        }
    }

    //public class BWOldDrillingMonitorData
    //{
    //    public const int NumOfBytes = 99;

    //    public byte UpdateTF;       // 1: update, 0: not update
    //    public byte IsGTF;          // 1: GTF, 0: MTF
    //    public byte UpdateMsg;      // 1: update, 0: not update
    //    public byte MsgID;          // 1 - 26
    //    public byte MsgType;        // 1: float, 0: integer
    //    public byte[] MsgData;      // float or integer depends on MsgType
    //    public byte[] Msg;          // maximum length 60
    //    public byte UpdateLanguage; // 1: update, 0: not update
    //    public byte Language;       // 1: English, 0: Chinese

    //    public int RealtimeClock;
    //    public float MD;
    //    public float Inc;
    //    public float Azi;
    //    public float PP;
    //    public float BitDepth;
    //    public float ToolFace;

    //    public BWOldDrillingMonitorData()
    //    {
    //        UpdateTF = 0;
    //        IsGTF = 1;
    //        UpdateMsg = 0;
    //        MsgID = 0;
    //        MsgType = 0;
    //        MsgData = BWConverter.IntToBytes(0);
    //        Msg = new byte[60];
    //        UpdateLanguage = 0;
    //        Language = 0;

    //        RealtimeClock = (int)BWConverter.DateTimeToSeconds(DateTime.Now);
    //    }

    //    public byte[] GetData()
    //    {
    //        byte[] data = new byte[NumOfBytes];

    //        data[0] = UpdateTF;
    //        data[1] = IsGTF;
    //        data[2] = UpdateMsg;
    //        data[3] = MsgID;
    //        data[4] = MsgType;

    //        data[5] = UpdateLanguage;
    //        data[6] = Language;

    //        byte[] temp = null;
    //        temp = BWConverter.FloatToBytes(MD);
    //        Array.Copy(temp, 0, data, 7, 4);
    //        temp = BWConverter.FloatToBytes(Inc);
    //        Array.Copy(temp, 0, data, 11, 4);
    //        temp = BWConverter.FloatToBytes(Azi);
    //        Array.Copy(temp, 0, data, 15, 4);
    //        temp = BWConverter.FloatToBytes(PP);
    //        Array.Copy(temp, 0, data, 19, 4);
    //        temp = BWConverter.FloatToBytes(BitDepth);
    //        Array.Copy(temp, 0, data, 23, 4);
    //        temp = BWConverter.FloatToBytes(ToolFace);
    //        Array.Copy(temp, 0, data, 27, 4);
    //        temp = BWConverter.IntToBytes(RealtimeClock);
    //        Array.Copy(temp, 0, data, 31, 4);

    //        Array.Copy(MsgData, 0, data, 35, 4);
    //        Array.Copy(Msg, 0, data, 39, 60);

    //        return data;
    //    }

    //    public byte[] GenerateDataPacket()
    //    {
    //        // DstAddr  SrcAddr PayLoad  Command Data       CRC
    //        // 1 byte   1 byte  2 bytes  2-65529 bytes      2 bytes
    //        byte dst = 0x0A;        // drilling monitor CAN ID
    //        byte src = 0x0E;        // surface computer
    //        ushort length = 8 + NumOfBytes;
    //        byte[] payLoad = BWConverter.UShortToBytes(length);
    //        // 16 bits
    //        // Response Reserve Object  Parameter   Return
    //        // 1 bit    2 bits  5 bits  4 bits      4 bits
    //        byte[] header = new byte[2];
    //        header[0] = 0x0B;       // tool specific
    //        header[1] = 0x00;
    //        byte[] data = GetData();

    //        byte[] dataCrc = new byte[length - 2];
    //        dataCrc[0] = dst;
    //        dataCrc[1] = src;
    //        Array.Copy(payLoad, 0, dataCrc, 2, 2);
    //        Array.Copy(header, 0, dataCrc, 4, 2);
    //        Array.Copy(data, 0, dataCrc, 6, NumOfBytes);
    //        byte[] crc = new Crc16().ComputeChecksumBytes(dataCrc);

    //        byte[] dataPacket = new byte[length];
    //        Array.Copy(dataCrc, 0, dataPacket, 0, length - 2);
    //        Array.Copy(crc, 0, dataPacket, length - 2, 2);

    //        return dataPacket;
    //    }
    //}

    public class BWDrillingMonitorMessage
    {
        public const int NumOfBytes = 3401;

        public byte[] Msg;          // length 3400
        public byte Language;       // 1: English, 0: Chinese

        public BWDrillingMonitorMessage()
        {
            Msg = new byte[3400];
            //UpdateLanguage = 0;
            Language = 0;
        }

        public byte[] GetData()
        {
            byte[] data = new byte[NumOfBytes];

            data[0] = Language;
            Array.Copy(Msg, 0, data, 1, 3400);

            return data;
        }

        public byte[] GenerateDataPacket()
        {
            // DstAddr  SrcAddr PayLoad  Command Data       CRC
            // 1 byte   1 byte  2 bytes  2-65529 bytes      2 bytes
            byte dst = 0x0A;        // drilling monitor CAN ID
            byte src = 0x0E;        // surface computer
            ushort length = 8 + NumOfBytes;
            byte[] payLoad = BWConverter.UShortToBytes(length);
            // 16 bits
            // Response Reserve Object  Parameter   Return
            // 1 bit    2 bits  5 bits  4 bits      4 bits
            byte[] header = new byte[2];
            header[0] = 0x0B;       // tool specific
            header[1] = 0x10;
            byte[] data = GetData();

            byte[] dataCrc = new byte[length - 2];
            dataCrc[0] = dst;
            dataCrc[1] = src;
            Array.Copy(payLoad, 0, dataCrc, 2, 2);
            Array.Copy(header, 0, dataCrc, 4, 2);
            Array.Copy(data, 0, dataCrc, 6, NumOfBytes);
            byte[] crc = new Crc16().ComputeChecksumBytes(dataCrc);

            byte[] dataPacket = new byte[length];
            Array.Copy(dataCrc, 0, dataPacket, 0, length - 2);
            Array.Copy(crc, 0, dataPacket, length - 2, 2);

            return dataPacket;
        }
    }

    public class Crc16
    {
        const ushort polynomial = 0xA001;
        ushort[] table = new ushort[256];

        public ushort ComputeChecksum(byte[] bytes)
        {
            ushort crc = 0;
            for (int i = 0; i < bytes.Length; ++i)
            {
                byte index = (byte)(crc ^ bytes[i]);
                crc = (ushort)((crc >> 8) ^ table[index]);
            }
            return crc;
        }

        public byte[] ComputeChecksumBytes(byte[] bytes)
        {
            //ushort crc = ComputeChecksum(bytes);
            ushort crc = (ushort)ComputeChecksum(bytes, bytes.Length, 0);
            return BitConverter.GetBytes(crc);
        }

        public Crc16()
        {
            ushort value;
            ushort temp;
            for (ushort i = 0; i < table.Length; ++i)
            {
                value = 0;
                temp = i;
                for (byte j = 0; j < 8; ++j)
                {
                    if (((value ^ temp) & 0x0001) != 0)
                    {
                        value = (ushort)((value >> 1) ^ polynomial);
                    }
                    else
                    {
                        value >>= 1;
                    }
                    temp >>= 1;
                }
                table[i] = value;
            }
        }

        int[] crc16LUT = {
            0x0000, 0x1021, 0x2042, 0x3063, 0x4084, 0x50A5, 0x60C6, 0x70E7,
            0x8108, 0x9129, 0xA14A, 0xB16B, 0xC18C, 0xD1AD, 0xE1CE, 0xF1EF,
            0x1231, 0x0210, 0x3273, 0x2252, 0x52B5, 0x4294, 0x72F7, 0x62D6,
            0x9339, 0x8318, 0xB37B, 0xA35A, 0xD3BD, 0xC39C, 0xF3FF, 0xE3DE,
            0x2462, 0x3443, 0x0420, 0x1401, 0x64E6, 0x74C7, 0x44A4, 0x5485,
            0xA56A, 0xB54B, 0x8528, 0x9509, 0xE5EE, 0xF5CF, 0xC5AC, 0xD58D,
            0x3653, 0x2672, 0x1611, 0x0630, 0x76D7, 0x66F6, 0x5695, 0x46B4,
            0xB75B, 0xA77A, 0x9719, 0x8738, 0xF7DF, 0xE7FE, 0xD79D, 0xC7BC,
            0x48C4, 0x58E5, 0x6886, 0x78A7, 0x0840, 0x1861, 0x2802, 0x3823,
            0xC9CC, 0xD9ED, 0xE98E, 0xF9AF, 0x8948, 0x9969, 0xA90A, 0xB92B,
            0x5AF5, 0x4AD4, 0x7AB7, 0x6A96, 0x1A71, 0x0A50, 0x3A33, 0x2A12,
            0xDBFD, 0xCBDC, 0xFBBF, 0xEB9E, 0x9B79, 0x8B58, 0xBB3B, 0xAB1A,
            0x6CA6, 0x7C87, 0x4CE4, 0x5CC5, 0x2C22, 0x3C03, 0x0C60, 0x1C41,
            0xEDAE, 0xFD8F, 0xCDEC, 0xDDCD, 0xAD2A, 0xBD0B, 0x8D68, 0x9D49,
            0x7E97, 0x6EB6, 0x5ED5, 0x4EF4, 0x3E13, 0x2E32, 0x1E51, 0x0E70,
            0xFF9F, 0xEFBE, 0xDFDD, 0xCFFC, 0xBF1B, 0xAF3A, 0x9F59, 0x8F78,
            0x9188, 0x81A9, 0xB1CA, 0xA1EB, 0xD10C, 0xC12D, 0xF14E, 0xE16F,
            0x1080, 0x00A1, 0x30C2, 0x20E3, 0x5004, 0x4025, 0x7046, 0x6067,
            0x83B9, 0x9398, 0xA3FB, 0xB3DA, 0xC33D, 0xD31C, 0xE37F, 0xF35E,
            0x02B1, 0x1290, 0x22F3, 0x32D2, 0x4235, 0x5214, 0x6277, 0x7256,
            0xB5EA, 0xA5CB, 0x95A8, 0x8589, 0xF56E, 0xE54F, 0xD52C, 0xC50D,
            0x34E2, 0x24C3, 0x14A0, 0x0481, 0x7466, 0x6447, 0x5424, 0x4405,
            0xA7DB, 0xB7FA, 0x8799, 0x97B8, 0xE75F, 0xF77E, 0xC71D, 0xD73C,
            0x26D3, 0x36F2, 0x0691, 0x16B0, 0x6657, 0x7676, 0x4615, 0x5634,
            0xD94C, 0xC96D, 0xF90E, 0xE92F, 0x99C8, 0x89E9, 0xB98A, 0xA9AB,
            0x5844, 0x4865, 0x7806, 0x6827, 0x18C0, 0x08E1, 0x3882, 0x28A3,
            0xCB7D, 0xDB5C, 0xEB3F, 0xFB1E, 0x8BF9, 0x9BD8, 0xABBB, 0xBB9A,
            0x4A75, 0x5A54, 0x6A37, 0x7A16, 0x0AF1, 0x1AD0, 0x2AB3, 0x3A92,
            0xFD2E, 0xED0F, 0xDD6C, 0xCD4D, 0xBDAA, 0xAD8B, 0x9DE8, 0x8DC9,
            0x7C26, 0x6C07, 0x5C64, 0x4C45, 0x3CA2, 0x2C83, 0x1CE0, 0x0CC1,
            0xEF1F, 0xFF3E, 0xCF5D, 0xDF7C, 0xAF9B, 0xBFBA, 0x8FD9, 0x9FF8,
            0x6E17, 0x7E36, 0x4E55, 0x5E74, 0x2E93, 0x3EB2, 0x0ED1, 0x1EF0
        }; // crc16LUT

        int ComputeChecksum(byte[] pData, int byLen, int wReg)
        {
            int i;

            wReg = 0xFFFF;
            for (i = 0; i < byLen; i++)
            {
                //crcReg = (crcReg << 8) ^ crc16LUT[((BYTE)(crcReg >> 8)) ^ crcData[i]];
                wReg = (wReg >> 8) ^ crc16LUT[((byte)(wReg & 0xff)) ^ pData[i]];
            }
            return wReg;

        }
    }

    public class BWRealtime
    {
        public BWProject Project;
        public BWGraphViewData GvData;
        public BWLWDSurface LWDSurface;

        public double CurrentMD
        {
            get { return (timeDepthObj == null) ? BWDataset.NO_READING : timeDepthObj.CurrentDepthSettings.CurrentMD; }
        }
        public double CurrentPP
        {
            get { return (mudPressureObj == null) ? BWDataset.NO_READING : mudPressureObj.CurrentMudPressure; }
        }
        public static bool IsPumpOn;
        public static bool IsDrilling;
        public bool OnBottom
        {
            get { return (timeDepthObj == null) ? false : timeDepthObj.OnBottom; }
        }

        private BWSurfaceCommunicationObject commObj;
        private static BWEnumRealtimeState state;

        private BWTimeDepth timeDepthObj;
        private BWMudPressure mudPressureObj;
        public BWTimeDepth TimeDepthObj
        {
            get { return timeDepthObj; }
            set { timeDepthObj = value; }
        }
        public BWMudPressure MudPressureObj
        {
            get { return mudPressureObj; }
            set { mudPressureObj = value; }
        }

        // ROP
        private int ROPUpdateInterval = 60;         // update ROP each 60 seconds
        private int lastROPUpdateTime = -1;
        private double lastROPUpdateMD = -1;
        private double currentROP = 0;

        private const int numberOfCurrentStatus = 13;
        private double[] currentStatus = new double[numberOfCurrentStatus];
        private const int numberOfCalculatedData = 13;
        private double[] calcData = new double[numberOfCalculatedData];

        private static int samplingRate = 32;
        private static int maxRecords = 1000000;

        // output
        private DateTime startTime;

        //// 13 columns: time, MD, bitMD, Inc, Azi, HTF, MTF, DIP, RTResCurveName1, RTResCurveName2, GA, RPM, TEMP
        //private BWDataset timeStatusDataset;

        // receiving data buffer
        private static int maxNumOfDataReceived = 32 * 60 * 1; // =1920, 1 mins
        private static int NumOfBytesEachPackage = 8;
        private int numOfDataReceived = 0;
        private int numOfDataProcessed = 0;
        private byte[] dataReceived = new byte[maxNumOfDataReceived * NumOfBytesEachPackage];

        // setup dialogs
        private BWRealtimeSetupHookloadDlg hookloadDlg;
        private BWRealtimeSetupStandPipeDlg standpipeDlg;
        private BWRealtimeSetupEncoderDlg encoderDlg;
        private BWRealtimeSetupDepthDlg depthDlg;
        private BWDrillingMonitorMessageBitmapDlg drillingMonitorMessageBitmapDlg;
        //private BWDrillingMonitorMessageDlg       drillingMonitorMessageDlg;

        // save realtime data or recorded sensor data (RSD) to file (*.rsd) for later replay
        private StreamWriter swRSD;

        public event BWEvent RawDatasetChanged;
        public event BWEvent RestartRealtime;
        public event BWEvent StopRealtime;
        public event BWEvent PumpOn;
        public event BWEvent PumpOff;
        public const int TimeInterval = 1000;   // 1 sec

        #region controls
        private Label labelRTResCurve1;
        private Label labelRTResCurve1_CT;
        private Label labelRTResCurve1_BC;
        private Label labelRTResCurve2;
        private Label labelRTResCurve2_CT;
        private Label labelRTResCurve2_BC;

        private TextBox textBoxHookloadValue;
        private TextBox textBoxHookloadVolts;
        private TextBox textBoxStandPipeValue;
        private TextBox textBoxStandPipeVolts;
        private TextBox textBoxBlockHeightValue;
        private TextBox textBoxEncoderCounts;
        private TextBox textBoxMD;
        private TextBox textBoxBitMD;
        private TextBox textBoxBlockPos;
        private TextBox textBoxRPM;
        private TextBox textBoxTemp;
        private TextBox textBoxROP;
        private TextBox textBoxInc;
        private TextBox textBoxAzi;
        private TextBox textBoxHTF;
        private TextBox textBoxMTF;
        private TextBox textBoxDIP;
        private TextBox textBoxRTResCurve1;
        private TextBox textBoxRTResCurve1_CT;
        private TextBox textBoxRTResCurve1_BC;
        private TextBox textBoxRTResCurve2;
        private TextBox textBoxRTResCurve2_CT;
        private TextBox textBoxRTResCurve2_BC;
        private TextBox textBoxGA;
        private TextBox textBoxGX;
        private TextBox textBoxGY;
        private TextBox textBoxGZ;
        private TextBox textBoxHX;
        private TextBox textBoxHY;
        private TextBox textBoxHZ;
        private TextBox textBoxInc_Calc;
        private TextBox textBoxAzi_Calc;
        private TextBox textBoxHTF_Calc;
        private TextBox textBoxMTF_Calc;
        private TextBox textBoxTGF_Calc;
        private TextBox textBoxTMF_Calc;
        private TextBox textBoxDIP_Calc;

        private Button buttonSetupHookload;
        private Button buttonSetupStandPipe;
        private Button buttonSetupBlockHeight;
        private Button buttonSetupCurrentDepth;
        private Button buttonSetupInitialDepths;
        private Button buttonDrillingMonitor;
        private Button buttonCommunication;
        private Button buttonStart;
        private Button buttonPause;
        private Button buttonStop;

        private CheckBox checkBoxEnableSimulation;
        private CheckBox checkBoxEnforceDrilling;
        private GroupBox groupBoxCurrentData;

        private ToolStripStatusLabel toolStripStatus;
        private ToolStripStatusLabel toolStripStatusSend;
        private ToolStripStatusLabel toolStripStatusReceive;
        private ToolStripStatusLabel toolStripStatusDrilling;
        private ToolStripStatusLabel toolStripStatusInSlip;
        private System.Windows.Forms.Timer timer1;
        private System.IO.Ports.SerialPort serialPort1;

        public List<String> recentDrillerDisplayMsgs;

        #endregion

        public BWRealtime()
        {
            startTime = DateTime.MinValue;

            timeDepthObj = new BWTimeDepth();
            mudPressureObj = new BWMudPressure();

            state = BWEnumRealtimeState.NotStarted;

            swRSD = null;
        }

        public BWRealtime(
            Label lbC1, Label lbC1_CT, Label lbC1_BC, Label lbC2, Label lbC2_CT, Label lbC2_BC,                                     // 1. 6 res labels
            TextBox tbHLValue, TextBox tbHLVolts, TextBox tbSPValue, TextBox tbSPVolts, TextBox tbBHValue, TextBox tbECCounts,      // 2. 3 sensors
            TextBox tbMD, TextBox tbBitMD, TextBox tbBlockPos, TextBox tbRPM, TextBox tbTemp, TextBox tbROP,                        // 3. column 1, 6 mwd
            TextBox tbInc, TextBox tbAzi, TextBox tbHTF, TextBox tbMTF, TextBox tbDIP,                                              // 4. column 2, 5 mwd
            TextBox tbC1, TextBox tbC1_CT, TextBox tbC1_BC, TextBox tbC2, TextBox tbC2_CT, TextBox tbC2_BC, TextBox tbGA,           // 5. column 3, 6 res + 1 ga
            TextBox tbGX, TextBox tbGY, TextBox tbGZ, TextBox tbHX, TextBox tbHY, TextBox tbHZ,                                     // 6. GX - HZ
            TextBox tbInc_Calc, TextBox tbAzi_Calc, TextBox tbHTF_Calc, TextBox tbMTF_Calc,                                         // 7. calc 1
            TextBox tbTGF_Calc, TextBox tbTMF_Calc, TextBox tbDIP_Calc,                                                             // 8. calc 2
            Button btSetupHookload, Button btSetupStandPipe, Button btSetupBlockHeight,                                             // 9. 3 sensor buttons
            Button btSetupCurrentDepth, Button btSetupInitialDepths,                                                                // 10. 2 depth buttons
            Button btDrillingMonitor, Button btCommunication,                                                                       // 11. DM and Comm buttons
            Button btStart, Button btPause, Button btStop,                                                                          // 12. 3 buttons
            CheckBox ckSimulation, CheckBox ckDrilling, GroupBox gbCurrentData,                                                     // 13. 2 check boxes, 1 group box
            ToolStripStatusLabel ssStatus, ToolStripStatusLabel ssSend, ToolStripStatusLabel ssReceive,                             // 14. 3 status labels
            ToolStripStatusLabel ssDrilling, ToolStripStatusLabel ssInSlip,                                                         // 15. 2 status labels
            System.Windows.Forms.Timer tm1, System.IO.Ports.SerialPort sp1)                                                         // 16. timer and serial port
        {
            // controls
            labelRTResCurve1 = lbC1;
            labelRTResCurve1_CT = lbC1_CT;
            labelRTResCurve1_BC = lbC1_BC;
            labelRTResCurve2 = lbC2;
            labelRTResCurve2_CT = lbC2_CT;
            labelRTResCurve2_BC = lbC2_BC;

            textBoxHookloadValue = tbHLValue;
            textBoxHookloadVolts = tbHLVolts;
            textBoxStandPipeValue = tbSPValue;
            textBoxStandPipeVolts = tbSPVolts;
            textBoxBlockHeightValue = tbBHValue;
            textBoxEncoderCounts = tbECCounts;
            textBoxMD = tbMD;
            textBoxBitMD = tbBitMD;
            textBoxBlockPos = tbBlockPos;
            textBoxRPM =  tbRPM;
            textBoxTemp = tbTemp;
            textBoxROP = tbROP;
            textBoxInc = tbInc; 
            textBoxAzi = tbAzi; 
            textBoxHTF = tbHTF; 
            textBoxMTF = tbMTF; 
            textBoxDIP = tbDIP;
            textBoxRTResCurve1 = tbC1;
            textBoxRTResCurve1_CT = tbC1_CT;
            textBoxRTResCurve1_BC = tbC1_BC;
            textBoxRTResCurve2 = tbC2;
            textBoxRTResCurve2_CT = tbC2_CT;
            textBoxRTResCurve2_BC = tbC2_BC;
            textBoxGA = tbGA; 
            textBoxGX = tbGX; 
            textBoxGY = tbGY; 
            textBoxGZ = tbGZ; 
            textBoxHX = tbHX; 
            textBoxHY = tbHY; 
            textBoxHZ = tbHZ; 
            textBoxInc_Calc = tbInc_Calc; 
            textBoxAzi_Calc = tbAzi_Calc;
            textBoxHTF_Calc = tbHTF_Calc;
            textBoxMTF_Calc = tbMTF_Calc;
            textBoxTGF_Calc = tbTGF_Calc;
            textBoxTMF_Calc = tbTMF_Calc;
            textBoxDIP_Calc = tbDIP_Calc;

            buttonSetupHookload = btSetupHookload;
            buttonSetupStandPipe = btSetupStandPipe;
            buttonSetupBlockHeight = btSetupBlockHeight;
            buttonSetupCurrentDepth = btSetupCurrentDepth;
            buttonSetupInitialDepths = btSetupInitialDepths;
            buttonDrillingMonitor = btDrillingMonitor;
            buttonCommunication = btCommunication;
            buttonStart = btStart;
            buttonPause = btPause;
            buttonStop = btStop;

            checkBoxEnableSimulation = ckSimulation;
            checkBoxEnforceDrilling = ckDrilling;
            groupBoxCurrentData = gbCurrentData;

            toolStripStatus = ssStatus;
            toolStripStatusSend = ssSend;
            toolStripStatusReceive = ssReceive;
            toolStripStatusDrilling = ssDrilling;
            toolStripStatusInSlip = ssInSlip;
            timer1 = tm1;
            serialPort1 = sp1;

            // add button click events
            buttonCommunication.Click += new EventHandler(buttonCommunication_Click);
            buttonStart.Click += new EventHandler(buttonStart_Click);
            buttonPause.Click += new EventHandler(buttonPause_Click);
            buttonStop.Click += new EventHandler(buttonStop_Click);
            buttonSetupHookload.Click += new EventHandler(buttonSetupHookload_Click);
            buttonSetupStandPipe.Click += new EventHandler(buttonSetupStandPipe_Click);
            buttonSetupBlockHeight.Click += new EventHandler(buttonSetupBlockHeight_Click);
            buttonSetupCurrentDepth.Click += new EventHandler(buttonSetupCurrentDepth_Click);
            buttonSetupInitialDepths.Click += new EventHandler(buttonSetupInitialDepths_Click);
            buttonDrillingMonitor.Click += new EventHandler(buttonDrillingMonitor_Click);

            checkBoxEnableSimulation.CheckedChanged += new EventHandler(checkBoxEnableSimulation_CheckedChanged);
            checkBoxEnforceDrilling.CheckedChanged += new EventHandler(checkBoxEnforceDrilling_CheckedChanged);

            timer1.Tick += new EventHandler(timer1_Tick);

            startTime = DateTime.MinValue;

            timeDepthObj = new BWTimeDepth();
            mudPressureObj = new BWMudPressure();

            state = BWEnumRealtimeState.NotStarted;

            swRSD = null;
        }

        public void Load()
        {
            if (Project == null) return;

            labelRTResCurve1.Text = BWUftTelMemData.RTResCurveName1;
            labelRTResCurve1_CT.Text = BWUftTelMemData.RTResCurveName1 + "_CT";
            labelRTResCurve1_BC.Text = BWUftTelMemData.RTResCurveName1 + "_BC";
            labelRTResCurve2.Text = BWUftTelMemData.RTResCurveName2;
            labelRTResCurve2_CT.Text = BWUftTelMemData.RTResCurveName2 + "_CT";
            labelRTResCurve2_BC.Text = BWUftTelMemData.RTResCurveName2 + "_BC";

            //listViewTimeDepth.Columns[8].Text = BWUftTelMemData.RTResCurveName1;
            //listViewTimeDepth.Columns[9].Text = BWUftTelMemData.RTResCurveName2;

            if (Project.TimePulseDataset != null && Project.TimeDepthDataset != null)
            {
                Project.TimePulseDataset.ClearData();
                Project.TimeDepthDataset.ClearData();
            }
            else
            {
                Project.TimePulseDataset = new BWDataset();
                Project.TimePulseDataset.Name = "Raw Data";
                Project.TimePulseDataset.TotalColumns = 2;

                Project.TimeDepthDataset = new BWDataset();
                Project.TimeDepthDataset.Name = "Time Depth";
                Project.TimeDepthDataset.TotalColumns = 2;
            }

            mudPressureObj.RawDataset = Project.TimePulseDataset;
            timeDepthObj.TimeDepthDataset = Project.TimeDepthDataset;

            //timeStatusDataset = new BWDataset();
            //timeStatusDataset.Name = "Time Status";
            //timeStatusDataset.TotalColumns = numberOfCurrentStatus;

            //Project.ProjectSettings.UseNewDrillingMonitor = true;

            enableControls();

            loadRealtimeSettings();
        }
        
        private void initialSetup()
        {
            startTime = DateTime.MinValue;
            timeDepthObj.InitialSetup();
            mudPressureObj.InitialSetup();

            numOfDataReceived = 0;
            numOfDataProcessed = 0;
            BWSimulation.Enabled = checkBoxEnableSimulation.Checked;
            //samplingRate = BWSimulation.Enabled ? 25 : samplingRate;

            timer1.Interval = TimeInterval;
        }

        private void buttonCommunication_Click(object sender, EventArgs e)
        {
            if (commObj != null) commObj.Close();

            if (BWUtility.SetPort(serialPort1) == true)
            {
                commObj = new BWSurfaceSerialPort(serialPort1);
            }
            else
            {
                commObj = new BWSurfaceValueCan();
            }

            commObj.Open();
            String lastErr = commObj.GetLastError();
            if (lastErr != String.Empty)
            {
                this.toolStripStatus.Text = lastErr;
                this.toolStripStatus.BackColor = Color.Yellow;
            }

            if (BWSimulation.Enabled == true)
            {
                BWSimulation.CanObj = commObj;
                BWSimulation.Initial();
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            initialSetup();
            state = BWEnumRealtimeState.Playing;
            enableControls();
            timer1.Enabled = true;

            // notify gvDecode to clear up
            BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
            if (RestartRealtime != null)
            {
                RestartRealtime(this, be);
            }

            // start receiving
            Thread receivingDataThread = new Thread(new ThreadStart(Receive));
            receivingDataThread.Start();
            //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_receiving_data");
            String text = MyStrings.String_Start_receiving_data;
            this.toolStripStatusReceive.Text = text;

            // start sending
            if (BWSimulation.Enabled == true)
            {
                BWSimulation.Start();
                //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_sending_data");
                text = MyStrings.String_Start_sending_data;
                this.toolStripStatusReceive.Text = text;
                this.toolStripStatusSend.Text = text;
            }
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            //if (buttonPause.Text == "Pause")
            if (state != BWEnumRealtimeState.Pause)
            {
                state = BWEnumRealtimeState.Pause;
                //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Pause_receiving_data");
                String text = MyStrings.String_Pause_receiving_data;
                this.toolStripStatusReceive.Text = text;
                timer1.Enabled = false;

                if (BWSimulation.Enabled == true)
                {
                    BWSimulation.Pause();
                    //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Pause_sending_data");
                    text = MyStrings.String_Pause_sending_data;
                    this.toolStripStatusSend.Text = text;
                }
            }
            //else if (buttonPause.Text == "Continue")
            else if (state == BWEnumRealtimeState.Pause)
            {
                state = BWEnumRealtimeState.Playing;

                // start receiving
                Thread receivingDataThread = new Thread(new ThreadStart(Receive));
                receivingDataThread.Start();
                //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_receiving_data");
                String text = MyStrings.String_Start_receiving_data;
                this.toolStripStatusReceive.Text = text;
                timer1.Enabled = true;

                // start sending
                if (BWSimulation.Enabled == true)
                {
                    BWSimulation.Continue();
                    //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Start_sending_data");
                    text = MyStrings.String_Start_sending_data;
                    this.toolStripStatusSend.Text = text;
                }
            }
            enableControls();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            state = BWEnumRealtimeState.Stop;
            //String text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Stop_receiving_data");
            String text = MyStrings.String_Stop_receiving_data;
            this.toolStripStatusReceive.Text = text;
            enableControls();
            timer1.Enabled = false;

            if (BWSimulation.Enabled == true)
            {
                BWSimulation.Stop();
                //text = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Stop_sending_data");
                text = MyStrings.String_Stop_sending_data;
                this.toolStripStatusSend.Text = text;
            }
        }

        private void enableControls()
        {
            if (state == BWEnumRealtimeState.NotStarted)
            {
                buttonStart.Text = MyStrings.String_Start;
                buttonPause.Text = MyStrings.String_Pause;
                buttonStop.Text = MyStrings.String_Stop;
                buttonCommunication.Enabled = true;
                buttonStart.Enabled = true;
                buttonPause.Enabled = false;
                buttonStop.Enabled = false;
            }
            else if (state == BWEnumRealtimeState.Playing)
            {
                buttonStart.Text = MyStrings.String_Start;
                buttonPause.Text = MyStrings.String_Pause;
                buttonStop.Text = MyStrings.String_Stop;
                buttonCommunication.Enabled = false;
                buttonStart.Enabled = false;
                buttonPause.Enabled = true;
                buttonStop.Enabled = true;
            }
            else if (state == BWEnumRealtimeState.Pause)
            {
                buttonStart.Text = MyStrings.String_Restart;
                buttonPause.Text = MyStrings.String_Continue;
                buttonStop.Text = MyStrings.String_Stop;
                buttonCommunication.Enabled = false;
                buttonStart.Enabled = true;
                buttonPause.Enabled = true;
                buttonStop.Enabled = false;
            }
            else if (state == BWEnumRealtimeState.Stop)
            {
                buttonStart.Text = MyStrings.String_Restart;
                buttonPause.Text = MyStrings.String_Pause;
                buttonStop.Text = MyStrings.String_Stop;
                buttonCommunication.Enabled = true;
                buttonStart.Enabled = true;
                buttonPause.Enabled = false;
                buttonStop.Enabled = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            processReceivedData();
        }

        public void Receive()
        {
            if (commObj == null) return;
            int packetSize = 8;     // each packet is 8 bytes

            while (state == BWEnumRealtimeState.Playing)
            {
                byte[] data = commObj.Receive();

                if (data == null || data.Length < packetSize) continue;

                int n = data.Length / packetSize;
                if (numOfDataReceived + n < maxNumOfDataReceived)
                {
                    Array.Copy(data, 0, dataReceived, numOfDataReceived * packetSize, n * packetSize);
                    numOfDataReceived += n;
                }
                else
                {
                    int p = numOfDataReceived + n - maxNumOfDataReceived;
                    Array.Copy(data, 0, dataReceived, numOfDataReceived * packetSize, (n - p) * packetSize);
                    Array.Copy(data, (n - p) * packetSize, dataReceived, 0, p * packetSize);
                    numOfDataReceived = p;
                }

                Thread.Sleep(10);
            }

            return;
        }

        public void Dispose()
        {   // force receive thread to stop when the program exit unexpectly
            state = BWEnumRealtimeState.Stop;
        }

        // creates a new SensorData[time].rsd file for each run when pump is on
        private void createRSDFile()
        {
            if (checkBoxEnableSimulation.Checked == true) return;

            try
            {
                if (swRSD == null)
                {
                    String projectDir = Project.ProjectSettings.CurrentWorkingDirectory;
                    String realtimeDir = Path.Combine(projectDir, "Realtime");
                    DateTime dt = DateTime.Now;
                    double seconds = BWConverter.DateTimeToSeconds(dt);
                    String time = BWConverter.SecondsToLongTime2(seconds);
                    String fileName = "SensorData" + time + ".rsd";
                    String fileFullName = Path.Combine(realtimeDir, fileName);  // recorded sensor data
                    swRSD = new StreamWriter(fileFullName, true);

                    // write version, 4 bytes
                    float version = 1.0f;
                    byte[] dataBytes = BWConverter.FloatToBytes(version);
                    swRSD.BaseStream.Write(dataBytes, 0, dataBytes.Length);
                    // write start time, 4 bytes
                    dataBytes = BWConverter.IntToBytes((int)seconds);
                    swRSD.BaseStream.Write(dataBytes, 0, dataBytes.Length);
                }
                //swRSD.Close();
                //swRSD.Dispose();
            }
            catch (Exception ex)
            {
                String debugMsg = "BWRealtime::createRSDFile(): " + ex.Message;
                BWUtility.DebugLog(debugMsg);
                swRSD = null;
            }
        }
        // close the RSD file when pump is off
        private void closeRSDFile()
        {
            if (checkBoxEnableSimulation.Checked == true) return;

            try
            {
                if (swRSD != null)
                {
                    swRSD.Close();
                    swRSD.Dispose();
                    swRSD = null;
                }
            }
            catch (Exception ex)
            {
                String debugMsg = "BWRealtime::closeRSDFile(): " + ex.Message;
                BWUtility.DebugLog(debugMsg);
                swRSD = null;
            }
        }
        // save recorded sensor data to RSD file
        private void saveReceivedDataToFile(byte[] buffer, int startIndex, int count)
        {
            if (checkBoxEnableSimulation.Checked == true) return;
            if (swRSD == null) return;

            if (buffer == null || buffer.Length <= startIndex) return;
            if (count > buffer.Length - startIndex) count = buffer.Length - startIndex;

            byte[] data = new byte[count];
            Array.Copy(buffer, startIndex, data, 0, count);

            try
            {
                swRSD.BaseStream.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                String debugMsg = "BWRealtime::saveReceivedDataToFile(): " + ex.Message;
                BWUtility.DebugLog(debugMsg);
            }
        }

        private void processReceivedData()
        {
            int curPos = numOfDataReceived;

            if (numOfDataProcessed == curPos) return;

            byte[] data = new byte[8];
            if (numOfDataProcessed < curPos)
            {
                for (int i = numOfDataProcessed; i < curPos; i++)
                {
                    Array.Copy(dataReceived, i * 8, data, 0, 8);
                    processReceivedData(data);
                }

                // save received data to recorded sensor data file
                saveReceivedDataToFile(dataReceived, numOfDataProcessed * 8, (curPos - numOfDataProcessed) * 8);
            }
            else
            {
                for (int i = numOfDataProcessed; i < maxNumOfDataReceived; i++)
                {
                    Array.Copy(dataReceived, i * 8, data, 0, 8);
                    processReceivedData(data);
                }

                // save received data to recorded sensor data file
                saveReceivedDataToFile(dataReceived, numOfDataProcessed * 8, (maxNumOfDataReceived - numOfDataProcessed) * 8);

                for (int i = 0; i < curPos; i++)
                {
                    Array.Copy(dataReceived, i * 8, data, 0, 8);
                    processReceivedData(data);
                }

                // save received data to recorded sensor data file
                saveReceivedDataToFile(dataReceived, 0 * 8, curPos * 8);
            }

            numOfDataProcessed = curPos;

            BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
            // check if pump is on/off
            if (Project != null && Project.DecodeSettings != null)
            {
                if (CurrentPP > Project.DecodeSettings.PumpOnThreshold && IsPumpOn == false)
                {
                    toolStripStatus.Text = MyStrings.String_Pump_On;
                    toolStripStatus.BackColor = Color.Lime;
                    IsPumpOn = true;

                    if (PumpOn != null)
                    {
                        PumpOn(this, be);
                    }

                    timeDepthObj.LastTimeDepthTime = 0;
                    timeDepthObj.TimeDepthDataset.ClearData();
                    mudPressureObj.LastRawDataTime = 0;
                    mudPressureObj.RawDataset.ClearData();

                    numOfDataReceived = 0;
                    numOfDataProcessed = 0;

                    createRSDFile();
                }
                else if (CurrentPP <= Project.DecodeSettings.PumpOnThreshold && IsPumpOn == true)
                {
                    toolStripStatus.Text = MyStrings.String_Pump_Off;
                    toolStripStatus.BackColor = Color.LightGray;
                    IsPumpOn = false;

                    if (PumpOff != null)
                    {
                        PumpOff(this, be);
                    }

                    closeRSDFile();
                }
            }

            // check if it is in drilling state
            // 1. pump is on
            // 2. bitMD = MD,   tolerance is 0.25 meter
            if (checkBoxEnforceDrilling.Checked == true ||
                (IsPumpOn == true && timeDepthObj.OnBottom == true))
            {
                IsDrilling = true;
                toolStripStatusDrilling.Text = "Drilling";
                toolStripStatusDrilling.BackColor = Color.Red;
            }
            else
            {
                IsDrilling = false;
                toolStripStatusDrilling.Text = "Not Drilling";
                toolStripStatusDrilling.BackColor = Color.Gray;
            }

            // hookload
            textBoxHookloadValue.Text = timeDepthObj.CurrentHookload.ToString("F2");
            textBoxHookloadVolts.Text = timeDepthObj.CurrentHookloadVolts.ToString("F2");
            if (hookloadDlg != null) hookloadDlg.CurVolts = timeDepthObj.CurrentHookloadVolts;
            if (timeDepthObj.CurrentHookload < timeDepthObj.HookloadSettings.HLThreshold)
            {
                String text = MyStrings.String_In_Slip;
                toolStripStatusInSlip.Text = text;
                toolStripStatusInSlip.BackColor = Color.Red;
            }
            else
            {
                String text = MyStrings.String_Not_In_Slip;
                toolStripStatusInSlip.Text = text;
                toolStripStatusInSlip.BackColor = Color.Green;
            }
            // stand pipe
            textBoxStandPipeValue.Text = mudPressureObj.CurrentMudPressure.ToString("F2");
            textBoxStandPipeVolts.Text = mudPressureObj.CurrentMudPressureVolts.ToString("F2");
            if (standpipeDlg != null) standpipeDlg.CurVolts = mudPressureObj.CurrentMudPressureVolts;
            // block height
            textBoxBlockHeightValue.Text = timeDepthObj.CurrentDepthSettings.CurrentBlockPos.ToString("F2");
            textBoxEncoderCounts.Text = timeDepthObj.CurrentDepthSettings.CurrentCountMe.ToString();
            if (encoderDlg != null) encoderDlg.CurCounts = timeDepthObj.CurrentDepthSettings.CurrentCountMe;
            // current depth
            textBoxMD.Text = formatDataDisplay(timeDepthObj.CurrentDepthSettings.CurrentMD);
            textBoxBitMD.Text = formatDataDisplay(timeDepthObj.CurrentDepthSettings.CurrentBitMD);
            textBoxBlockPos.Text = formatDataDisplay(timeDepthObj.CurrentDepthSettings.CurrentBlockPos);

            // groupBoxCurrentData
            groupBoxCurrentData.Text = DateTime.Now.ToLongTimeString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data">8 bytes</param>
        private void processReceivedData(byte[] data)
        {
            if (data == null || data.Length != 8) return;

            //DateTime t1 = DateTime.Now;

            mudPressureObj.CurrentMudPressureVolts = BWConverter.BytesToShortReverse(data, 0);         // -32768 - 32768 <==> -10 to 10 volts
            mudPressureObj.CurrentMudPressureVolts *= 10.0 / 32786;                                    // -10 to 10 volts
            mudPressureObj.CurrentMudPressure = mudPressureObj.VoltsToStandpipePressure(mudPressureObj.CurrentMudPressureVolts);

            timeDepthObj.CurrentHookloadVolts = BWConverter.BytesToShortReverse(data, 2);            // -32768 - 32768 <==> -10 to 10 volts
            timeDepthObj.CurrentHookloadVolts *= 10.0 / 32786;                                       // -10 to 10 volts
            timeDepthObj.CurrentHookload = timeDepthObj.VoltsToHookload(timeDepthObj.CurrentHookloadVolts);

            timeDepthObj.CurrentCount = BWConverter.BytesToIntReverse(data, 4);                      // total accumulated counts (signed)
            // for in house test, decrease count by 2
            bool isTesting = false;
            if (isTesting == true) timeDepthObj.CurrentCount = timeDepthObj.LastCount - 2;          // i.e. 1 second = 2 counts. if 1 meter = 300, or 360 counts, ROP = 2.5, or 3 minutes/meter
            timeDepthObj.CurrentDepthSettings.CurrentCountMe = timeDepthObj.LastCountMe + timeDepthObj.CurrentCount - timeDepthObj.LastCount;

            DateTime dateTime = DateTime.Now;
            if (startTime == DateTime.MinValue) startTime = dateTime;

            double time = 0;
            double value = 0;

            time = mudPressureObj.LastRawDataTime + 1.0 / samplingRate;
            value = mudPressureObj.CurrentMudPressure;

            if (IsPumpOn == true)
            {
                mudPressureObj.RawDataset.AppendData(new BWDataPoint(new double[] { time, value }));

                if (mudPressureObj.RawDataset.TotalRecords > maxRecords)
                {   // prevent memory overflow
                    mudPressureObj.RawDataset.DeleteData(0, 1000);
                }
            }

            double blockHeightDiff = timeDepthObj.CountToBlockHeight(timeDepthObj.CurrentDepthSettings.CurrentCountMe) - timeDepthObj.CountToBlockHeight(timeDepthObj.LastCountMe);
            timeDepthObj.CurrentDepthSettings.CurrentBlockPos += blockHeightDiff;

            // check if hook on drilling pipes
            if (timeDepthObj.CurrentHookload >= timeDepthObj.HookloadSettings.HLThreshold)
            {
                timeDepthObj.CurrentDepthSettings.CurrentBitMD += -blockHeightDiff;
                if (timeDepthObj.CurrentDepthSettings.CurrentBitMD > timeDepthObj.CurrentDepthSettings.CurrentMD)
                {
                    timeDepthObj.CurrentDepthSettings.CurrentMD = timeDepthObj.CurrentDepthSettings.CurrentBitMD;
                }
            }

            // notify Project to export sensor data through Wits
            if (Project != null)
            {
                BWWitsSensorData sensorData = new BWWitsSensorData();
                sensorData.DataTime = DateTime.Now;
                sensorData.MD = timeDepthObj.CurrentDepthSettings.CurrentMD;
                sensorData.ROP = currentROP;
                sensorData.BitMD = timeDepthObj.CurrentDepthSettings.CurrentBitMD;
                sensorData.BlockPos = timeDepthObj.CurrentDepthSettings.CurrentBlockPos;
                sensorData.SPP = mudPressureObj.CurrentMudPressure;
                sensorData.Hookload = timeDepthObj.CurrentHookload;

                Project.WitsExportSensorData(sensorData);
            }

            // notify LWDSurface that new data comes
            if (time - timeDepthObj.LastTimeDepthTime >= 5 * TimeInterval / 1000)
            {
                if (IsPumpOn == true)
                {
                    timeDepthObj.TimeDepthDataset.AppendData(new BWDataPoint(new double[] { time, timeDepthObj.CurrentDepthSettings.CurrentBitMD }));
                    //timeStatusDataset.AppendData(new BWDataPoint(new double[] { time, currentMD, currentBitMD, currentBlockPos, currentHookload }));
                }

                if (timeDepthObj.TimeDepthDataset.TotalRecords > maxRecords)
                {   // prevent memory overflow
                    timeDepthObj.TimeDepthDataset.DeleteData(0, 1000);
                    //timeStatusDataset.DeleteData(0, 1000);
                }

                // BitMD, MD and PP will be sent to drilling monitor            
                BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
                be.MD = CurrentMD;
                be.Data = new double[2];
                be.Data[0] = CurrentPP;
                be.Data[1] = timeDepthObj.CurrentDepthSettings.CurrentBitMD;
                if (RawDatasetChanged != null)
                {
                    RawDatasetChanged(this, be);
                }

                timeDepthObj.LastTimeDepthTime = time;
            }

            mudPressureObj.LastRawDataTime = time;
            timeDepthObj.LastCount = timeDepthObj.CurrentCount;
            timeDepthObj.LastCountMe = timeDepthObj.CurrentDepthSettings.CurrentCountMe;

            //DateTime t2 = DateTime.Now;
            //TimeSpan ts12 = t2 - t1;
            //String msg = String.Format("Received {0}, Processed {1}, {2}", numOfDataReceived, numOfDataProcessed, ts12.Milliseconds);
            //System.Diagnostics.Debug.WriteLine(msg);
        }

        public void DecodedDataUpdated(object sender, BWEventArgs be)
        {
            BWNSGraphView.BWGraphViewDecode gvDecode = (BWNSGraphView.BWGraphViewDecode)sender;
            if (gvDecode == null) return;
            BWDecodedRealtimeData decodedData = gvDecode.RealtimeDecodedData;

            //if (be.Data == null) return;
            //decodedData.DecodedData = be.Data;

            currentStatus[0] = be.Time;
            //System.Diagnostics.Debug.WriteLine(be.Time);
            //currentStatus[1] = currentMD;
            //currentStatus[2] = currentBitMD;
            currentStatus[3] = decodedData.INC;
            currentStatus[4] = decodedData.GetValueByCurveName("AZI");
            currentStatus[5] = decodedData.GetValueByCurveName("HTF");
            currentStatus[6] = decodedData.GetValueByCurveName("MTF");
            currentStatus[7] = decodedData.GetValueByCurveName("DIP");
            currentStatus[8] = decodedData.GetValueByCurveName(BWUftTelMemData.RTResCurveName1);
            currentStatus[9] = decodedData.GetValueByCurveName(BWUftTelMemData.RTResCurveName2);
            currentStatus[10] = decodedData.GetValueByCurveName("GA");
            currentStatus[11] = decodedData.RPM;
            currentStatus[12] = decodedData.GetValueByCurveName("TEM");

            if (decodedData.LastUpdatedData == BWEnumLastUpdatedData.AZI ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.INC ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.HTF ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.MTF ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.DIP ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.RTResCurve1 ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.RTResCurve2 ||
                decodedData.LastUpdatedData == BWEnumLastUpdatedData.GA)
            {
                //timeStatusDataset.AppendData(new BWDataPoint(currentStatus));
            }

            calcData[0] = decodedData.GetValueByCurveName("GX");
            calcData[1] = decodedData.GetValueByCurveName("GY");
            calcData[2] = decodedData.GetValueByCurveName("GZ");
            calcData[3] = decodedData.GetValueByCurveName("HX");
            calcData[4] = decodedData.GetValueByCurveName("HY");
            calcData[5] = decodedData.GetValueByCurveName("HZ");
            calcData[6] = decodedData.INC_c;
            calcData[7] = decodedData.AZI_c;
            calcData[8] = decodedData.HTF_c;
            calcData[9] = decodedData.MTF_c;
            calcData[10] = decodedData.TGF_c;
            calcData[11] = decodedData.TMF_c;
            calcData[12] = decodedData.DIP_c;

            refreshDisplay();
        }

        private void refreshDisplay()
        {
            // time and depth
            //int itemCount = listViewTimeDepth.Items.Count;
            //if (timeStatusDataset != null && timeStatusDataset.TotalRecords > itemCount)
            //{
                //groupBoxCurrentData.Text = BWConverter.SecondsToLongTime(currentStatus[0]);

                // current status
                //textBoxMD.Text = formatDataDisplay(currentStatus[1]);
                //textBoxBitMD.Text = formatDataDisplay(currentStatus[2]);
                //textBoxBlockPos.Text = formatDataDisplay(currentBlockPos);
                if (formatDataDisplay(currentStatus[11]) != String.Empty) textBoxRPM.Text = formatDataDisplay(currentStatus[11]);
                if (formatDataDisplay(currentStatus[12]) != String.Empty) textBoxTemp.Text = formatDataDisplay(currentStatus[12]);

                if (formatDataDisplay(currentStatus[3]) != String.Empty) textBoxInc.Text = formatDataDisplay(currentStatus[3]);
                if (formatDataDisplay(currentStatus[4]) != String.Empty) textBoxAzi.Text = formatDataDisplay(currentStatus[4]);
                if (formatDataDisplay(currentStatus[5]) != String.Empty) textBoxHTF.Text = formatDataDisplay(currentStatus[5]);
                if (formatDataDisplay(currentStatus[6]) != String.Empty) textBoxMTF.Text = formatDataDisplay(currentStatus[6]);
                if (formatDataDisplay(currentStatus[7]) != String.Empty) textBoxDIP.Text = formatDataDisplay(currentStatus[7]);

                if (formatDataDisplay(currentStatus[8]) != String.Empty) textBoxRTResCurve1.Text = formatDataDisplay(currentStatus[8]);
                if (formatDataDisplay(currentStatus[9]) != String.Empty) textBoxRTResCurve2.Text = formatDataDisplay(currentStatus[9]);
                if (formatDataDisplay(currentStatus[10]) != String.Empty) textBoxGA.Text = formatDataDisplay(currentStatus[10]);

                double Res1_CT = BWDecodedRealtimeData.NO_READING;
                double Res1_BC = BWDecodedRealtimeData.NO_READING;
                double Res2_CT = BWDecodedRealtimeData.NO_READING;
                double Res2_BC = BWDecodedRealtimeData.NO_READING;
                double GA = BWDecodedRealtimeData.NO_READING;
                if (currentStatus[8] != BWDecodedRealtimeData.NO_READING)
                {
                    Res1_CT = BWGraphViewData.AirHangCorrectionAndApplyConversionChart(currentStatus[8], BWUftTelMemData.RTResCurve1, Project.DecodeSettings.ToolSettings.AirHangData8, Project.DecodeSettings.ResCali);
                    if (GvData != null) Res1_BC = GvData.BoreholeCorrection(currentStatus[8], BWUftTelMemData.RTResCurve1, currentStatus[12], Project.DecodeSettings.ToolSettings.AirHangData8, Project.DecodeSettings.ResCali);
                    //Res1_CT = BWGraphViewData.ResistivityCalibration(Res1_CT, BWUftTelMemData.RTResCurve1, Project.DecodeSettings.SurfaceSettings);
                    //Res1_BC = BWGraphViewData.ResistivityCalibration(Res1_BC, BWUftTelMemData.RTResCurve1, Project.DecodeSettings.SurfaceSettings);

                    textBoxRTResCurve1_CT.Text = formatDataDisplay(Res1_CT);
                    textBoxRTResCurve1_BC.Text = formatDataDisplay(Res1_BC);
                }
                if (currentStatus[9] != BWDecodedRealtimeData.NO_READING)
                {
                    Res2_CT = BWGraphViewData.AirHangCorrectionAndApplyConversionChart(currentStatus[9], BWUftTelMemData.RTResCurve2, Project.DecodeSettings.ToolSettings.AirHangData8, Project.DecodeSettings.ResCali);
                    if (GvData != null) Res2_BC = GvData.BoreholeCorrection(currentStatus[9], BWUftTelMemData.RTResCurve2, currentStatus[12], Project.DecodeSettings.ToolSettings.AirHangData8, Project.DecodeSettings.ResCali);
                    //Res2_CT = BWGraphViewData.ResistivityCalibration(Res2_CT, BWUftTelMemData.RTResCurve2, Project.DecodeSettings.SurfaceSettings);
                    //Res2_BC = BWGraphViewData.ResistivityCalibration(Res2_BC, BWUftTelMemData.RTResCurve2, Project.DecodeSettings.SurfaceSettings);

                    textBoxRTResCurve2_CT.Text = formatDataDisplay(Res2_CT);
                    textBoxRTResCurve2_BC.Text = formatDataDisplay(Res2_BC);
                }
                if (currentStatus[10] != BWDecodedRealtimeData.NO_READING)
                {
                    GA = BWGraphViewData.GammaCorrection(currentStatus[10], Project.DecodeSettings);

                    textBoxGA.Text = formatDataDisplay(GA);
                }

                //// list view
                //for (int i = itemCount; i < timeStatusDataset.TotalRecords; i++)
                //{
                //    double time = timeStatusDataset[i, 0];
                //    double md = currentMD;  // timeStatusDataset[i, 1];
                //    double bitmd = currentBitMD;    // timeStatusDataset[i, 2];
                //    double inc = timeStatusDataset[i, 3];
                //    double azi = timeStatusDataset[i, 4];
                //    double htf = timeStatusDataset[i, 5];
                //    double mtf = timeStatusDataset[i, 6];
                //    double dip = timeStatusDataset[i, 7];
                //    double res1 = timeStatusDataset[i, 8];
                //    double res2 = timeStatusDataset[i, 9];
                //    double ga = timeStatusDataset[i, 10];

                //    ListViewItem item = new ListViewItem(BWConverter.SecondsToLongTime(time));
                //    item.SubItems.Add(formatDataDisplay(md));
                //    item.SubItems.Add(formatDataDisplay(bitmd));
                //    item.SubItems.Add(formatDataDisplay(inc));
                //    item.SubItems.Add(formatDataDisplay(azi));
                //    item.SubItems.Add(formatDataDisplay(htf));
                //    item.SubItems.Add(formatDataDisplay(mtf));
                //    item.SubItems.Add(formatDataDisplay(dip));
                //    item.SubItems.Add(formatDataDisplay(res1));
                //    item.SubItems.Add(formatDataDisplay(res2));
                //    item.SubItems.Add(formatDataDisplay(ga));

                //    listViewTimeDepth.Items.Add(item);
                //    listViewTimeDepth.EnsureVisible(listViewTimeDepth.Items.Count - 1);
                //}
            //}
            //listViewRawData.MultiSelect = false;
            //listViewRawData.Items[listViewRawData.Items.Count - 1].Selected;

            // calculated data
            textBoxGX.Text = formatDataDisplay(calcData[0]);
            textBoxGY.Text = formatDataDisplay(calcData[1]);
            textBoxGZ.Text = formatDataDisplay(calcData[2]);
            textBoxHX.Text = formatDataDisplay(calcData[3]);
            textBoxHY.Text = formatDataDisplay(calcData[4]);
            textBoxHZ.Text = formatDataDisplay(calcData[5]);
            textBoxInc_Calc.Text = formatDataDisplay(calcData[6]);
            textBoxAzi_Calc.Text = formatDataDisplay(calcData[7]);
            textBoxHTF_Calc.Text = formatDataDisplay(calcData[8]);
            textBoxMTF_Calc.Text = formatDataDisplay(calcData[9]);
            textBoxTGF_Calc.Text = formatDataDisplay(calcData[10]);
            textBoxTMF_Calc.Text = formatDataDisplay(calcData[11]);
            textBoxDIP_Calc.Text = formatDataDisplay(calcData[12]);

            // update ROP if time passed ROP updateInterval
            updateROP();
        }

        private String formatDataDisplay(double value)
        {
            String display = String.Empty;

            if (BWDataset.IsNoReading(value) == false)
            {
                display = value.ToString("F2");
            }

            return display;
        }

        private void updateROP()
        {
            DateTime dateTime = DateTime.Now;
            int totalSeconds = (int)(BWConverter.DateTimeToSeconds(dateTime));
            if (totalSeconds - lastROPUpdateTime >= ROPUpdateInterval)
            {
                double rop = 0;
                if (timeDepthObj.CurrentDepthSettings.CurrentMD - lastROPUpdateMD < 1.0e-3) rop = 0;
                else
                {
                    rop = (totalSeconds - lastROPUpdateTime) / (timeDepthObj.CurrentDepthSettings.CurrentMD - lastROPUpdateMD) / 60;
                }

                if (rop >= 0 && rop < 60)
                {   // normally less than 60 minute / meter
                    textBoxROP.Text = formatDataDisplay(rop);
                    currentROP = rop;
                    if (OnBottom == true) Project.ROPDataset.AppendData(new BWDataPoint(timeDepthObj.CurrentDepthSettings.CurrentBitMD, rop));
                }
                else textBoxROP.Text = "N/A";
                lastROPUpdateMD = timeDepthObj.CurrentDepthSettings.CurrentMD;
                lastROPUpdateTime = totalSeconds;
            }
        }

        public void UpdateDrillingMonitor(BWDrillingMonitorData dmData)
        {
            byte[] dataPacket = dmData.GenerateDataPacket();

            if (commObj != null && dataPacket != null)
            {
                commObj.Send2(dataPacket);
            }
            else
            {
                this.toolStripStatus.Text = "Can is not open!";
                this.toolStripStatus.BackColor = Color.Yellow;
            }
        }

        //public void UpdateDrillingMonitor(BWOldDrillingMonitorData dmData)
        //{
        //    byte[] dataPacket = dmData.GenerateDataPacket();

        //    if (commObj != null && dataPacket != null)
        //    {
        //        commObj.Send2(dataPacket);
        //    }
        //    else
        //    {
        //        this.toolStripStatus.Text = "Can is not open!";
        //        this.toolStripStatus.BackColor = Color.Yellow;
        //    }
        //}

        public void UpdateDrillingMonitorMessage(BWDrillingMonitorMessage dmMsg)
        {
            byte[] dataPacket = dmMsg.GenerateDataPacket();

            if (commObj != null && dataPacket != null)
            {
                commObj.Send2(dataPacket);
            }
            else
            {
                this.toolStripStatus.Text = "Can is not open!";
                this.toolStripStatus.BackColor = Color.Yellow;
            }
        }

        public void ChangeRTResCurveName()
        {
            labelRTResCurve1.Text = BWUftTelMemData.RTResCurveName1;
            labelRTResCurve1_CT.Text = BWUftTelMemData.RTResCurveName1 + "_CT";
            labelRTResCurve1_BC.Text = BWUftTelMemData.RTResCurveName1 + "_BC";
            labelRTResCurve2.Text = BWUftTelMemData.RTResCurveName2;
            labelRTResCurve2_CT.Text = BWUftTelMemData.RTResCurveName2 + "_CT";
            labelRTResCurve2_BC.Text = BWUftTelMemData.RTResCurveName2 + "_BC";
        }

        // realtime setup
        private void buttonSetupHookload_Click(object sender, EventArgs e)
        {
            hookloadDlg = new BWRealtimeSetupHookloadDlg();

            BWRealtimeSetupHookloadDlg dlg = hookloadDlg;
            dlg.Realtime = this;
            dlg.CurVolts = timeDepthObj.CurrentHookloadVolts;
            dlg.HookloadSettings = timeDepthObj.HookloadSettings;

            //dlg.LowVolts = timeDepthObj.HookloadSettings.HLLowVolts;
            //dlg.HighVolts = timeDepthObj.HookloadSettings.HLHighVolts;
            //dlg.LowValue = timeDepthObj.HookloadSettings.HLLowValue;
            //dlg.HighValue = timeDepthObj.HookloadSettings.HLHighValue;
            //dlg.Threshold = timeDepthObj.HookloadSettings.HLThreshold;

            dlg.Show();

            buttonSetupHookload.Enabled = false;
            hookloadDlg.FormClosed += new FormClosedEventHandler(hookloadDlg_FormClosed);
        }
        private void buttonSetupStandPipe_Click(object sender, EventArgs e)
        {
            standpipeDlg = new BWRealtimeSetupStandPipeDlg();

            BWRealtimeSetupStandPipeDlg dlg = standpipeDlg;
            dlg.Realtime = this;
            dlg.CurVolts = mudPressureObj.CurrentMudPressureVolts;
            dlg.StandpipeSettings = mudPressureObj.StandpipeSettings;

            //dlg.LowVolts = mudPressureObj.StandpipeSettings.SPLowVolts;
            //dlg.HighVolts = mudPressureObj.StandpipeSettings.SPHighVolts;
            //dlg.LowValue = mudPressureObj.StandpipeSettings.SPLowValue;
            //dlg.HighValue = mudPressureObj.StandpipeSettings.SPHighValue;

            dlg.Show();

            buttonSetupStandPipe.Enabled = false;
            standpipeDlg.FormClosed += new FormClosedEventHandler(standpipeDlg_FormClosed);
        }
        private void buttonSetupBlockHeight_Click(object sender, EventArgs e)
        {
            encoderDlg = new BWRealtimeSetupEncoderDlg();

            BWRealtimeSetupEncoderDlg dlg = encoderDlg;
            dlg.Realtime = this;
            dlg.CurCounts = timeDepthObj.CurrentDepthSettings.CurrentCountMe;
            dlg.EncoderSettings = timeDepthObj.EncoderSettings;

            //dlg.BlockHeightTable = timeDepthObj.EncoderSettings.BlockHeightTable;

            dlg.Show();
            buttonSetupBlockHeight.Enabled = false;
            encoderDlg.FormClosed += new FormClosedEventHandler(encoderDlg_FormClosed);
        }
        private void buttonSetupCurrentDepth_Click(object sender, EventArgs e)
        {
            depthDlg = new BWRealtimeSetupDepthDlg();

            BWRealtimeSetupDepthDlg dlg = depthDlg;
            dlg.Realtime = this;
            dlg.CurrentDepthSettings = timeDepthObj.CurrentDepthSettings;

            //dlg.CurrentMD = timeDepthObj.CurrentMD;
            //dlg.CurrentBitMD = timeDepthObj.CurrentBitMD;
            //dlg.CurrentCounts = timeDepthObj.CurrentCountMe;
            //dlg.CurrentBlockHeight = timeDepthObj.CurrentBlockPos;
            //dlg.BlockHeightTable = timeDepthObj.EncoderSettings.BlockHeightTable;

            dlg.Show();
            buttonSetupCurrentDepth.Enabled = false;
            depthDlg.FormClosed += new FormClosedEventHandler(currentDepthDlg_FormClosed);
        }

        private void buttonSetupInitialDepths_Click(object sender, EventArgs e)
        {
            BWRealtimeSetupInitialDlg dlg = new BWRealtimeSetupInitialDlg();
            dlg.InitialDepthSettings = timeDepthObj.InitialDepthSettings;

            //dlg.InitMD = timeDepthObj.InitMD;
            //dlg.InitBitMD = timeDepthObj.InitBitMD;
            //dlg.InitCounts = timeDepthObj.InitCount;
            //dlg.InitBlockHeight = timeDepthObj.InitBlockPos;
            //dlg.BlockHeightTable = timeDepthObj.EncoderSettings.BlockHeightTable;

            if (dlg.ShowDialog(this.LWDSurface.ParentForm) == DialogResult.OK)
            {
                timeDepthObj.InitialDepthSettings = dlg.InitialDepthSettings;

                //timeDepthObj.InitMD = dlg.InitMD;
                //timeDepthObj.InitBitMD = dlg.InitBitMD;
                //timeDepthObj.InitCount = dlg.InitCounts;
                //timeDepthObj.InitBlockPos = dlg.InitBlockHeight;
            }
        }

        private void buttonDrillingMonitor_Click(object sender, EventArgs e)
        {
            //drillingMonitorMessageDlg = new BWDrillingMonitorMessageDlg();
            //drillingMonitorMessageDlg.Realtime = this;
            //drillingMonitorMessageDlg.FormClosed += new FormClosedEventHandler(drillingMonitorMessageDlg_FormClosed);
            //drillingMonitorMessageDlg.Show();
            //buttonDrillingMonitor.Enabled = false;

            drillingMonitorMessageBitmapDlg = new BWDrillingMonitorMessageBitmapDlg();
            drillingMonitorMessageBitmapDlg.Realtime = this;
            drillingMonitorMessageBitmapDlg.RecentDrillerDisplayMessages = recentDrillerDisplayMsgs;
            drillingMonitorMessageBitmapDlg.PopulateRecentMessages();
            drillingMonitorMessageBitmapDlg.FormClosed += new FormClosedEventHandler(BWDrillingMonitorMessageBitmapDlg_FormClosed);
            drillingMonitorMessageBitmapDlg.Show();
            buttonDrillingMonitor.Enabled = false;
        }

        private void hookloadDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            buttonSetupHookload.Enabled = true;
        }
        private void standpipeDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            buttonSetupStandPipe.Enabled = true;
        }
        private void encoderDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            buttonSetupBlockHeight.Enabled = true;
        }
        private void currentDepthDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            buttonSetupCurrentDepth.Enabled = true;
        }

        //private void drillingMonitorMessageDlg_FormClosed(object sender, FormClosedEventArgs e)
        //{
        //    buttonDrillingMonitor.Enabled = true;
        //    //drillingMonitorMessageDlg = null;
        //}
        private void BWDrillingMonitorMessageBitmapDlg_FormClosed(object sender, FormClosedEventArgs e)
        {
            buttonDrillingMonitor.Enabled = true;
            recentDrillerDisplayMsgs = drillingMonitorMessageBitmapDlg.RecentDrillerDisplayMessages;
            drillingMonitorMessageBitmapDlg = null;
        }
        // load realtime settings from project
        private void loadRealtimeSettings()
        {
            if (Project == null || Project.RealtimeSettings == null) return;

            // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
            timeDepthObj.HookloadSettings = Project.RealtimeSettings.HookloadSettings;
            //timeDepthObj.HookloadSettings.HLLowVolts = Project.RealtimeSettings.hlLowVolts;
            //timeDepthObj.HookloadSettings.HLHighVolts = Project.RealtimeSettings.hlHighVolts;
            //timeDepthObj.HookloadSettings.HLLowValue = Project.RealtimeSettings.hlLowValue;
            //timeDepthObj.HookloadSettings.HLHighValue = Project.RealtimeSettings.hlHighValue;
            //timeDepthObj.HookloadSettings.HLThreshold = Project.RealtimeSettings.hlThreshold;

            // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
            timeDepthObj.EncoderSettings = Project.RealtimeSettings.EncoderSettings;
            //mudPressureObj.StandpipeSettings.SPLowVolts = Project.RealtimeSettings.spLowVolts;
            //mudPressureObj.StandpipeSettings.SPHighVolts = Project.RealtimeSettings.spHighVolts;
            //mudPressureObj.StandpipeSettings.SPLowValue = Project.RealtimeSettings.spLowValue;
            //mudPressureObj.StandpipeSettings.SPHighValue = Project.RealtimeSettings.spHighValue;

            // 3. Digital sensor calibration. determines the block height based on encoder counts
            mudPressureObj.StandpipeSettings = Project.RealtimeSettings.StandpipeSettings;
            //// columns: Height, Count
            //// Count values are increasing
            //if (Project.RealtimeSettings.blockHeightTable != null && Project.RealtimeSettings.blockHeightTable.Length > 0)
            //{
            //    timeDepthObj.EncoderSettings.BlockHeightTable = new double[Project.RealtimeSettings.blockHeightTable.Length];
            //    Array.Copy(Project.RealtimeSettings.blockHeightTable, timeDepthObj.EncoderSettings.BlockHeightTable, Project.RealtimeSettings.blockHeightTable.Length);
            //}
            //else
            //{
            //    timeDepthObj.EncoderSettings.Initial();
            //}

            // 4. initial setup
            timeDepthObj.InitialDepthSettings = Project.RealtimeSettings.InitialDepthSettings;
            //timeDepthObj.InitMD = Project.RealtimeSettings.initMD;
            //timeDepthObj.InitBitMD = Project.RealtimeSettings.initBitMD;
            //timeDepthObj.InitCount = Project.RealtimeSettings.initCount;
            //timeDepthObj.InitBlockPos = Project.RealtimeSettings.initBlockPos;
        }
        // save realtime settings to project
        private void saveRealtimeSettings()
        {
            if (Project == null) return;

            if (Project.RealtimeSettings == null)
            {
                Project.RealtimeSettings = new BWRealtimeSettings();
            }

            // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
            Project.RealtimeSettings.HookloadSettings = timeDepthObj.HookloadSettings;
            //Project.RealtimeSettings.hlLowVolts = timeDepthObj.HookloadSettings.HLLowVolts;
            //Project.RealtimeSettings.hlHighVolts = timeDepthObj.HookloadSettings.HLHighVolts;
            //Project.RealtimeSettings.hlLowValue = timeDepthObj.HookloadSettings.HLLowValue;      // klbf
            //Project.RealtimeSettings.hlHighValue = timeDepthObj.HookloadSettings.HLHighValue;  // klbf
            //Project.RealtimeSettings.hlThreshold = timeDepthObj.HookloadSettings.HLThreshold;   // klbf

            // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
            Project.RealtimeSettings.StandpipeSettings = mudPressureObj.StandpipeSettings;
            //Project.RealtimeSettings.spLowVolts = mudPressureObj.StandpipeSettings.SPLowVolts;
            //Project.RealtimeSettings.spHighVolts = mudPressureObj.StandpipeSettings.SPHighVolts;
            //Project.RealtimeSettings.spLowValue = mudPressureObj.StandpipeSettings.SPLowValue;      // psi
            //Project.RealtimeSettings.spHighValue = mudPressureObj.StandpipeSettings.SPHighValue;  // psi

            // 3. Digital sensor calibration. determines the block height based on encoder counts
            Project.RealtimeSettings.EncoderSettings = timeDepthObj.EncoderSettings;
            //// columns: Height, Count
            //// Count values are increasing
            //if (timeDepthObj.EncoderSettings.BlockHeightTable != null && timeDepthObj.EncoderSettings.BlockHeightTable.Length > 0)
            //{
            //    Project.RealtimeSettings.blockHeightTable = new double[timeDepthObj.EncoderSettings.BlockHeightTable.Length];
            //    Array.Copy(timeDepthObj.EncoderSettings.BlockHeightTable, Project.RealtimeSettings.blockHeightTable, timeDepthObj.EncoderSettings.BlockHeightTable.Length);
            //}
            //else
            //{
            //    Project.RealtimeSettings.blockHeightTable = new double[4];
            //    Project.RealtimeSettings.blockHeightTable[0] = 0;
            //    Project.RealtimeSettings.blockHeightTable[1] = -10000;
            //    Project.RealtimeSettings.blockHeightTable[2] = 100;
            //    Project.RealtimeSettings.blockHeightTable[3] = 10000;
            //}

            // 4. initial setup
            Project.RealtimeSettings.InitialDepthSettings = timeDepthObj.InitialDepthSettings;
            //Project.RealtimeSettings.initMD = timeDepthObj.InitMD;
            //Project.RealtimeSettings.initBitMD = timeDepthObj.InitBitMD;
            //Project.RealtimeSettings.initCount = timeDepthObj.InitCount;
            //Project.RealtimeSettings.initBlockPos = timeDepthObj.InitBlockPos;
        }

        private void checkBoxEnableSimulation_CheckedChanged(object sender, EventArgs e)
        {
            BWSimulation.Enabled = checkBoxEnableSimulation.Checked;
            if (checkBoxEnableSimulation.Checked == true)
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Title = "Open Simulation Data File";
                dlg.Filter = "Rsd files (*.rsd)|*.rsd|Text files (*.txt)|*.txt|All files (*.*)|*.*";
                dlg.FilterIndex = 0;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    BWSimulation.RawDataFileName = dlg.FileName;
                    if (commObj != null) BWSimulation.CanObj = commObj;
                    BWSimulation.Initial();
                }
            }
        }

        private void checkBoxEnforceDrilling_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEnforceDrilling.Checked == true)
            {
                IsDrilling = true;
                toolStripStatusDrilling.Text = "Drilling";
                toolStripStatusDrilling.BackColor = Color.Red;
            }
            else
            {
                //IsDrilling = false;
                //toolStripStatusLabelDrilling.Text = "Not Drilling";
                //toolStripStatusLabelDrilling.BackColor = Color.Gray;
            }
        }
    }

    //public struct BWHookloadSettings
    //{
    //    // 1. Analog sensor calibration. determines hookload based on hookload sensor volts
    //    public double HLLowVolts;
    //    public double HLHighVolts;
    //    public double HLLowValue;      // klbf
    //    public double HLHighValue;  // klbf
    //    public double HLThreshold;   // klbf

    //    public void Initial()
    //    {
    //        HLLowVolts = -10;
    //        HLHighVolts = 10;
    //        HLLowValue = 0;      // klbf
    //        HLHighValue = 1000;  // klbf
    //        HLThreshold = 100;   // klbf
    //    }
    //}
    //public struct BWStandpipeSettings
    //{
    //    // 2. Analog sensor calibration. determines stand pipe pressure based on stand pipe pressure sensor volts
    //    public double SPLowVolts;
    //    public double SPHighVolts;
    //    public double SPLowValue;      // psi
    //    public double SPHighValue;  // psi

    //    public void Initial()
    //    {
    //        SPLowVolts = -10;
    //        SPHighVolts = 10;
    //        SPLowValue = 0;      // psi
    //        SPHighValue = 1000;  // psi
    //    }
    //}
    //public struct BWEncoderSettings
    //{
    //    // 3. Digital sensor calibration. determines the block height based on encoder counts
    //    // columns: Height, Count
    //    // Count values are increasing
    //    public double[] BlockHeightTable;

    //    public void Initial()
    //    {
    //        BlockHeightTable = new double[2 * 2];
    //        BlockHeightTable[2 * 0] = 0;
    //        BlockHeightTable[2 * 0 + 1] = -10000;
    //        BlockHeightTable[2 * 1] = 100;
    //        BlockHeightTable[2 * 1 + 1] = 10000;
    //    }
    //}

    public class BWTimeDepth
    {
        public BWHookloadSettings HookloadSettings;
        public BWEncoderSettings EncoderSettings;
        public BWInitialDepthSettings InitialDepthSettings;
        public BWCurrentDepthSettings CurrentDepthSettings;

        public bool OnBottom
        {
            get
            {
                if (CurrentDepthSettings.CurrentBitMD >= CurrentDepthSettings.CurrentMD - 0.25) return true;
                else return false;
            }
        }

        //// 4. initial setup
        //public double InitMD;
        //public double InitBitMD;
        //public int InitCount;
        //public double InitBlockPos;

        // current
        public int LastCount;
        public int CurrentCount;
        public int LastCountMe;
        //public int CurrentCountMe;
        //public double CurrentMD;
        //public double CurrentBitMD;
        //public double CurrentBlockPos;
        public double CurrentHookload;
        public double CurrentHookloadVolts;

        // 2 columns: time, MD
        public BWDataset TimeDepthDataset;

        public double LastTimeDepthTime;

        // constructor
        public BWTimeDepth()
        {
            LastTimeDepthTime = -1;
            TimeDepthDataset = null;
        }

        public void InitialSetup()
        {
            LastCountMe = InitialDepthSettings.InitCount;
            CurrentDepthSettings.CurrentCountMe = InitialDepthSettings.InitCount;
            CurrentDepthSettings.CurrentMD = InitialDepthSettings.InitMD;
            CurrentDepthSettings.CurrentBitMD = InitialDepthSettings.InitBitMD;
            CurrentDepthSettings.CurrentBlockPos = InitialDepthSettings.InitBlockPos;
            CurrentHookload = 0;
            CurrentHookloadVolts = 0;

            LastTimeDepthTime = 0;
            TimeDepthDataset.ClearData();
        }

        //public void SetHookloadSettings(double lowVolts, double highVolts, double lowValue, double highValue, double threshold)
        //{
        //    HookloadSettings.HLLowVolts = lowVolts;
        //    HookloadSettings.HLHighVolts = highVolts;
        //    HookloadSettings.HLLowValue = lowValue;
        //    HookloadSettings.HLHighValue = highValue;
        //    HookloadSettings.HLThreshold = threshold;
        //}
        //public void SetEncoderSettings(double[] blockHeightT)
        //{
        //    EncoderSettings.BlockHeightTable = blockHeightT;
        //}
        //public void SetCurrentDepthSettings(double MD, double bitMD, int count, double blockHeight)
        //{
        //    CurrentMD = MD;
        //    CurrentBitMD = bitMD;
        //    LastCountMe = count;
        //    CurrentCountMe = count;
        //    CurrentBlockPos = blockHeight;

        //    //textBoxMD.Text = formatDataDisplay(CurrentMD);
        //    //textBoxBitMD.Text = formatDataDisplay(CurrentBitMD);
        //    //textBoxBlockPos.Text = formatDataDisplay(CurrentBlockPos);
        //}

        public double VoltsToHookload(double volts)
        {
            if (HookloadSettings.HLLowVolts == HookloadSettings.HLHighVolts) return 0;

            double hookload = 0;
            hookload = HookloadSettings.HLLowValue + (HookloadSettings.HLHighValue - HookloadSettings.HLLowValue)
                * (volts - HookloadSettings.HLLowVolts) / (HookloadSettings.HLHighVolts - HookloadSettings.HLLowVolts);

            return hookload;
        }
        public double CountToBlockHeight(int count)
        {
            if (EncoderSettings.BlockHeightTable == null || EncoderSettings.BlockHeightTable.Length < 4) return 0;

            double value = 0;
            int lastIndex = -1;
            BWDatasetUtility.BinarySearch(EncoderSettings.BlockHeightTable, 2, EncoderSettings.BlockHeightTable.Length / 2, 1, 0, count, false, out value, ref lastIndex);

            return value;
        }

    }

    public class BWMudPressure
    {
        public BWStandpipeSettings StandpipeSettings;

        public double CurrentMudPressure;
        public double CurrentMudPressureVolts;

        // 2 columns: time, value
        public BWDataset RawDataset;

        public double LastRawDataTime;

        // constructor
        public BWMudPressure()
        {
            LastRawDataTime = -1;
            RawDataset = null;
        }

        public void InitialSetup()
        {
            CurrentMudPressure = 0;
            CurrentMudPressureVolts = 0;

            LastRawDataTime = 0;
            RawDataset.ClearData();
        }

        //public void SetStandpipeSettings(double lowVolts, double highVolts, double lowValue, double highValue)
        //{
        //    StandpipeSettings.SPLowVolts = lowVolts;
        //    StandpipeSettings.SPHighVolts = highVolts;
        //    StandpipeSettings.SPLowValue = lowValue;
        //    StandpipeSettings.SPHighValue = highValue;
        //}

        public double VoltsToStandpipePressure(double volts)
        {
            if (StandpipeSettings.SPLowVolts == StandpipeSettings.SPHighVolts) return 0;

            double spp = 0;
            spp = StandpipeSettings.SPLowValue + (StandpipeSettings.SPHighValue - StandpipeSettings.SPLowValue)
                * (volts - StandpipeSettings.SPLowVolts) / (StandpipeSettings.SPHighVolts - StandpipeSettings.SPLowVolts);

            return spp;
        }
    }
}
