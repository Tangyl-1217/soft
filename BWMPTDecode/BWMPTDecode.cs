using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;     // for message box

using BWNSUtility;
using BWNSDecodeSettings;

namespace BWNSMPTDecode
{
    public enum BWEnumDecodingState
    {
        Start,
        Pause,
        Stop,
        End,
    }
    public enum BWEnumDecodeDataType
    {
        DataRate,
        TimeSync,
        Fid,
        Data,
    }
    public enum Parity
    {
        None = 0,
        Odd = 1,
        Even = 2,
    }

    //public struct BWDecodeResult
    //{
    //    public DateTime Time;
    //    public double StartTime;
    //    public double EndTime;


    //    public String Name;
    //    public double Value;
    //    public String Unit;
    //    public String Parity;
    //    public bool Quality;
    //    public ushort M;
    //    public ushort N;
    //    public ushort[] PulseLocations;
    //    public uint RawValue;
    //    public String BitStream;
    //    public float[] PulseOffsets;

    //    public double Deviation
    //    {
    //        get
    //        {
    //            if (PulseOffsets == null || PulseOffsets.Length != M) return -1;

    //            double dev = 0;
    //            for (int j = 0; j < M; j++) dev += Math.Abs(PulseOffsets[j]);

    //            return dev;
    //        }
    //    }
    //}

    /// <summary>
    /// class BWMPTDecode
    /// </summary>
    public class BWMPTDecode
    {
        // input
        private int numberOfRawData;
        private double[] rawData;

        private int numberOfData;
        private double[] dataEncoded;

        // output
        private int numberOfDataRateSignals;
        private int[] dataRateSignals;
        private int numberOfTimeSyncSignals;
        private int[] timeSyncSignals;

        private List<BWDecodeResult> decodeResultList;

        // state
        private bool dataRateSignalsDetected;
        private bool timeSyncSignalsDetected;

        private double currentPosition;              // decoding position, between minTime and maxTime
        private double currentWindowSize;
        private BWEnumDecodeDataType currentDataType;
        private BWEnumFid currentFid;
        private BWUftData currentUftData;
        private int currentUftDataIndex;

        private static double maxTime;                      // unit s, maximum time of data 
        private static double minTime;                      // unit s, minimum time of data 
        private BWEnumDecodingState decodingState;

        /* pump on                                                                2slots   3slots
         *                                 ____    ____                        ___      ___
         * |______________________________|    |__|    |______________________|   |____|   |______|...
         *           initTimeDelay          2s  1s  2s           10s           1.5slots  1.5slots
         */

        private BWDecodeSettings decodeSettings;
        //private BWToolSettings toolSettings;
        //private BWSurfaceSettings surfaceSettings;

        //private bool isRotating;
        //private bool isHighInclination;             // true if inc > 3 degree

        public static DateTime SignalStartTime;
        public double DataStartTime;        // time where time sync signals end and the first Fid starts
        // public properties
        public double[] RawData
        {
            get { return rawData; }
            set { rawData = value; }
        }
        public double[] DataEncoded
        {
            get { return dataEncoded; }
            set { dataEncoded = value; }
        }
        public int[] DataRateSignals
        {
            get { return dataRateSignals; }
        }
        public float DataRateSignalWindowSize
        {
            get { return decodeSettings.DataRateSignalWindowSize; }
            set { decodeSettings.DataRateSignalWindowSize = value; }
        }
        public int[] TimeSyncSignals
        {
            get { return timeSyncSignals; }
        }
        public List<BWDecodeResult> DecodeResultList
        {
            get { return decodeResultList; }
        }

        public double CurrentPosition
        {
            get { return currentPosition; }
            set { currentPosition = value; }
        }
        public BWEnumDecodeDataType CurrentDataType 
        { 
            get { return currentDataType; }
            set { currentDataType = value; }
        }
        public BWUftData CurrentUftData { get { return currentUftData; } }
        public BWEnumFid CurrentFid
        {
            get { return currentFid; }
            set { currentFid = value; }
        }

        public BWEnumDecodingState DecodingState
        {
            get { return decodingState; }
            set { decodingState = value; }
        }
        public double TimeSlot { get { return decodeSettings.TimeSlot; } }
        public BWDecodeSettings DecodeSettings
        {
            get { return decodeSettings; }
            set { decodeSettings = value; }
        }

        //private static bool logging = true;

        public BWMPTDecode(double[] data, BWDecodeSettings dcSettings)
        {
            dataEncoded = data;
            decodeSettings = dcSettings;

            InitialDecode();
        }

        public void InitialDecode()
        {
            if (decodeSettings == null) return;

            dataRateSignalsDetected = false;
            timeSyncSignalsDetected = false;

            currentDataType = BWEnumDecodeDataType.DataRate;
            currentFid = BWEnumFid.Unknown;
            currentUftData = new BWUftData();
            currentUftDataIndex = -1;
            currentPosition = decodeSettings.InitTimeDelay;
            currentWindowSize = getCurrentWindowSize();

            DataStartTime = -1;

            DecodingState = BWEnumDecodingState.Start;

            if (decodeResultList != null) decodeResultList.Clear();
            else decodeResultList = new List<BWDecodeResult>();
        }

        // move the current position to next position
        public double NextPosition()
        {
            //int decodingSpeed = 1000;    // ms
            //System.Threading.Thread.Sleep(decodingSpeed);

            //if (currentDataType == BWEnumDecodeDataType.DataRate && dataRateSignalsDetected == false ||
            //    currentDataType == BWEnumDecodeDataType.TimeSync && timeSyncSignalsDetected == false) return currentPosition;

            currentWindowSize = getCurrentWindowSize();
            if (currentPosition + currentWindowSize > maxTime)
            {
                decodingState = BWEnumDecodingState.End;
                //currentPosition = maxTime;
                return currentPosition;
            }

            currentPosition += currentWindowSize;

            if (currentDataType == BWEnumDecodeDataType.DataRate)
            {
                if (dataRateSignalsDetected == true) currentDataType = BWEnumDecodeDataType.TimeSync;
            }
            else if (currentDataType == BWEnumDecodeDataType.TimeSync)
            {
                if (timeSyncSignalsDetected == true) currentDataType = BWEnumDecodeDataType.Fid;
            }
            else if (currentDataType == BWEnumDecodeDataType.Fid)
            {
                currentDataType = BWEnumDecodeDataType.Data;
                currentUftDataIndex = 0;
            }
            else
            {   // check if this is the last data in this fid
                int totalNumberOfData = getTotalNumberOfDataByFid(currentFid);
                if (currentUftDataIndex < totalNumberOfData - 1)
                {
                    currentDataType = BWEnumDecodeDataType.Data;
                    currentUftDataIndex++;
                }
                else
                {
                    currentDataType = BWEnumDecodeDataType.Fid;
                    currentUftDataIndex = -1;
                }
            }

            return currentPosition;
        }

        public bool Decode()
        {
            if (dataEncoded == null || dataEncoded.Length == 0) return false;
            numberOfData = dataEncoded.Length / 2;
            minTime = dataEncoded[2 * 0];
            maxTime = dataEncoded[2 * (numberOfData - 1)];

            currentWindowSize = getCurrentWindowSize();
            if (currentPosition >= maxTime)
            {
                decodingState = BWEnumDecodingState.End;
                return true;
            }
            else if (currentPosition + currentWindowSize > maxTime)
            {
                decodingState = BWEnumDecodingState.End;
                //return false;
                return true;
            }

            BWDecodeResult decodeResult = new BWDecodeResult();
            if (currentDataType == BWEnumDecodeDataType.DataRate)
            {
                if (DetectDataRateSignals(dataEncoded) == false) return false;
            }
            else if (currentDataType == BWEnumDecodeDataType.TimeSync)
            {
                if (DetectTimeSyncSiganals(dataEncoded) == false) return false;
            }
            else if (currentDataType == BWEnumDecodeDataType.Fid)
            {
                //String debugMsg = String.Format("Before DetectFid(), currentPosition = {0}", currentPosition);
                //debugMsg = "BWMPTDecode::Decode(): " + debugMsg;
                //if (logging == true) BWUtility.DebugLog(debugMsg);

                bool success = DetectFid(dataEncoded, ref currentPosition, TimeSlot, decodeSettings.MinPulseHeight, ref decodeResult);
                if (decodeResultList == null) decodeResultList = new List<BWDecodeResult>();
                decodeResultList.Add(decodeResult);

                //debugMsg = String.Format("After DetectFid(), currentPosition = {0}, success = {1}, Fid = {2}, currentDataType = {3}, maxTime = {3}", 
                //    currentPosition, success, (int)decodeResult.Value, currentDataType, maxTime);
                //debugMsg = "BWMPTDecode::Decode(): " + debugMsg;
                //if (logging == true) BWUtility.DebugLog(debugMsg);

                if (success == false) return false;
                //currentPosition += TimeSlot * (int)CombinatorialEncoding.FidN;
                //currentDataType = BWEnumDecodeDataType.Data;
                currentFid = (BWEnumFid)(int)(decodeResult.Value);
                NextPosition();

                //debugMsg = String.Format("After NextPosition(), currentPosition = {0}, currentFid = {1}, currentDataType = {2}",
                //    currentPosition, (int)currentFid, currentDataType);
                //debugMsg = "BWMPTDecode::Decode(): " + debugMsg;
                //if (logging == true) BWUtility.DebugLog(debugMsg);
            }
            else
            {
                //String debugMsg = String.Format("Before DetectDataByFid(), currentPosition = {0}, currentFid = {1}, currentDataType = {2}, currentUftDataIndex = {3}",
                //    currentPosition, (int)currentFid, currentDataType, currentUftDataIndex);
                //debugMsg = "BWMPTDecode::Decode(): " + debugMsg;
                //if (logging == true) BWUtility.DebugLog(debugMsg);

                //int startIndex = getDataIndexByCurrentPosition(currentPosition, currentFid, decodeResultList);
                if (DetectDataByFid(dataEncoded, currentFid, currentUftDataIndex) == false) return false;
            }

            return true;
        }

        /// <summary>
        /// detects data rate siganals
        /// </summary>
        public bool DetectDataRateSignals(double[] data)
        {
            currentWindowSize = getCurrentWindowSize();
            //for (float curPos = (float)currentPosition; curPos < maxTime; curPos += decodeSettings.TimeSlot * 4)
            for (float curPos = (float)currentPosition; curPos < decodeSettings.InitTimeDelay * 10; curPos += decodeSettings.TimeSlot * 2)
            {
                List<int> indexList = new List<int>();

                // step 1. find all extreme max
                // step 2. check minPulseHeight
                FindMudPulserSignals(data, curPos, curPos + currentWindowSize, indexList, decodeSettings.MinPulseHeight); 
                if (indexList == null || indexList.Count == 0) continue;

                // found mud pulse signal(s), set curPos to first signal - dataRateSignalWidth, try to find all data rate signals
                curPos = Math.Max(curPos, (float)(data[2 * indexList[0]] - decodeSettings.DataRateSignalWidth));
                indexList.Clear();
                FindMudPulserSignals(data, curPos, curPos + currentWindowSize, indexList, decodeSettings.MinPulseHeight); 

                // if only 1 signal, number of data rate signals = 1
                if (indexList.Count == 1)
                {
                    //dataRateSignalsDetected = true;
                    //numberOfDataRateSignals = 1;
                    //dataRateSignals = new int[numberOfDataRateSignals];
                    //dataRateSignals[0] = indexList[0];

                    //currentPosition = curPos + currentWindowSize;
                    //currentDataType = BWEnumDecodeDataType.TimeSync;
                    //return true;
                    continue;
                }

                // step 3. check to see if the time period is dataRateSignalWidth + timeBetweenDataRateSignals
                double timePeriod = decodeSettings.TimeBetweenDataRateSignals + decodeSettings.DataRateSignalWidth;
                double torelence = SignalDeviationTolerance;
                List<int> signalIndexList = new List<int>();
                for (int i = 0; i < indexList.Count - 1; i++)
                {   // first signal from 0 to Count - 1
                    double t1 = data[2 * indexList[i]];
                    for (int j = i + 1; j < indexList.Count; j++)
                    {   // second signal from i+1 to Count
                        double t2 = data[2 * indexList[j]];
                        if (Math.Abs(Math.Abs(t2 - t1) - timePeriod) < 1.5*torelence)
                        {   // i and j is a pair of signals, remove all signals between i and j
                            signalIndexList.Add(indexList[i]);
                            signalIndexList.Add(indexList[j]);
                            i = j;
                            break;  // exit from j loop and look for next signal starting from j
                        }
                    }
                }

                if (signalIndexList.Count > 1)
                {
                    numberOfDataRateSignals = signalIndexList.Count;
                    dataRateSignals = signalIndexList.ToArray();
                    dataRateSignalsDetected = true;
                    double center = 0.5 * (data[2 * dataRateSignals[0]] + data[2 * dataRateSignals[numberOfDataRateSignals - 1]]);
                    currentPosition = center + currentWindowSize / 2;
                    currentDataType = BWEnumDecodeDataType.TimeSync;

                    String msg = String.Format("Data rate signals found, signal[0] = {0}, signal[1] = {1}", data[2 * indexList[0]], data[2 * indexList[1]]);
                    System.Diagnostics.Debug.WriteLine(msg);
                    return true;
                }
            }

            return false;
        }
        /// <summary>
        /// detects time sync signals
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool DetectTimeSyncSiganals(double[] data)
        {
            currentWindowSize = getCurrentWindowSize();
            //float timeSyncWindowSize = (decodeSettings.TimeSyncSignalWidth * 2 + decodeSettings.TimeBetweenTimeSyncSignals) * 2;
            for (float curPos = (float)currentPosition; curPos < maxTime; curPos += decodeSettings.TimeSlot)
            {
                List<int> indexList = new List<int>();

                // step 1. find all extreme max
                // step 2. check minPulseHeight
                FindMudPulserSignals(data, curPos, curPos + currentWindowSize, indexList, decodeSettings.MinPulseHeight);
                if (indexList == null || indexList.Count == 0) continue;

                // must be 2 time sync signals
                if (indexList.Count <= 1) continue;

                // step 3. check to see if the time period is timeSyncSignalWidth + timeBetweenTimeSyncSignals
                double timePeriod = decodeSettings.TimeBetweenTimeSyncSignals + decodeSettings.TimePulseWidth;
                double torelence = SignalDeviationTolerance * TimeSlot * 2;
                List<int> signalIndexList = new List<int>();
                for (int i = 0; i < indexList.Count - 1; i++)
                {   // first signal from 0 to Count - 1
                    double t1 = data[2 * indexList[i]];
                    for (int j = i + 1; j < indexList.Count; j++)
                    {   // second signal from i+1 to Count
                        double t2 = data[2 * indexList[j]];
                        if (Math.Abs(Math.Abs(t2 - t1) - timePeriod) < torelence*2)
                        {   // i and j is a pair of signals, remove all signals between i and j
                            signalIndexList.Add(indexList[i]);
                            signalIndexList.Add(indexList[j]);
                            i = j;
                            break;  // exit from j loop and look for next signal starting from j
                        }
                    }
                }

                if (signalIndexList.Count == 2)
                {   // must be 2 time sync signals
                    timeSyncSignals = signalIndexList.ToArray();
                    timeSyncSignalsDetected = true;

                    // adjust currentPosition
                    double t1 = data[timeSyncSignals[0]*2];
                    double t2 = data[timeSyncSignals[1]*2];
                    double center = 0.5 * (t1 + t2);    // this should be the end of second slots

                    currentPosition = center + decodeSettings.TimeSlot * 6; // since there are 8 slots
                    DataStartTime = currentPosition;
                    currentDataType = BWEnumDecodeDataType.Fid;
                    return true;
                }
            }

            return false;
        }

        public static bool DetectFid(double[] data, ref double startPos, double timeSlot, double minPulseHeight, ref BWDecodeResult decodeResult)
        {
            int M = (int)CombinatorialEncoding.FidM;
            int N = (int)CombinatorialEncoding.FidN;

            double fidWindowSize = timeSlot * N;
            double shift = timeSlot * 3 / 8;
            double start = startPos - shift;
            double end = startPos + shift;
            double step = timeSlot / 10;

            double bestStartPos = startPos;
            double bestDeviation = 1.0e6;
            List<int> bestIndexList = new List<int>();

            // moving starting position in the interval [currentPosition - slotTime, currentPosition + slotTime], and
            // looking for signals, to find the best match
            bool[] fidSignals = null;
            BWEnumFid fid = BWEnumFid.Unknown;
            
            decodeResult = madeupDecodeResult(data, BWEnumFid.Unknown, null, 16, startPos, startPos + fidWindowSize, timeSlot);
            for (double curPos = start; curPos < end; curPos += step)
            {
                List<int> indexList = new List<int>();

                // step 1. find all extreme max
                // step 2. check minPulseHeight
                FindMudPulserSignals(data, curPos, curPos + fidWindowSize, indexList, minPulseHeight);
                if (indexList == null || indexList.Count == 0) continue;

                // must be >= M pulse signals, when > M, use VerifyAndAdjustFidSignals() method to filter
                if (indexList.Count < M) continue;

                // step 3. check and filter based on combinatorial signal rules
                if (VerifyAndAdjustFidSignals(data, curPos, curPos + fidWindowSize, indexList, timeSlot) == true)
                {
                    if (indexList.Count > M)
                    {
                        RemoveExtraPointsBasedOnPulseHeight(data, curPos, curPos + fidWindowSize, indexList, M);
                    }

                    if (indexList.Count == M)
                    {   // decode the fid, special handle for the first signal
                        fidSignals = convertToSignalArray(data, curPos, curPos + fidWindowSize, indexList, timeSlot);
                        if (fidSignals[0] == false && fidSignals[1] == false) continue;
                        fidSignals[0] = true;
                        fidSignals[1] = false;
                        fid = CombinatorialEncoding.DecodeFid(fidSignals);
                        decodeResult = madeupDecodeResult(data, fid, indexList, (uint)fid,
                            curPos, curPos + fidWindowSize, timeSlot);

                        if (fid == BWEnumFid.Unknown) continue;

                        if (decodeResult.Deviation < bestDeviation)
                        {
                            bestDeviation = decodeResult.Deviation;
                            bestStartPos = curPos;
                            bestIndexList.Clear();
                            bestIndexList.AddRange(indexList);
                        }
                    }
                }                
            }

            fidSignals = convertToSignalArray(data, bestStartPos, bestStartPos + fidWindowSize, bestIndexList, timeSlot);
            if (fidSignals == null || fidSignals.Length != N)
            {
                //String debugMsg = (fidSignals == null) ? "fidSignals is null!" : String.Format("fidSignals.Length = {0} != {1}", fidSignals.Length, N);
                //debugMsg = "BWMPTDecode::DetectFid(): " + debugMsg;
                //if (logging == true) BWUtility.DebugLog(debugMsg);
                //logging = false;

                return false;
            }

            fidSignals[0] = true;
            fidSignals[1] = false;
            fid = CombinatorialEncoding.DecodeFid(fidSignals);
            decodeResult = madeupDecodeResult(data, fid, bestIndexList, (uint)fid,
                bestStartPos, bestStartPos + fidWindowSize, timeSlot);

            if (fid == BWEnumFid.Unknown || decodeResult.Quality == false)
            {   
                //String debugMsg = (fid == BWEnumFid.Unknown) ? "fid is unknown!" : "decodeResult.Quality is false!";
                //debugMsg = "BWMPTDecode::DetectFid(): " + debugMsg;
                //BWUtility.DebugLog(debugMsg);

                return false;
            }

            // adjust currentPosition
            startPos = bestStartPos;

            return true;
        }
        public bool DetectDataByFid(double[] data, BWEnumFid fid, int startIndex)
        {
            if (decodeSettings == null) return false;
            BWTelFid telFid = findTelFidInList(decodeSettings.FidList, fid);
            if (telFid.IsValid() == false) return false;
            if (startIndex < 0 || startIndex >= telFid.DataNodeList.Count) return true;

            // loop for each uftData through the list
            List<BWTelDataNode> dataNodeList = telFid.DataNodeList;
            for (int i = startIndex; i < dataNodeList.Count; i++)
            {
                BWTelDataNode dataNode = dataNodeList[i];
                String name = dataNode.UftDataName;
                //BWUftData uftData = BWUftTelMemData.FindUftDataInList(name, decodeSettings.UftMptMemData.UftDataList);
                // fix bug: when change SYSERRX format (4 slots vs 6 slots), UftMptMemData.UftDataList does not change immediately
                BWUftData uftData = BWUftTelMemData.FindUftDataInList(name, BWUftTelMemData.DefaultUftDataList);
                if (uftData.Name == null)
                {
                    return false;
                }

                //String debugMsg = String.Format("Decoding data of index {0} and name {1}", i, uftData.Name);
                //debugMsg = "BWMPTDecode::DetectDataByFid(): " + debugMsg;
                //BWUtility.DebugLog(debugMsg);

                currentDataType = BWEnumDecodeDataType.Data;
                currentUftData = uftData;

                currentWindowSize = getCurrentWindowSize();
                if (currentPosition >= maxTime)
                {
                    decodingState = BWEnumDecodingState.End;
                    return true;
                }
                else if (currentPosition + currentWindowSize > maxTime)
                {
                    decodingState = BWEnumDecodingState.End;
                    return false;
                }

                BWDecodeResult decodeResult = new BWDecodeResult();
                int timeShiftOption = decodeSettings.SurfaceSettings.TimeShiftOption;
                bool success = DetectData(data, uftData, (Parity)dataNode.Parity, currentPosition, TimeSlot, decodeSettings.MinPulseHeight, ref decodeResult, timeShiftOption);
                decodeResultList.Add(decodeResult);

                if (success == false) return false;
                //currentPosition += decodeResult.EndTime - decodeResult.StartTime;
                NextPosition();
            }

            currentDataType = BWEnumDecodeDataType.Fid;

            return true;
        }
        // Not good
        public static bool DetectData_New(double[] data, BWUftData uftData, Parity parity, double startPos, double timeSlot, double minPulseHeight, ref BWDecodeResult decodeResult)
        {
            ushort numOfBits = BWUftTelMemData.GetNumOfBits(uftData.Format);
            uint n = CombinatorialEncoding.NumOfSlots(numOfBits);
            uint m = CombinatorialEncoding.NumOfPulses(numOfBits);
            double windowSize = timeSlot * n;

            List<int> indexList = new List<int>();

            // moving starting position in the interval [currentPosition - slotTime, currentPosition + slotTime], and
            // looking for signals, to find the best match
            double shift = timeSlot * 3 / 8.0;
            double start = startPos - shift;
            double end = startPos + shift;
            double step = timeSlot / 10;

            double bestStartPos = startPos;
            double bestDeviation = 1.0e6;
            List<int> bestIndexList = new List<int>();
            BWDecodeResult bestDecodeResult = new BWDecodeResult();

            bool[] dataSignals = null;
            uint rawValue = 0;

            for (double curPos = start; curPos < end; curPos += step)
            {
                FindMudPulserSignals(data, curPos, curPos + windowSize, indexList, minPulseHeight);
                if (indexList.Count < m) continue;
                else if (indexList.Count > m)
                {   // remove extra points based on pulse height
                    if (VerifyAndAdjustDataSignals(data, curPos, curPos + windowSize, indexList, timeSlot, m, n) == false) continue;
                    if (indexList.Count > m) RemoveExtraPointsBasedOnPulseHeight(data, curPos, curPos + windowSize, indexList, (int)m);
                }
                else
                {
                    if (VerifyAndAdjustDataSignals(data, curPos, curPos + windowSize, indexList, timeSlot, m, n) == false) continue;
                }

                System.Diagnostics.Debug.Assert(indexList != null && indexList.Count == m);

                // check parity and pulse offsets
                dataSignals = convertToSignalArray(data, curPos, curPos + windowSize, indexList, timeSlot);
                rawValue = CombinatorialEncoding.Decode(dataSignals, parity);
                decodeResult = madeupDecodeResult(data, uftData, parity, indexList, rawValue, curPos, curPos + windowSize, timeSlot);

                //if (DetectDataOnFixedTimeWindow(data, uftData, parity, curPos, timeSlot, minPulseHeight, ref decodeResult) == false) continue;

                if (decodeResult.Quality == true)
                {
                    //if (decodeResult.Deviation < bestDeviation)
                    if (Math.Abs(curPos - startPos) < bestDeviation)
                    {
                        //bestDeviation = decodeResult.Deviation;
                        bestDeviation = Math.Abs(curPos - startPos);
                        bestStartPos = curPos;
                        //bestIndexList.Clear();
                        //bestIndexList.AddRange(indexList);
                        bestDecodeResult = decodeResult;
                    }
                }
            }

            //dataSignals = convertToSignalArray(data, bestStartPos, bestStartPos + windowSize, bestIndexList, timeSlot);
            //rawValue = CombinatorialEncoding.Decode(dataSignals, parity);
            //decodeResult = madeupDecodeResult(data, uftData, parity, bestIndexList, rawValue, bestStartPos, bestStartPos + windowSize, timeSlot);
            if (bestDecodeResult.Quality == true) decodeResult = bestDecodeResult;

            if (decodeResult.Quality == false) return false;

            //if (decodeResultList == null) decodeResultList = new List<BWDecodeResult>();
            //decodeResultList.Add(decodeResult);

            //currentPosition = bestStartPos + windowSize;
            //currentPosition += windowSize;

            return true;
        }
        public static bool DetectData(double[] data, BWUftData uftData, Parity parity, double startPos, double timeSlot, double minPulseHeight, ref BWDecodeResult decodeResult, int timeShiftOption)
        {
            ushort numOfBits = BWUftTelMemData.GetNumOfBits(uftData.Format);
            uint n = CombinatorialEncoding.NumOfSlots(numOfBits);
            uint m = CombinatorialEncoding.NumOfPulses(numOfBits);
            double windowSize = timeSlot * n;

            List<int> indexList = new List<int>();

            // moving starting position in the interval [currentPosition - slotTime, currentPosition + slotTime], and
            // looking for signals, to find the best match
            double shift = timeSlot * timeShiftOption / 8;      // 0, 1/8, 1/4, 3/8, 1/2
            double start = startPos - shift;
            double end = startPos + shift;
            double step = timeSlot / 10;

            double bestStartPos = startPos;
            double bestDeviation = 1.0e6;
            List<int> bestIndexList = new List<int>();
            double bestStartPos2 = startPos;
            double bestDeviation2 = 1.0e6;
            List<int> bestIndexList2 = new List<int>();

            bool[] dataSignals = null;
            uint rawValue = 0;

            for (double curPos = start; curPos <= end; curPos += step)
            {
                FindMudPulserSignals(data, curPos, curPos + windowSize, indexList, minPulseHeight);
                if (indexList.Count < m) continue;
                else if (indexList.Count > m)
                {   // remove extra points based on pulse height
                    if (VerifyAndAdjustDataSignals(data, curPos, curPos + windowSize, indexList, timeSlot, m, n) == false) continue;
                    if (indexList.Count > m) RemoveExtraPointsBasedOnPulseHeight(data, curPos, curPos + windowSize, indexList, (int)m);
                }
                else
                {
                    if (VerifyAndAdjustDataSignals(data, curPos, curPos + windowSize, indexList, timeSlot, m, n) == false) continue;
                }

                System.Diagnostics.Debug.Assert(indexList != null && indexList.Count == m);

                // check parity and pulse offsets
                dataSignals = convertToSignalArray(data, curPos, curPos + windowSize, indexList, timeSlot);

                rawValue = CombinatorialEncoding.Decode(dataSignals, parity);
                decodeResult = madeupDecodeResult(data, uftData, parity, indexList, rawValue, curPos, curPos + windowSize, timeSlot);
                //if (decodeResult.Deviation < bestDeviation)
                if (Math.Abs(curPos - startPos) < bestDeviation)
                {
                    //bestDeviation = decodeResult.Deviation;
                    bestDeviation = Math.Abs(curPos - startPos);
                    bestStartPos = curPos;
                    bestIndexList.Clear();
                    bestIndexList.AddRange(indexList);
                }

                if (parity != Parity.None)
                {   // check parity
                    if ((parity == Parity.Even && CombinatorialEncoding.IsEvenParity(dataSignals) == false) ||
                        (parity == Parity.Odd && CombinatorialEncoding.IsEvenParity(dataSignals) == true))
                    {
                        continue;
                    }
                }
                //if (decodeResult.Deviation < bestDeviation2)
                if (Math.Abs(curPos - startPos) < bestDeviation2)
                {
                    //bestDeviation2 = decodeResult.Deviation;
                    bestDeviation2 = Math.Abs(curPos - startPos);
                    bestStartPos2 = curPos;
                    bestIndexList2.Clear();
                    bestIndexList2.AddRange(indexList);
                }
            }

            if (bestIndexList2 != null && bestIndexList2.Count == m)
            {
                bestStartPos = bestStartPos2;
                bestIndexList = bestIndexList2;
            }

            dataSignals = convertToSignalArray(data, bestStartPos, bestStartPos + windowSize, bestIndexList, timeSlot);
            rawValue = CombinatorialEncoding.Decode(dataSignals, parity);
            decodeResult = madeupDecodeResult(data, uftData, parity, bestIndexList, rawValue, bestStartPos, bestStartPos + windowSize, timeSlot);

            if (dataSignals == null || dataSignals.Length != n || decodeResult.Quality == false)
            {
                return false;
            }

            return true;
        }
        public static bool DetectDataOnFixedTimeWindow(double[] data, BWUftData uftData, Parity parity, double startPos, double timeSlot, double minPulseHeight, ref BWDecodeResult decodeResult)
        {
            ushort numOfBits = BWUftTelMemData.GetNumOfBits(uftData.Format);
            uint n = CombinatorialEncoding.NumOfSlots(numOfBits);
            uint m = CombinatorialEncoding.NumOfPulses(numOfBits);
            double windowSize = timeSlot * n;

            List<int> indexList = new List<int>();

            bool[] dataSignals = null;
            uint rawValue = 0;
            bool success = true;

            FindMudPulserSignals(data, startPos, startPos + windowSize, indexList, minPulseHeight);
            if (indexList.Count < m) success = false;   // 1. # of available mud pulse signals < m, probably need lower the min pulse height setting
            else if (indexList.Count > m)
            {   // remove extra points based on pulse height
                if (VerifyAndAdjustDataSignals(data, startPos, startPos + windowSize, indexList, timeSlot, m, n) == false) success = false; // 2. violates the 2 basic mud pulse signal rules
                if (indexList.Count > m) RemoveExtraPointsBasedOnPulseHeight(data, startPos, startPos + windowSize, indexList, (int)m);
            }
            else
            {
                if (VerifyAndAdjustDataSignals(data, startPos, startPos + windowSize, indexList, timeSlot, m, n) == false) success = false; // 2. violates the 2 basic mud pulse signal rules
            }

            //System.Diagnostics.Debug.Assert(indexList != null && indexList.Count == m);

            // check parity and pulse offsets
            dataSignals = convertToSignalArray(data, startPos, startPos + windowSize, indexList, timeSlot);
            rawValue = CombinatorialEncoding.Decode(dataSignals, parity);
            decodeResult = madeupDecodeResult(data, uftData, parity, indexList, rawValue, startPos, startPos + windowSize, timeSlot);

            if (success == false || dataSignals == null || dataSignals.Length != n || decodeResult.Quality == false) return false;

            return true;
        }

        // public static functions
        /// <summary>
        /// find extreme max or min values in the input data
        /// </summary>
        /// <param name="data">contains of (x, y) pairs</param>
        /// <param name="x1">x is between x1 and x2</param>
        /// <param name="x2"></param>
        /// <return>indices of extreme values</return>
        public static void FindExtremeValues(double[] data, double x1, double x2, List<int> indexList, bool extremeMax)
        {
            if (indexList == null) return;
            indexList.Clear();

            if (data == null || data.Length == 0) return;
            int numOfRecords = data.Length / 2;

            for (int i = 1; i < numOfRecords - 1; i++)
            {
                if ((data[2 * i] - x1) * (x2 - data[2 * i]) < 0) continue;

                if (extremeMax == true)
                {
                    if (data[2 * i + 1] >= data[2 * (i - 1) + 1] && data[2 * i + 1] >= data[2 * (i + 1) + 1])
                    {
                        indexList.Add(i);
                    }
                }
                else
                {
                    if (data[2 * i + 1] <= data[2 * (i - 1) + 1] && data[2 * i + 1] <= data[2 * (i + 1) + 1])
                    {
                        indexList.Add(i);
                    }
                }

            }
        }
        /// <summary>
        /// finds mud pulser signals in the time interval (x1, x2)
        /// </summary>
        /// <param name="data"></param>
        /// <param name="x1"></param>
        /// <param name="x2"></param>
        /// <param name="indexList">returned</param>
        /// <return>indices of mud pulser signals</return>
        public static void FindMudPulserSignals(double[] data, double x1, double x2, List<int> indexList, double minPulseHeight)
        {
            // step 1. find all extreme max
            FindExtremeValues(data, x1, x2, indexList, true);
            if (indexList == null || indexList.Count == 0) return;

            // step 2. check minPulseHeight
            int count = indexList.Count;
            for (int k = 0; k < indexList.Count; k++)
            {
                int i = indexList[k];
                double x = data[2 * i];
                List<int> tempIndexList = new List<int>();
                // find extreme mins before x
                double leftBound = x - 10;
                FindExtremeValues(data, leftBound, x, tempIndexList, false);
                if (tempIndexList.Count == 0)
                {   // not a mud pulse signal
                    indexList.RemoveAt(k);
                    k--;
                }
                else
                {   // get the pulse height, and compare it with minPulseHeight
                    int lastIndex = tempIndexList[tempIndexList.Count - 1];
                    double pulseHeight = data[2 * i + 1] - data[2 * lastIndex + 1];
                    if (pulseHeight < minPulseHeight)
                    {
                        indexList.RemoveAt(k);
                        k--;
                    }
                }
            }
        }

        // mud pulse related methods
        public static float SignalDeviationTolerance = 0.25f;    // 1/4 slot

        /// <summary>
        /// This function should be used after roughly detecting the fid signals, whose indices are in the input parameter indexFidList.
        /// It will verify those signals based on the following rules:
        /// 
        /// 1. first slot must be a signal
        /// 2. two signals must be separated by at least 2 slots;
        /// 3. there must be at least two slots after the last signal;
        /// 
        /// and correct them if not right, indexFidList also serves as the output
        /// </summary>
        /// <param name="data"></param>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <param name="indexFidList"></param>
        /// <param name="slotTime"></param>
        /// <returns></returns>
        public static bool VerifyAndAdjustFidSignals_Old(double[] data, double t1, double t2, List<int> indexFidList, double slotTime)
        {
            int M = (int)CombinatorialEncoding.FidM;
            int N = (int)CombinatorialEncoding.FidN;

            if (indexFidList == null || indexFidList.Count < M) return false;
            System.Diagnostics.Debug.Assert(Math.Abs(t2 - t1) - slotTime * N < SignalDeviationTolerance * slotTime / 10);

            int m = indexFidList.Count;     // m >= M

            // rule #1, first slot must be a signal
            double x = data[indexFidList[0]*2];
            if (Math.Abs(x - t1) >= 2*slotTime + slotTime * SignalDeviationTolerance / 10)
            {
                if (m <= M) return false;
                indexFidList.RemoveAt(0);
                return VerifyAndAdjustFidSignals(data, t1, t2, indexFidList, slotTime);
            }

            // rule #2, two signals must be separated by at least 2 slots
            for (int i = 1; i < indexFidList.Count; i++)
            {
                int j1 = CalcSlotIndex(t1, t2, data[indexFidList[i - 1] * 2], slotTime);
                int j2 = CalcSlotIndex(t1, t2, data[indexFidList[i] * 2], slotTime);
                if (Math.Abs(j2 - j1) <= 2)
                {   // need remove one of them
                    if (m == M) return false;

                    List<int> tempList = new List<int>(m);
                    tempList.AddRange(indexFidList);
                    tempList.RemoveAt(i - 1);
                    if (VerifyAndAdjustFidSignals(data, t1, t2, tempList, slotTime) == true)
                    {
                        indexFidList.Clear();
                        indexFidList.AddRange(tempList);
                        return true;
                    }
                    else
                    {
                        tempList.Clear();
                        tempList.AddRange(indexFidList);
                        tempList.RemoveAt(i);
                        if (VerifyAndAdjustFidSignals(data, t1, t2, tempList, slotTime) == true)
                        {
                            indexFidList.Clear();
                            indexFidList.AddRange(tempList);
                            return true;
                        }
                        else return false;
                    }
                }
            }

            // rule #3, there must be at least two slots after the last signal
            double xM = data[indexFidList[m - 1]*2];
            int jM = CalcSlotIndex(t1, t2, xM, slotTime);
            if (N - jM <= 2)
            {   // need remove the last one
                if (m == M) return false;
                indexFidList.RemoveAt(m - 1);

                return VerifyAndAdjustFidSignals(data, t1, t2, indexFidList, slotTime);
            }

            return true;
        }
        public static bool VerifyAndAdjustFidSignals(double[] data, double t1, double t2, List<int> indexFidList, double slotTime)
        {
            uint M = CombinatorialEncoding.FidM;
            uint N = CombinatorialEncoding.FidN;

            if (indexFidList == null || indexFidList.Count < M) return false;
            System.Diagnostics.Debug.Assert(Math.Abs(t2 - t1) - slotTime * N < SignalDeviationTolerance * slotTime / 10);

            int m = indexFidList.Count;     // m >= M

            // rule #1, first slot must be a signal
            double x = data[indexFidList[0] * 2];
            if (Math.Abs(x - t1) >= 2 * slotTime + slotTime * SignalDeviationTolerance / 10)
            {
                if (m <= M) return false;
                indexFidList.RemoveAt(0);
                return VerifyAndAdjustFidSignals(data, t1, t2, indexFidList, slotTime);
            }

            // rule #2, two signals must be separated by at least 2 slots
            // rule #3, there must be at least two slots after the last signal
            return VerifyAndAdjustDataSignals(data, t1, t2, indexFidList, slotTime, M, N);
        }
        /// <summary>
        /// This function should be used after detecting data signals, whose indices are in the input parameter indexDataList.
        /// It will verify those signals based on the following rules:
        /// 
        /// 1. two signals must be separated by at least 2 slots;
        /// 2. there must be at least two slots after the last signal;
        /// 
        /// and correct them if not right, indexDataList also serves as the output
        /// </summary>
        /// <param name="data"></param>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <param name="indexDataList"></param>
        /// <param name="slotTime"></param>
        /// <returns></returns>
        //public static bool VerifyAndAdjustDataSignals(double[] data, double t1, double t2, List<int> indexDataList, double slotTime, BWUftData uftData)
        //{
        //    ushort numOfBits = BWUftTelMemData.GetNumOfBits(uftData.Format);
        //    uint N = CombinatorialEncoding.NumOfSlots(numOfBits);
        //    uint M = CombinatorialEncoding.NumOfPulses(numOfBits);
        //    double windowSize = slotTime * N;

        //    if (indexDataList == null || indexDataList.Count < M) return false;
        //    System.Diagnostics.Debug.Assert(Math.Abs(Math.Abs(t2 - t1) - slotTime * N) < SignalDeviationTolerance * slotTime / 10);

        //    int m = indexDataList.Count;     // m >= M

        //    // rule #1, two signals must be separated by at least 2 slots
        //    for (int i = 1; i < indexDataList.Count; i++)
        //    {
        //        int j1 = calcSlotIndex(t1, t2, data[indexDataList[i - 1] * 2], slotTime);
        //        int j2 = calcSlotIndex(t1, t2, data[indexDataList[i] * 2], slotTime);
        //        if (Math.Abs(j2 - j1) <= 2)
        //        {   // need remove one of them
        //            if (m == M) return false;

        //            List<int> tempList = new List<int>(m);
        //            tempList.AddRange(indexDataList);
        //            tempList.RemoveAt(i - 1);
        //            if (VerifyAndAdjustDataSignals(data, t1, t2, tempList, slotTime, uftData) == true)
        //            {
        //                indexDataList.Clear();
        //                indexDataList.AddRange(tempList);
        //                //indexDataList = tempList;
        //                return true;
        //            }
        //            else
        //            {
        //                tempList.Clear();
        //                tempList.AddRange(indexDataList);
        //                tempList.RemoveAt(i);
        //                if (VerifyAndAdjustDataSignals(data, t1, t2, tempList, slotTime, uftData) == true)
        //                {
        //                    indexDataList.Clear();
        //                    indexDataList.AddRange(tempList);
        //                    //indexDataList = tempList;
        //                    return true;
        //                }
        //                else return false;
        //            }
        //        }
        //    }

        //    // rule #2, there must be at least two slots after the last signal
        //    double xM = data[indexDataList[m - 1] * 2];
        //    int jM = calcSlotIndex(t1, t2, xM, slotTime);
        //    if (N-jM <= 2)
        //    {   // need remove the last one
        //        if (m == M) return false;
        //        indexDataList.RemoveAt(m - 1);

        //        return VerifyAndAdjustDataSignals(data, t1, t2, indexDataList, slotTime, uftData);
        //    }

        //    return true;
        //}
        public static bool VerifyAndAdjustDataSignals(double[] data, double t1, double t2, List<int> indexDataList, double slotTime, uint M, uint N)
        {
            double windowSize = slotTime * N;

            if (indexDataList == null || indexDataList.Count < M) return false;
            System.Diagnostics.Debug.Assert(Math.Abs(Math.Abs(t2 - t1) - slotTime * N) < SignalDeviationTolerance * slotTime / 10);

            int m = indexDataList.Count;     // m >= M

            // rule #1, two signals must be separated by at least 2 slots
            for (int i = 1; i < indexDataList.Count; i++)
            {
                int j1 = CalcSlotIndex(t1, t2, data[indexDataList[i - 1] * 2], slotTime);
                int j2 = CalcSlotIndex(t1, t2, data[indexDataList[i] * 2], slotTime);
                if (Math.Abs(j2 - j1) <= 2)
                {   // need remove one of them
                    if (m == M) return false;

                    List<int> tempList = new List<int>(m);
                    tempList.AddRange(indexDataList);
                    tempList.RemoveAt(i - 1);
                    if (VerifyAndAdjustDataSignals(data, t1, t2, tempList, slotTime, M, N) == true)
                    {
                        indexDataList.Clear();
                        indexDataList.AddRange(tempList);
                        //indexDataList = tempList;
                        return true;
                    }
                    else
                    {
                        tempList.Clear();
                        tempList.AddRange(indexDataList);
                        tempList.RemoveAt(i);
                        if (VerifyAndAdjustDataSignals(data, t1, t2, tempList, slotTime, M, N) == true)
                        {
                            indexDataList.Clear();
                            indexDataList.AddRange(tempList);
                            //indexDataList = tempList;
                            return true;
                        }
                        else return false;
                    }
                }
            }

            // rule #2, there must be at least two slots after the last signal
            double xM = data[indexDataList[m - 1] * 2];
            int jM = CalcSlotIndex(t1, t2, xM, slotTime);
            if (N - jM <= 2)
            {   // need remove the last one
                if (m == M) return false;
                indexDataList.RemoveAt(m - 1);

                return VerifyAndAdjustDataSignals(data, t1, t2, indexDataList, slotTime, M, N);
            }

            return true;
        }

        /// <summary>
        /// converts a indexList to a bool signal array
        /// </summary>
        /// <param name="data"></param>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <param name="indexList"></param>
        /// <param name="slotTime"></param>
        /// <returns></returns>
        private static bool[] convertToSignalArray(double[] data, double t1, double t2, List<int> indexList, double slotTime)
        {
            if (indexList == null || indexList.Count == 0) return null;
            if (data == null || t2 <= t1 || slotTime <= 0) return null;

            int n = (int)((t2 - t1) / slotTime + 0.1);
            int m = indexList.Count;
            if (n <= m) return null;

            bool[] slots = new bool[n];
            Array.Clear(slots, 0, n);

            for (int j = 0; j < m; j++)
            {
                int i = CalcSlotIndex(t1, t2, data[indexList[j]*2], slotTime);
                System.Diagnostics.Debug.Assert(i >= 0 && i < n);
                if (i < 0 || i > n) return slots;
                slots[i] = true;
            }

            return slots;
        }
        /// <summary>
        /// Assert(t2 - t1 == slotTime * n)
        /// Assert(t1 <= t < t2)
        /// </summary>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <param name="t"></param>
        /// <param name="slotTime"></param>
        /// <returns>[0, n-1]</returns>
        public static int CalcSlotIndex(double t1, double t2, double t, double slotTime)
        {
            if (slotTime <= 0) return -1;
            return (int)((t - t1) / slotTime);
        }

        private static BWTelFid findTelFidInList(List<BWTelFid> fidList, BWEnumFid fid)
        {
            BWTelFid telFid = new BWTelFid();
            telFid.Fid = BWEnumFid.Unknown;

            if (fidList == null || fidList.Count == 0) return telFid;

            foreach (BWTelFid tf in fidList)
            {
                if ((BWEnumFid)tf.Fid == fid) return tf;
            }

            return telFid;
        }
        private static BWDecodeResult madeupDecodeResult(double[] data, BWUftData uftData, Parity parity, 
            List<int> indexList, uint rawValue, double startTime, double endTime, double slotTime)
        {
            // made up the decode result
            BWDecodeResult decodeResult = new BWDecodeResult();
            //if (indexList == null || indexList.Count == 0) return decodeResult;
            ushort numOfBits = BWUftTelMemData.GetNumOfBits(uftData.Format);
            uint n = CombinatorialEncoding.NumOfSlots(numOfBits);
            uint m = CombinatorialEncoding.NumOfPulses(numOfBits);
            double windowSize = slotTime * n;
            System.Diagnostics.Debug.Assert(Math.Abs(Math.Abs(endTime - startTime) - windowSize) < slotTime * SignalDeviationTolerance);

            bool[] dataSignals = convertToSignalArray(data, startTime, endTime, indexList, slotTime);

            //decodeResult.Time = SignalStartTime.AddSeconds(startTime - minTime);
            decodeResult.Time = SignalStartTime.AddSeconds(startTime);  // minTime = data[2*0] <> 0, when data is deleted
            //// use computer system time
            //decodeResult.Time = DateTime.Now;
            decodeResult.StartTime = startTime;
            decodeResult.EndTime = endTime;

            //String debugMsg = "Info: BWMPTDecode::madeupDecodeResult(): ";
            //debugMsg += String.Format("SignalStartTime = {0}, startTime = {1}, minTime = {2}, decodeResult.Time = {3}",
            //    SignalStartTime, startTime, minTime, decodeResult.Time);
            //BWUtility.DebugLog(debugMsg);

            decodeResult.IsFid = false;
            decodeResult.Name = uftData.Name;
            decodeResult.Value = calcDataValue(uftData, rawValue, parity);
            decodeResult.Unit = uftData.Units;
            decodeResult.Parity = parity.ToString();
            Parity p = CombinatorialEncoding.IsEvenParity(dataSignals) ? Parity.Even : Parity.Odd;
            decodeResult.Quality = ((parity == Parity.None || p == parity) && rawValue > 0 && rawValue <= uftData.Scale);
            if (indexList == null || indexList.Count != m) decodeResult.Quality = false;

            //// detect SYSERR: 0 - error; 1 - normal
            //if (String.Compare(uftData.Name, "SYSERRX", true) == 0 && Math.Abs(decodeResult.Value - 0) < 1.0e-2)
            //{
            //    decodeResult.Quality = false;
            //}

            decodeResult.M = (ushort)m;
            decodeResult.N = (ushort)n;
            decodeResult.RawValue = rawValue;
            decodeResult.BitStream = BWNSUtility.BWConverter.UintToBinaryString(rawValue, numOfBits);
            decodeResult.PulseLocations = new ushort[m];
            decodeResult.PulseOffsets = new float[m];
            if (dataSignals != null && dataSignals.Length == n)
            {
                int j = 0;
                for (int i = 0; i < n; i++)
                {
                    if (dataSignals[i] == true && j < m)
                    {
                        decodeResult.PulseLocations[j] = (ushort)i;
                        double t = data[2 * indexList[j]] - startTime;
                        // t should be at slotTime * (i + 0.5)
                        decodeResult.PulseOffsets[j] = (float)((t - slotTime * (i + 0.5)) / slotTime);   // -0.50 to 0.50
                        j++;
                    }
                }
            }

            return decodeResult;
        }
        private static BWDecodeResult madeupDecodeResult(double[] data, BWEnumFid fid,
            List<int> indexList, uint rawValue, double startTime, double endTime, double slotTime)
        {
            // made up the decode result
            BWDecodeResult decodeResult = new BWDecodeResult();
            //if (indexList == null || indexList.Count == 0) return decodeResult;
            uint n = CombinatorialEncoding.FidN;
            uint m = CombinatorialEncoding.FidM;
            double windowSize = slotTime * n;
            System.Diagnostics.Debug.Assert(Math.Abs(Math.Abs(endTime - startTime) - windowSize) < slotTime * SignalDeviationTolerance / 10);

            bool[] dataSignals = convertToSignalArray(data, startTime, endTime, indexList, slotTime);

            //decodeResult.Time = SignalStartTime.AddSeconds(startTime - minTime);
            decodeResult.Time = SignalStartTime.AddSeconds(startTime);  // minTime = data[2*0] <> 0, when data is deleted
            //// use computer system time
            //decodeResult.Time = DateTime.Now;
            decodeResult.StartTime = startTime;
            decodeResult.EndTime = endTime;

            decodeResult.IsFid = true;
            decodeResult.Name = BWDecodeSettings.FidName(fid);
            decodeResult.Value = (rawValue >= 0 && rawValue <= 15) ? rawValue : 16;
            decodeResult.Parity = Parity.None.ToString();
            decodeResult.Quality = (rawValue >= 0 && rawValue <= 15);            // no parity check, check if 0 <= rawValue <= 15
            decodeResult.M = (ushort)m;
            decodeResult.N = (ushort)n;
            decodeResult.RawValue = (rawValue >= 0 && rawValue <= 15) ? rawValue : 16;
            decodeResult.BitStream = BWNSUtility.BWConverter.UintToBinaryString(rawValue, 7);
            decodeResult.PulseLocations = new ushort[m];
            decodeResult.PulseOffsets = new float[m];
            if (dataSignals != null && dataSignals.Length == n)
            {
                int j = 0;
                for (int i = 0; i < n; i++)
                {
                    if (dataSignals[i] == true && j < m)
                    {
                        decodeResult.PulseLocations[j] = (ushort)i;
                        double t = data[indexList[j] * 2] - startTime;
                        // t should be at slotTime * (i + 0.5)
                        if (decodeResult.IsFid == true && j == 0)
                        {
                            decodeResult.PulseOffsets[j] = (float)((t - slotTime * (i + 0.0)) / slotTime);   // -0.50 to 0.50
                        }
                        else
                        {
                            decodeResult.PulseOffsets[j] = (float)((t - slotTime * (i + 0.5)) / slotTime);   // -0.50 to 0.50
                        }
                        j++;
                    }
                }
            }

            return decodeResult;
        }
        private static double calcDataValue(BWUftData uftData, uint rawValue, Parity parity)
        {
            double value = -1;
            double min = uftData.Low_K1;
            double max = uftData.High_K2;
            if (min == max) return rawValue;

            //ushort numOfBits = BWUftTelMemData.GetNumOfBits(uftData.Format);
            if (String.Compare(uftData.Name, "SYSERRX", true) == 0)
            {   // SYSERRX
                value = rawValue - 1;
            }
            else if (String.Compare(uftData.Name, "GRBX", true) == 0)
            {   // gamma
                value = (rawValue + 0.2665) / 5.929;
            }
            else if (uftData.Name.StartsWith("PDBC", StringComparison.OrdinalIgnoreCase) == true)
            {   // res phase
                //value = Math.Pow(2, (rawValue - 187.8) / 124.5) - 0.85;
                // min = -2, max = 50, a = 312.69, b = 124.5, c = 2.18
                double b = 124.5;
                double c = (max - min) / (Math.Pow(2, (uftData.Scale - 1) / b) - 1) - min;
                double a = -b * Math.Log((min + c), 2);
                value = Math.Pow(2, (rawValue - a) / b) - c;
            }
            else if (uftData.Name.StartsWith("ATBC", StringComparison.OrdinalIgnoreCase) == true)
            {   // res attenuation
                value = Math.Pow(0.5, (rawValue - 51320.0) / 14800);
            }
            else
            {   // mwd
                double S = uftData.Scale;
                if (rawValue <= 0 || S <= 1) return -1;

                value = min + (max - min) * (rawValue - 1) / (S - 1);
            }
            //if (min < 0) value = (max - min) * (rawValue - 0.5*(S-1)) / (S - 1);
            //else value = (max - min) * (rawValue - 1) / (S - 1);
            //value = min + (max - min) * uftData.Scale;
            //if (uftData.Scale > 0) value /= uftData.Scale;

            return value;
        }

        ///// <summary>
        ///// find, in the dataNodeList of the given fid, the index of the data
        ///// </summary>
        ///// <param name="curPos">current decode position, should be the same as the start time of the data</param>
        ///// <param name="curFid"></param>
        ///// <param name="drList"></param>
        ///// <returns></returns>
        //private int getDataIndexByCurrentPosition(double curPos, BWEnumFid curFid, List<BWDecodeResult> drList)
        //{
        //    int index = -1;
        //    if (decodeSettings == null) return -1;
        //    BWTelFid telFid = findTelFidInList(decodeSettings.FidList, curFid);
        //    if (telFid.IsValid() == false) return -1;
        //    if (drList == null || drList.Count == 0) return -1;

        //    BWEnumFid curFidInList = BWEnumFid.Unknown;
        //    foreach (BWDecodeResult dr in drList)
        //    {
        //        if (dr.IsFid == true)
        //        {   // dr is a fid
        //            curFidInList = (BWEnumFid)(int)(dr.Value);
        //            if (curFidInList != curFid)
        //            {
        //                index = -1;
        //                continue;
        //            }
        //            else index = 0;
        //        }
        //        else
        //        {   // dr is data
        //            if (curFidInList == curFid)
        //            {   // dr is within curfid
        //                if (Math.Abs(curPos - dr.EndTime) >= TimeSlot) index++;
        //                else break;
        //            }
        //        }
        //    }

        //    return index;
        //}
        /// <summary>
        /// gets the total number of data configured under a given fid
        /// </summary>
        /// <param name="fid"></param>
        /// <returns>DatNodeList.Count; 
        /// -1, if decodeSettings == null or invalid fid</returns>
        private int getTotalNumberOfDataByFid(BWEnumFid fid)
        {
            if (decodeSettings == null) return -1;
            BWTelFid telFid = findTelFidInList(decodeSettings.FidList, fid);
            if (telFid.IsValid() == false) return -1;

            return telFid.DataNodeList.Count;
        }
        private double getCurrentWindowSize()
        {
            if (currentDataType == BWEnumDecodeDataType.DataRate) return decodeSettings.DataRateSignalWindowSize;
            else if (currentDataType == BWEnumDecodeDataType.TimeSync) return (decodeSettings.TimeSyncSignalWidth * 2 + decodeSettings.TimeBetweenTimeSyncSignals) * 2;
            else if (currentDataType == BWEnumDecodeDataType.Fid) return TimeSlot * CombinatorialEncoding.FidN;
            else
            {
                // get currentUftData by currentUftDataIndex, used only for after manually decoded Fid
                BWTelFid telFid = findTelFidInList(decodeSettings.FidList, currentFid);
                if (telFid.IsValid() == true)
                {
                    if (currentUftDataIndex >= 0 && currentUftDataIndex < telFid.DataNodeList.Count)
                    {
                        String name = telFid.DataNodeList[currentUftDataIndex].UftDataName;
                        currentUftData = BWUftTelMemData.FindUftDataInList(name, decodeSettings.UftMptMemData.UftDataList);
                    }
                }

                ushort numOfBits = BWUftTelMemData.GetNumOfBits(currentUftData.Format);
                uint n = CombinatorialEncoding.NumOfSlots(numOfBits);
                return TimeSlot * n;
            }
        }

        public static void RemoveExtraPointsBasedOnPulseHeight(double[] data, double x1, double x2, List<int> indexList, int m)
        {
            if (indexList == null || indexList.Count <= m) return;

            // find pulse height
            int count = indexList.Count;
            List<double> ph = new List<double>();
            List<double> pha = new List<double>();
            for (int k = 0; k < indexList.Count; k++)
            {
                int i = indexList[k];
                double x = data[2 * i];
                List<int> tempIndexList = new List<int>();
                // find extreme mins before x
                FindExtremeValues(data, data[2 * 0], x, tempIndexList, false);
                if (tempIndexList.Count == 0)
                {   // pulse height = 0;
                    ph.Add(0);
                }
                else
                {   // get the pulse height
                    int lastIndex = tempIndexList[tempIndexList.Count - 1];
                    double pulseHeight = data[2 * i + 1] - data[2 * lastIndex + 1];
                    ph.Add(pulseHeight);
                }

                pha.Add(data[2 * i + 1]);
            }

            // remove indices with smaller pulse height
            while (indexList.Count > m)
            {   
                // order ph and pha
                int[] indPH = new int[indexList.Count];
                int[] indPHa = new int[indexList.Count];
                orderArrayDecrease(ph.ToArray(), indPH);
                orderArrayDecrease(pha.ToArray(), indPHa);

                // find the smallest absolute pulse height in pha with indices > m - 1 in ph
                int minPHaIndex = -1;
                for (int k = indPHa.Length - 1; k >= 0; k--)
                {   // check if indPHa[k] is an index which is of smaller pulse height rank > m - 1
                    for (int i = indPH.Length - 1; i >= m - 2; i--)
                    {
                        if (indPHa[k] == indPH[i])
                        {
                            minPHaIndex = indPHa[k];
                            break;
                        }
                    }

                    if (minPHaIndex != -1) break;
                }

                if (minPHaIndex == -1) minPHaIndex = indPH[indPH.Length - 1];

                indexList.RemoveAt(minPHaIndex);
                ph.RemoveAt(minPHaIndex);
                pha.RemoveAt(minPHaIndex);
            }
        }

        private static void orderArrayDecrease(double[] data, int[] indices)
        {
            if (data == null || indices == null || data.Length != indices.Length) return;

            for (int i = 0; i < data.Length; i++) indices[i] = i;

            for (int i = 0; i < data.Length; i++)
            {
                for (int j = i + 1; j < data.Length; j++)
                {
                    if (data[j] > data[i])
                    {
                        double t = data[i];
                        data[i] = data[j];
                        data[j] = t;

                        int s = indices[i];
                        indices[i] = indices[j];
                        indices[j] = s;
                    }
                }
            }

        }
    }

    public static class CombinatorialEncoding
    {
        /* Fast M in N table
         * # of bits    Pulses (M)  Slots (N)   Resolution  Combinations    Excess      Even    Odd
         *  1           1            4           1.00             2              0      1       1
         *  2           1            6           2.00             4              0      2       2
         *  3           2            9           3.32            10              2      4       6
         *  4           2           11           4.39            21              5      9       12
         *  5           2           13           5.17            36              4      16      20
         *  6           3           15           6.39            84             20      44      40
         *  7           3           17           7.37           165             37      85      80
         *  8           3           19           8.16           286             30      146     140
         *  9           4           21           9.48           715            203      365     350
         * 10           4           23          10.41          1365            341      693     672
         * 11           4           25          11.22          2380            322      1204    1176
         * 12           5           26          12.09          4368            272      2184    2184
         * 13           5           28          13.06          8658            376      4284    4374
         * 14           6           30          14.18         18564           2180      9240    9324
         * 15           6           32          15.24         38760           5922      19320   19440
         * 16           6           34          16.19         74613           9077      37224   37389
        */

        private const uint L = 3;

        // Encode/Decode for data
        /// <summary>
        /// convert a unsigned integer to a bool array using combinatorial encoding with parity.
        /// </summary>
        /// <param name="value">a number between 1 and S = MaxNumber()</param>
        /// <returns></returns>
        public static bool[] Encode(uint value, ushort numOfBits, Parity parity)
        {
            if (numOfBits == 0 || numOfBits > 16) return null;

            uint m = NumOfPulses(numOfBits);
            uint n = NumOfSlots(numOfBits);
            uint S = MaxNumber(numOfBits, parity);

            if (value == 0 || value > S) return null;

            // check parity
            //if (parity == Parity.None) return encode(value, m, n);
            //else return encode(value, m, n, parity == Parity.Even);

            return encode2((int)m, (int)n, (int)value, parity);
        }
        /// <summary>
        /// convert a bool array to a unsigned integer using combinatorial decoding with parity.
        /// </summary>
        /// <param name="mudPulses"></param>
        /// <returns>
        /// normal: [1, S], S = MaxNumber()
        /// error: 0
        /// </returns>
        public static uint Decode(bool[] mudPulses, Parity parity)
        {
            //if (parity == Parity.None) return decode(mudPulses);
            //else return decode(mudPulses, parity == Parity.Even);

            return decode2(mudPulses, parity);
        }

        // private functions used in Encode/Decode functions
        //private static bool[] encode(uint value, uint m, uint n)
        //{
        //    bool[] boolArray = new bool[n];
        //    if (m == 1)
        //    {
        //        if (value >= 1 && value < n)
        //        {
        //            boolArray[value-1] = true;
        //            return boolArray;
        //        }
        //        else
        //        {   // something wrong
        //            return null;
        //        }
        //    }

        //    uint S = C(L, m, n);
        //    if (value == 0 || value > S) return null;

        //    // divide all combinations into classes, based on the position of the first signal.
        //    // there are N - M*L + 1 classes:
        //    // class 1 has S1 = C(M-1, N-L) numbers
        //    // class k has Sk = C(M-1, N-L-(k-1)) numbers
        //    // last class has only one number.
        //    uint numOfClasses = n - m * L + 1;
        //    uint[] R = new uint[numOfClasses];
        //    R[0] = C(L, m - 1, (uint)(n - L));
        //    for (int k = 1; k < numOfClasses; k++)
        //    {
        //        R[k] = R[k - 1] + C(L, m - 1, (uint)(n - L - (k)));
        //    }


        //    for (int k = 0; k < numOfClasses; k++)
        //    {
        //        if (value <= R[k])
        //        {
        //            boolArray[k] = true;
        //            if (m == 1) return boolArray;

        //            if (k > 0) value = value - R[k - 1];
        //            bool[] temp = encode((uint)(value), (uint)(m - 1), (uint)(n - k - L));
        //            if (temp == null) return null;
        //            else
        //            {
        //                Array.Copy(temp, 0, boolArray, k + L, n - k - L);
        //                return boolArray;
        //            }
        //        }
        //    }

        //    return boolArray;
        //}
        private static bool[] encode(uint value, uint m, uint n)
        {
            bool[] ba = new bool[n];
            uint count = 0;
            start(m, n, ba);
            count = 1;
            while (count < value)
            {
                if (next(m, n, ba) == false) return ba;
                count++;
            }

            return ba;
        }
        private static bool[] encode(uint value, uint m, uint n, bool evenParity)
        {
            bool[] ba = new bool[n];
            uint count = 0;
            start(m, n, evenParity, ba);
            count = 1;
            while (count < value)
            {
                if (next(m, n, evenParity, ba) == false) return ba;
                if (IsEvenParity(ba) == evenParity) count++;
            }

            return ba;
        }
        private static uint decode(bool[] mudPulses)
        {
            if (mudPulses == null || mudPulses.Length < 3 || mudPulses.Length > 34) return 0;

            uint n = (uint)(mudPulses.Length);
            uint m = 0;
            for (int i = 0; i < n; i++)
            {
                if (mudPulses[i] == true) m++;
            }
            if (m == 0) return 0;

            if (m == 1)
            {
                for (int i = 0; i < n; i++)
                {
                    if (mudPulses[i] == true) return (uint)(i + 1);
                }
            }

            // divide all combinations into classes, based on the position of the first signal.
            // there are N - M*L + 1 classes:
            // class 1 has S1 = C(M-1, N-L) numbers
            // class k has Sk = C(M-1, N-L-(k-1)) numbers
            // last class has only one number.
            int numOfClasses = (int)(n - m * L + 1);
            uint[] R = new uint[numOfClasses];
            R[0] = C(L, m - 1, (uint)(n - L));
            for (int k = 1; k < numOfClasses; k++)
            {
                R[k] = R[k - 1] + C(L, m - 1, (uint)(n - L - (k)));
            }

            for (int k = 0; k < numOfClasses; k++)
            {
                if (mudPulses[k] == true)
                {
                    bool[] temp = new bool[n - (k + L)];
                    Array.Copy(mudPulses, k + L, temp, 0, n - (k + L));

                    if (k == 0) return decode(temp);
                    return R[k-1] + decode(temp);
                }
            }

            return 0;
        }
        private static uint decode(bool[] mudPulses, bool evenParity)
        {
            if (mudPulses == null || mudPulses.Length < 3 || mudPulses.Length > 34) return 0;

            uint n = (uint)(mudPulses.Length);
            uint m = 0;
            for (int i = 0; i < n; i++)
            {
                if (mudPulses[i] == true) m++;
            }
            if (m == 0) return 0;

            uint count = 0;
            bool[] ba = new bool[n];
            start(m, n, evenParity, ba);
            count = 1;
            while (isSameBoolArray(ba, mudPulses) == false)
            {
                if (next(m, n, evenParity, ba) == false) return 0;
                count++;
            } 

            return count;
        }

        private static void start(uint m, uint n, bool evenParity, bool[] signals)
        {
            start(m, n, signals);
            while (IsEvenParity(signals) != evenParity)
            {
                if (next(m, n, signals) == false) return;
            }
        }
        private static void start(uint m, uint n, bool[] signals)
        {
            Array.Clear(signals, 0, (int)n);
            uint index = 0;
            for (int j = 1; j <= m; j++)
            {
                if (index < n) signals[index] = true;
                index += L;
            }
        }
        private static bool next(uint m, uint n, bool evenParity, bool[] signals)
        {
            if (next(m, n, signals) == false) return false;
            //while (IsEvenParity(signals) != evenParity)
            while (true)
            {
                // check signal parity
                bool isEvenParity = false;
                if (signals == null || signals.Length == 0) isEvenParity = true;
                else
                {
                    uint parity = 0;
                    for (int i = 0; i < signals.Length; i++)
                    {
                        if (signals[i] == true) parity += (uint)(i + 1);
                    }
                    isEvenParity = (parity % 2 == 0);
                }
                if (isEvenParity == evenParity) break;

                if (next(m, n, signals) == false) return false;
            }

            return true;
        }
        private static bool next(uint m, uint n, bool[] signals)
        {
            if (signals == null || signals.Length != n) return false;

            // find the index, which is the last signal has more than 2 empty slots to the next signal.
            // if such an index can't be found, the signals is the last signal combination, which does not have any next one
            int index = -1;
            int lastIndex = (int)n;
            int j = (int)m + 1; // j between 1 and m
            for (int i = (int)n - 1; i >= 0; i--)
            {
                if (signals[i] == true)
                {
                    j--;
                    if (lastIndex - i > L)
                    {
                        index = i;
                        break;
                    }
                    else lastIndex = i;
                }
            }

            if (index == -1) return false;    // last signal combination

            System.Diagnostics.Debug.Assert(j >= 1 && j <= m);

            // move the found signal to next slot and align all next signals together
            Array.Clear(signals, index, (int)n - index);

            signals[index + 1] = true;
            j++;
            lastIndex = index + 1;
            for (int i = index + 2; i < n; i++)
            {
                if (j > m) break;
                if (i - lastIndex == L && i <= n - L)
                {
                    signals[i] = true;
                    lastIndex = i;
                    j++;
                }
            }

            if (NumOfSignals(signals) != m) return false;
            return true;
        }

        //private static bool isEven(uint number)
        //{
        //    return (number % 2 == 0);
        //}
        private static bool isSameBoolArray(bool[] ba1, bool[] ba2)
        {
            if (ba1 == null || ba2 == null || ba1.Length != ba2.Length) return false;

            for (int i = 0; i < ba1.Length; i++)
            {
                if (ba1[i] & ba2[i] == false) return false;
            }

            return true;
        }

        // public utility functions specifically for this class CombinatorialEncoding
        /// <summary>
        /// get number of slots (N) required for a given numOfBits
        /// </summary>
        /// <param name="numOfBits">numOfBits >= 1 && numOfBits <= 16</param>
        /// <returns>0 if param is out of range</returns>
        public static ushort NumOfSlots(ushort numOfBits)
        {
            if (numOfBits <= 0 || numOfBits > 16) return 0;

            switch (numOfBits)
            {
                case 1: return 4;
                case 2: return 6;
                case 3: return 9;
                case 4: return 11;
                case 5: return 13;
                case 6: return 15;
                case 7: return 17;
                case 8: return 19;
                case 9: return 21;
                case 10: return 23;
                case 11: return 25;
                case 12: return 26;
                case 13: return 28;
                case 14: return 30;
                case 15: return 32;
                case 16: return 34;
                default: return 0;
            }
        }
        /// <summary>
        /// get number of pulses (M) for a given numOfBits
        /// </summary>
        /// <param name="numOfBits">numOfBits >= 1 && numOfBits <= 16</param>
        /// <returns>0 if param is out of range</returns>
        public static ushort NumOfPulses(ushort numOfBits)
        {
            if (numOfBits <= 0 || numOfBits > 16) return 0;

            switch (numOfBits)
            {
                case 1: return 1;
                case 2: return 1;
                case 3: return 2;
                case 4: return 2;
                case 5: return 2;
                case 6: return 3;
                case 7: return 3;
                case 8: return 3;
                case 9: return 4;
                case 10: return 4;
                case 11: return 4;
                case 12: return 5;
                case 13: return 5;
                case 14: return 6;
                case 15: return 6;
                case 16: return 6;
                default: return 0;
            }
        }
        /// <summary>
        /// get the maximum number (S) for a given numOfBits, and parity
        /// </summary>
        /// <param name="numOfBits">numOfBits >= 1 && numOfBits <= 16</param>
        /// <param name="parity"></param>
        /// <returns>0 if param is out of range</returns>
        public static uint MaxNumber(ushort numOfBits, Parity parity)
        {
            if (numOfBits <= 0 || numOfBits > 16) return 0;

            if (parity == Parity.None)
            {
                uint m = NumOfPulses(numOfBits);
                uint n = NumOfSlots(numOfBits);
                uint S = C(L, m, n);
                return S;
            }

            bool evenParity = (parity == Parity.Even);
            switch (numOfBits)
            {
                case 1: return (uint)(evenParity ? 1 : 1);
                case 2: return (uint)(evenParity ? 2 : 2);
                case 3: return (uint)(evenParity ? 4 : 6);
                case 4: return (uint)(evenParity ? 9 : 12);
                case 5: return (uint)(evenParity ? 16 : 20);
                case 6: return (uint)(evenParity ? 44 : 40);
                case 7: return (uint)(evenParity ? 85 : 80);
                case 8: return (uint)(evenParity ? 146 : 140);
                case 9: return (uint)(evenParity ? 365 : 350);
                case 10: return (uint)(evenParity ? 693 : 672);
                case 11: return (uint)(evenParity ? 1204 : 1176);
                case 12: return (uint)(evenParity ? 2184 : 2184);
                case 13: return (uint)(evenParity ? 4284 : 4374);
                case 14: return (uint)(evenParity ? 9240 : 9324);
                case 15: return (uint)(evenParity ? 19320 : 19440);
                case 16: return (uint)(evenParity ? 37224 : 37389);
                default: return 0;
            }
        }
        /// <summary>
        /// C(L, M, N) = (N-M*L + M)! / (M! * (N-M*L)!)
        /// </summary>
        /// <param name="l">L >= 1</param>
        /// <param name="m">M >= 1</param>
        /// <param name="n">N > M*L</param>
        /// <returns></returns>
        public static uint C(uint l, uint m, uint n)
        {
            if (l < 1 || m < 1 || m * l >= n) return 1;

            return (n - m * l + m) * C(l, m, n - 1) / (n - m * l);
        }

        // Encode/Decode for Fid
        public static uint FidM { get { return 4; } }
        public static uint FidN { get { return 20; } }

        public static bool[] EncodeFid(BWEnumFid fid)
        {
            int n = (int)FidN;
            //int m = 4;

            bool[] b = new bool[n];
            Array.Clear(b, 0, n);

            switch (fid)
            {
                case (BWEnumFid)0: b[0] = b[5] = b[8] = b[17] = true; break;
                case (BWEnumFid)1: b[0] = b[5] = b[10] = b[17] = true; break;
                case (BWEnumFid)2: b[0] = b[5] = b[14] = b[17] = true; break;

                case (BWEnumFid)3: b[0] = b[5] = b[8] = b[15] = true; break;
                case (BWEnumFid)4: b[0] = b[7] = b[10] = b[15] = true; break;

                case (BWEnumFid)5: b[0] = b[7] = b[12] = b[17] = true; break;
                case (BWEnumFid)6: b[0] = b[7] = b[12] = b[15] = true; break;
                //case (BWEnumFid)7: b[0] = b[9] = b[13] = b[17] = true; break;
                case (BWEnumFid)7: b[0] = b[9] = b[12] = b[17] = true; break;

                case (BWEnumFid)8: b[0] = b[5] = b[10] = b[13] = true; break;
                case (BWEnumFid)9: b[0] = b[9] = b[14] = b[17] = true; break;

                case (BWEnumFid)10: b[0] = b[5] = b[8] = b[13] = true; break;
                case (BWEnumFid)11: b[0] = b[5] = b[12] = b[17] = true; break;

                case (BWEnumFid)12: b[0] = b[7] = b[14] = b[17] = true; break;
                case (BWEnumFid)13: b[0] = b[5] = b[10] = b[15] = true; break;

                case (BWEnumFid)14: b[0] = b[5] = b[12] = b[15] = true; break;
                case (BWEnumFid)15: b[0] = b[7] = b[10] = b[17] = true; break;
                default: return null;
            }

            return b;
        }
        public static BWEnumFid DecodeFid(bool[] mudPulses)
        {
            int n = (int)FidN;
            int m = (int)FidM;

            if (mudPulses == null || mudPulses.Length != n) return BWEnumFid.Unknown;

            int[] mi = new int[m];
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (mudPulses[i] == true && count < m)
                {
                    mi[count] = i;
                    count++;
                }
            }

            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 8 && mi[3] == 17) return (BWEnumFid)0;
            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 10 && mi[3] == 17) return (BWEnumFid)1;
            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 14 && mi[3] == 17) return (BWEnumFid)2;

            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 8 && mi[3] == 15) return (BWEnumFid)3;
            if (mi[0] == 0 && mi[1] == 7 && mi[2] == 10 && mi[3] == 15) return (BWEnumFid)4;

            if (mi[0] == 0 && mi[1] == 7 && mi[2] == 12 && mi[3] == 17) return (BWEnumFid)5;
            if (mi[0] == 0 && mi[1] == 7 && mi[2] == 12 && mi[3] == 15) return (BWEnumFid)6;
            //if (mi[0] == 0 && mi[1] == 9 && mi[2] == 13 && mi[3] == 17) return (BWEnumFid)7;
            if (mi[0] == 0 && mi[1] == 9 && mi[2] == 12 && mi[3] == 17) return (BWEnumFid)7;

            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 10 && mi[3] == 13) return (BWEnumFid)8;
            if (mi[0] == 0 && mi[1] == 9 && mi[2] == 14 && mi[3] == 17) return (BWEnumFid)9;

            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 8 && mi[3] == 13) return (BWEnumFid)10;
            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 12 && mi[3] == 17) return (BWEnumFid)11;

            if (mi[0] == 0 && mi[1] == 7 && mi[2] == 14 && mi[3] == 17) return (BWEnumFid)12;
            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 10 && mi[3] == 15) return (BWEnumFid)13;

            if (mi[0] == 0 && mi[1] == 5 && mi[2] == 12 && mi[3] == 15) return (BWEnumFid)14;
            if (mi[0] == 0 && mi[1] == 7 && mi[2] == 10 && mi[3] == 17) return (BWEnumFid)15;

            return BWEnumFid.Unknown;
        }

        // public utility functions
        public static int NumOfSignals(bool[] ba)
        {
            if (ba == null || ba.Length == 0) return 0;
            int count = 0;
            for (int i = 0; i < ba.Length; i++)
            {
                if (ba[i] == true) count++;
            }
            return count;
        }
        public static bool IsEvenParity(bool[] ba)
        {
            if (ba == null || ba.Length == 0) return true;
            uint parity = 0;
            for (int i = 0; i < ba.Length; i++)
            {
                if (ba[i] == true) parity += (uint)(i + 1);
            }
            //return isEven(parity);
            return (parity % 2 == 0);
        }

        public static void Test()
        {
            int m = 1;
            int n = 6;
            bool[] signal = new bool[n];
            for (int i = 0; i < 4; i++)
            {
                signal[i] = true;
                uint v = Decode(signal, Parity.None);
                System.Diagnostics.Debug.WriteLine("i = " + i + ", v = " + v);
                signal[i] = false;
            }

            //// encode/decode test
            //ushort numOfBits = 15;
            //Parity parity = Parity.Even;
            //uint min = 0;
            //uint max = MaxNumber(numOfBits, parity);

            //System.Diagnostics.Debug.WriteLine("NumOfBits: " + numOfBits);
            //DateTime t1 = DateTime.Now;

            //int evenCount = 0;
            ////uint v = 16384;
            ////for (int i = 0; i < 100; i++)
            //for (uint v = min; v <= max; v = v + 97)
            //{
            //    bool[] ba = Encode(v, numOfBits, parity);

            //    if (ba != null)
            //    {
            //        uint d = Decode(ba, parity);
            //        System.Diagnostics.Debug.Write(v + "  ");

            //        int parity1 = 0;
            //        for (int i = 0; i < ba.Length; i++)
            //        {
            //            if (ba[i] == true)
            //            {
            //                parity1 += (i + 1);
            //                System.Diagnostics.Debug.Write("+");
            //            }
            //            else
            //            {
            //                System.Diagnostics.Debug.Write("_");
            //            }
            //        }

            //        if (parity1 % 2 == 0)
            //        {
            //            System.Diagnostics.Debug.Write("  " + d + " Even");
            //            evenCount++;
            //        }
            //        else
            //        {
            //            System.Diagnostics.Debug.Write("  " + d + " Odd");
            //        }
            //    }
            //    System.Diagnostics.Debug.WriteLine("");
            //}

            //System.Diagnostics.Debug.WriteLine("numOfEven: " + evenCount + "; numOfOdd: " + (max - evenCount));
            //DateTime t2 = DateTime.Now;
            //TimeSpan ts = t2 - t1;
            //System.Diagnostics.Debug.WriteLine(ts);
        }

        public static bool[] encode2(int m, int n, int input, Parity parity)
        {
            int L = 3;

            int pulse1 = 0;
            int pulse2 = 1;
            int pulse3 = 2;
            int pulse4 = 3;
            int pulse5 = 4;
            int pulse6 = 5;

            int parityCounter = 0;

            bool[] signals = new bool[n];
            for (int i = 0; i < n; i++)
            {
                signals[i] = false;
            }

            if (m == 1)
            {
                if (input == 1)
                {
                    signals[0] = true;
                }
                else
                {
                    signals[1] = true;
                }
                return signals;
            }

            if (m == 2)
            {
                for (pulse1 = 0; pulse1 <= (n - 2 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 1 * L); pulse2++)
                    {
                        if (parity == Parity.None ||
                            parity == Parity.Even && (pulse1 + pulse2 + 2) % 2 == 0 ||
                            parity == Parity.Odd  && (pulse1 + pulse2 + 2) % 2 == 1)
                        {
                            parityCounter++;
                        }

                        if (input == parityCounter)
                        {
                            signals[pulse1] = true;
                            signals[pulse2] = true;
                            return signals;
                        }
                    }
                }
            }

            if (m == 3)
            {
                for (pulse1 = 0; pulse1 <= (n - 3 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 2 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 1 * L); pulse3++)
                        {
                            if (parity == Parity.None ||
                                parity == Parity.Even && (pulse1 + pulse2 + pulse3 + 3) % 2 == 0 ||
                                parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + 3) % 2 == 1)
                            {
                                parityCounter++;
                            }

                            if (input == parityCounter)
                            {
                                signals[pulse1] = true;
                                signals[pulse2] = true;
                                signals[pulse3] = true;
                                return signals;
                            }
                        }
                    }
                }
            }

            if (m == 4)
            {
                for (pulse1 = 0; pulse1 <= (n - 4 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 3 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 2 * L); pulse3++)
                        {
                            for (pulse4 = pulse3 + L; pulse4 <= (n - 1 * L); pulse4++)
                            {
                                if (parity == Parity.None ||
                                    parity == Parity.Even && (pulse1 + pulse2 + pulse3 + pulse4 + 4) % 2 == 0 ||
                                    parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + pulse4 + 4) % 2 == 1)
                                {
                                    parityCounter++;
                                }

                                if (input == parityCounter)
                                {
                                    signals[pulse1] = true;
                                    signals[pulse2] = true;
                                    signals[pulse3] = true;
                                    signals[pulse4] = true;
                                    return signals;
                                }
                            }
                        }
                    }
                }
            }

            if (m == 5)
            {
                for (pulse1 = 0; pulse1 <= (n - 5 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 4 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 3 * L); pulse3++)
                        {
                            for (pulse4 = pulse3 + L; pulse4 <= (n - 2 * L); pulse4++)
                            {
                                for (pulse5 = pulse4 + L; pulse5 <= (n - L); pulse5++)
                                {
                                    if (parity == Parity.None ||
                                        parity == Parity.Even && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + 5) % 2 == 0 ||
                                        parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + 5) % 2 == 1)
                                    {
                                        parityCounter++;
                                    }

                                    if (input == parityCounter)
                                    {
                                        signals[pulse1] = true;
                                        signals[pulse2] = true;
                                        signals[pulse3] = true;
                                        signals[pulse4] = true;
                                        signals[pulse5] = true;
                                        return signals;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (m == 6)
            {
                for (pulse1 = 0; pulse1 <= (n - 6 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 5 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 4 * L); pulse3++)
                        {
                            for (pulse4 = pulse3 + L; pulse4 <= (n - 3 * L); pulse4++)
                            {
                                for (pulse5 = pulse4 + L; pulse5 <= (n - 2 * L); pulse5++)
                                {
                                    for (pulse6 = pulse5 + L; pulse6 <= (n - L); pulse6++)
                                    {
                                        if (parity == Parity.None ||
                                            parity == Parity.Even && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + pulse6 + 6) % 2 == 0 ||
                                            parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + pulse6 + 6) % 2 == 1)
                                        {
                                            parityCounter++;
                                        }

                                        if (input == parityCounter)
                                        {
                                            signals[pulse1] = true;
                                            signals[pulse2] = true;
                                            signals[pulse3] = true;
                                            signals[pulse4] = true;
                                            signals[pulse5] = true;
                                            signals[pulse6] = true;
                                            return signals;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return null;
        }
        public static uint decode2(bool[] signals, Parity parity)
        {
            if (signals == null || signals.Length < 3 || signals.Length > 34) return 0;

            int L = 3;

            uint n = (uint)(signals.Length);
            uint m = 0;
            int[] pulses = new int[6];
            for (int j = 0; j < n; j++)
            {
                if (signals[j] == true)
                {
                    pulses[m] = j;
                    m++;
                }
            }
            if (m == 0) return 0;

            int pulse1 = 0;
            int pulse2 = 1;
            int pulse3 = 2;
            int pulse4 = 3;
            int pulse5 = 4;
            int pulse6 = 5;

            uint parityCounter = 1;

            pulse1 = 0;
            if (m == 1)
            {
                //if (signals[0] == true)
                //{
                //    parityCounter = 1;
                //}
                //else
                //{
                //    parityCounter = 2;
                //}
                //return parityCounter;

                for (pulse1 = 0; pulse1 <= (n - 1 * L); pulse1++)
                {
                    if (pulse1 == pulses[0])
                    {
                        return parityCounter;
                    }

                    if (parity == Parity.None ||
                        parity == Parity.Even && (pulse1 + 1) % 2 == 0 ||
                        parity == Parity.Odd && (pulse1 + 1) % 2 == 1)
                    {
                        parityCounter++;
                    }
                }
            }

            if (m == 2)
            {
                for (pulse1 = 0; pulse1 <= (n - 2 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 1 * L); pulse2++)
                    {
                        if (pulse1 == pulses[0] &&
                            pulse2 == pulses[1])
                        {
                            return parityCounter;
                        }

                        if (parity == Parity.None ||
                            parity == Parity.Even && (pulse1 + pulse2 + 2) % 2 == 0 ||
                            parity == Parity.Odd && (pulse1 + pulse2 + 2) % 2 == 1)
                        {
                            parityCounter++;
                        }
                    }
                }
            }

            if (m == 3)
            {
                for (pulse1 = 0; pulse1 <= (n - 3 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 2 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 1 * L); pulse3++)
                        {
                            if (pulse1 == pulses[0] &&
                                pulse2 == pulses[1] &&
                                pulse3 == pulses[2])
                            {
                                return parityCounter;
                            }

                            if (parity == Parity.None ||
                                parity == Parity.Even && (pulse1 + pulse2 + pulse3 + 3) % 2 == 0 ||
                                parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + 3) % 2 == 1)
                            {
                                parityCounter++;
                            }
                        }
                    }
                }
            }

            if (m == 4)
            {
                for (pulse1 = 0; pulse1 <= (n - 4 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 3 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 2 * L); pulse3++)
                        {
                            for (pulse4 = pulse3 + L; pulse4 <= (n - 1 * L); pulse4++)
                            {
                                if (pulse1 == pulses[0] &&
                                    pulse2 == pulses[1] &&
                                    pulse3 == pulses[2] &&
                                    pulse4 == pulses[3])
                                {
                                    return parityCounter;
                                }

                                if (parity == Parity.None ||
                                    parity == Parity.Even && (pulse1 + pulse2 + pulse3 + pulse4 + 4) % 2 == 0 ||
                                    parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + pulse4 + 4) % 2 == 1)
                                {
                                    parityCounter++;
                                }
                            }
                        }
                    }

                }
            }

            if (m == 5)
            {
                for (pulse1 = 0; pulse1 <= (n - 5 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 4 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 3 * L); pulse3++)
                        {
                            for (pulse4 = pulse3 + L; pulse4 <= (n - 2 * L); pulse4++)
                            {
                                for (pulse5 = pulse4 + L; pulse5 <= (n - L); pulse5++)
                                {
                                    if (pulse1 == pulses[0] &&
                                        pulse2 == pulses[1] &&
                                        pulse3 == pulses[2] &&
                                        pulse4 == pulses[3] &&
                                        pulse5 == pulses[4])
                                    {
                                        return parityCounter;
                                    }

                                    if (parity == Parity.None ||
                                        parity == Parity.Even && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + 5) % 2 == 0 ||
                                        parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + 5) % 2 == 1)
                                    {
                                        parityCounter++;
                                    }
                                }
                            }

                        }
                    }
                }
            }

            if (m == 6)
            {
                for (pulse1 = 0; pulse1 <= (n - 6 * L); pulse1++)
                {
                    for (pulse2 = pulse1 + L; pulse2 <= (n - 5 * L); pulse2++)
                    {
                        for (pulse3 = pulse2 + L; pulse3 <= (n - 4 * L); pulse3++)
                        {
                            for (pulse4 = pulse3 + L; pulse4 <= (n - 3 * L); pulse4++)
                            {
                                for (pulse5 = pulse4 + L; pulse5 <= (n - 2 * L); pulse5++)
                                {
                                    for (pulse6 = pulse5 + L; pulse6 <= (n - L); pulse6++)
                                    {
                                        if (pulse1 == pulses[0] &&
                                            pulse2 == pulses[1] &&
                                            pulse3 == pulses[2] &&
                                            pulse4 == pulses[3] &&
                                            pulse5 == pulses[4] &&
                                            pulse6 == pulses[5])
                                        {
                                            return parityCounter;
                                        }

                                        if (parity == Parity.None ||
                                            parity == Parity.Even && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + pulse6 + 6) % 2 == 0 ||
                                            parity == Parity.Odd && (pulse1 + pulse2 + pulse3 + pulse4 + pulse5 + pulse6 + 6) % 2 == 1)
                                        {
                                            parityCounter++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return 0;
        }
    }
}
