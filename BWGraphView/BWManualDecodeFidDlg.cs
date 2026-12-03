using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSXYPlot;
using BWNSDataset;
using BWNSUtility;
using BWNSDecodeSettings;
using BWNSMPTDecode;


namespace BWNSGraphView
{
    public partial class BWManualDecodeFidDlg : Form
    {
        private BWXYPlotManualDecode xyPlot;
        private BWDataset datasetCorrelated;
        // original decodePlot's plotSettings, carries curve display property, YAxis viewMin and viewMax
        // do not make any change to it
        public BWXYPlotSetting XYPlotSettings;
        public List<BWTelFid> TelFidList;

        private BWMPTDecode mptDecode;
        private double minPulseHeight;
        private List<BWDecodeResult> decodeResultList;

        private double timeSlot;
        private double selectedStartTime;
        private double selectedEndTime;

        // output
        //private BWEnumFid fid;
        //private double currentPosition;
        private int currentDecodeResultIndex;
        private BWDecodeResult currentDecodeResult;
        public BWDecodeResult CurrentDecodeResult
        {
            get { return currentDecodeResult; }
            set { currentDecodeResult = value; }
        }

        // currentPosition is restrict to [selectedStartTime - 2 * timeSlot, selectedStartTime + 4 * timeSlot]
        private double curPosStart;
        private double curPosEnd;
        private double[] signals;
        private List<BWDecodeResult> matchedFidList;

        public BWManualDecodeFidDlg(BWDataset datasetCorrelatedIn, BWMPTDecode mptDecodeIn, double startTime, double endTime)
        {
            InitializeComponent();

            datasetCorrelated = datasetCorrelatedIn;

            if (mptDecodeIn != null)
            {
                mptDecode = mptDecodeIn;
                minPulseHeight = mptDecode.DecodeSettings.MinPulseHeight;
                decodeResultList = mptDecode.DecodeResultList;
                timeSlot = mptDecode.TimeSlot;
            }

            selectedStartTime = startTime;
            selectedEndTime = endTime;
            //currentPosition = selectedStartTime - timeSlot;

            Control parentControl = this.splitContainer1.Panel1;
            Graphics g = null;
            Rectangle rect = parentControl.ClientRectangle;
            xyPlot = new BWXYPlotManualDecode(g, parentControl, rect);
        }

        private void BWManualDecodeFidDlg_Load(object sender, EventArgs e)
        {
            // initial plot
            BWXYPlotSetting plotSettings = xyPlot.XYPlotSettings;
            plotSettings.XAxis.ViewMin = selectedStartTime - 2;
            plotSettings.XAxis.ViewMax = selectedEndTime + 2;
            plotSettings.YAxis.ViewMin = XYPlotSettings.YAxis.ViewMin;
            plotSettings.YAxis.ViewMax = XYPlotSettings.YAxis.ViewMax;
            BWDisplayProperty dp = XYPlotSettings.GetDisplaySetting("Correlated Data");
            plotSettings.DisplayPropertyList.Add(dp);
            plotSettings.ShowMinorGrid = false;
            plotSettings.ShowMajorGrid = false;
            plotSettings.EnableLegend = false;

            double actualStartTime = findActualStartTime(selectedStartTime);
            xyPlot.SetPlotData(datasetCorrelated, timeSlot, selectedStartTime, selectedEndTime, actualStartTime);

            //fid = BWEnumFid.Unknown;
            //currentPosition = selectedStartTime - timeSlot;
            currentDecodeResult.Value = -1;
            currentDecodeResult.Quality = false;

            findSignals();
            //findMatchedFids();
            // try to look for matched Fid for all combinations of the signals
            if (signals == null) return;
            double [] signalsCopy = new double[signals.Length];
            Array.Copy(signals, signalsCopy, signals.Length);
            signals = new double[4];
            for (int i1 = 0; i1 < signalsCopy.Length - 3; i1++)
            {
                signals[0] = signalsCopy[i1];
                for (int i2 = i1 + 1; i2 < signalsCopy.Length - 2; i2++)
                {
                    if (i2 >= signalsCopy.Length) break;
                    signals[1] = signalsCopy[i2];
                    for (int i3 = i2 + 1; i3 < signalsCopy.Length - 1; i3++)
                    {
                        if (i3 >= signalsCopy.Length) break;
                        signals[2] = signalsCopy[i3];
                        for (int i4 = i3 + 1; i4 < signalsCopy.Length; i4++)
                        {
                            if (i4 >= signalsCopy.Length) break;
                            signals[3] = signalsCopy[i4];

                            findMatchedFids();
                        }
                    }
                }
            }

            addConfiguredFidList(signalsCopy);
            sortMatchedFidListByDeviation();
            refreshDisplay();
            if (listView1.Items.Count > 0)
            {
                listView1.Items[0].Selected = true;
            }
        }

        private void findSignals()
        {
            if (datasetCorrelated == null || datasetCorrelated.TotalRecords == 0) return;

            int totalRecords = 0;
            double[] data = null;
            datasetCorrelated.GetData(out totalRecords, out data);
            if (data == null || totalRecords == 0) return;
            int totalColumns = datasetCorrelated.TotalColumns;

            // find all maximum values
            List<int> indexList = new List<int>();
            BWMPTDecode.FindMudPulserSignals(data, selectedStartTime, selectedEndTime, indexList, minPulseHeight);
            int count = 0;
            while (indexList.Count == 0 && count < 20)
            {
                minPulseHeight *= 0.9;
                BWMPTDecode.FindMudPulserSignals(data, selectedStartTime, selectedEndTime, indexList, minPulseHeight);
                count++;
            }
            if (indexList.Count == 0)
            {
                //MessageBox.Show("No signals!");
                //String msg = ResourceManager.GetString("String_No_signals");
                String msg = MyStrings.String_No_signals;
                MessageBox.Show(msg);
                return;
            }
            double firstSignal = data[totalColumns * indexList[0]];
            curPosStart = firstSignal - 2 * timeSlot;
            curPosEnd = firstSignal + (CombinatorialEncoding.FidN - 2) * timeSlot;

            BWMPTDecode.FindExtremeValues(data, curPosStart, curPosEnd, indexList, true);

            if (indexList == null || indexList.Count < 4)
            {
                //MessageBox.Show("Too less signals!");
                //String msg = ResourceManager.GetString("String_Too_less_signals");
                String msg = MyStrings.String_Too_less_signals;
                MessageBox.Show(msg);
                return;
            }

            // do not remove any signals, just do all possible combinations
            // remove extra signals based on pulse heights
            //BWMPTDecode.RemoveExtraPointsBasedOnPulseHeight(data, curPosStart, curPosEnd, indexList, (int)(CombinatorialEncoding.FidM));
            //System.Diagnostics.Debug.Assert(indexList != null && indexList.Count == CombinatorialEncoding.FidM);

            signals = new double[indexList.Count];
            for (int i = 0; i < indexList.Count; i++)
            {
                double time = data[totalColumns * indexList[i]];
                signals[i] = time;
            }

            //curPosStart = signals[0] - 2 * timeSlot;
            // why change to 3 time slots? 
            // because sometime the position of pulse[0] is shifted, can be 3.
            curPosStart = signals[0] - 3 * timeSlot;
            curPosEnd = signals[0] + timeSlot;
        }

        // loop curPos from curPosStart to curPosEnd, calculate signals positions,
        // check if matches any fid
        private void findMatchedFids()
        {
            if (matchedFidList == null) matchedFidList = new List<BWDecodeResult>();
            double fidWindowSize = CombinatorialEncoding.FidN * timeSlot;
            //for (double curPos = curPosStart; curPos < curPosEnd; curPos += timeSlot / 10)
            // change 10 to 20 will allow the search more accurate
            for (double curPos = curPosStart; curPos < curPosEnd; curPos += timeSlot / 20)
            {
                // check if 4th signal is after curPos + fidWindowSize
                if (signals[CombinatorialEncoding.FidM-1] >= curPos + fidWindowSize) continue;

                // calculate signal indices: 1 to n
                int[] signalIndices = new int[signals.Length];
                for (int j = 0; j < signals.Length; j++)
                {
                    int slotIndex = BWMPTDecode.CalcSlotIndex(curPos, curPos + fidWindowSize, signals[j], timeSlot);
                    signalIndices[j] = slotIndex + 1;
                }

                // check if any fid matches some combination of found signals
                List<BWEnumFid> fidList = matchFids(signalIndices);
                if (fidList == null || fidList.Count == 0) continue;

                foreach (BWEnumFid fid in fidList)
                {
                    BWDecodeResult decodedResult = fid2DecodeResult(fid, curPos, fidWindowSize, signals);
                    matchedFidList.Add(decodedResult);
                }
            }
        }

        private void sortMatchedFidListByDeviation()
        {
            List<BWDecodeResult> sortedList = new List<BWDecodeResult>();
            if (matchedFidList == null || matchedFidList.Count <= 1) return;

            while (matchedFidList.Count > 0)
            {
                int k = findMinDeviation();
                if (k < 0) break;

                // check in sortedList to see if records with same fid exists
                int index = -1;
                for (int j = 0; j < sortedList.Count; j++)
                {
                    if (Math.Abs(sortedList[j].Value - matchedFidList[k].Value) < 1.0e-6)
                    {
                        index = j;
                        break;
                    }
                }

                if (index == -1)
                {
                    sortedList.Add(matchedFidList[k]);
                }
                else if (matchedFidList[k].Deviation < sortedList[index].Deviation)
                {
                    sortedList.RemoveAt(index);
                    sortedList.Add(matchedFidList[k]);
                }
                matchedFidList.RemoveAt(k);
            }

            matchedFidList = sortedList;
        }

        private void addConfiguredFidList(double[] signals)
        {   // add configured fid list
            if (TelFidList == null || TelFidList.Count == 0) return;

            foreach (BWTelFid telFid in TelFidList)
            {   // check if this Fid exists in matchedFidList
                bool found = false;
                foreach (BWDecodeResult dr in matchedFidList)
                {
                    int fid = (int)dr.Value;
                    if (fid == (int)telFid.Fid)
                    {
                        found = true;
                        break;
                    }
                }

                if (found == false)
                {
                    double actualStartTime = findActualStartTime(selectedStartTime);
                    BWDecodeResult decodedResult = fid2DecodeResult2(telFid.Fid, actualStartTime, CombinatorialEncoding.FidN * timeSlot, signals);
                    matchedFidList.Add(decodedResult);
                }
            }
        }

        private void refreshDisplay()
        {
            if (matchedFidList == null || matchedFidList.Count == 0) return;

            listView1.Items.Clear();

            foreach (BWDecodeResult decodeResult in matchedFidList)
            {
                int fid = (int)(decodeResult.Value);
                String fidName = ((BWEnumFid)fid).ToString();
                fidName = String.Format("{0} {1}", fid, fidName);
                ListViewItem item = new ListViewItem(fidName.ToString());

                String str = String.Empty;
                if (decodeResult.PulseLocations != null)
                {
                    for (int j = 0; j < decodeResult.PulseLocations.Length; j++)
                    {
                        if (j == 0 && decodeResult.IsFid == true) str += decodeResult.PulseLocations[j];
                        else str += decodeResult.PulseLocations[j] + 1;

                        if (j < decodeResult.PulseLocations.Length - 1) str += ", ";
                    }
                }
                item.SubItems.Add(str);

                str = String.Empty;
                if (decodeResult.PulseOffsets != null)
                {
                    for (int j = 0; j < decodeResult.PulseOffsets.Length; j++)
                    {
                        str += decodeResult.PulseOffsets[j].ToString("F2");
                        if (j < decodeResult.PulseOffsets.Length - 1) str += ", ";
                    }
                    item.SubItems.Add(str);
                }

                item.SubItems.Add(decodeResult.Deviation.ToString("F2"));

                listView1.Items.Add(item);
            }
        }

        private List<BWEnumFid> matchFids(int[] pulses)
        {
            List<BWEnumFid> fidList = new List<BWEnumFid>();

            // pulses[0] must be 1 or 2
            //if (pulses[0] != 1 && pulses[0] != 2) return fidList;
            // for some realtime project, the position of pulse[0] is shifted, can be 3.
            // include more Fids, let user pick
            if (pulses[0] != 1 && pulses[0] != 2 && pulses[0] != 3) return fidList;

            // check slots in pulses[1] to pulses[m]
            if (checkSlots(6, 9, 18, pulses) == true) fidList.Add((BWEnumFid)0);
            if (checkSlots(6, 11, 18, pulses) == true) fidList.Add((BWEnumFid)1);
            if (checkSlots(6, 15, 18, pulses) == true) fidList.Add((BWEnumFid)2);
            if (checkSlots(6, 9, 16, pulses) == true) fidList.Add((BWEnumFid)3);
            if (checkSlots(8, 11, 16, pulses) == true) fidList.Add((BWEnumFid)4);
            if (checkSlots(8, 13, 18, pulses) == true) fidList.Add((BWEnumFid)5);
            if (checkSlots(8, 13, 16, pulses) == true) fidList.Add((BWEnumFid)6);
            if (checkSlots(10, 13, 18, pulses) == true) fidList.Add((BWEnumFid)7);
            if (checkSlots(6, 11, 14, pulses) == true) fidList.Add((BWEnumFid)8);
            if (checkSlots(10, 15, 18, pulses) == true) fidList.Add((BWEnumFid)9);
            if (checkSlots(6, 9, 14, pulses) == true) fidList.Add((BWEnumFid)10);
            if (checkSlots(6, 13, 18, pulses) == true) fidList.Add((BWEnumFid)11);
            if (checkSlots(8, 15, 18, pulses) == true) fidList.Add((BWEnumFid)12);
            if (checkSlots(6, 11, 16, pulses) == true) fidList.Add((BWEnumFid)13);
            if (checkSlots(6, 13, 16, pulses) == true) fidList.Add((BWEnumFid)14);
            if (checkSlots(8, 11, 18, pulses) == true) fidList.Add((BWEnumFid)15);

            return fidList;
        }
        private int findMinDeviation()
        {
            if (matchedFidList == null || matchedFidList.Count == 0) return -1;

            int indexMin = 0;
            double min = matchedFidList[0].Deviation;
            for (int k = 1; k < matchedFidList.Count; k++)
            {
                if (matchedFidList[k].Deviation < min)
                {
                    indexMin = k;
                    min = matchedFidList[k].Deviation;
                }
            }

            return indexMin;
        }
        private bool checkSlots(int s1, int s2, int s3, int[] pulses)
        {
            bool found1 = false;
            bool found2 = false;
            bool found3 = false;
            for (int j = 1; j < pulses.Length; j++)
            {
                if (pulses[j] == s1) found1 = true;
                if (pulses[j] == s2) found2 = true;
                if (pulses[j] == s3) found3 = true;
            }

            return (found1 == true && found2 == true && found3 == true);
        }
        // use signals calculate PulseLocations and PulseOffsets
        private BWDecodeResult fid2DecodeResult(BWEnumFid fid, double startTime, double fidWindowSize, double[] signals)
        {
            BWDecodeResult decodedResult = new BWDecodeResult();

            decodedResult.Time = BWMPTDecode.SignalStartTime.AddSeconds(startTime - 0);
            decodedResult.StartTime = startTime;
            decodedResult.EndTime = startTime + fidWindowSize;

            decodedResult.IsFid = true;
            decodedResult.Name = BWDecodeSettings.FidName(fid);
            decodedResult.Value = (int)fid;
            decodedResult.Parity = Parity.None.ToString();
            decodedResult.Quality = (fid != BWEnumFid.Unknown);            // no parity check, check if 0 <= rawValue <= 15
            decodedResult.M = (ushort)(CombinatorialEncoding.FidM);
            decodedResult.N = (ushort)(CombinatorialEncoding.FidN);
            decodedResult.RawValue = (uint)(decodedResult.Value);
            decodedResult.BitStream = BWNSUtility.BWConverter.UintToBinaryString(decodedResult.RawValue, 7);

            decodedResult.PulseLocations = new ushort[CombinatorialEncoding.FidM];
            decodedResult.PulseOffsets = new float[CombinatorialEncoding.FidM];

            for (int j = 0; j < signals.Length; j++)
            {
                int slotIndex = BWMPTDecode.CalcSlotIndex(startTime, startTime + fidWindowSize, signals[j], timeSlot);
                decodedResult.PulseLocations[j] = (ushort)slotIndex;
                if (j == 0) decodedResult.PulseLocations[j] = 1;

                if (j == 0)
                {
                    //decodedResult.PulseOffsets[j] = (float)((signals[j] - timeSlot * (slotIndex + 0.0)) / timeSlot);   // -0.50 to 0.50
                    decodedResult.PulseOffsets[j] = 0;
                }
                else
                {
                    decodedResult.PulseOffsets[j] = (float)((signals[j] - startTime - timeSlot * (slotIndex + 0.5)) / timeSlot);   // -0.50 to 0.50
                }
            }

            return decodedResult;
        }
        // use fid to calculate PulseLocations, signals to calculate PulseOffsets
        private BWDecodeResult fid2DecodeResult2(BWEnumFid fid, double startTime, double fidWindowSize, double[] signals)
        {
            BWDecodeResult decodedResult = new BWDecodeResult();

            decodedResult.Time = BWMPTDecode.SignalStartTime.AddSeconds(startTime - 0);
            decodedResult.StartTime = startTime;
            decodedResult.EndTime = startTime + fidWindowSize;

            decodedResult.IsFid = true;
            decodedResult.Name = BWDecodeSettings.FidName(fid);
            decodedResult.Value = (int)fid;
            decodedResult.Parity = Parity.None.ToString();
            decodedResult.Quality = (fid != BWEnumFid.Unknown);            // no parity check, check if 0 <= rawValue <= 15
            decodedResult.M = (ushort)(CombinatorialEncoding.FidM);
            decodedResult.N = (ushort)(CombinatorialEncoding.FidN);
            decodedResult.RawValue = (uint)(decodedResult.Value);
            decodedResult.BitStream = BWNSUtility.BWConverter.UintToBinaryString(decodedResult.RawValue, 7);

            decodedResult.PulseLocations = new ushort[CombinatorialEncoding.FidM];
            decodedResult.PulseOffsets = new float[CombinatorialEncoding.FidM];

            bool[] b = CombinatorialEncoding.EncodeFid(fid);
            int count = 0;
            for (int i = 0; i < b.Length; i++)
            {
                if (b[i] == true && count < decodedResult.PulseLocations.Length)
                {
                    decodedResult.PulseLocations[count] = (ushort)(i);
                    if (count == 0) decodedResult.PulseLocations[count] = 1;
                    count++;
                }
            }
            for (int j = 0; j < decodedResult.PulseOffsets.Length; j++)
            {
                int slotIndex = decodedResult.PulseLocations[j];

                if (j == 0)
                {
                    //decodedResult.PulseOffsets[j] = (float)((signals[j] - timeSlot * (slotIndex + 0.0)) / timeSlot);   // -0.50 to 0.50
                    decodedResult.PulseOffsets[j] = 0;
                }
                else
                {
                    double min = Math.Abs((signals[0] - startTime - timeSlot * (slotIndex + 0.5)) / timeSlot);
                    int index = 0;
                    for (int k = 1; k < signals.Length; k++)
                    {
                        double offset = (signals[k] - startTime - timeSlot * (slotIndex + 0.5)) / timeSlot;
                        if (Math.Abs(offset) < min)
                        {
                            index = k;
                            min = Math.Abs(offset);
                        }
                    }

                    decodedResult.PulseOffsets[j] = (float)((signals[index] - startTime - timeSlot * (slotIndex + 0.5)) / timeSlot);   // -0.50 to 0.50 ?
                }
            }

            return decodedResult;
        }

        private void Panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (xyPlot == null) return;

            xyPlot.Graphics = e.Graphics;

            xyPlot.Draw();
        }

        private int findDecodeResultIndex()
        {
            if (decodeResultList == null || decodeResultList.Count == 0) return 0;

            for (int i = 0; i < decodeResultList.Count; i++)
            {
                if (Math.Abs(decodeResultList[i].StartTime - currentDecodeResult.StartTime) < 1.2 * timeSlot)
                {
                    return i;
                }
            }

            //return -1;
            return 0;
        }

        private double findActualStartTime(double selectedStartTime)
        {
            if (mptDecode != null && mptDecode.DataStartTime >= 0)
            {   // check if selectedStartTime is close to mptDecode.DataStartTime
                if (Math.Abs(mptDecode.DataStartTime - selectedStartTime) < 4 * timeSlot) return mptDecode.DataStartTime;
            }

            if (decodeResultList == null || decodeResultList.Count == 0) return -1;

            int index = 0;
            double min = Math.Abs(decodeResultList[0].StartTime - selectedStartTime);
            for (int i = 0; i < decodeResultList.Count; i++)
            {
                if (Math.Abs(decodeResultList[i].StartTime - selectedStartTime) < min)
                {
                    index = i;
                    min = Math.Abs(decodeResultList[i].StartTime - selectedStartTime);
                }
            }

            if (Math.Abs(decodeResultList[decodeResultList.Count - 1].EndTime - selectedStartTime) < min)
            {   // compare with last endTime
                return decodeResultList[decodeResultList.Count - 1].EndTime;
            }
            else return decodeResultList[index].StartTime;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (currentDecodeResult.Value >= 0 && currentDecodeResult.Quality == true)
            {
                currentDecodeResultIndex = findDecodeResultIndex();
                if (currentDecodeResultIndex >= 0 && currentDecodeResultIndex < decodeResultList.Count)
                {
                    decodeResultList.RemoveRange(currentDecodeResultIndex, decodeResultList.Count - currentDecodeResultIndex);
                    decodeResultList.Insert(currentDecodeResultIndex, currentDecodeResult);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices == null || listView1.SelectedIndices.Count == 0) return;

            int index = listView1.SelectedIndices[0];
            currentDecodeResult = matchedFidList[index];

            xyPlot.DecodeResult = currentDecodeResult;
            this.splitContainer1.Panel1.Invalidate();
        }

        private void checkBoxRestrict_CheckedChanged(object sender, EventArgs e)
        {
            // not implemented yet
        }
    }
}
