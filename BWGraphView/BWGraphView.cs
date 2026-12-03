using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.Serialization;
using System.IO;
using System.Data;

using BWNSDataset;
using BWNSUtility;
using BWNSXYPlot;
using BWNSDB;
using BWNSMPTDecode;
using BWNSDecodeSettings;
using BWNSDsp;
using BWNSRtTables;
using BWNSProject;
using BWNSPhysicalTools;
using BWNSLWDData;          // for class BWResData

///
///     Number  Date        Developer   Update
///     1       12/17/2012  Andy        if deleted curve is MergedTimeDepth and current run>0, delete both data of MergedTimeDepth & TimeDepthDataset 
///     2       2/1/2013    SW          rename L12P to H34P when T1 and T2 fails 
///     3       2/4/2013    lzhao       add the function updateFromDataset() when user choose onbottom or isbad updating Merged time depth dataset
///     4       2/5/2013    SW          modify ApplyChange() 
///     5       2/6/2013    SW          IntHTFDiff is dedcut from BHA tool now, but calculated HTF and MTF have to deducted here 
///     6       2/8/2013    SW          ApplyDepthSystem() returns 4 columns datasets if timeDepthDataset has 4 columns, modification is in DepthMatch() 
///     7       2/11/2013   SW          Delete previous data from datasetRaw, etc to prevent memory full
///     8       2/12/2013   SW          Delete Mwd plot
///     9       3/27/2013   SW          Add BWGraphViewDirRes
///     10      4/9/2013    lzhao       only show rotatingFIds,NRLowIncFids and NRHighIncFids in BWManualDecodeFidDlg
///     11      4/10/2013   SW          update SeparateDecodedResults() to handle DirRes data
///     12      4/11/2013   SW          create BWLWDDatasetFactory class, move all codes of creating LWD datasets in the new class
///     13      5/23/2013   SW          Change CreateBoreholeCorrectionObject() to parameterless, add calls to it if the object is null
///     14      5/23/2013   SW          Instead having Phase/Attenuation convert back from CT dataset, Borehole Correction is now using Phase/Attenuation directly from those datasets 
///     15      6/17/2013   YL          Fix unable to delete all entries in the datagridview: comment out data == null in ApplyChange() and SetDataGridViewData()
///     16      6/17/2013   YL          Remove multiple event subscriptions for RowsDeleted in Load(); only one subscripition allowed
///     17      6/25/2013   SW          Resistivity calibration is moved from CT and BC curves to Phase/Attenuation 
///     18      11/17/2013  SW          set order = 64 + 1 back to original 
///     19      11/21/2013  SW          add IsDirResDataUpdated in gvDecode to control when DirResDlg to update 

namespace BWNSGraphView
{
    public enum BWGraphMouseMode
    {
        // View
        None,
        Zoom,
        Pan,
        Select,

        // Move boundary
        MoveBoundary,
        MovePlot,
    };

    public enum BWGraphMouseModeGroup
    {
        MouseGroupTarget,
        MouseGroupMarkerBed,
        MouseGroupGMP,
        MouseGroupDipPick,
        MouseGroupOther,
    };

    public enum BWRTErr
    {
        None = 0,
        Mwd = 1,
        T1ORT2 = 2,
        T1AndT2 = 3,
    };

    [Serializable]
    public class BWGraphView
    {
        [NonSerialized]
        public Control ParentControl;
        [NonSerialized]
        public Graphics Graphics;
        [NonSerialized]
        public Rectangle ClientRectangle;

        [NonSerialized]
        public int TotalXYPlots;
        [NonSerialized]
        protected BWXYPlot[] xyPlots;
        [NonSerialized]
        public List<BWDataset> DatasetList;

        // mouse
        public BWGraphMouseMode MouseMode;

        [NonSerialized]
        public Point PtMouseStart;
        [NonSerialized]
        public Point PtMouseEnd;

        public bool ReDraw;

        // for implementing:
        // 1.   CTRL + mouse move ---> Pan
        // 2.   SHIFT + mouse move ---> Zoom
        // and
        // 3.   Move plot boundary
        [NonSerialized]
        protected BWGraphMouseMode savedMouseMode;
        [NonSerialized]
        protected bool temporaryMode;

        //// events
        //public event BWEvent MouseDownOnWellPath;
        //public event BWEvent MouseUpOnWellPath;
        //public event BWEvent MouseMoveOnWellPath;

        public BWGraphView()
        {
            ParentControl = null;
            Graphics = null;
            ClientRectangle = Rectangle.Empty;
            ClientRectangle.Size = Size.Empty;

            initializeView();
        }

        public BWGraphView(Control parentControl)
        {
            ParentControl = parentControl;
            Graphics = parentControl.CreateGraphics();
            ClientRectangle = parentControl.ClientRectangle;
            //ClientRectangle.Size = new Size(ClientRectangle.Width, ClientRectangle.Height - 22);

            initializeView();
        }

        private void initializeView()
        {
            DatasetList = new List<BWDataset>();

            MouseMode = BWGraphMouseMode.None;
            PtMouseStart = Point.Empty;
            PtMouseEnd = Point.Empty;

            ReDraw = true;

            temporaryMode = false;
            savedMouseMode = BWGraphMouseMode.None;
        }

        public virtual void Load()
        {
        }

        public virtual void ReLoad()
        {
        }

        public virtual void Paint(object sender, PaintEventArgs e)
        {
            // update Graphics and ClientRectangle
            //Graphics = e.Graphics;

            // update XYPlots' Graphics
            foreach (BWXYPlot plot in xyPlots) plot.Graphics = Graphics;

            Draw();
        }

        public virtual void Resize()
        {
            // update Graphics and ClientRectangle
            Graphics = ParentControl.CreateGraphics();
            ClientRectangle = ParentControl.ClientRectangle;
            ClientRectangle.Size = new Size(ClientRectangle.Width, ClientRectangle.Height);

            // update XYPlots' Graphics
            foreach (BWXYPlot plot in xyPlots) plot.Graphics = Graphics;

            // re-arrange XYPlots
            layoutPlots();

            // update XYPlots' ClientRectangle
            foreach (BWXYPlot plot in xyPlots) plot.CalculateClientRectangle();
        }

        public virtual void Draw()
        {
            if (ReDraw == false) return;

            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot.Visible == true)
                {
                    //plot.Graphics = Graphics;
                    plot.Draw();
                }
            }
        }

        public virtual void FullView()
        {
            if (xyPlots == null) return;

            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot == null) continue;
                plot.FullView();
            }

            RefreshPlots();
        }

        public virtual void RefreshPlots()
        {
            ParentControl.Invalidate();
        }

        public virtual void Save()
        {
        }

        public virtual void DatasetListChanged()
        {
        }

        public virtual void OnMouseDown(MouseEventArgs e)
        {
            BWGraphMouseMode mouseMode = MouseMode;
            if (Control.ModifierKeys == Keys.Shift)
            {
                mouseMode = BWGraphMouseMode.Zoom;
            }
            else if (Control.ModifierKeys == Keys.Control)
            {
                mouseMode = BWGraphMouseMode.Pan;
            }

            if (e.Button == MouseButtons.Left)
            {
                PtMouseStart = e.Location;
                PtMouseEnd = PtMouseStart;

                switch (mouseMode)
                {
                    case BWGraphMouseMode.None:
                        DrawReversibleCrossLines(PtMouseStart);
                        break;

                    default:
                        break;
                }
            }
            else
            {
                PtMouseStart = e.Location;
            }
        }

        public virtual void OnMouseUp(MouseEventArgs e)
        {
            using (new WaitCursor())
            {
                BWGraphMouseMode mouseMode = MouseMode;
                if (Control.ModifierKeys == Keys.Shift)
                {
                    mouseMode = BWGraphMouseMode.Zoom;
                }
                else if (Control.ModifierKeys == Keys.Control)
                {
                    mouseMode = BWGraphMouseMode.Pan;
                }

                if (e.Button == MouseButtons.Left)
                {
                    PtMouseEnd = e.Location;

                    BWXYPlot xyPlot = GetXYPlot(PtMouseStart);
                    if (xyPlot != null)
                    {
                        switch (mouseMode)
                        {
                            case BWGraphMouseMode.Zoom:
                                if (PtMouseStart != Point.Empty)
                                {
                                    xyPlot.Zoom(PtMouseStart, PtMouseEnd);
                                    DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                                    this.ParentControl.Invalidate();
                                }
                                break;

                            case BWGraphMouseMode.Pan:
                                if (PtMouseStart != Point.Empty)
                                {
                                    xyPlot.Pan(PtMouseStart, PtMouseEnd);
                                    //DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                                    DrawReversibleLine(PtMouseStart, PtMouseEnd);
                                    this.ParentControl.Invalidate();
                                }
                                break;

                            case BWGraphMouseMode.Select:
                                Select(xyPlot, PtMouseStart, PtMouseEnd);
                                DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                                this.ParentControl.Invalidate();
                                break;

                            case BWGraphMouseMode.None:
                                DrawReversibleCrossLines(PtMouseEnd);
                                break;

                            default:
                                break;
                        }
                    }
                    PtMouseStart = Point.Empty;
                    PtMouseEnd = Point.Empty;
                }

            }
        }

        public virtual void OnMouseMove(MouseEventArgs e)
        {
            Point ptCurrent = e.Location;
            if (ptCurrent == PtMouseStart) return;
            //if (Math.Abs(ptCurrent.X - PtMouseStart.X) <= 2 &&
            //    Math.Abs(ptCurrent.Y - PtMouseStart.Y) <= 2) return;

            BWGraphMouseMode mouseMode = MouseMode;
            if (Control.ModifierKeys == Keys.Shift)
            {
                mouseMode = BWGraphMouseMode.Zoom;
            }
            else if (Control.ModifierKeys == Keys.Control)
            {
                mouseMode = BWGraphMouseMode.Pan;
            }

            // Check if the left mouse button is pressed.
            if (e.Button == MouseButtons.Left)
            {
                switch (mouseMode)
                {
                    case BWGraphMouseMode.Zoom:
                        // erase previous rectangle
                        DrawReversibleRectangle(PtMouseStart, PtMouseEnd);

                        // draw new rectangle
                        DrawReversibleRectangle(PtMouseStart, ptCurrent);
                        break;

                    case BWGraphMouseMode.Pan:
                        // erase previous rectangle
                        //DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                        DrawReversibleLine(PtMouseStart, PtMouseEnd);

                        // draw new rectangle
                        //DrawReversibleRectangle(PtMouseStart, ptCurrent);
                        DrawReversibleLine(PtMouseStart, ptCurrent);
                        break;

                    case BWGraphMouseMode.Select:
                        // erase previous rectangle
                        DrawReversibleRectangle(PtMouseStart, PtMouseEnd);

                        // draw new rectangle
                        DrawReversibleRectangle(PtMouseStart, ptCurrent);
                        break;

                    case BWGraphMouseMode.None:
                        BWXYPlot xyPlot = GetXYPlot(PtMouseStart);
                        if (xyPlot != null)
                        {
                            // erase previous cross lines
                            DrawReversibleCrossLines(PtMouseEnd);

                            // draw new cross lines
                            DrawReversibleCrossLines(ptCurrent);
                        }
                        break;

                    default:
                        break;
                }
            }

            PtMouseEnd = ptCurrent;
        }

        public virtual void OnMouseWheel(MouseEventArgs e)
        {
            int delta = e.Delta;
            Point pt = new Point(e.Location.X - this.ParentControl.Left, e.Location.Y - this.ParentControl.Top);
            BWXYPlot xyPlot = GetXYPlot(pt);
            if (xyPlot != null)
            {
                xyPlot.Zoom(delta);
                this.ParentControl.Invalidate();
            }
        }

        public virtual void OnKeyUp(KeyEventArgs e)
        {
            //if (e.Control == true)
            //{   // CTRL key is down
            //    temporaryMode = true;
            //    if (MouseMode != BWGraphMouseMode.Pan) savedMouseMode = MouseMode;
            //    MouseMode = BWGraphMouseMode.Pan;
            //System.Diagnostics.Debug.WriteLine("CTRL key down");
            //}
            //else if (e.Shift)
            //{   // SHIFT key is down
            //    temporaryMode = true;
            //    if (MouseMode != BWGraphMouseMode.Zoom) savedMouseMode = MouseMode;
            //    MouseMode = BWGraphMouseMode.Zoom;
            //}
            //else
            //{
            //}

        }

        public virtual void OnKeyDown(KeyEventArgs e)
        {
            //if (e.Control == true)
            //{   // CTRL key is down
            //    temporaryMode = true;
            //    if (MouseMode != BWGraphMouseMode.Pan) savedMouseMode = MouseMode;
            //    MouseMode = BWGraphMouseMode.Pan;
            //System.Diagnostics.Debug.WriteLine("CTRL key down");
            //}
            //else if (e.Shift)
            //{   // SHIFT key is down
            //    temporaryMode = true;
            //    if (MouseMode != BWGraphMouseMode.Zoom) savedMouseMode = MouseMode;
            //    MouseMode = BWGraphMouseMode.Zoom;
            //}
            //else
            //{
            //}

        }

        public virtual void Select(BWXYPlot xyPlot, Point ptStart, Point ptEnd)
        {
        }

        public virtual BWXYPlot GetXYPlot(Point pt)
        {
            BWXYPlot xyPlot = null;

            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot.Visible == true)
                {
                    Rectangle rect = new Rectangle(plot.Location, plot.Size);
                    if (rect.Contains(pt)) xyPlot = plot;
                }
            }

            return xyPlot;
        }

        public virtual void DrawReversibleCrossLines(Point point)
        {
            return;
        }

        protected virtual void layoutPlots()
        {
            // basic checking
            if (xyPlots == null || xyPlots.Length == 0) return;

            // useful variables
            int left = ClientRectangle.Left;
            int right = ClientRectangle.Right;
            int top = ClientRectangle.Top;
            int bottom = ClientRectangle.Bottom;
            int width = ClientRectangle.Width;
            int height = ClientRectangle.Height;

            int n = 0;
            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot.Visible == true) n++;
            }
            if (n == 0) return;

            int i = 0;
            foreach (BWXYPlot plot in xyPlots)
            {   // landscape
                xyPlots[i].Visible = true;
                xyPlots[i].Location = new Point(left, top + height * i / n);
                xyPlots[i].Size = new Size(width, height / n);
                //// portrait
                //xyPlots[i].Visible = true;
                //xyPlots[i].Location = new Point(left + width * i / n, top);
                //xyPlots[i].Size = new Size(width / n, height);
                i++;
            }
        }

        // plot related events, used to change view limits together
        protected void SubscribePlotEvents(BWXYPlot plot)
        {
            plot.ViewXChanged += new BWEvent(OnViewXChanged);
            plot.ViewYChanged += new BWEvent(OnViewYChanged);
        }
        protected void OnViewXChanged(object sender, BWEventArgs e)
        {
            BWXYPlot plot = (BWXYPlot)sender;
            if (plot == null) return;

            double minView = plot.XYPlotSettings.XAxis.ViewMin;
            double maxView = plot.XYPlotSettings.XAxis.ViewMax;

            foreach (BWXYPlot xyplot in xyPlots)
            {
                if (xyplot.ZoomX == false) continue;
                xyplot.XYPlotSettings.XAxis.ViewMin = minView;
                xyplot.XYPlotSettings.XAxis.ViewMax = maxView;
            }
        }
        protected void OnViewYChanged(object sender, BWEventArgs e)
        {
            BWXYPlot plot = (BWXYPlot)sender;
            if (plot == null) return;

            double minView = plot.XYPlotSettings.YAxis.ViewMin;
            double maxView = plot.XYPlotSettings.YAxis.ViewMax;

            foreach (BWXYPlot xyplot in xyPlots)
            {
                if (xyplot.ZoomY == false) continue;
                xyplot.XYPlotSettings.YAxis.ViewMin = minView;
                xyplot.XYPlotSettings.YAxis.ViewMax = maxView;
            }
        }

        public void ShowPlotSettingDialog()
        {
            Point location = this.PtMouseStart;
            BWXYPlot xyPlot = GetXYPlot(location);
            if (xyPlot != null)
            {
                BWXYPlotSettingDlg dlg = new BWXYPlotSettingDlg(xyPlot.XYPlotSettings, xyPlot);
                dlg.InitialDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                }
            }
        }

        protected void DrawReversibleRectangle(Point p1, Point p2)
        {
            if (p1 == p2) return;
            p1 = this.ParentControl.PointToScreen(p1);
            p2 = this.ParentControl.PointToScreen(p2);
            int left = Math.Min(p1.X, p2.X);
            int right = Math.Max(p1.X, p2.X);
            int top = Math.Min(p1.Y, p2.Y);
            int bottom = Math.Max(p1.Y, p2.Y);
            Rectangle rect = new Rectangle(left, top, right - left, bottom - top);
            Color color = Color.LightGray;
            //color.A = 0.5;
            //ControlPaint.DrawReversibleFrame(rect, color, FrameStyle.Dashed);
            ControlPaint.FillReversibleRectangle(rect, Color.Transparent);
        }

        protected void DrawReversibleLine(Point p1, Point p2)
        {
            if (p1 == p2) return;
            p1 = this.ParentControl.PointToScreen(p1);
            p2 = this.ParentControl.PointToScreen(p2);
            ControlPaint.DrawReversibleLine(p1, p2, Color.Transparent);
        }
    }

    public class BWGraphViewDecode : BWGraphView
    {
        // 1 plot, 1 listview
        //private BWXYPlotMudPulse rawDataPlot;
        private BWXYPlotMudPulse decodedPlot;
        private ListView listViewDecodeResult;

        //public BWXYPlotMudPulse RawDataPlot
        //{
        //    get { return rawDataPlot; }
        //    set { rawDataPlot = value; }
        //}
        public BWXYPlotMudPulse DecodedPlot
        {
            get { return decodedPlot; }
            set { decodedPlot = value; }
        }
        public ListView ListViewDecodeResult
        {
            get { return listViewDecodeResult; }
            set { listViewDecodeResult = value; }
        }

        public BWDecodeSettings DecodeSettings;

        private static BWMPTDecode mptDecode;
        public static BWEnumDecodingState DecodingState
        {
            get { return (mptDecode == null) ? BWEnumDecodingState.End : mptDecode.DecodingState; }
            set { if (mptDecode != null) mptDecode.DecodingState = value; }
        }
        public static DateTime SignalStartTime
        {
            get { return BWMPTDecode.SignalStartTime; }
            set { BWMPTDecode.SignalStartTime = value; }
        }
        // used to remember last position in SeparateDecodedResults()
        private double lastPosition;
        private BWRTErr sysErr;         // realtime SYSERRX
        private BWDirResTool dirResTool;   // dirRes tool
        public bool IsDirResDataUpdated;    // set true if 8 dirRes data received, dirResDlg will be updated

        // filter and correlator
        private const int samplingRate = 25;
        private BWFilter theFilter;
        private int order
        {
            get
            {
                //return (int)(64 * DecodeSettings.TimePulseWidth + 1);
                return 64 + 1;
            }
        }
        private BWCorrelator theCorrelator;

        // 3 datasets
        private BWDataset datasetRaw;
        private BWDataset datasetFiltered;
        private BWDataset datasetCorrelated;
        public BWDataset DatasetRaw
        {
            get { return datasetRaw; }
            set { datasetRaw = value; }
        }

        public BWDecodedRealtimeData RealtimeDecodedData;

        public BWEvent DecodedDataUpdated;
        public BWEvent DirResDataUpdated;
        public BWEvent DirResDataStarted;

        private double selectedStartTime;
        private double selectedEndTime;

        // if true, decode screen and decode result list will auto scroll
        public bool AutoScroll;

        public BWTwoPointDiff TwoPoints;

        public BWGraphViewDecode()
            : base()
        {
            initialPlots();

            mptDecode = null;
        }

        public BWGraphViewDecode(Control parentControl)
            : base(parentControl)
        {
            initialPlots();

            mptDecode = null;
        }

        /// <summary>
        /// Loads ALL data in a project into the graph view
        /// </summary>
        public override void Load()
        {
            //datasetRaw = null;
            ////datasetCorrelatedOrig = null;
            //if (DatasetList != null)
            //{
            //    foreach (BWDataset dataset in DatasetList)
            //    {
            //        if (dataset != null && dataset.Name == "Raw Data") datasetRaw = dataset;
            //        //else if (dataset != null && dataset.Name == "Filtered Data") datasetFiltered = dataset;
            //        //else if (dataset != null && dataset.Name == "Correlated Data") datasetCorrelated = dataset;
            //        //else if (dataset != null && dataset.Name == "Correlated Data Orig") datasetCorrelatedOrig = dataset;
            //    }
            //}
            datasetFiltered = new BWDataset();
            datasetFiltered.Name = "Filtered Data";
            datasetCorrelated = new BWDataset();
            datasetCorrelated.Name = "Correlated Data";

            //if (rawDataPlot.DatasetList == null) rawDataPlot.DatasetList = new List<BWDataset>();
            //rawDataPlot.DatasetList.Clear();
            //rawDataPlot.AddDataset(datasetRaw);
            ////rawDataPlot.AddDataset(datasetCorrelatedOrig);

            if (decodedPlot.DatasetList == null) decodedPlot.DatasetList = new List<BWDataset>();
            decodedPlot.DatasetList.Clear();
            decodedPlot.AddDataset(datasetRaw);
            decodedPlot.AddDataset(datasetFiltered);
            decodedPlot.AddDataset(datasetCorrelated);
            //decodedPlot.AddDataset(datasetCorrelatedOrig);

            int totalRecords = 0;
            double[] data = null;
            if (datasetCorrelated != null) datasetCorrelated.GetData(out totalRecords, out data);

            //if (mptDecode == null) 
            mptDecode = new BWMPTDecode(data, DecodeSettings);
            //rawDataPlot.MPTDecode = mptDecode;
            //decodedPlot.MPTDecode = mptDecode;
        }

        # region Decoding
        public void InitialDecode()
        {
            if (mptDecode == null) return;
            mptDecode.InitialDecode();
            if (BWMPTDecode.SignalStartTime == DateTime.MinValue)
            {
                BWMPTDecode.SignalStartTime = DateTime.Now;

                String debugMsg = "Info: BWGraphViewDecode::InitialDecode(): Decode signal start time is changed to: " + BWMPTDecode.SignalStartTime;
                BWUtility.DebugLog(debugMsg);
            }

            datasetFiltered.ClearData();
            datasetCorrelated.ClearData();
            listViewDecodeResult.Items.Clear();

            createFilterCorrelator();

            lastPosition = mptDecode.CurrentPosition;

            decodedPlot.XYPlotSettings.XAxis.ViewMax -= decodedPlot.XYPlotSettings.XAxis.ViewMin;
            decodedPlot.XYPlotSettings.XAxis.ViewMin = 0;
            decodedPlot.Draw();
        }

        public void Decode()
        {
            if (datasetRaw == null) return;

            if (FilterRawData() == false) return;

            if (datasetCorrelated == null || mptDecode == null) return;

            // reset encoded data
            if (datasetCorrelated != null)
            {
                double[] dataCorr = null;
                int totalRecords = 0;
                datasetCorrelated.GetData(out totalRecords, out dataCorr);
                if (dataCorr != null && totalRecords != 0)
                {
                    mptDecode.DataEncoded = dataCorr;
                }
            }

            mptDecode.DecodingState = BWEnumDecodingState.Start;
            while (mptDecode.DecodingState == BWEnumDecodingState.Start)
            {
                bool success = mptDecode.Decode();
                if (success == true)
                {   // decode success
                }
                else
                {   // asking if need to manually decoding
                    bool manualDecodingEnabled = false;
                    if (manualDecodingEnabled == true)
                    {   // manual decoding enabled, try manual decode
                        success = ManualDecoding();
                        if (success == true)
                        {   // manual decode success
                        }
                        else
                        {   // manual decode failed, move to next item
                            if (mptDecode.DecodingState != BWEnumDecodingState.Pause) mptDecode.NextPosition();
                        }
                    }
                    else
                    {   // manual decoding is not enabled, decode next item
                        if (mptDecode.DecodingState != BWEnumDecodingState.End)
                        {
                            if (mptDecode.CurrentDataType == BWEnumDecodeDataType.DataRate &&
                                mptDecode.CurrentPosition >= DecodeSettings.InitTimeDelay * 5)
                            {
                                mptDecode.DecodingState = BWEnumDecodingState.Pause;
                                return;
                            }

                            mptDecode.NextPosition();
                        }
                        else
                        {
                            addDecodeResults();
                            decodedPlotAutoScroll();
                            decodedPlot.Draw();
                            break;
                        }
                    }
                }

                addDecodeResults();
                decodedPlotAutoScroll();
                decodedPlot.Draw();
            }

            deletePreviousData();
        }

        public bool FilterRawData()
        {
            if (datasetRaw == null || datasetRaw.TotalRecords == 0) return false;

            int filterDelay = theFilter.Order / 2 / samplingRate + 1;
            int correlatorDelay = theCorrelator.Order / 2 / samplingRate + 1;
            double curPos = mptDecode.CurrentPosition;
            double maxPos = datasetRaw[datasetRaw.TotalRecords - 1, 0];
            if (maxPos - curPos < 5 + filterDelay + correlatorDelay) return false;

            // take current piece of the raw data to filter
            // contains data between [curPos + correlatorDelay - filterDelay, maxPos] of datasetRaw
            int totalRecords = 0;
            double[] data = null;
            datasetRaw.GetData(out totalRecords, out data);
            int startIndex = 0;
            for (int i = totalRecords - 1; i >= 0; i--)
            {
                if (data[datasetRaw.TotalColumns * i + 0] <= curPos + correlatorDelay - filterDelay)
                {
                    startIndex = i;
                    break;
                }
            }
            int totalNewRecords = totalRecords - startIndex;
            double[] newData = new double[totalNewRecords * 2];
            Array.Copy(data, startIndex * 2, newData, 0, totalNewRecords * 2);

            BWDataset dataset = new BWDataset();
            dataset.SetData(totalNewRecords, newData);
            dataset = filterRawData(dataset);

            if (dataset == null) return false;
            //dataset.DeleteDataByDepth(curPos - filterDelay, curPos);
            dataset.DeleteDataByDepth(maxPos - filterDelay, maxPos);
            if (datasetFiltered.GetData() == null)
            {
                List<BWDataPoint> dpList = new List<BWDataPoint>();
                datasetFiltered.SetData(dpList);
            }
            BWDatasetUtility.Merge(datasetFiltered.GetData(), dataset.GetData(), BWDataMergeOption.append, false, true);

            //datasetFiltered.DeleteData(0, datasetFiltered.TotalRecords - 1);
            //if (dataset != null && dataset.GetData() != null)
            //{
            //    foreach (BWDataPoint dp in dataset.GetData())
            //    {
            //        datasetFiltered.AppendData(dp);
            //    }
            //}

            // take current piece of the filtered data to correlator
            //dataset = new BWDataset(datasetFiltered);
            //if (curPos > filterDelay + correlatorDelay) dataset.DeleteDataByDepth(0, curPos - correlatorDelay);

            dataset = correlateFilteredData(dataset);
            if (dataset == null) return false;
            //dataset.DeleteDataByDepth(curPos, curPos + correlatorDelay);
            dataset.DeleteDataByDepth(maxPos - filterDelay - correlatorDelay, maxPos);
            if (datasetCorrelated.GetData() == null)
            {
                List<BWDataPoint> dpList = new List<BWDataPoint>();
                datasetCorrelated.SetData(dpList);
            }

            BWDatasetUtility.Merge(datasetCorrelated.GetData(), dataset.GetData(), BWDataMergeOption.append, false, true);
            //datasetCorrelated.DeleteDataByDepth(maxPos - filterDelay - correlatorDelay, maxPos);

            //datasetCorrelated.DeleteData(0, datasetCorrelated.TotalRecords - 1);
            //if (dataset != null && dataset.GetData() != null)
            //{
            //    foreach (BWDataPoint dp in dataset.GetData())
            //    {
            //        datasetCorrelated.AppendData(dp);
            //    }
            //}

            ////correlateFilteredDataTest();
            //decodedPlot.RemoveDataset("Filtered Data");
            //decodedPlot.RemoveDataset("Correlated Data");
            //decodedPlot.AddDataset(datasetFiltered);
            //decodedPlot.AddDataset(datasetCorrelated);

            //decodedPlot.Draw();

            return true;
        }
        private void createFilterCorrelator()
        {
            double pulseWidth = DecodeSettings.TimePulseWidth;
            theFilter = new BWFilter(pulseWidth);

            theCorrelator = new BWCorrelator(order, BWEnumCorrelatorType.TopHat);
        }
        private BWDataset filterRawData(BWDataset rawDataset)
        {
            if (rawDataset == null) return null;

            // sampling at 0.04 seconds
            //double samplingRate = 25;
            rawDataset.ReSamplingData(1.0 / samplingRate);

            double[] rawData2 = null;
            int totalRecords = 0;
            rawDataset.GetData(out totalRecords, out rawData2);
            if (rawData2 == null || totalRecords == 0) return null;

            double[] rawData = new double[totalRecords];
            for (int i = 0; i < totalRecords; i++)
            {
                rawData[i] = rawData2[2 * i + 1];
            }

            //bool useBWFilter = true;
            double[] firData = null;
            //int halfOrder = 80;
            //if (useBWFilter == false)
            //{
            //    double cutoffLowRate = 0.002 * samplingRate;
            //    double cutoffHighRate = 0.05 * samplingRate;
            //    //int order = (totalSamplingData -1)/2;
            //    Filter firFilter = Filter.CreateLowpass(ImpulseResponse.Finite, samplingRate, cutoffLowRate, halfOrder);
            //    //Filter firFilter = Filter.CreateBandpass(ImpulseResponse.Finite, samplingRate, cutoffLowRate, cutoffHighRate, halfOrder);
            //    firData = firFilter.ProcessSamples(rawData);
            //    ////// high pass
            //    ////firFilter = Filter.CreateHighpass(ImpulseResponse.Finite, samplingRate, cutoffHighRate, halfOrder);
            //    ////firData = firFilter.ProcessSamples(firData);
            //}
            //else
            //{
            //    double pulseWidth = DecodeSettings.TimePulseWidth;
            //    BWFilter filter = new BWFilter(pulseWidth);
            //    firData = filter.FilterSamples(rawData);
            //}

            firData = theFilter.FilterSamples(rawData);

            if (firData == null || firData.Length != totalRecords) return null;
            firData = filterWildData(firData);

            BWDataset filteredDataset = new BWDataset();
            filteredDataset.Name = "Filtered Data";

            double[] firData2 = new double[totalRecords * 2];
            //int shift = halfOrder / 2;
            //if (useBWFilter == true) shift = 0;
            for (int i = 0; i < firData.Length; i++)
            {
                firData2[i * 2] = rawData2[2 * i];
                if (i >= 0 && i < totalRecords)
                {
                    firData2[i * 2 + 1] = firData[i];
                }
                else
                {
                    firData2[i * 2 + 1] = 0;
                }
            }

            filteredDataset.SetData(totalRecords, firData2);

            return filteredDataset;
        }
        private BWDataset correlateFilteredData(BWDataset filteredDataset)
        {
            if (filteredDataset == null) return null;

            // sampling at 0.04 seconds
            //int samplingRate = 25;
            //int order = 64 + 1;

            // check to see if it is needed ??
            filteredDataset.ReSamplingData(1.0 / samplingRate);
            double[] filteredData2 = null;
            int totalFilteredRecords = 0;
            filteredDataset.GetData(out totalFilteredRecords, out filteredData2);
            if (filteredData2 == null || totalFilteredRecords == 0) return null;

            double[] filteredData = new double[totalFilteredRecords];
            for (int i = 0; i < totalFilteredRecords; i++)
            {
                filteredData[i] = filteredData2[2 * i + 1];
            }

            //BWCorrelator correlator = new BWCorrelator(order, BWEnumCorrelatorType.TopHat);
            double[] correlatedData = theCorrelator.ProcessSamples(filteredData);

            if (correlatedData == null) return null;
            //correlatedData = filterWildData(correlatedData);
            //correlatedData = scaleDataTo100(correlatedData);

            BWDataset correlatedDataset = new BWDataset();
            correlatedDataset.Name = "Correlated Data";

            double[] correlatedData2 = new double[totalFilteredRecords * 2];
            int shift = order / 2;
            int count = 0;
            for (int i = 0; i < totalFilteredRecords; i++)
            {
                if (i - shift >= 0 && i - shift < totalFilteredRecords - 1)
                {
                    correlatedData2[count * 2] = filteredData2[i * 2];
                    correlatedData2[count * 2 + 1] = correlatedData[i - shift];
                    count++;
                }
            }

            correlatedDataset.SetData(totalFilteredRecords, correlatedData2);

            return correlatedDataset;
        }
        private BWDataset correlateFilteredDataTest()
        {
            int samplingRate = 4;
            int totalSamplingPoints = 8;
            double T = (double)totalSamplingPoints / samplingRate;
            int n = 100;

            double[] x = new double[n];
            double[] x2 = new double[n * 2];

            int start = 3;
            BWCorrelator corTest = new BWCorrelator(totalSamplingPoints, BWEnumCorrelatorType.Triangle);
            for (int i = 0; i < n; i++)
            {
                double t = i / (samplingRate - 1.0) * T;

                if (i >= start && i < start + samplingRate)
                {
                    x[i] = corTest.Coeffcients[i - start];
                }

                x2[2 * i] = t;
                x2[2 * i + 1] = x[i];
            }

            BWCorrelator correlator = new BWCorrelator(samplingRate, BWEnumCorrelatorType.TopHat);
            double[] y = correlator.ProcessSamples(x);

            if (y == null) return null;

            BWDataset correlatedDataset = new BWDataset();
            correlatedDataset.Name = "Correlated Data";

            double[] y2 = new double[n * 2];
            int shift = 0;
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (i + shift >= 0 && i + shift < n)
                {
                    y2[count * 2] = x2[i * 2];
                    y2[count * 2 + 1] = y[i + shift];
                    count++;
                }
            }

            datasetCorrelated.SetData(n, y2);

            return datasetCorrelated;
        }
        // filter wild data to be average
        private double[] filterWildData(double[] data)
        {
            if (data == null || data.Length == 0) return null;


            double average = 0;
            for (int i = 0; i < data.Length; i++) average += data[i];
            average /= data.Length;

            double[] goodData = new double[data.Length];
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (Math.Abs(data[i] - average) < 0.5 * Math.Abs(average))
                {
                    goodData[count] = data[i];
                    count++;
                }
            }

            if (count > 0)
            {
                data = new double[count];
                Array.Copy(goodData, data, count);
            }

            return data;
        }
        private double[] scaleDataTo100(double[] data)
        {
            if (data == null || data.Length == 0) return null;

            double min = data[0];
            double max = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                if (data[i] < min) min = data[i];
                if (data[i] > max) max = data[i];
            }

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = 0 + (data[i] - min) / (max - min) * 100;
            }

            return data;
        }

        // true: manual decoding success, or ignore
        // false: pause decoding
        public bool ManualDecoding()
        {
            //bool isManualDecodingEnabled = false;
            //if (isManualDecodingEnabled == false)
            //{
            //    if (mptDecode.CurrentDataType == BWEnumDecodeDataType.Fid) return false;
            //    else return true;
            //}

            String msg = String.Empty;
            if (mptDecode.CurrentDataType == BWEnumDecodeDataType.Fid)
            {
                msg = "Fid signals can't be decoded, do you want to decode manually?";
            }
            else if (mptDecode.CurrentDataType == BWEnumDecodeDataType.Data)
            {
                msg = mptDecode.CurrentUftData.Name + " data signals can't be decoded, do you want to decode manually?";
            }

            if (MessageBox.Show(msg, "Manual Decoding", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                if (mptDecode.CurrentDataType == BWEnumDecodeDataType.Fid) return false;
                else return true;
            }

            BWMPTManualDecodeDlg dlg = new BWMPTManualDecodeDlg(decodedPlot.DatasetList, mptDecode);
            dlg.XYPlotSettings = decodedPlot.XYPlotSettings;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                return true;
            }

            return false;
        }
        private void addDecodeResults()
        {
            if (listViewDecodeResult == null ||
                mptDecode == null ||
                mptDecode.DecodeResultList == null ||
                mptDecode.DecodeResultList.Count == 0) return;

            int count = listViewDecodeResult.Items.Count;
            int count2 = mptDecode.DecodeResultList.Count;

            if (count2 == count) return;

            if (count2 < count)
            {
                listViewDecodeResult.Items.Clear();
                count = 0;
            }

            if (count2 > count)
            {
                for (int i = count; i < count2; i++)
                {
                    BWDecodeResult decodeResult = mptDecode.DecodeResultList[i];
                    ListViewItem item = new ListViewItem(decodeResult.Time.ToLongTimeString());
                    if (decodeResult.IsFid == true) item.ForeColor = Color.Green;
                    if (decodeResult.Quality == false) item.BackColor = Color.Yellow;

                    // SYSERRX color
                    if (String.Compare(decodeResult.Name, "SYSERRX", true) == 0)
                    {
                        if (decodeResult.Value == 1 || decodeResult.Value == 3) item.BackColor = Color.Red;
                        else if (decodeResult.Value == 2) item.BackColor = Color.Yellow;
                    }

                    item.SubItems.Add(decodeResult.Name);
                    String str = String.Format("{0:G4}", decodeResult.Value);
                    if (decodeResult.IsFid == true)
                    {
                        if (decodeResult.Value >= 0 && decodeResult.Value < 16) item.SubItems.Add(str);
                        else item.SubItems.Add("-1");
                    }
                    else
                    {
                        item.SubItems.Add(str);
                    }
                    item.SubItems.Add(decodeResult.Parity);
                    item.SubItems.Add(decodeResult.Quality ? "Good" : "Bad");
                    item.SubItems.Add(decodeResult.M + "/" + decodeResult.N);
                    str = String.Empty;
                    if (decodeResult.PulseLocations != null)
                    {
                        for (int j = 0; j < decodeResult.PulseLocations.Length; j++)
                        {
                            if (j == 0 && decodeResult.IsFid == true) str += decodeResult.PulseLocations[j];
                            else str += decodeResult.PulseLocations[j] + 1;

                            if (j < decodeResult.PulseLocations.Length - 1) str += ", ";
                        }
                        item.SubItems.Add(str);
                    }
                    if (decodeResult.IsFid == true)
                    {
                        if (decodeResult.RawValue >= 0 && decodeResult.RawValue < 16) item.SubItems.Add(decodeResult.RawValue.ToString());
                        else item.SubItems.Add("-1");
                    }
                    else
                    {
                        item.SubItems.Add(decodeResult.RawValue.ToString());
                    }
                    item.SubItems.Add(decodeResult.BitStream);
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

                    // do not add last invalid fid
                    if (i == count2 - 1 && decodeResult.IsFid == true && decodeResult.RawValue >= 16) continue;

                    listViewDecodeResult.Items.Add(item);
                }
            }

            if (listViewDecodeResult.Items.Count >= 1 && AutoScroll == true) listViewDecodeResult.EnsureVisible(listViewDecodeResult.Items.Count - 1);
        }
        # endregion

        public List<BWDataset> SeparateDecodedResults()
        {
            if (mptDecode == null || mptDecode.DecodeResultList == null || mptDecode.DecodeResultList.Count == 0) return null;
            // if Fid is unknown, do not put data in datasetList
            if (mptDecode.CurrentFid == BWEnumFid.Unknown) return null;

            // clear previous decoded data
            //RealtimeDecodedData.Initial();
            RealtimeDecodedData.LastUpdateTime = (int)BWConverter.DateTimeToSeconds(DateTime.Now);

            List<BWDataset> datasetList = new List<BWDataset>();
            BWDataset dataset = null;
            foreach (BWDecodeResult decodeResult in mptDecode.DecodeResultList)
            {
                if (decodeResult.StartTime < lastPosition - mptDecode.TimeSlot) continue;
                if (decodeResult.IsFid == true && decodeResult.Value == (int)BWEnumFid.CR)
                {   // request LWDSurface to open dirResDlg
                    if (DirResDataStarted != null)
                    {
                        BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
                        DirResDataStarted(this, be);
                    }
                }
                if (decodeResult.IsFid == true) continue;

                String name = decodeResult.Name;
                double time = decodeResult.StartTime;
                double value = decodeResult.Value;

                if (decodeResult.Quality == true)
                {   // update decoded realtime data
                    TimeSpan ts = decodeResult.Time - new DateTime(1970, 1, 1);

                    // SYSERRX
                    if (String.Compare(name, "SYSERRX", true) == 0)
                    {
                        sysErr = (BWRTErr)value;
                    }

                    // HTF/MTF correction
                    if (String.Compare(name, "HTFX", true) == 0 || String.Compare(name, "MTFX", true) == 0)
                    {   // the IntHTFDiff is deducted from BHA tool
                        value += DecodeSettings.SurfaceSettings.ExtHTFDiff;
                        value = value % 360;
                    }

                    // Azi correction
                    if (String.Compare(name, "AZNX", true) == 0 || String.Compare(name, "AZRX", true) == 0)
                    {
                        value = (value + DecodeSettings.AZICorr) % 360;
                    }

                    // Inc correction
                    if (String.Compare(name, "INNX0", true) == 0 || String.Compare(name, "INNX1", true) == 0 || String.Compare(name, "INRX", true) == 0)
                    {
                        value = (value + DecodeSettings.INCCorr) % 360;
                    }

                    if (mptDecode.CurrentFid == BWEnumFid.CR)
                    {   // dir res data
                        if (dirResTool == null) dirResTool = new BWDirResTool();
                        dirResTool.SetData(name, time, value);
                    }

                    RealtimeDecodedData.SetValue(name, (int)(ts.TotalSeconds), value);
                }

                String curveName = BWUftTelMemData.ConvertRTCurveName(name);

                if (sysErr == BWRTErr.T1AndT2)
                {   // in the case of both long transmitters fail, downhole system transmitts H34P instead of L12P
                    if (String.Compare(curveName, "L12P", true) == 0)
                    {
                        curveName = "H34P";
                        BWUftTelMemData.RTResCurveName1 = "H34P";
                    }
                }

                if (string.Compare(curveName, "HZ", true) == 0)
                {   // calculated HTF and MTF can't deduct IntHTFDiff from BHA tool, and have to deducted here
                    if (RealtimeDecodedData.INC_c > 5)
                    {
                        RealtimeDecodedData.HTF_c = (RealtimeDecodedData.HTF_c + DecodeSettings.HTFDiff) % 360;
                    }
                    else
                    {
                        RealtimeDecodedData.MTF_c = (RealtimeDecodedData.MTF_c + DecodeSettings.HTFDiff) % 360;
                    }
                }

                if (curveName == String.Empty ||
                    String.Compare(curveName, "GX", true) == 0 ||
                    String.Compare(curveName, "GY", true) == 0 ||
                    String.Compare(curveName, "GZ", true) == 0 ||
                    String.Compare(curveName, "HX", true) == 0 ||
                    String.Compare(curveName, "HY", true) == 0 ||
                    String.Compare(curveName, "HZ", true) == 0) continue;

                dataset = BWDatasetUtility.FindDatasetInList(curveName, datasetList);
                if (dataset == null)
                {
                    //dataset = new BWDataset();
                    //dataset.Name = curveName;
                    //dataset.DepthType = BWDepthType.typeTime;
                    //dataset.DepthUnit = EnumUnit.SECONDS.ToString();
                    //BWUftData uftData = BWUftTelMemData.FindUftDataInList(name, DecodeSettings.UftMptMemData.UftDataList);
                    //if (String.Compare(uftData.ToolName, "Mwd", true) == 0) dataset.DataType = BWDataType.typeDataMwd;
                    //else if (String.Compare(uftData.ToolName, "Gamma", true) == 0) dataset.DataType = BWDataType.typeDataGamma;
                    //else if (String.Compare(uftData.ToolName, "Resistivity", true) == 0) dataset.DataType = BWDataType.typeDataResistivity;
                    //else if (String.Compare(uftData.ToolName, "DirRes", true) == 0) dataset.DataType = BWDataType.typeDataDirRes;
                    //dataset.ValueUnit = decodeResult.Unit;

                    dataset = BWLWDDatasetFactory.CreateTimeDataset(name);
                    datasetList.Add(dataset);
                }

                if (decodeResult.Quality == true)
                {
                    if (dataset.DataType == BWDataType.typeDataDirRes)
                    {
                        if (dirResTool != null && dirResTool.GetData() != null)
                        {
                            double[] temp = dirResTool.GetData();
                            dataset.AppendData(new BWDataPoint(temp));
                            //String msg = String.Format("Info: BWGraphViewDecode::SeparateDecodedResults(): Append dirRes data");
                            //foreach (double d in temp) msg += "," + d.ToString("F2");
                            //BWUtility.DebugLog(msg);
                            IsDirResDataUpdated = true;
                        }
                    }
                    else
                    {
                        dataset.AppendData(new BWDataPoint(time, value));
                    }
                }
            }

            lastPosition = mptDecode.CurrentPosition;

            // send decoded data to realtime_Dlg
            if (DecodedDataUpdated != null)
            {
                BWEventArgs be = new BWEventArgs(BWEventNumber.Update);
                be.Time = RealtimeDecodedData.LastUpdateTime;
                be.Data = RealtimeDecodedData.DecodedData;
                DecodedDataUpdated(this, be);
            }

            return datasetList;
        }

        // plots related methods
        //public override void Resize()
        //{
        //    // update Graphics and ClientRectangle
        //    Graphics = ParentControl.CreateGraphics();
        //    ClientRectangle = ParentControl.ClientRectangle;
        //    ClientRectangle.Size = new Size(ClientRectangle.Width, ClientRectangle.Height);

        //    // update XYPlots' Graphics
        //    rawDataPlot.Graphics = Graphics;
        //    decodedPlot.Graphics = Graphics;

        //    // re-arrange XYPlots
        //    layoutPlots();

        //    // update XYPlots' ClientRectangle
        //    rawDataPlot.CalculateClientRectangle();
        //    decodedPlot.CalculateClientRectangle();
        //}
        public override void Draw()
        {
            if (ReDraw == false) return;

            if (mptDecode != null && mptDecode.DecodeSettings != null)
            {
                decodedPlot.SetDecodeData(mptDecode.DataEncoded, mptDecode.CurrentPosition, mptDecode.DataRateSignals, mptDecode.TimeSyncSignals,
                    mptDecode.DataRateSignalWindowSize, mptDecode.TimeSlot, mptDecode.DecodeResultList);

                decodedPlotAutoScroll();
            }

            //rawDataPlot.Draw();
            decodedPlot.Draw();
        }
        //public override void FullView()
        //{
        //    decodedPlot.AutoScale();
        //}
        //public override BWXYPlot GetXYPlot(Point pt)
        //{
        //    BWXYPlot xyPlot = null;

        //    if (rawDataPlot.Visible == true)
        //    {
        //        Rectangle rect = new Rectangle(rawDataPlot.Location, rawDataPlot.Size);
        //        if (rect.Contains(pt)) xyPlot = rawDataPlot;
        //    }

        //    if (decodedPlot.Visible == true)
        //    {
        //        Rectangle rect = new Rectangle(decodedPlot.Location, decodedPlot.Size);
        //        if (rect.Contains(pt)) xyPlot = decodedPlot;
        //    }

        //    return xyPlot;
        //}
        //public void ShowPlotSettingDialog()
        //{
        //    Point location = this.PtMouseStart;
        //    BWXYPlot xyPlot = GetXYPlot(location);
        //    if (xyPlot != null)
        //    {
        //        BWXYPlotSettingDlg dlg = new BWXYPlotSettingDlg(xyPlot.XYPlotSettings, xyPlot);
        //        dlg.InitialDialog();
        //        if (dlg.ShowDialog() == DialogResult.OK)
        //        {
        //        }
        //    }
        //}
        private void decodedPlotAutoScroll()
        {
            if ((mptDecode.DecodingState == BWEnumDecodingState.Start || mptDecode.DecodingState == BWEnumDecodingState.End) && AutoScroll == true)
            {
                // decodePlot reposition
                double min = decodedPlot.XYPlotSettings.XAxis.ViewMin;
                double max = decodedPlot.XYPlotSettings.XAxis.ViewMax;
                if (mptDecode.CurrentPosition >= min + (max - min) * 0.9)
                {
                    decodedPlot.XYPlotSettings.XAxis.ViewMin = mptDecode.CurrentPosition - 0.1 * (max - min);
                    decodedPlot.XYPlotSettings.XAxis.ViewMax = mptDecode.CurrentPosition + 0.9 * (max - min);
                }
            }
        }
        /// <summary>
        /// delete previous data to prevent memory full
        /// </summary>
        private void deletePreviousData()
        {
            int maxNumOfRecords = 2 * 3600 * 32;    // 4 hours, 1 hour = 3600 seconds, 1 second has 32 records
            if (datasetRaw.TotalRecords >= maxNumOfRecords)
            {
                datasetRaw.DeleteData(0, 3600 * 32);

                String msg = String.Format("Info: BWGraphViewDecode::deletePreviousData(): {0} records deleted.", 3600 * 32);
                BWUtility.DebugLog(msg);
                msg = String.Format("Info: BWGraphViewDecode::deletePreviousData(): datasetRaw: {0} records", datasetRaw.TotalRecords);
                BWUtility.DebugLog(msg);
            }
            if (datasetFiltered.TotalRecords >= maxNumOfRecords)
            {
                datasetFiltered.DeleteData(0, 3600 * 32);

                String msg = String.Format("Info: BWGraphViewDecode::deletePreviousData(): {0} records deleted.", 3600 * 32);
                BWUtility.DebugLog(msg);
                msg = String.Format("Info: BWGraphViewDecode::deletePreviousData(): datasetFiltered: {0} records", datasetFiltered.TotalRecords);
                BWUtility.DebugLog(msg);
            }
            if (datasetCorrelated.TotalRecords >= maxNumOfRecords)
            {
                datasetCorrelated.DeleteData(0, 3600 * 32);

                String msg = String.Format("Info: BWGraphViewDecode::deletePreviousData(): {0} records deleted.", 3600 * 32);
                BWUtility.DebugLog(msg);
                msg = String.Format("Info: BWGraphViewDecode::deletePreviousData(): datasetCorrelated: {0} records", datasetCorrelated.TotalRecords);
                BWUtility.DebugLog(msg);
            }
        }

        // initialPlots
        private void initialPlots()
        {
            createPlots();
            initialPlotSettings();
            layoutPlots();
        }
        private void createPlots()
        {
            // create and place plots
            // 1        decodedPlot
            TotalXYPlots = 1;
            xyPlots = new BWXYPlot[TotalXYPlots];
            for (int i = 0; i < TotalXYPlots; i++)
            {
                xyPlots[i] = new BWXYPlotMudPulse(Graphics, ParentControl, ClientRectangle);
            }

            //rawDataPlot = new BWXYPlotMudPulse(Graphics, ParentControl, ClientRectangle);
            decodedPlot = (BWXYPlotMudPulse)xyPlots[0];
        }
        private void initialPlotSettings()
        {
            // setup all axis names
            //rawDataPlot.XYPlotSettings.XAxis.Name = "Time";
            //rawDataPlot.XYPlotSettings.YAxis.Name = "";
            //rawDataPlot.XYPlotSettings.ShowMajorGrid = false;
            //rawDataPlot.XYPlotSettings.ShowMinorGrid = false;
            //rawDataPlot.XYPlotSettings.Landscape = true;

            decodedPlot.XYPlotSettings.XAxis.Name = "Time";
            decodedPlot.XYPlotSettings.YAxis.Name = "";
            decodedPlot.XYPlotSettings.ShowMajorGrid = false;
            decodedPlot.XYPlotSettings.ShowMinorGrid = false;
            decodedPlot.XYPlotSettings.Landscape = true;
            decodedPlot.XYPlotSettings.BackColor = Color.Black;
            decodedPlot.XYPlotSettings.XAxis.TickColor = Color.SpringGreen;
            decodedPlot.XYPlotSettings.YAxis.EnableTick = false;
            decodedPlot.XYPlotSettings.YAxis.EnableName = false;

            int index = decodedPlot.XYPlotSettings.GetDisplaySettingIndex("Raw Data");
            if (index >= 0 && index < decodedPlot.XYPlotSettings.DisplayPropertyList.Count)
            {
                BWDisplayProperty dp = decodedPlot.XYPlotSettings.DisplayPropertyList[index];
                dp.Display = true;
                dp.Color = Color.WhiteSmoke;
                dp.TempAxisOverWrite = true;
                dp.TempAxisViewMin = 2800;
                dp.TempAxisViewMax = 3200;
            }
            else
            {
                BWDisplayProperty dp = new BWDisplayProperty("Raw Data");
                dp.Display = true;
                dp.Color = Color.WhiteSmoke;
                dp.TempAxisOverWrite = true;
                dp.TempAxisViewMin = 2800;
                dp.TempAxisViewMax = 3200;
                decodedPlot.XYPlotSettings.DisplayPropertyList.Add(dp);
            }
            index = decodedPlot.XYPlotSettings.GetDisplaySettingIndex("Filtered Data");
            if (index >= 0 && index < decodedPlot.XYPlotSettings.DisplayPropertyList.Count)
            {
                BWDisplayProperty dp = decodedPlot.XYPlotSettings.DisplayPropertyList[index];
                dp.Display = true;
                dp.Color = Color.Yellow;
                //dp.Width = 2;
                dp.TempAxisOverWrite = true;
                dp.TempAxisViewMin = 2800;
                dp.TempAxisViewMax = 3200;
            }
            else
            {
                BWDisplayProperty dp = new BWDisplayProperty("Filtered Data");
                dp.Display = true;
                dp.Color = Color.Yellow;
                //dp.Width = 2;
                dp.TempAxisOverWrite = true;
                dp.TempAxisViewMin = 2800;
                dp.TempAxisViewMax = 3200;
                decodedPlot.XYPlotSettings.DisplayPropertyList.Add(dp);
            }
            index = decodedPlot.XYPlotSettings.GetDisplaySettingIndex("Correlated Data");
            if (index >= 0 && index < decodedPlot.XYPlotSettings.DisplayPropertyList.Count)
            {
                BWDisplayProperty dp = decodedPlot.XYPlotSettings.DisplayPropertyList[index];
                dp.Display = true;
                dp.Color = Color.SpringGreen;
                dp.Width = 2;
                dp.TempAxisOverWrite = true;
                dp.TempAxisViewMin = -60;
                dp.TempAxisViewMax = -40;
            }
            else
            {
                BWDisplayProperty dp = new BWDisplayProperty("Correlated Data");
                dp.Display = true;
                dp.Color = Color.SpringGreen;
                dp.Width = 2;
                dp.TempAxisOverWrite = true;
                dp.TempAxisViewMin = -60;
                dp.TempAxisViewMax = -40;
                decodedPlot.XYPlotSettings.DisplayPropertyList.Add(dp);
            }
        }
        protected override void layoutPlots()
        {
            // basic checking
            if (decodedPlot == null) return;

            // useful variables
            int left = ClientRectangle.Left;
            int right = ClientRectangle.Right;
            int top = ClientRectangle.Top;
            int bottom = ClientRectangle.Bottom;
            int width = ClientRectangle.Width;
            int height = ClientRectangle.Height;

            //rawDataPlot.Visible = false;
            //rawDataPlot.Location = new Point(left, top);
            //rawDataPlot.Size = new Size(width, height/4);

            decodedPlot.Visible = true;
            decodedPlot.Location = new Point(left, top);
            decodedPlot.Size = new Size(width, height);
        }

        // overwrite base.OnMouseUp()
        public override void OnMouseUp(MouseEventArgs e)
        {
            // doing the following because I want to turn off the wait cursor
            // at points other than when I exit the try block which was a using block
            var WC = new WaitCursor();
            try
            {
                BWGraphMouseMode mouseMode = MouseMode;
                if (Control.ModifierKeys == Keys.Shift)
                {
                    mouseMode = BWGraphMouseMode.Zoom;
                }
                else if (Control.ModifierKeys == Keys.Control)
                {
                    mouseMode = BWGraphMouseMode.Pan;
                }

                if (e.Button == MouseButtons.Left)
                {
                    PtMouseEnd = e.Location;

                    // for measuring difference of two points
                    //if (TwoPoints.IsP1 == true)
                    //{
                    //    TwoPoints.P1 = e.Location;
                    //    TwoPoints.IsP1 = false;
                    //}
                    //else
                    //{
                    //    TwoPoints.P2 = e.Location;
                    //    TwoPoints.IsP1 = true;
                    //}

                    // current always P2
                    TwoPoints.P1 = TwoPoints.P2;
                    TwoPoints.P2 = e.Location;

                    BWXYPlot xyPlot = GetXYPlot(PtMouseStart);
                    if (xyPlot != null)
                    {
                        switch (mouseMode)
                        {
                            case BWGraphMouseMode.Zoom:
                                // special handling zoom/pan for SurveyPlot
                                if (PtMouseStart != Point.Empty)
                                {
                                    xyPlot.Zoom(PtMouseStart, PtMouseEnd);
                                    DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                                    this.ParentControl.Invalidate();
                                }
                                break;

                            case BWGraphMouseMode.Pan:
                                // special handling zoom/pan for SurveyPlot
                                if (PtMouseStart != Point.Empty)
                                {
                                    xyPlot.Pan(PtMouseStart, PtMouseEnd);
                                    //DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                                    DrawReversibleLine(PtMouseStart, PtMouseEnd);
                                    this.ParentControl.Invalidate();
                                }
                                break;

                            case BWGraphMouseMode.Select:
                            case BWGraphMouseMode.None:
                                showContextMenuManualDecode();

                                DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                                this.ParentControl.Invalidate();
                                break;

                            default:
                                ParentControl.Invalidate();
                                break;
                        }
                    }

                    PtMouseStart = Point.Empty;
                    PtMouseEnd = Point.Empty;
                }
            } // end of "try" that brackets the waitcursor
            finally
            {
                if (WC != null)
                {
                    WC.Dispose();
                    WC = null; // this is actually overkill
                }
            }
        }
        public override void OnMouseMove(MouseEventArgs e)
        {
            Point ptCurrent = e.Location;
            if (ptCurrent == PtMouseStart) return;
            //if (Math.Abs(ptCurrent.X - PtMouseStart.X) <= 2 &&
            //    Math.Abs(ptCurrent.Y - PtMouseStart.Y) <= 2) return;

            BWGraphMouseMode mouseMode = MouseMode;
            if (Control.ModifierKeys == Keys.Shift)
            {
                mouseMode = BWGraphMouseMode.Zoom;
            }
            else if (Control.ModifierKeys == Keys.Control)
            {
                mouseMode = BWGraphMouseMode.Pan;
            }

            // Check if the left mouse button is pressed.
            if (e.Button == MouseButtons.Left)
            {
                switch (mouseMode)
                {
                    case BWGraphMouseMode.Zoom:
                        // erase previous rectangle
                        DrawReversibleRectangle(PtMouseStart, PtMouseEnd);

                        // draw new rectangle
                        DrawReversibleRectangle(PtMouseStart, ptCurrent);
                        break;

                    case BWGraphMouseMode.Pan:
                        // erase previous rectangle
                        //DrawReversibleRectangle(PtMouseStart, PtMouseEnd);
                        DrawReversibleLine(PtMouseStart, PtMouseEnd);

                        // draw new rectangle
                        //DrawReversibleRectangle(PtMouseStart, ptCurrent);
                        DrawReversibleLine(PtMouseStart, ptCurrent);
                        break;

                    case BWGraphMouseMode.Select:
                    case BWGraphMouseMode.None:
                        BWXYPlot xyPlot = GetXYPlot(PtMouseStart);
                        if (xyPlot != null)
                        {
                            // erase previous rectangle
                            DrawReversibleRectangle(PtMouseStart, PtMouseEnd);

                            // draw new rectangle
                            DrawReversibleRectangle(PtMouseStart, ptCurrent);
                        }
                        break;

                    default:
                        break;
                }
            }

            PtMouseEnd = ptCurrent;
        }

        public void ListView_SelectedIndexChanged()
        {
            if (listViewDecodeResult.SelectedIndices == null || listViewDecodeResult.SelectedIndices.Count == 0) return;

            int index = listViewDecodeResult.SelectedIndices[0];
            if (mptDecode == null || mptDecode.DecodeResultList == null ||
                index < 0 || index > mptDecode.DecodeResultList.Count - 1) return;

            BWDecodeResult decodeResult = mptDecode.DecodeResultList[index];
            //double startTime = decodeResult.StartTime;
            //double endTime = decodeResult.EndTime;
            double center = 0.5 * (decodeResult.StartTime + decodeResult.EndTime);
            double centerOrig = 0.5 * (decodedPlot.XYPlotSettings.XAxis.ViewMin + decodedPlot.XYPlotSettings.XAxis.ViewMax);
            decodedPlot.XYPlotSettings.XAxis.ViewMin += center - centerOrig;
            decodedPlot.XYPlotSettings.XAxis.ViewMax += center - centerOrig;
            Draw();
        }

        private void showContextMenuManualDecode()
        {
            if (Math.Abs(PtMouseEnd.X - PtMouseStart.X) < 10 && Math.Abs(PtMouseEnd.Y - PtMouseStart.Y) < 10) return;

            selectedStartTime = decodedPlot.GetXValue(PtMouseStart);
            selectedEndTime = decodedPlot.GetXValue(PtMouseEnd);
            if (selectedStartTime > selectedEndTime)
            {
                double temp = selectedStartTime;
                selectedStartTime = selectedEndTime;
                selectedEndTime = temp;
            }

            // 
            // manualDecodeFidToolStripMenuItem
            // 
            ToolStripItem manualDecodeFidToolStripMenuItem = new ToolStripMenuItem();
            manualDecodeFidToolStripMenuItem.Name = "manualDecodeFidToolStripMenuItem";
            manualDecodeFidToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            manualDecodeFidToolStripMenuItem.Text = "Manual Decode Fid ...";
            manualDecodeFidToolStripMenuItem.Click += new System.EventHandler(this.manualDecodeFidToolStripMenuItem_Click);
            // 
            // contextMenuStripManualDecode
            // 
            ContextMenuStrip contextMenuStripManualDecode = new ContextMenuStrip();
            contextMenuStripManualDecode.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                manualDecodeFidToolStripMenuItem});
            contextMenuStripManualDecode.Name = "contextMenuStripManualDecode";
            contextMenuStripManualDecode.Size = new System.Drawing.Size(189, 48);

            contextMenuStripManualDecode.Show(PtMouseEnd);
        }
        private void manualDecodeFidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedStartTime > selectedEndTime) return;

            BWManualDecodeFidDlg dlg = new BWManualDecodeFidDlg(datasetCorrelated, mptDecode, selectedStartTime, selectedEndTime);
            dlg.XYPlotSettings = decodedPlot.XYPlotSettings;
            //dlg.TelFidList = DecodeSettings.FidList;
            if (DecodeSettings.FidList == null) return;
            List<BWTelFid> fidList = new List<BWTelFid>();
            foreach (BWTelFid telFid in DecodeSettings.FidList)
            {
                foreach (BWEnumFid enumRFid in DecodeSettings.FidSequence.RotatingFids.FidArray)
                {
                    if (telFid.Fid == enumRFid)
                    {
                        fidList.Add(telFid);
                        break;
                    }
                }
                foreach (BWEnumFid enumNRLFid in DecodeSettings.FidSequence.NRLowIncFids.FidArray)
                {
                    if (telFid.Fid == enumNRLFid)
                    {
                        fidList.Add(telFid);
                        break;
                    }
                }
                foreach (BWEnumFid enumNRHFid in DecodeSettings.FidSequence.NRHighIncFids.FidArray)
                {
                    if (telFid.Fid == enumNRHFid)
                    {
                        fidList.Add(telFid);
                        break;
                    }
                }
            }
            dlg.TelFidList = fidList;

            mptDecode.DecodingState = BWEnumDecodingState.Pause;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                // remove items after currentPosition in decodeResultList
                mptDecode.CurrentPosition = dlg.CurrentDecodeResult.StartTime;
                mptDecode.CurrentDataType = BWEnumDecodeDataType.Fid;
                mptDecode.CurrentFid = (BWEnumFid)(dlg.CurrentDecodeResult.Value);
                mptDecode.NextPosition();

                //if (DecodedDataUpdated != null)
                //{
                //    DecodedDataUpdated(this, new BWEventArgs(BWEventNumber.Update));
                //}

                addDecodeResults();
            }

            mptDecode.DecodingState = BWEnumDecodingState.Start;
            Decode();
        }

        public double TwoPointDiff()
        {
            PointF p1F = PixelToValue(TwoPoints.P1);
            PointF p2F = PixelToValue(TwoPoints.P2);
            //PointF dpF = PixelToValue(new Point(TwoPoints.P2.X-TwoPoints.P1.X, TwoPoints.P2.Y-TwoPoints.P1.Y));
            //d = String.Format("P1 ({0}, {1}), P2 ({2}, {3}), P2-P1 ({4}, {5})", p1F.X, p1F.Y, p2F.X, p2F.Y, p2F.X-p1F.X, p2F.Y-p1F.Y);

            return p2F.Y - p1F.Y;
        }

        public PointF PixelToValue(Point p)
        {
            PointF pF = new PointF();

            if (decodedPlot == null || decodedPlot.XYPlotSettings == null) return pF;

            String curveName = "Correlated Data";
            BWXYPlotSetting settings = decodedPlot.XYPlotSettings;
            BWDisplayProperty dp = settings.GetDisplaySetting(curveName);
            BWAxis xAxis = settings.XAxis;
            BWAxis yAxis = settings.YAxis;

            // check if overwrite primary y axis
            if (dp.TempAxisOverWrite == true)
            {
                yAxis = new BWAxis();
                yAxis.IsLog = dp.TempAxisIsLog;
                yAxis.ViewMin = dp.TempAxisViewMin;
                yAxis.ViewMax = dp.TempAxisViewMax;
                yAxis.ReversedScale = dp.TempAxisReversedScale;
            }

            pF.X = (float)decodedPlot.GetXValue(p, xAxis);
            pF.Y = (float)decodedPlot.GetYValue(p, yAxis);

            return pF;
        }
    }

    public class BWGraphViewData : BWGraphView
    {
        // 1 treeview, 1 datagridview
        private BWProject project;
        private TreeView treeViewProjectData;
        private BWDataGridView dataGridViewProjectData;

        // 3 plots, mwd, resistivity, and gamma
        // change to 2 plots, resistivity and gamma
        //private BWXYPlot mwdPlot;
        private BWXYPlot resPlot;
        private BWXYPlot gamPlot;

        private BWBoreholeCorrection boreholeCorrectionObject;
        //private double[] resistivityCalibration;
        public bool IsTvd;
        public BWProject Project
        {
            get { return project; }
            set { project = value; }
        }
        public TreeView TreeViewProjectData
        {
            get { return treeViewProjectData; }
            set { treeViewProjectData = value; }
        }
        public BWDataGridView DataGridViewProjectData
        {
            get { return dataGridViewProjectData; }
            set { dataGridViewProjectData = value; }
        }

        public BWGraphViewData()
            : base()
        {
            boreholeCorrectionObject = null;
            initialPlots();
        }

        public BWGraphViewData(Control parentControl)
            : base(parentControl)
        {
            boreholeCorrectionObject = null;
            initialPlots();
        }

        public override void Load()
        {
            if (DatasetList == null || DatasetList.Count == 0) return;

            foreach (BWXYPlot plot in xyPlots) plot.RemoveAllDatasets();

            foreach (BWDataset dataset in DatasetList)
            {
                if (dataset == null || dataset.TotalRecords == 0) continue;

                if (dataset.DataType == BWDataType.typeDataMwd)
                {
                    //mwdPlot.AddDataset(dataset);
                }
                else if (dataset.DataType == BWDataType.typeDataResistivity)
                {
                    resPlot.AddDataset(dataset);
                }
                else if (dataset.DataType == BWDataType.typeDataGamma || dataset.Name == "GA_BC")
                {
                    gamPlot.AddDataset(dataset);
                }
            }

            // add rop dataset on gamPlot
            gamPlot.AddDataset(Project.ROPDataset);

            if (dataGridViewProjectData.IsRowsDeletedEventNull)
            {
                dataGridViewProjectData.RowsDeleted += new BWEvent(OnRowsDeleted);
            }
        }

        // as user deletes rows on datagridview, it forces ApplyChange() be called
        private void OnRowsDeleted(object sender, BWEventArgs be)
        {
            ApplyChange();
        }

        public static void Test()
        {
            BWRtTables.Test();
            BWBoreholeCorrection.Test();
        }

        // TreeViewProjectData
        private BWDataset datasetSelected;
        public void LoadPageDataView()
        {
            if (project == null ||
                ((project.RealtimeData.RealtimeDataRunList == null) &&
                 (project.MemoryData.MemoryDataRunList == null) &&
                 (project.MergedDepthDatasetList == null))) return;

            treeViewProjectData.Nodes.Clear();

            // root node
            TreeNode realtimeNode = treeViewProjectData.Nodes.Add("Realtime", "Realtime");
            TreeNode memoryNode = treeViewProjectData.Nodes.Add("Memory", "Memory");
            TreeNode projectNode = treeViewProjectData.Nodes.Add("Project", "Project");

            bool showMilliSeconds = false;
            bool showDate = true;
            // realtime node, level 1
            if (project.RealtimeData.RealtimeDataRunList != null && project.RealtimeData.RealtimeDataRunList.Count > 0)
            {
                String key = String.Empty;
                String text = String.Empty;
                // runs nodes, level 2
                foreach (BWRealtimeDataOneRun rtData1r in project.RealtimeData.RealtimeDataRunList)
                {
                    key = String.Format("{0}.Run{1}", realtimeNode.Name, rtData1r.RunNumber);
                    String startTime = BWConverter.SecondsToLongTime(rtData1r.StartTime, showMilliSeconds, showDate);
                    String endTime = BWConverter.SecondsToLongTime(rtData1r.EndTime, showMilliSeconds, showDate);
                    text = String.Format("Run {0}    {1} - {2}", rtData1r.RunNumber, startTime, endTime);
                    TreeNode nodeRun = realtimeNode.Nodes.Add(key, text);

                    // curves in this run number, level 3
                    key = String.Format("{0}.{1}", nodeRun.Name, "RawPulse");
                    nodeRun.Nodes.Add(key, "Raw Pulse");
                    key = String.Format("{0}.{1}", nodeRun.Name, "TimeDepth");
                    nodeRun.Nodes.Add(key, "Time Depth");

                    // time-based datasets in this run
                    key = String.Format("{0}.{1}", nodeRun.Name, "TimeCurves");
                    TreeNode nodeTimeCurves = nodeRun.Nodes.Add(key, "Time Curves");
                    if (rtData1r.TimeDatasetList != null && rtData1r.TimeDatasetList.Count > 0)
                    {
                        foreach (BWDataset dataset in rtData1r.TimeDatasetList)
                        {   // level 4
                            key = String.Format("{0}.{1}", nodeTimeCurves.Name, dataset.Name);
                            nodeTimeCurves.Nodes.Add(key, dataset.Name);
                        }
                    }
                    // depth-based datasets in this run
                    key = String.Format("{0}.{1}", nodeRun.Name, "DepthCurves");
                    TreeNode nodeDepthCurves = nodeRun.Nodes.Add(key, "Depth Curves");
                    if (rtData1r.DepthDatasetList != null && rtData1r.DepthDatasetList.Count > 0)
                    {
                        foreach (BWDataset dataset in rtData1r.DepthDatasetList)
                        {   // level 4
                            key = String.Format("{0}.{1}", nodeDepthCurves.Name, dataset.Name);
                            nodeDepthCurves.Nodes.Add(key, dataset.Name);
                        }
                    }
                }

                // mergedDepthDatasetList, level 2
                key = String.Format("{0}.{1}", realtimeNode.Name, "MergedDepthCurves");
                TreeNode nodeMergedDepthCurves = realtimeNode.Nodes.Add(key, "Depth Curves");
                if (project.RealtimeData.MergedDepthDatasetList != null && project.RealtimeData.MergedDepthDatasetList.Count > 0)
                {
                    foreach (BWDataset dataset in project.RealtimeData.MergedDepthDatasetList)
                    {   // level 3
                        key = String.Format("{0}.{1}", nodeMergedDepthCurves.Name, dataset.Name);
                        nodeMergedDepthCurves.Nodes.Add(key, dataset.Name);
                    }
                }
            }

            // memory node, level 1
            if (project.MemoryData.MemoryDataRunList != null && project.MemoryData.MemoryDataRunList.Count > 0)
            {
                String key = String.Empty;
                String text = String.Empty;
                // runs, level 2
                foreach (BWMemoryDataOneRun memData1r in project.MemoryData.MemoryDataRunList)
                {
                    key = String.Format("{0}.Run{1}", memoryNode.Name, memData1r.RunNumber);
                    String startTime = BWConverter.SecondsToLongTime(memData1r.StartTime, showMilliSeconds, showDate);
                    String endTime = BWConverter.SecondsToLongTime(memData1r.EndTime, showMilliSeconds, showDate);
                    text = String.Format("Run {0}    {1} - {2}", memData1r.RunNumber, startTime, endTime);
                    TreeNode nodeRun = memoryNode.Nodes.Add(key, text);

                    // time-based datasets in this run, level 3
                    key = String.Format("{0}.{1}", nodeRun.Name, "TimeCurves");
                    TreeNode nodeTimeCurves = nodeRun.Nodes.Add(key, "Time Curves");
                    if (memData1r.TimeDatasetList != null && memData1r.TimeDatasetList.Count > 0)
                    {
                        foreach (BWDataset dataset in memData1r.TimeDatasetList)
                        {   // level 4
                            key = String.Format("{0}.{1}", nodeTimeCurves.Name, dataset.Name);
                            nodeTimeCurves.Nodes.Add(key, dataset.Name);
                        }
                    }

                    // depth-based datasets in this run, level 3
                    key = String.Format("{0}.{1}", nodeRun.Name, "DepthCurves");
                    TreeNode nodeDepthCurves = nodeRun.Nodes.Add(key, "Depth Curves");
                    if (memData1r.DepthDatasetList != null && memData1r.DepthDatasetList.Count > 0)
                    {
                        foreach (BWDataset dataset in memData1r.DepthDatasetList)
                        {   // level 4
                            key = String.Format("{0}.{1}", nodeDepthCurves.Name, dataset.Name);
                            nodeDepthCurves.Nodes.Add(key, dataset.Name);
                        }
                    }
                }

                // mergedDepthDatasetList, level 2
                key = String.Format("{0}.{1}", memoryNode.Name, "MergedDepthCurves");
                TreeNode nodeMergedDepthCurves = memoryNode.Nodes.Add(key, "Depth Curves");
                if (project.MemoryData.MergedDepthDatasetList != null)
                {
                    foreach (BWDataset dataset in project.MemoryData.MergedDepthDatasetList)
                    {   // level 3
                        key = String.Format("{0}.{1}", nodeMergedDepthCurves.Name, dataset.Name);
                        nodeMergedDepthCurves.Nodes.Add(key, dataset.Name);
                    }
                }
            }

            // project node, level 1
            // time depth
            if (project.MergedTimeDepthDataset == null || project.MergedTimeDepthDataset.TotalRecords == 0)
            {
                BWDataset timeDepthDataset = project.RealtimeData.MergeTimeDepthDataset();
                if (timeDepthDataset != null && timeDepthDataset.TotalRecords > 0)
                {
                    project.MergedTimeDepthDataset = timeDepthDataset;
                }
            }
            if (project.MergedTimeDepthDataset != null)
            {
                String key = String.Empty;
                String text = String.Empty;
                // mergedTimeDepthDataset
                key = String.Format("{0}.{1}", projectNode.Name, "MergedTimeDepth");
                // level 2
                projectNode.Nodes.Add(key, project.MergedTimeDepthDataset.Name);
            }

            // temperature
            //if (project.MergedTemperatureDataset == null || project.MergedTemperatureDataset.TotalRecords == 0)
            //{
            //    BWDataset temperatureDataset = project.RealtimeData.MergeTemperatureDataset();
            //    if (temperatureDataset != null && temperatureDataset.TotalRecords > 0)
            //    {
            //        project.MergedTemperatureDataset = temperatureDataset;
            //    }
            //}
            if (project.MergedTemperatureDataset != null)
            {
                String key = String.Empty;
                String text = String.Empty;
                // mergedTemperatureDataset
                key = String.Format("{0}.{1}", projectNode.Name, "MergedTemperature");
                // level 2
                //projectNode.Nodes.Add(key, project.MergedTemperatureDataset.Name);
                projectNode.Nodes.Add(key, "Merged Temperature");
            }

            // depth curves
            if (project.MergedDepthDatasetList != null && project.MergedDepthDatasetList.Count > 0)
            {
                // mergedDepthDatasetList
                String key = String.Format("{0}.{1}", projectNode.Name, "MergedDepthCurves");
                // level 2
                TreeNode nodeMergedDepthCurves = projectNode.Nodes.Add(key, "Depth Curves");
                foreach (BWDataset dataset in project.MergedDepthDatasetList)
                {
                    key = String.Format("{0}.{1}", nodeMergedDepthCurves.Name, dataset.Name);
                    // level 3
                    nodeMergedDepthCurves.Nodes.Add(key, dataset.Name);
                }
                if (project.ROPDataset != null && project.ROPDataset.TotalRecords > 0)
                {
                    key = String.Format("{0}.{1}", nodeMergedDepthCurves.Name, project.ROPDataset.Name);
                    nodeMergedDepthCurves.Nodes.Add(key, project.ROPDataset.Name);
                }
            }

            realtimeNode.Expand();
            memoryNode.Expand();
            projectNode.Expand();

            DatasetList = project.MergedDepthDatasetList;
            Load();
            Draw();
        }
        public void TreeViewProjectData_AfterSelect(object sender, System.Windows.Forms.TreeViewEventArgs e)
        {
            if (IsTvd == true)
            {
                foreach (BWDataset datasetNew in DatasetList)
                {
                    project.Tvd2Md(datasetNew);
                }
                IsTvd = false;
            }

            TreeNode node = e.Node;

            int nCols = 2;
            String[] colNames = new String[] { "Time", "Value" };
            BWDataset dataset = null;

            String[] nodeNames = node.Name.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (nodeNames == null || nodeNames.Length <= 1) return;
            String dsName = String.Empty;

            if (String.Compare(nodeNames[0], "Realtime", StringComparison.OrdinalIgnoreCase) == 0)
            {
                if (nodeNames.Length <= 2) return;
                if (String.Compare(nodeNames[1], "MergedDepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged depth based curves
                    dsName = nodeNames[2];
                    dataset = BWDatasetUtility.FindDatasetInList(dsName, project.RealtimeData.MergedDepthDatasetList);
                    //colNames = new String[] { "Depth", "Value" };
                    colNames = new String[] { "Depth", dsName };
                    //displayData(nCols, colNames, dataset);
                    if (dataset != null && dataset.TotalColumns > 2)
                    {
                        nCols = dataset.TotalColumns;
                        colNames = dataset.ColumnNames;

                    }
                    setDataGridViewData(nCols, colNames, dataset, DateTime.MinValue);
                }
                else
                {
                    int runNumber = int.Parse(nodeNames[1].Substring(3));
                    BWRealtimeDataOneRun rt1r = BWRealtimeData.FindRunInList(runNumber, project.RealtimeData.RealtimeDataRunList);

                    if (String.Compare(nodeNames[2], "RawPulse", StringComparison.OrdinalIgnoreCase) == 0)
                    {   // raw pulse
                        dataset = rt1r.RawDataset;
                        colNames = new String[] { "Time", "Value" };
                        //colNames = new String[] { "Time", dsName };
                    }
                    else if (String.Compare(nodeNames[2], "TimeDepth", StringComparison.OrdinalIgnoreCase) == 0)
                    {   // time depth
                        dataset = rt1r.TimeDepthDataset;
                        colNames = new String[] { "Time", "Depth" };
                    }
                    else
                    {
                        if (nodeNames.Length <= 3) return;
                        if (String.Compare(nodeNames[2], "TimeCurves", StringComparison.OrdinalIgnoreCase) == 0)
                        {   // time based curves 
                            dsName = nodeNames[3];
                            dataset = BWDatasetUtility.FindDatasetInList(dsName, rt1r.TimeDatasetList);
                            //colNames = new String[] { "Time", "Value" };
                            colNames = new String[] { "Time", dsName };
                        }
                        else if (String.Compare(nodeNames[2], "DepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                        {
                            // depth based curves
                            dsName = nodeNames[3];
                            dataset = BWDatasetUtility.FindDatasetInList(dsName, rt1r.DepthDatasetList);
                            //colNames = new String[] { "Depth", "Value" };                            
                            colNames = new String[] { "Depth", dsName };
                        }
                    }
                    if (dataset != null && dataset.TotalColumns > 2)
                    {
                        nCols = dataset.TotalColumns;
                        colNames = dataset.ColumnNames;

                    }
                    //displayData(nCols, colNames, dataset, new DateTime(1970, 1, 1).AddSeconds(rt1r.StartTime));
                    setDataGridViewData(nCols, colNames, dataset, new DateTime(1970, 1, 1).AddSeconds(rt1r.StartTime));
                }
            }
            else if (String.Compare(nodeNames[0], "Memory", StringComparison.OrdinalIgnoreCase) == 0)
            {
                if (nodeNames.Length <= 2) return;
                if (String.Compare(nodeNames[1], "MergedDepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged depth based curves
                    dsName = nodeNames[2];
                    dataset = BWDatasetUtility.FindDatasetInList(dsName, project.MemoryData.MergedDepthDatasetList);
                    //colNames = new String[] { "Depth", "Value" };
                    colNames = new String[] { "Depth", dsName };
                }
                else
                {
                    int runNumber = int.Parse(nodeNames[1].Substring(3));
                    BWMemoryDataOneRun mm1r = BWMemoryData.FindRunInList(runNumber, project.MemoryData.MemoryDataRunList);

                    if (nodeNames.Length <= 3) return;
                    if (String.Compare(nodeNames[2], "TimeCurves", StringComparison.OrdinalIgnoreCase) == 0)
                    {   // time based curves 
                        dsName = nodeNames[3];
                        dataset = BWDatasetUtility.FindDatasetInList(dsName, mm1r.TimeDatasetList);
                        //colNames = new String[] { "Time", "Value" };
                        colNames = new String[] { "Time", dsName };
                    }
                    else if (String.Compare(nodeNames[2], "DepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        // depth based curves
                        dsName = nodeNames[3];
                        dataset = BWDatasetUtility.FindDatasetInList(dsName, mm1r.DepthDatasetList);
                        //colNames = new String[] { "Depth", "Value" };
                        colNames = new String[] { "Depth", dsName };
                    }
                }
                if (dataset != null && dataset.TotalColumns > 2)
                {
                    nCols = dataset.TotalColumns;
                    colNames = dataset.ColumnNames;
                }
                //displayData(nCols, colNames, dataset, new DateTime(1970, 1, 1));
                setDataGridViewData(nCols, colNames, dataset, new DateTime(1970, 1, 1));
            }
            else if (String.Compare(nodeNames[0], "Project", StringComparison.OrdinalIgnoreCase) == 0)
            {
                if (String.Compare(nodeNames[1], "MergedTimeDepth", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged time-depth dataset
                    dataset = project.MergedTimeDepthDataset;
                }
                else if (String.Compare(nodeNames[1], "MergedTemperature", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged temperature dataset
                    dataset = project.MergedTemperatureDataset;
                }
                else if (String.Compare(nodeNames[1], "MergedDepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged depth-based datasets
                    if (nodeNames.Length <= 2) return;
                    dsName = nodeNames[2];
                    if (dsName == "ROP")
                        dataset = project.ROPDataset;
                    else
                        dataset = BWDatasetUtility.FindDatasetInList(dsName, project.MergedDepthDatasetList);
                }
                nCols = dataset.TotalColumns;
                colNames = dataset.ColumnNames;
                //displayData(nCols, colNames, dataset, new DateTime(1970, 1, 1));
                setDataGridViewData(nCols, colNames, dataset, new DateTime(1970, 1, 1));
            }

            datasetSelected = dataset;

            RefreshDataOnDataGridView();
            //RefreshPlots();

            // auto adjust width of split container and columns
            dataGridViewProjectData.AutoResizeColumns();
            int totalWidth = 0;
            foreach (DataGridViewColumn item in dataGridViewProjectData.Columns)
            {
                totalWidth += item.Width;
            }
            totalWidth += dataGridViewProjectData.RowHeadersWidth;
            ((SplitContainer)(this.ParentControl.Parent)).SplitterDistance = totalWidth + 150;
            ((SplitContainer)(((TreeView)sender).Parent.Parent)).SplitterDistance = 135;
        }

        private void setDataGridViewData(int nCols, String[] colNames, BWDataset dataset, DateTime startTime)
        {
            //if (dataset == null || dataset.TotalRecords == 0) return;
            if (dataset == null) return;

            double[] data = null;
            int totalRecords = 0;
            dataset.GetData(out totalRecords, out data);

            dataGridViewProjectData.SetData(nCols, colNames, data, startTime);
            if (dataGridViewProjectData.Columns["Time"] != null) dataGridViewProjectData.Columns["Time"].Width = 140;
        }

        public void DeleteSelectedRun()
        {
            if (treeViewProjectData.SelectedNode == null) return;

            TreeNode selectedNode = treeViewProjectData.SelectedNode;

            String[] nodeNames = selectedNode.Name.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (nodeNames.Length != 2) return;
            if (String.Compare(nodeNames[0], "Realtime", StringComparison.OrdinalIgnoreCase) == 0)
            {
                if (String.Compare(nodeNames[1], "MergedDepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged depth-based datasets
                    project.RealtimeData.MergedDepthDatasetList.Clear();
                }
                else
                {
                    int runNumber = int.Parse(nodeNames[1].Substring(3));
                    for (int i = 0; i < project.RealtimeData.RealtimeDataRunList.Count; i++)
                    {
                        if (project.RealtimeData.RealtimeDataRunList[i].RunNumber == runNumber)
                        {
                            project.RealtimeData.RealtimeDataRunList.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
            else if (String.Compare(nodeNames[0], "Memory", StringComparison.OrdinalIgnoreCase) == 0)
            {
                if (String.Compare(nodeNames[1], "MergedDepthCurves", StringComparison.OrdinalIgnoreCase) == 0)
                {   // merged depth-based datasets
                    project.MemoryData.MergedDepthDatasetList.Clear();
                }
                else
                {
                    int runNumber = int.Parse(nodeNames[1].Substring(3));
                    for (int i = 0; i < project.MemoryData.MemoryDataRunList.Count; i++)
                    {
                        if (project.MemoryData.MemoryDataRunList[i].RunNumber == runNumber)
                        {
                            project.MemoryData.MemoryDataRunList.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
            else if (String.Compare(nodeNames[0], "Project", StringComparison.OrdinalIgnoreCase) == 0)
            {
            }

            treeViewProjectData.SelectedNode = selectedNode.NextNode;
            treeViewProjectData.Nodes.Remove(selectedNode);
            //LoadPageDataView();
        }
        // switch between md and tvd
        public void ChangeDepthType(bool isTvd)
        {
            if (Project == null || Project.MdTvdTable == null || Project.MdTvdTable.TotalRecords == 0) return;

            // conversion between Md and Tvd

            if (isTvd)
            {
                foreach (BWDataset dataset in DatasetList)
                {

                    project.Md2Tvd(dataset);

                }
                IsTvd = true;
            }
            else if (IsTvd == true)
            {
                foreach (BWDataset dataset in DatasetList)
                {

                    project.Tvd2Md(dataset);

                }

                IsTvd = false;

            }




            //RefreshDataOnDataGridView();
            RefreshPlots();
        }

        // updates the selected dataset and refresh plots.
        // if user deletes rows, will do corresponding tasks
        public void ApplyChange()
        {
            if (datasetSelected == null || dataGridViewProjectData == null) return;

            // general handling
            int totalRecords = 0;
            double[] data = null;

            // LZ start
            //delete the tvd value firstly
            double[] dataNoTvd = null;
            dataGridViewProjectData.GetData(out data, out totalRecords);

            if (data == null || totalRecords == 0)
            { 
                //delete all data
                datasetSelected.ClearData();  
            }
            else
            {
                int nColumns = data.Length / totalRecords;
                dataNoTvd = new double[data.Length - totalRecords];
                if (nColumns > 2)
                {
                    for (int i = 0; i < totalRecords; i++)
                    {
                        for (int j = 0; j < nColumns; j++)
                        {//Tvd is in the second column
                            if (dataGridViewProjectData.Columns[1].Name == "Tvd")
                            {
                                if (j == 0)
                                    dataNoTvd[i * (nColumns - 1) + j] = data[i * nColumns + j];
                                else if (j > 1)
                                    dataNoTvd[i * (nColumns - 1) + j - 1] = data[i * nColumns + j];
                            }
                            //Tvd is in the third column 
                            else if (dataGridViewProjectData.Columns[2].Name == "Tvd")
                            {
                                if (j < 2)
                                    dataNoTvd[i * (nColumns - 1) + j] = data[i * nColumns + j];
                                else if (j > 2)
                                    dataNoTvd[i * (nColumns - 1) + j - 1] = data[i * nColumns + j];
                            }
                            //else
                            //{
                            //    dataNoTvd[i * nColumns + j] = data[i * nColumns + j];
                            //}
                        }
                    }
                    datasetSelected.SetData(totalRecords, dataNoTvd);
                }
                else
                    datasetSelected.SetData(totalRecords, data);

                // LZ end

                // SW start
                //dataGridViewProjectData.GetData(out data, out totalRecords);
                ////if (data == null || totalRecords == 0) return;
                //datasetSelected.SetData(totalRecords, data);                
                // SW end
            }
            // handles deleting rows
            if (dataGridViewProjectData.LastEditAction == BWEnumEditAction.Delete)
            {
                double startDepth = dataGridViewProjectData.StartDepthDeleted;
                double endDepth = dataGridViewProjectData.EndDepthDeleted;

                if (datasetSelected == project.MergedTimeDepthDataset)
                {   // delete all curve's data within the depth range
                    deleteData(DatasetList, startDepth - 0.01, endDepth + 0.01, project.DecodeSettings.MwdDist2Bit,
                        project.DecodeSettings.AprDist2Bit, project.DecodeSettings.GaDist2Bit);

                    // also delete project.TimeDepthDataset within the time range
                    deleteDataFromTimeDepthDataset();
                }
                else if (datasetSelected.DataType == BWDataType.typeDataResistivity)
                {   // delete all resistivity data within the depth range
                    deleteResistivityData(DatasetList, startDepth - 0.01, endDepth + 0.01, datasetSelected.Name);
                }

                // reset editing mode
                dataGridViewProjectData.LastEditAction = BWEnumEditAction.Unknown;
                if (dataGridViewProjectData.DeletedDepthList != null
                    && dataGridViewProjectData.DeletedDepthList.Count != 0) dataGridViewProjectData.DeletedDepthList.Clear();
                if (dataGridViewProjectData.DeletedTimeList != null
                    && dataGridViewProjectData.DeletedTimeList.Count != 0) dataGridViewProjectData.DeletedTimeList.Clear();
            }
            //updateFromDataset(project.MergedTimeDepthDataset);

            RefreshPlots();
        }

        ///// <summary>
        ///// when user choose the data is bad or on bottom ,save the data into dataset//2013.1.31
        ///// </summary>
        ///// <param name="dataset"></param>
        //private void updateFromDataset(BWDataset dataset)
        //{
        //     if (dataset == null) return ;
        //    int totalRecords = 0; 
        //    double[] data = null;
        //    dataset.TotalColumns = 4;
        //    dataset.ColumnNames=new string[]{"Depth","Value","On Bottom","IsBad"};
        //    dataset.GetData(out totalRecords, out data);
        //    if (dataset.TotalColumns == 2)
        //    {
        //        double[] newData = null;
        //        int k=0;

        //        newData=new double[totalRecords*dataset.TotalColumns];
        //        for (int j = 0; j < totalRecords;j++)
        //        {
        //            newData[j * dataset.TotalColumns] = data[k];
        //            k++;
        //            newData[j * dataset.TotalColumns + 1] = data[k];       
        //            k++;
        //            newData[j * dataset.TotalColumns + 2] = 1;
        //            newData[j * dataset.TotalColumns + 3] = 0;

        //        }
        //        data = new double[totalRecords * 4];
        //        data = newData;
        //    }
        //    for (int i = 0; i <dataGridViewProjectData.Rows.Count-1; i++)
        //    {
        //        if ((bool)dataGridViewProjectData.Rows[i].Cells[2].EditedFormattedValue == true)
        //        {
        //            data[i * dataset.TotalColumns + 2] = 1;
        //        }
        //        else
        //            data[i * dataset.TotalColumns + 2] = 0;
        //        if((bool)dataGridViewProjectData.Rows[i].Cells[3].EditedFormattedValue == true)
        //        {
        //            data[i * dataset.TotalColumns + 3] = 1;
        //        }
        //        else
        //            data[i * dataset.TotalColumns + 3] = 0;
        //    }
        //    dataset.ClearData();
        //    dataset.SetData(dataset.TotalColumns,totalRecords, data);
        //}

        /// <summary>
        /// when delete data from project's MergedTimeDepthDataset, also delete corresponding data from project's TimeDepthDataset
        /// </summary>
        private void deleteDataFromTimeDepthDataset()
        {
            if (project == null || project.TimeDepthDataset == null || project.TimeDepthDataset.TotalRecords == 0) return;
            if (dataGridViewProjectData.DeletedTimeList == null || dataGridViewProjectData.DeletedTimeList.Count == 0) return;

            double longStartDepth = dataGridViewProjectData.StartTimeDeleted;
            double longEndDepth = dataGridViewProjectData.EndTimeDeleted;
            double startDepth = longStartDepth - project.CurrentRunStartTime;
            double endDepth = longEndDepth - project.CurrentRunStartTime;

            project.TimeDepthDataset.DeleteDataByDepth(startDepth, endDepth);
        }

        private void deleteData(List<BWDataset> datasetList, double start, double end, double shiftMwd, double shiftRes, double shiftGA)
        {
            if (datasetList == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) continue;

                double shift = 0;
                switch (dataset.DataType)
                {
                    case BWDataType.typeDataMwd:
                        shift = shiftMwd;
                        break;
                    case BWDataType.typeDataResistivity:
                        shift = shiftRes;
                        break;
                    case BWDataType.typeDataGamma:
                        shift = shiftGA;
                        break;
                    case BWDataType.typeDataDirRes:
                        shift = shiftRes + BWDirResTool.MeasOffset;
                        break;
                    default:
                        continue;
                    //break;
                }

                dataset.DeleteDataByDepth(start - shift, end - shift);
            }
        }
        private void deleteResistivityData(List<BWDataset> datasetList, double start, double end, String name)
        {
            if (datasetList == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) continue;

                if (String.Compare(dataset.Name, 0, name, 0, 4) == 0) dataset.DeleteDataByDepth(start, end);
            }
        }

        // temperily function
        private BWDataset getResDataset_NotUsed(String name, List<BWDataPoint> depthDataList, int totalRecords, int colIndex)
        {
            BWDataset dataset = new BWDataset();
            dataset.Name = name;
            double[] tempData = new double[2 * totalRecords];
            for (int i = 0; i < totalRecords; i++)
            {
                tempData[0 + i * 2] = depthDataList[i][0];
                tempData[1 + i * 2] = depthDataList[i][colIndex];
            }
            dataset.SetData(totalRecords, tempData);
            return dataset;
        }

        //public override void FullView()
        //{
        //    if (xyPlots == null) return;

        //    foreach (BWXYPlot plot in xyPlots)
        //    {
        //        if (plot == null) continue;
        //        plot.FullView();
        //    }

        //    RefreshPlots();
        //}

        // refresh data on datagridview
        public void RefreshDataOnDataGridView()
        {
            if (datasetSelected == null) return;

            double[] data = null;
            int totalRecords = 0;

            // LZ start
            double[] dataNew = null;
            datasetSelected.GetData(out totalRecords, out data);
            if (data.Length == 0 || totalRecords == 0) return;
            //curves don't contain depth 
            if (datasetSelected.ColumnNames[0] == "Time" && datasetSelected.ColumnNames[1] != "Depth")
            {
                dataGridViewProjectData.SetData2(data);

            }
            else
            {
                dataNew = new double[data.Length + totalRecords];
                int nColumns = dataNew.Length / totalRecords;
                for (int i = 0; i < totalRecords; i++)
                {
                    for (int j = 0; j < nColumns; j++)
                    {
                        //Depth is in the first column
                        if (datasetSelected.ColumnNames[0] == "Depth")
                        {
                            if (j == 0)
                                dataNew[nColumns * i + j] = data[(nColumns - 1) * i + j];
                            else if (j == 1)
                                dataNew[nColumns * i + j] = project.Md2Tvd(data[(nColumns - 1) * i + 0]);
                            else
                            {
                                dataNew[nColumns * i + j] = data[(nColumns - 1) * i + (j - 1)];
                            }
                        }
                        else
                        {//depth is in the second column as timedepth curve
                            if (j < 2)
                                dataNew[nColumns * i + j] = data[(nColumns - 1) * i + j];
                            else if (j == 2)
                                dataNew[nColumns * i + j] = project.Md2Tvd(data[(nColumns - 1) * i + 1]);
                            else
                            {
                                dataNew[nColumns * i + j] = data[(nColumns - 1) * i + (j - 1)];
                            }
                        }
                    }
                }

                dataGridViewProjectData.SetData2(dataNew);
            }
            // LZ end

            // SW start
            //datasetSelected.GetData(out totalRecords, out data);
            //dataGridViewProjectData.SetData2(data);
            // SW end
        }

        //public void RefreshPlots()
        //{
        //    this.ParentControl.Invalidate();
        //}

        /// <summary>
        /// Assuming timeDepthDataset gives the relationship between time and depth of drill bit
        /// 1. sort timeDepthDataset;
        /// 2. foreach dataset in datasetList, 
        ///     a. call DepthMatch to convert time-based dataset to depth-based dataset
        ///     b. removes data with depths are too close, threshold = 0.05.
        ///     c. also adjust depth for each tool by the distance from measurement point to drill bit.
        /// </summary>
        public static List<BWDataset> ApplyDepthSystem(List<BWDataset> datasetList, BWDataset timeDepthDataset, BWDecodeSettings decodeSettings)
        {
            if (timeDepthDataset == null || timeDepthDataset.TotalRecords == 0 ||
                datasetList == null || datasetList.Count == 0 || decodeSettings == null) return null;

            timeDepthDataset.Sort();

            List<BWDataset> depthDatasetList = new List<BWDataset>();
            foreach (BWDataset timeDataDataset in datasetList)
            {
                double shift = 0;
                if (timeDataDataset.DataType == BWDataType.typeDataMwd) shift = decodeSettings.MwdDist2Bit;
                else if (timeDataDataset.DataType == BWDataType.typeDataGamma) shift = decodeSettings.GaDist2Bit;
                else if (timeDataDataset.DataType == BWDataType.typeDataResistivity) shift = decodeSettings.AprDist2Bit;
                else if (timeDataDataset.DataType == BWDataType.typeDataDirRes) shift = decodeSettings.AprDist2Bit + BWDirResTool.MeasOffset;

                BWDataset dataset = DepthMatch(timeDepthDataset, timeDataDataset, shift);
                if (dataset != null && dataset.TotalRecords > 0)
                {
                    depthDatasetList.Add(dataset);
                }
            }

            return depthDatasetList;
        }

        /// <summary>
        /// Depth match: converts time-based dataset to depth-based dataset
        /// removes data with depths are too close, threshold = 0.05.
        /// also adjust depth for each tool by the distance from measurement point to drill bit.
        /// </summary>
        /// <param name="timeDepthDataset"></param>
        /// <param name="dataset"></param>
        /// <param name="depthShift">distance from the measurement point to drill bit for each tool</param>
        /// <returns></returns>
        public static BWDataset DepthMatch(BWDataset timeDepthDataset, BWDataset dataset, double depthShift)
        {
            if (timeDepthDataset == null || timeDepthDataset.TotalRecords == 0) return null;
            if (dataset == null || dataset.TotalRecords == 0) return null;

            //BWDataset depthDataset = new BWDataset(dataset);
            //depthDataset.DepthType = BWDepthType.typeDepthMD;
            //depthDataset.DepthUnit = timeDepthDataset.ValueUnit;
            //if (timeDepthDataset.TotalColumns == 2)
            //{
            //    depthDataset.TotalColumns = 2;
            //    depthDataset.ColumnNames = new String[] { "Depth", dataset.Name };
            //}
            //else if (timeDepthDataset.TotalColumns == 4)
            //{
            //    depthDataset.TotalColumns = 4;
            //    depthDataset.ColumnNames = new String[]{"Depth", dataset.Name, "OnBottom", "IsBad"};
            //}

            //String msg = String.Format("Info: BWGraphViewData::DepthMatch(): timeData Name {0}, TotalColumns: {1}, TotalRecords: {2}", dataset.Name, dataset.TotalColumns, dataset.TotalRecords);
            //BWUtility.DebugLog(msg);

            BWDataset depthDataset = BWLWDDatasetFactory.CreateDepthDataset(dataset, timeDepthDataset.ValueUnit);

            List<BWDataPoint> dataPointList = DepthMatch(timeDepthDataset.GetData(), dataset.GetData(), depthShift);
            depthDataset.SetData(dataPointList);

            //msg = String.Format("Info: BWGraphViewData::DepthMatch(): depthData Name {0}, TotalColumns: {1}, TotalRecords: {2}", depthDataset.Name, depthDataset.TotalColumns, depthDataset.TotalRecords);
            //BWUtility.DebugLog(msg);

            return depthDataset;
        }

        /// <summary>
        /// Depth match: assuming time in timeDepthList is ordered.
        /// removes data with depths are too close, threshold = 0.05.
        /// also adjust depth for each tool by the distance from measurement point to drill bit.
        /// </summary>
        /// <param name="timeDepthList">2 or 4 columns: time, depth, [OnBottom, IsBad]</param>
        /// <param name="timeDataList">2 or 11 columns: time, value, [value1, ..., value7, theta, distance]</param>
        /// <param name="depthShift">distance from the measurement point to drill bit for each tool</param>
        /// <returns>depthDataList has 2 (or 11) or 4 (or 11) columns: depth, value, [value1, ..., value7, theta, distance], [OnBottom, IsBad], depends on timeDepthList</returns>
        public static List<BWDataPoint> DepthMatch(List<BWDataPoint> timeDepthList, List<BWDataPoint> timeDataList, double depthShift)
        {
            if (timeDepthList == null || timeDepthList.Count == 0) return null;
            if (timeDataList == null || timeDataList.Count == 0) return null;

            List<BWDataPoint> depthDataList = new List<BWDataPoint>();

            int totalRecords = timeDepthList.Count;
            int totalColumns = timeDepthList[0].DataPoint.Length;
            double[] timeDepthData = new double[totalRecords * totalColumns];
            for (int i = 0; i < totalRecords; i++)
            {
                for (int j = 0; j < totalColumns; j++)
                {
                    timeDepthData[j + i * totalColumns] = timeDepthList[i][j];
                }
            }

            // totalTimeDataColumns can be
            // 1. 2 columns: Time, Value
            // 2. 11 columns: Time, DirRes0, ..., DirRes7, Theta, Distance
            int totalTimeDataColumns = timeDataList[0].DataPoint.Length;

            double threshold = 0.05;       // remove duplicated depths
            double lastDepth = -1;
            for (int i = 0; i < timeDataList.Count; i++)
            {
                double time = timeDataList[i][0];
                double lastTime = (i > 0) ? timeDataList[i - 1][0] : timeDataList[i][0];
                double nextTime = (i < timeDataList.Count - 1) ? timeDataList[i + 1][0] : timeDataList[i][0];

                //String msg = String.Format("Info: BWGraphViewData::DepthMatch(): i: {0}, time: {1}, lastTime: {2}, nextTime: {3}", i, time, lastTime, nextTime);
                //BWUtility.DebugLog(msg);
                //msg = String.Format("Info: BWGraphViewData::DepthMatch(): timeDepthData[0 + 0 * totalColumns]: {0}, timeDepthData[0 + (totalRecords - 1) * totalColumns]: {1}", timeDepthData[0 + 0 * totalColumns], timeDepthData[0 + (totalRecords - 1) * totalColumns]);
                //BWUtility.DebugLog(msg);

                // will enable for real data
                if (time < timeDepthData[0 + 0 * totalColumns]) continue;
                else if (time > timeDepthData[0 + (totalRecords - 1) * totalColumns]) break;
                else if (time - lastTime > 300 && nextTime - time > 300) continue;

                double depth = 0;
                int lastIndex = -1;
                BWDatasetUtility.BinarySearch(timeDepthData, totalColumns, totalRecords, 0, 1, time, false, out depth, ref lastIndex);

                //msg = String.Format("Info: BWGraphViewData::DepthMatch(): timeDepthData.Length: {0}, totalColumns: {1}, totalRecords: {2}", timeDepthData.Length, totalColumns, totalRecords);
                //BWUtility.DebugLog(msg);
                //msg = String.Format("Info: BWGraphViewData::DepthMatch(): depth: {0}, lastDepth: {1}", depth, lastDepth);
                //BWUtility.DebugLog(msg);

                if (Math.Abs(depth - lastDepth) >= threshold)
                {
                    if (totalTimeDataColumns != 11)
                    {   // regular data, add IsBottom and IsBad columns
                        double[] temp = new double[totalTimeDataColumns + 2];
                        temp[0] = depth - depthShift;
                        for (int j = 1; j < totalTimeDataColumns; j++) temp[j] = timeDataList[i][j];
                        if (totalColumns == 4)
                        {   // time depth dataset has OnBottom and IsBad columns
                            if (lastIndex >= 0)
                            {
                                temp[totalTimeDataColumns] = timeDepthData[lastIndex * totalColumns + 2];      // OnBottom uses timeDepthData's OnBottom
                                temp[totalTimeDataColumns + 1] = timeDepthData[lastIndex * totalColumns + 3];      // IsBad uses timeDepthData's IsBad
                            }
                            else
                            {
                                temp[totalTimeDataColumns] = 1;    // OnBottom is true
                                temp[totalTimeDataColumns + 1] = 0;    // IsBad is false
                            }
                        }
                        else
                        {   // time depth dataset doesn't have OnBottom and IsBad columns
                            temp[totalTimeDataColumns] = 1;    // OnBottom is true
                            temp[totalTimeDataColumns + 1] = 0;    // IsBad is false
                        }

                        BWDataPoint dataPoint = new BWDataPoint(temp);

                        depthDataList.Add(dataPoint);
                        lastDepth = depth;
                    }
                    else
                    {   // DirRes data, do not add IsBottom and IsBad columns
                        double[] temp = new double[totalTimeDataColumns];
                        temp[0] = depth - depthShift;
                        for (int j = 1; j < totalTimeDataColumns; j++) temp[j] = timeDataList[i][j];

                        BWDataPoint dataPoint = new BWDataPoint(temp);

                        depthDataList.Add(dataPoint);
                        lastDepth = depth;
                    }
                }
            }

            return depthDataList;
        }

        /// <summary>
        /// foreach pa curve in datasetList, it creates a corresponding curve with name _CT:
        /// 1. air hang correction
        /// 2. calibration
        /// 3. apply conversion chart
        /// </summary>
        /// <param name="datasetList"></param>
        public static void AirHangCorrectionAndApplyConversionChart(List<BWDataset> datasetList, double[] airHang, double[] calib)
        {
            airHang = validateAirHang(airHang);
            if (airHang == null || airHang.Length != 8) return;

            if (datasetList == null || datasetList.Count == 0) return;

            List<BWDataset> ctDatasetList = null;
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataResistivity) continue;

                int j = 0;
                if (String.Compare(dataset.Name, "H12P", true) == 0) j = 0;
                else if (String.Compare(dataset.Name, "H12A", true) == 0) j = 1;
                else if (String.Compare(dataset.Name, "H34P", true) == 0) j = 2;
                else if (String.Compare(dataset.Name, "H34A", true) == 0) j = 3;
                else if (String.Compare(dataset.Name, "L12P", true) == 0) j = 4;
                else if (String.Compare(dataset.Name, "L12A", true) == 0) j = 5;
                else if (String.Compare(dataset.Name, "L34P", true) == 0) j = 6;
                else if (String.Compare(dataset.Name, "L34A", true) == 0) j = 7;
                else continue;

                BWDataset ctDataset = BWDatasetUtility.FindDatasetInList(dataset.Name, datasetList);
                ctDataset = new BWDataset(dataset);
                ctDataset.Name = dataset.Name + "_CT";
                List<BWDataPoint> dpList = ctDataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;

                    dp[1] -= airHang[j];
                    dp[1] = BWNSRtTables.BWRtTables.GetRtValue(dp[1] * calib[j], (BWEnumResCurves)(j));
                }

                if (ctDatasetList == null) ctDatasetList = new List<BWDataset>();
                ctDatasetList.Add(ctDataset);
            }

            BWDatasetUtility.Merge(datasetList, ctDatasetList, BWDataMergeOption.replaceAll);
        }
        public static double AirHangCorrectionAndApplyConversionChart(double pa, BWEnumResCurves curve, double[] airHang, double[] calib)
        {
            airHang = validateAirHang(airHang);
            if (airHang == null || airHang.Length != 8) return BWDataset.NO_READING;

            double pa_airHang = pa - airHang[(int)curve];
            double pa_ct = BWNSRtTables.BWRtTables.GetRtValue(pa_airHang * calib[(int)curve], curve);

            return pa_ct;
        }

        /// <summary>
        /// foreach pa curve in datasetList, it creates a corresponding curve with name _BC:
        /// 1. air hang correction
        /// 2. calibration
        /// 3. borehole correction
        /// </summary>
        /// <param name="datasetList"></param>
        public void BoreholeCorrection(List<BWDataset> datasetList, BWDataset temperatureDataset, double[] airHang, double[] calib)
        {
            if (datasetList == null || datasetList.Count == 0) return;
            if (boreholeCorrectionObject == null) CreateBoreholeCorrectionObject();
            if (boreholeCorrectionObject == null) return;

            // airhang
            airHang = validateAirHang(airHang);
            if (airHang == null || airHang.Length != 8) return;

            // temperature
            int totalTempRecords = 0;
            double[] tempData = null;
            if (temperatureDataset != null) temperatureDataset.GetData(out totalTempRecords, out tempData);
            int lastIndex = -1;

            List<BWDataset> bcDatasetList = null;
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataResistivity) continue;

                int j = 0;
                if (String.Compare(dataset.Name, "H12P", true) == 0) j = 0;
                else if (String.Compare(dataset.Name, "H12A", true) == 0) j = 1;
                else if (String.Compare(dataset.Name, "H34P", true) == 0) j = 2;
                else if (String.Compare(dataset.Name, "H34A", true) == 0) j = 3;
                else if (String.Compare(dataset.Name, "L12P", true) == 0) j = 4;
                else if (String.Compare(dataset.Name, "L12A", true) == 0) j = 5;
                else if (String.Compare(dataset.Name, "L34P", true) == 0) j = 6;
                else if (String.Compare(dataset.Name, "L34A", true) == 0) j = 7;
                else continue;

                BWDataset bcDataset = BWDatasetUtility.FindDatasetInList(dataset.Name, datasetList);
                bcDataset = new BWDataset(dataset);
                bcDataset.Name = dataset.Name + "_BC";
                List<BWDataPoint> dpList = bcDataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;
                    //dp[1] = BWNSRtTables.BWRtTables.GetRtValue(dp[1], (BWEnumResCurves)(j));
                    //dp[1] = BWNSRtTables.BWRtTables.GetPAValue(dp[1], (BWEnumResCurves)(j));

                    double bhTemp = BWDataset.NO_READING;
                    if (tempData != null && totalTempRecords > 0)
                    {
                        BWDatasetUtility.BinarySearch(tempData, temperatureDataset.TotalColumns, totalTempRecords, 0, 1, dp[0], false, out bhTemp, ref lastIndex);
                    }

                    dp[1] -= airHang[j];
                    dp[1] = boreholeCorrectionObject.BoreholeCorrection(bhTemp, dp[1] * calib[j], (BWEnumResCurves)(j));
                }

                if (bcDatasetList == null) bcDatasetList = new List<BWDataset>();
                bcDatasetList.Add(bcDataset);
            }

            BWDatasetUtility.Merge(datasetList, bcDatasetList, BWDataMergeOption.replaceAll);
        }

        /// <summary>
        /// used on realtime dialog
        /// </summary>
        /// <param name="pa_ct"></param>
        /// <param name="curve"></param>
        /// <param name="bhTemp"></param>
        /// <returns></returns>
        public double BoreholeCorrection(double pa, BWEnumResCurves curve, double bhTemp, double[] airHang, double[] calib)
        {
            if (boreholeCorrectionObject == null) CreateBoreholeCorrectionObject();
            if (boreholeCorrectionObject == null) return BWDataset.NO_READING;

            airHang = validateAirHang(airHang);
            if (airHang == null || airHang.Length != 8) return BWDataset.NO_READING;

            //double pa = BWNSRtTables.BWRtTables.GetPAValue(pa_ct, curve);
            pa -= airHang[(int)curve];
            double pa_bc = boreholeCorrectionObject.BoreholeCorrection(bhTemp, pa * calib[(int)curve], curve);

            return pa_bc;
        }

        public void CreateBoreholeCorrectionObject()
        {
            if (project == null || project.DecodeSettings == null || project.DecodeSettings.SurfaceSettings == null) return;

            double holesize = project.DecodeSettings.SurfaceSettings.Holesize;
            double mudResistivity = project.DecodeSettings.SurfaceSettings.MudResistivity;
            double surfaceTemperature = project.DecodeSettings.SurfaceSettings.SurfaceTemperature;
            bool enableDCC = project.DecodeSettings.SurfaceSettings.EnableDCC;

            if (boreholeCorrectionObject == null ||
                Math.Abs(boreholeCorrectionObject.Holesize - holesize) > 1.0e-6 ||
                Math.Abs(boreholeCorrectionObject.RmSurface - mudResistivity) > 1.0e-6 ||
                Math.Abs(boreholeCorrectionObject.SurfaceTemperature - surfaceTemperature) > 1.0e-6 ||
                boreholeCorrectionObject.EnableDielectricConstantCorrection != enableDCC)
            {
              //  boreholeCorrectionObject = new BWBoreholeCorrection(holesize, mudResistivity, surfaceTemperature, enableDCC);//**--20250421
            }
        }

        //public void CreateBoreholeCorrectionObject(double holesize, double mudResistivity, double surfaceTemperature, bool enableDCC)
        //{
        //    if (boreholeCorrectionObject == null ||
        //        Math.Abs(boreholeCorrectionObject.Holesize - holesize) > 1.0e-6 ||
        //        Math.Abs(boreholeCorrectionObject.RmSurface - mudResistivity) > 1.0e-6 ||
        //        Math.Abs(boreholeCorrectionObject.SurfaceTemperature - surfaceTemperature) > 1.0e-6 ||
        //        boreholeCorrectionObject.EnableDielectricConstantCorrection != enableDCC)
        //    {
        //        boreholeCorrectionObject = new BWBoreholeCorrection(holesize, mudResistivity, surfaceTemperature, enableDCC);
        //    }
        //}

        //public void SetResistivityCalibration(double[] calibration)
        //{
        //    if (calibration == null || (calibration.Length != 8 && calibration.Length != 16)) return;

        //    if (resistivityCalibration == null || resistivityCalibration.Length != 16)
        //    {
        //        resistivityCalibration = new double[16];
        //        for (int i = 0; i < 16; i++) resistivityCalibration[i] = (i < 8) ? 1 : 0;
        //    }

        //    if (calibration.Length == 16) Array.Copy(calibration, resistivityCalibration, 16);
        //    else if (calibration.Length == 8)
        //    {
        //        Array.Copy(calibration, 0, resistivityCalibration, 0, 8);
        //    }
        //}
        //private double calibrateResistivity(double rt, BWEnumResCurves curve)
        //{
        //    if (rt == BWDataset.NO_READING) return rt;

        //    if (resistivityCalibration == null || resistivityCalibration.Length != 16)
        //    {
        //        resistivityCalibration = new double[16];
        //        for (int i = 0; i < 16; i++) resistivityCalibration[i] = (i < 8) ? 1 : 0;
        //    }

        //    double k = resistivityCalibration[(int)curve];
        //    double b = resistivityCalibration[(int)curve + 8];

        //    return k * rt + b;
        //}

        public static void ResistivityCalibration(List<BWDataset> datasetList, BWSurfaceSettings surfaceSettings)
        {
            if (datasetList == null || datasetList.Count == 0) return;
            if (surfaceSettings == null || surfaceSettings.ResCali == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataResistivity) continue;

                int j = 0;
                if (String.Compare(dataset.Name, "H12P_CT", true) == 0 || String.Compare(dataset.Name, "H12P_BC", true) == 0) j = 0;
                else if (String.Compare(dataset.Name, "H12A_CT", true) == 0 || String.Compare(dataset.Name, "H12A_BC", true) == 0) j = 1;
                else if (String.Compare(dataset.Name, "H34P_CT", true) == 0 || String.Compare(dataset.Name, "H34P_BC", true) == 0) j = 2;
                else if (String.Compare(dataset.Name, "H34A_CT", true) == 0 || String.Compare(dataset.Name, "H34A_BC", true) == 0) j = 3;
                else if (String.Compare(dataset.Name, "L12P_CT", true) == 0 || String.Compare(dataset.Name, "L12P_BC", true) == 0) j = 4;
                else if (String.Compare(dataset.Name, "L12A_CT", true) == 0 || String.Compare(dataset.Name, "L12A_BC", true) == 0) j = 5;
                else if (String.Compare(dataset.Name, "L34P_CT", true) == 0 || String.Compare(dataset.Name, "L34P_BC", true) == 0) j = 6;
                else if (String.Compare(dataset.Name, "L34A_CT", true) == 0 || String.Compare(dataset.Name, "L34A_BC", true) == 0) j = 7;
                else continue;

                List<BWDataPoint> dpList = dataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;
                    dp[1] = dp[1] * surfaceSettings.ResCali[j];
                }
            }
        }

        public static double ResistivityCalibration(double res, BWEnumResCurves curve, BWSurfaceSettings surfaceSettings)
        {
            return res * surfaceSettings.ResCali[(int)curve];
        }
        public static void GammaCorrection2(List<BWDataset> datasetList, BWDecodeSettings decodeSettings)
        {
            if (datasetList == null || datasetList.Count == 0) return;
            if (decodeSettings == null) return;
            BWDataset GA_BC = null;
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataGamma || dataset.Name != "GA") continue;
                GA_BC = new BWDataset(dataset);
                GA_BC.Name = dataset.Name + "_BC";
                List<BWDataPoint> dpList = GA_BC.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;
                    dp[1] = GammaCorrection(dp[1], decodeSettings);
                }
                BWDataset ds = BWDatasetUtility.FindDatasetInList(GA_BC.Name, datasetList);
                if (ds == null)
                    datasetList.Add(GA_BC);
                else
                {
                    foreach (BWDataset dataset1 in datasetList)
                    {   // temperary allow GA_BC with DataType of typeDataCurve ???
                        //if (dataset1 == null || dataset1.DataType != BWDataType.typeDataGamma || dataset1.Name != "GA_BC") continue;
                        if (dataset1 == null || dataset1.Name != "GA_BC") continue;

                        if (dataset1.DataType != BWDataType.typeDataGamma) dataset1.DataType = BWDataType.typeDataGamma;
                        BWDatasetUtility.Merge(dataset1, GA_BC, BWDataMergeOption.replaceAll);
                        break;
                    }
                }

                break;
            }



        }
        public static double GetAverageGamma(List<BWDataset> datasetList, BWDecodeSettings decodeSettings)
        {
            if (datasetList == null || datasetList.Count == 0) return 0;
            if (decodeSettings == null) return 0;
            double ga_avg = 0;
            double ga_sum = 0; ;
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataGamma || dataset.Name != "GA") continue;

                List<BWDataPoint> dpList = dataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;
                for (int i = 0; i < dpList.Count; i++)
                {
                    ga_sum += dpList[i][1];
                }
                ga_avg = ga_sum / dpList.Count;
                break;
            }
            return ga_avg;
        }
        public static void RestoreGammaCorrection(List<BWDataset> datasetList, BWDecodeSettings decodeSettings)
        {
            if (datasetList == null || datasetList.Count == 0) return;
            if (decodeSettings == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataGamma || dataset.Name != "GA") continue;

                List<BWDataPoint> dpList = dataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;
                    //dp[1] = (dp[1] - surfaceSettings.GaCorr) * surfaceSettings.GaCali;
                    dp[1] = RestoreGammaCorrection(dp[1], decodeSettings);
                }
            }
        }
        public static void GammaCorrection(List<BWDataset> datasetList, BWDecodeSettings decodeSettings)
        {
            if (datasetList == null || datasetList.Count == 0) return;
            if (decodeSettings == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataGamma) continue;

                List<BWDataPoint> dpList = dataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;
                    //dp[1] = (dp[1] - surfaceSettings.GaCorr) * surfaceSettings.GaCali;
                    dp[1] = GammaCorrection(dp[1], decodeSettings);
                }
            }
        }
        public static double RestoreGammaCorrection(double ga_corr, BWDecodeSettings decodeSettings)
        {
            if (decodeSettings == null || decodeSettings.SurfaceSettings == null || decodeSettings.ToolSettings == null) return ga_corr;
            double tubeOD = decodeSettings.ToolSettings.GammaPressureTubeOD;          // in
            double tubeThickness = 0.1875;    // in
            double collarOD = decodeSettings.ToolSettings.ToolOutsideDiameter;            // in
            double collarID = decodeSettings.ToolSettings.ToolInsideDiameter;              // in

            double holesize = decodeSettings.SurfaceSettings.Holesize;      // in
            double APIScaleFactor = decodeSettings.SurfaceSettings.GaCali;  // CPS/API
            double mudWeight = decodeSettings.SurfaceSettings.MudWeight;    // g/cm3
            mudWeight /= 0.119826;                                          // lb/gal or ppg, 1 lb/gal = 0.119826 g/cm3
            double mudKCL = decodeSettings.SurfaceSettings.MudKCL;          // percentage

            // 1. Collor correction
            double collarThickness = 0.5 * (collarOD - collarID);
            double collarCorrFactor = Math.Exp(0.911 * collarThickness);

            // 2. Mud correction
            double mudThickness = 0.5 * ((holesize - collarOD) + (collarID - tubeOD));
            double mudCorrFactor = Math.Exp(0.00451 * mudWeight * mudThickness);
            if (APIScaleFactor <= 0) return ga_corr;
            double ga = ga_corr * APIScaleFactor / (collarCorrFactor * mudCorrFactor);
            // 3. KCL correction
            if (mudKCL <= 0)
                return ga;
            double tubeCorrFactor = Math.Exp(0.911 * tubeThickness);
            double innerMudThickness = 0.5 * (collarID - tubeOD);
            double outerMudThickness = 0.5 * (holesize - collarOD);
            double innerMudCorrAPI = mudKCL * (-0.019 * innerMudThickness * innerMudThickness + 0.441 * innerMudThickness + 0.016);
            double outerMudCorrAPI = mudKCL * (-0.019 * outerMudThickness * outerMudThickness + 0.441 * outerMudThickness + 0.016);
            ga_corr = ga_corr + (innerMudCorrAPI / tubeCorrFactor) + (outerMudCorrAPI / collarCorrFactor);
            ga = ga_corr * APIScaleFactor / (collarCorrFactor * mudCorrFactor);
            return ga;

        }
        public static double GammaCorrection(double ga, BWDecodeSettings decodeSettings)
        {
            if (decodeSettings == null || decodeSettings.SurfaceSettings == null || decodeSettings.ToolSettings == null) return ga;

            double tubeOD = decodeSettings.ToolSettings.GammaPressureTubeOD;          // in
            double tubeThickness = 0.1875;    // in
            double collarOD = decodeSettings.ToolSettings.ToolOutsideDiameter;            // in
            double collarID = decodeSettings.ToolSettings.ToolInsideDiameter;              // in

            double holesize = decodeSettings.SurfaceSettings.Holesize;      // in
            double APIScaleFactor = decodeSettings.SurfaceSettings.GaCali;  // CPS/API
            double mudWeight = decodeSettings.SurfaceSettings.MudWeight;    // g/cm3
            mudWeight /= 0.119826;                                          // lb/gal or ppg, 1 lb/gal = 0.119826 g/cm3
            double mudKCL = decodeSettings.SurfaceSettings.MudKCL;          // percentage

            // 1. Collor correction
            double collarThickness = 0.5 * (collarOD - collarID);
            double collarCorrFactor = Math.Exp(0.911 * collarThickness);

            // 2. Mud correction
            double mudThickness = 0.5 * ((holesize - collarOD) + (collarID - tubeOD));
            double mudCorrFactor = Math.Exp(0.00451 * mudWeight * mudThickness);

            if (APIScaleFactor <= 0) return ga;
            double ga_corr = ga * collarCorrFactor * mudCorrFactor / APIScaleFactor;

            // 3. KCL correction
            if (mudKCL <= 0) return ga_corr;

            double tubeCorrFactor = Math.Exp(0.911 * tubeThickness);
            double innerMudThickness = 0.5 * (collarID - tubeOD);
            double outerMudThickness = 0.5 * (holesize - collarOD);
            double innerMudCorrAPI = mudKCL * (-0.019 * innerMudThickness * innerMudThickness + 0.441 * innerMudThickness + 0.016);
            double outerMudCorrAPI = mudKCL * (-0.019 * outerMudThickness * outerMudThickness + 0.441 * outerMudThickness + 0.016);

            ga_corr = ga_corr - (innerMudCorrAPI / tubeCorrFactor) - (outerMudCorrAPI / collarCorrFactor);

            return ga_corr;
        }

        /// <summary>
        /// used only in memory data process. realtime Mwd data have been corrected after decoding
        /// </summary>
        /// <param name="datasetList"></param>
        /// <param name="surfaceSettings"></param>
        public static void MwdCorrection(List<BWDataset> datasetList, BWSurfaceSettings surfaceSettings)
        {
            if (datasetList == null || datasetList.Count == 0) return;
            if (surfaceSettings == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null || dataset.DataType != BWDataType.typeDataMwd) continue;
                String dsName = dataset.Name;
                if (String.Compare(dsName, "INC", true) != 0 &&
                    String.Compare(dsName, "AZI", true) != 0) continue;

                List<BWDataPoint> dpList = dataset.GetData();
                if (dpList == null || dpList.Count == 0) continue;

                foreach (BWDataPoint dp in dpList)
                {
                    if (dp == null || dp.DataPoint.Length < 2) continue;
                    double corr = (String.Compare(dsName, "INC", true) == 0) ? surfaceSettings.IncCorr : surfaceSettings.AziCorr;
                    dp[1] = dp[1] + corr;
                }
            }
        }

        // convert airHang32 to airHang8, airHang32 can be 8 compensated data
        private static double[] validateAirHang(double[] airHang32)
        {
            double[] airHang8 = null;

            //if (airHang32 == null) airHang8 = new double[] { 0.42380, 5.36670, 0.71310, 8.50840, 0.20170, 5.33410, 0.06170, 8.50890 };   // comes from an actual tool
            if (airHang32 == null)
            {   // comes from model with epsilon correction
                double[] airhang_4 = { 0.00411, 5.60720, 0.00299, 8.71128, 0.01412, 5.60948, 0.01039, 8.71236 };
                double[] airhang_6 = { 0.00960, 5.48258, 0.00028, 8.43954, 0.02812, 5.48307, -0.00017, 8.44126 };
                double[] airhang_8 = { -0.00092, 5.38927, -0.00191, 8.26438, -0.00419, 5.39270, -0.00333, 8.26712 };
                if (BWRtTables.ToolSize == BWEnumResToolSize.BWR6) airHang8 = airhang_6;
                else if (BWRtTables.ToolSize == BWEnumResToolSize.BWR4) airHang8 = airhang_4;
                else if (BWRtTables.ToolSize == BWEnumResToolSize.BWR8) airHang8 = airhang_8;
            }
            else if (airHang32.Length == 32)
            {
                BWResData resData = new BWResData(airHang32);
                airHang8 = resData.Compensated;
            }
            else if (airHang32.Length == 8) airHang8 = airHang32;

            return airHang8;
        }

        // initialPlots
        private void initialPlots()
        {
            createPlots();
            initialPlotSettings();
            layoutPlots();
        }
        private void createPlots()
        {
            // create and place plots
            // 1        resPlot
            // 2        gamPlot
            TotalXYPlots = 2;
            xyPlots = new BWXYPlot[2];

            //mwdPlot = new BWXYPlot(Graphics, ParentControl, ClientRectangle);
            resPlot = new BWXYPlot(Graphics, ParentControl, ClientRectangle);
            gamPlot = new BWXYPlot(Graphics, ParentControl, ClientRectangle);

            //xyPlots[0] = mwdPlot;
            xyPlots[0] = resPlot;
            xyPlots[1] = gamPlot;

            foreach (BWXYPlot plot in xyPlots)
            {
                SubscribePlotEvents(plot);
                plot.PlotType = BWPlotType.XYPlotLWD;       // curves may have 4 columns: Depth, Value, OnBottom, IsBad
            }
        }
        private void initialPlotSettings()
        {
            // setup all axis names
            //mwdPlot.XYPlotSettings.XAxis.Name = "Mwd";
            resPlot.XYPlotSettings.XAxis.Name = "Resistivity";
            resPlot.XYPlotSettings.XAxis.IsLog = true;
            gamPlot.XYPlotSettings.XAxis.Name = "Gamma";

            String[] symbolNames = BWSymbol.GetSymbolList();

            // Override default MWD plot settings  
            ////AZI 0
            ////INC 1
            ////RPM 2
            ////TEM 3
            ////HTF 4
            ////MTF 5
            ////DIP 6
            //initialPlotCurveSettings(mwdPlot, "AZI", Color.Red, 2.0f, Color.Green, symbolNames[0], 0, 360);
            //initialPlotCurveSettings(mwdPlot, "INC", Color.Green, 2.0f, Color.Blue, symbolNames[1], 0, 180);
            //initialPlotCurveSettings(mwdPlot, "RPM", Color.Blue, 2.0f, Color.Cyan, symbolNames[2], 0, 180);
            //initialPlotCurveSettings(mwdPlot, "TEM", Color.Purple, 2.0f, Color.Purple, symbolNames[3], -20, 180);
            //initialPlotCurveSettings(mwdPlot, "HTF", Color.SaddleBrown, 2.0f, Color.Orange, symbolNames[4], 0, 360);
            //initialPlotCurveSettings(mwdPlot, "MTF", Color.SaddleBrown, 2.0f, Color.Brown, symbolNames[5], 0, 360);
            //initialPlotCurveSettings(mwdPlot, "DIP", Color.DarkMagenta, 2.0f, Color.Red, symbolNames[0], 0, 90);
            //mwdPlot.XYPlotSettings.XAxis.ViewMin = 0;
            //mwdPlot.XYPlotSettings.XAxis.ViewMax = 360;
            //mwdPlot.XYPlotSettings.YAxis.ReversedScale = true;
            //mwdPlot.XYPlotSettings.YAxis.IsTickVertical = true;

            //Override default Resistivity plot settings 
            //L12P
            //L12P_CT
            //L12P_BC
            //L34P
            //L34P_CT
            //L34P_BC
            initialPlotCurveSettings(resPlot, BWUftTelMemData.RTResCurveName1, Color.Purple, 2.0f, Color.Green, symbolNames[0], -20, 180, false);
            initialPlotCurveSettings(resPlot, BWUftTelMemData.RTResCurveName1 + "_CT", Color.Purple, 2.0f, Color.Blue, symbolNames[1], -20, 180, true);
            initialPlotCurveSettings(resPlot, BWUftTelMemData.RTResCurveName1 + "_BC", Color.Purple, 2.0f, Color.Cyan, symbolNames[2], -20, 180, true);
            initialPlotCurveSettings(resPlot, BWUftTelMemData.RTResCurveName2, Color.Green, 2.0f, Color.Purple, symbolNames[3], 5, 30, false);
            initialPlotCurveSettings(resPlot, BWUftTelMemData.RTResCurveName2 + "_CT", Color.Green, 2.0f, Color.Orange, symbolNames[4], 5, 30, true);
            initialPlotCurveSettings(resPlot, BWUftTelMemData.RTResCurveName2 + "_BC", Color.Green, 2.0f, Color.Brown, symbolNames[5], 5, 30, true);
            resPlot.XYPlotSettings.XAxis.ViewMin = 0.2;
            resPlot.XYPlotSettings.XAxis.ViewMax = 200;
            resPlot.XYPlotSettings.YAxis.ReversedScale = true;
            resPlot.XYPlotSettings.YAxis.IsTickVertical = true;

            // Gamma 
            initialPlotCurveSettings(gamPlot, "GA", Color.Blue, 2.0f, Color.Red, symbolNames[0], 0, 200, true);
            //initialPlotCurveSettings(gamPlot, "GA_BC", Color.Azure, 2.0f, Color.Red, symbolNames[1], 0, 200, true);
            gamPlot.XYPlotSettings.XAxis.ViewMin = 0;
            gamPlot.XYPlotSettings.XAxis.ViewMax = 200;

            gamPlot.XYPlotSettings.YAxis.ReversedScale = true;
            gamPlot.XYPlotSettings.YAxis.IsTickVertical = true;

            foreach (BWXYPlot plot in xyPlots)
            {
                plot.XYPlotSettings.Landscape = false;
                plot.XYPlotSettings.YAxis.ReversedScale = true;
                plot.XYPlotSettings.YAxis.IsTickVertical = true;
                plot.XYPlotSettings.YAxis.Name = "Depth";
                plot.ZoomX = false;
                plot.ZoomY = true;
            }
        }
        protected override void layoutPlots()
        {
            // basic checking
            if (resPlot == null || gamPlot == null) return;

            // useful variables
            int left = ClientRectangle.Left;
            int right = ClientRectangle.Right;
            int top = ClientRectangle.Top;
            int bottom = ClientRectangle.Bottom;
            int width = ClientRectangle.Width;
            int height = ClientRectangle.Height;

            //mwdPlot.Visible = true;
            //mwdPlot.Location = new Point(left, top);
            //mwdPlot.Size = new Size(width / 3, height);

            resPlot.Visible = true;
            resPlot.Location = new Point(left, top);
            resPlot.Size = new Size(width / 2, height);

            gamPlot.Visible = true;
            gamPlot.Location = new Point(left + width / 2, top);
            gamPlot.Size = new Size(width / 2, height);
        }
        private void initialPlotCurveSettings(BWXYPlot xyPlot, String curveName, Color color, float width, Color symbolColor,
            String symbol, double min, double max, bool display)
        {
            int index;
            BWDisplayProperty dp;

            index = xyPlot.XYPlotSettings.GetDisplaySettingIndex(curveName);
            if (index >= 0 && index < xyPlot.XYPlotSettings.DisplayPropertyList.Count)
            {
                dp = xyPlot.XYPlotSettings.DisplayPropertyList[index];
                dp.Color = color;
                dp.Width = width;
                dp.ShowSymbol = false;
                dp.SymbolColor = symbolColor;
                dp.Symbol = symbol;
                dp.TempAxisViewMin = min;
                dp.TempAxisViewMax = max;
                dp.Display = display;
            }
            else
            {
                dp = new BWDisplayProperty(curveName);
                dp.Color = color;
                dp.Width = width;
                dp.ShowSymbol = false;
                dp.SymbolColor = symbolColor;
                dp.Symbol = symbol;
                dp.TempAxisViewMin = min;
                dp.TempAxisViewMax = max;
                dp.Display = display;
                xyPlot.XYPlotSettings.DisplayPropertyList.Add(dp);
            }
        }
    }

    public struct BWDirRes
    {
        public double MD;
        public double BitMD;
        public double SensorMD;
        public String Name { get { return (DirResDataset == null) ? "Unknown" : DirResDataset.Name; } }

        public double LowResistivity;
        public double Temperature;
        public double CaliFactor;
        public double TempFactor;

        public BWDataset DirResDataset;
    }

    public class BWGraphViewDirRes : BWGraphView
    {
        // 2 plots, image, curve
        private BWXYPlotImage imagePlot;
        private BWXYPlotDirRes curvePlot;

        // image dataset having 9 columns: depth + 8 sectors
        //private BWDataset dirResDataset;
        // includes dir res datasets at different depths 
        public List<BWDirRes> DirResList;

        public BWXYPlotSetting ImagePlotSettings
        {
            get
            {
                if (imagePlot != null) return imagePlot.XYPlotSettings;
                else return new BWXYPlotSetting();
            }
        }
        public double Theta
        {
            get
            {
                if (imagePlot == null) return BWDataset.NO_READING;
                else return imagePlot.Theta;
            }
        }

        public double LowResistivity;
        public double Temperature;
        public double CaliFactor;
        public double TempFactor;

        public BWGraphViewDirRes()
            : base()
        {
            initialPlots();
        }

        public BWGraphViewDirRes(Control parentControl)
            : base(parentControl)
        {
            initialPlots();

            DirResList = new List<BWDirRes>();

            LowResistivity = 2.0;
            Temperature = 25;
            CaliFactor = 2.02e-7;
            TempFactor = 1.707;
        }

        public override void Load()
        {
            if (DatasetList == null || DatasetList.Count == 0) return;

            //foreach (BWXYPlot plot in xyPlots) plot.DatasetList = DatasetList;

            //dirResDataset = DatasetList[0];
            //ImagePlotSettings.MinValue = (float)dirResDataset.MinValue;
            //ImagePlotSettings.MaxValue = (float)dirResDataset.MaxValue;

            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot.DatasetList == null) plot.DatasetList = new List<BWDataset>();
                plot.DatasetList.Clear();
            }

            foreach (BWDataset dataset in DatasetList)
            {
                if (dataset == null) continue;

                if (dataset.DataType == BWDataType.typeDataDirRes || dataset.DataType == BWDataType.typeDataImage)
                {
                    imagePlot.DatasetList.Add(dataset);
                }
                else if (dataset.DataType == BWDataType.typeDataResistivity)
                {
                    curvePlot.DatasetList.Add(dataset);

                    // add regular resistivity dataset on image plot
                    if (String.Compare(dataset.Name, BWUftTelMemData.RTResCurveName1 + "_BC", true) == 0)
                    {
                        imagePlot.ResistivityDataset = dataset;
                    }
                }
            }

            imagePlot.ColorSettingChanged();

            //curvePlot.SeparateDataset();
            //curvePlot.XYPlotSettings.YAxis.ViewMin = ImagePlotSettings.MinValue;
            //curvePlot.XYPlotSettings.YAxis.ViewMax = ImagePlotSettings.MaxValue;

            //FullView();
            Draw();
        }

        //public override void FullView()
        //{
        //    if (xyPlots == null) return;

        //    foreach (BWXYPlot plot in xyPlots)
        //    {
        //        if (plot == null) continue;
        //        plot.FullView();
        //    }

        //    RefreshPlots();
        //}

        public override void RefreshPlots()
        {
            imagePlot.ColorSettingChanged();

            this.ParentControl.Invalidate();
        }

        public void AddBackgroundResistivity(bool add)
        {
            imagePlot.AddBackRes = add;
            //RefreshPlots();
        }

        public void OnXChanged()
        {
            if (imagePlot != null) imagePlot.OnChangeViewX();
        }

        // to be deleted
        public void DisplaySelectedCurve(BWDataset dataset)
        {
            imagePlot.XYPlotSettings.SetDisplaySettingDisplay(dataset.Name, true, BWDatasetUtility.GetDataTypeName(dataset.DataType));
        }

        // initialPlots
        private void initialPlots()
        {
            createPlots();
            initialPlotSettings();
            layoutPlots();
        }
        private void createPlots()
        {
            // create and place plots
            // 1        imagePlot
            // 2        curvePlot
            TotalXYPlots = 2;
            xyPlots = new BWXYPlot[2];

            imagePlot = new BWXYPlotImage(Graphics, ParentControl, ClientRectangle);
            curvePlot = new BWXYPlotDirRes(Graphics, ParentControl, ClientRectangle);

            xyPlots[0] = imagePlot;
            xyPlots[1] = curvePlot;

            foreach (BWXYPlot plot in xyPlots)
            {
                plot.Visible = true;
                SubscribePlotEvents(plot);
            }
        }
        private void initialPlotSettings()
        {
            // imagePlot
            BWXYPlotSetting plotSetting = imagePlot.XYPlotSettings;
            plotSetting.XAxis.Name = "MD";
            plotSetting.XAxis.EnableName = false;
            plotSetting.YAxis.EnableName = false;
            plotSetting.ShowMajorGrid = false;
            plotSetting.ShowMinorGrid = false;
            plotSetting.BackColor = Color.Cyan;
            plotSetting.EnableLegend = false;
            //plotSetting.MinValue = (float)dirResDataset.MinValue;
            //plotSetting.MaxValue = (float)dirResDataset.MaxValue;
            plotSetting.MinValue = 0;
            plotSetting.MaxValue = 1;
            plotSetting.YAxis.ViewMin = 0;
            plotSetting.YAxis.ViewMax = 360;
            plotSetting.ShowColorBar = true;
            plotSetting.InterpMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            //BWDisplayProperty dp = new BWDisplayProperty(dirResDataset.Name);
            BWDisplayProperty dp = new BWDisplayProperty("IDirRes");
            dp.CurveType = BWDatasetUtility.GetDataTypeName(BWDataType.typeDataImage);
            plotSetting.AddDisplayProperty(dp);
            imagePlot.XYPlotSettings = plotSetting;
            imagePlot.ZoomY = false;

            // curvePlot
            plotSetting = curvePlot.XYPlotSettings;
            plotSetting.XAxis.Name = "MD";
            plotSetting.YAxis.EnableName = false;
            //plotSetting.ShowMajorGrid = false;
            //plotSetting.ShowMinorGrid = false;
            //plotSetting.BackColor = Color.LightGreen;
            plotSetting.ShowMajorGrid = true;
            plotSetting.ShowMinorGrid = true;
            plotSetting.EnableLegend = false;
            //plotSetting.MinValue = (float)dirResDataset.MinValue;
            //plotSetting.MaxValue = (float)dirResDataset.MaxValue;
            plotSetting.YAxis.IsLog = true;
            plotSetting.YAxis.ViewMin = 1;
            plotSetting.YAxis.ViewMax = 1000;
            //plotSetting.ShowColorBar = true;
            //dp = new BWDisplayProperty(dirResDataset.Name);
            //for (int i = 0; i < 8; i++)
            //{
            //    dp = new BWDisplayProperty("DirRes" + i * 45);
            //    dp.CurveType = BWDataType.typeDataCurve.ToString();
            //    dp.Color = BWXYPlotSetting.GetDefaultColor(i);
            //    dp.Width = 2;
            //    plotSetting.AddDisplayProperty(dp);
            //}
            curvePlot.XYPlotSettings = plotSetting;

            initialPlotCurveSettings(curvePlot, "L12P_BC", Color.Green, 2.0f, Color.Blue, "Plus", 1, 1000, true);
            initialPlotCurveSettings(curvePlot, "L34P_BC", Color.Red, 2.0f, Color.Red, "Cross", 1, 1000, true);
        }
        private void initialPlotCurveSettings(BWXYPlot xyPlot, String curveName, Color color, float width, Color symbolColor,
            String symbol, double min, double max, bool display)
        {
            int index;
            BWDisplayProperty dp;

            index = xyPlot.XYPlotSettings.GetDisplaySettingIndex(curveName);
            if (index >= 0 && index < xyPlot.XYPlotSettings.DisplayPropertyList.Count)
            {
                dp = xyPlot.XYPlotSettings.DisplayPropertyList[index];
                dp.Color = color;
                dp.Width = width;
                dp.ShowSymbol = false;
                dp.SymbolColor = symbolColor;
                dp.Symbol = symbol;
                dp.TempAxisViewMin = min;
                dp.TempAxisViewMax = max;
                dp.Display = display;
            }
            else
            {
                dp = new BWDisplayProperty(curveName);
                dp.Color = color;
                dp.Width = width;
                dp.ShowSymbol = false;
                dp.SymbolColor = symbolColor;
                dp.Symbol = symbol;
                dp.TempAxisViewMin = min;
                dp.TempAxisViewMax = max;
                dp.Display = display;
                xyPlot.XYPlotSettings.DisplayPropertyList.Add(dp);
            }
        }
    }

    //public class BWResData
    //{
    //    // 32 double
    //    public double[] resData;

    //    public double[] PH;             // 8, 2M
    //    public double[] AH;             // 8, 2M
    //    public double[] PL;             // 8, 500K
    //    public double[] AL;             // 8, 500K

    //    public double[] PHD;             // 4, 2M
    //    public double[] AHD;             // 4, 2M
    //    public double[] PLD;             // 4, 500K
    //    public double[] ALD;             // 4, 500K

    //    public double[] PHC;             // 2, 2M
    //    public double[] AHC;             // 2, 2M
    //    public double[] PLC;             // 2, 500K
    //    public double[] ALC;             // 2, 500K

    //    // 8 compensated data
    //    public double[] Compensated
    //    {
    //        get
    //        {
    //            if (PHC == null || AHC == null || PLC == null || ALC == null) return null;

    //            double[] compData = new double[8];
    //            compData[0] = PHC[0];
    //            compData[1] = AHC[0];
    //            compData[2] = PHC[1];
    //            compData[3] = AHC[1];
    //            compData[4] = PLC[0];
    //            compData[5] = ALC[0];
    //            compData[6] = PLC[1];
    //            compData[7] = ALC[1];

    //            return compData;
    //        }
    //    }

    //    public BWResData(double[] resRawData)
    //    {
    //        if (resRawData == null || resRawData.Length < 32) return;

    //        resData = new double[32];
    //        Array.Copy(resRawData, resData, 32);

    //        PH = new double[8];
    //        AH = new double[8];
    //        PL = new double[8];
    //        AL = new double[8];

    //        PHD = new double[4];
    //        AHD = new double[4];
    //        PLD = new double[4];
    //        ALD = new double[4];

    //        PHC = new double[2];
    //        AHC = new double[2];
    //        PLC = new double[2];
    //        ALC = new double[2];

    //        separation();
    //    }

    //    private void separation()
    //    {
    //        for (int t = 0; t < 4; t++)
    //        {
    //            for (int r = 0; r < 2; r++)
    //            {
    //                PH[2 * t + r] = resData[4 * t + 2 * r];
    //                AH[2 * t + r] = resData[4 * t + 2 * r + 1];

    //                PL[2 * t + r] = resData[16 + 4 * t + 2 * r];
    //                AL[2 * t + r] = resData[16 + 4 * t + 2 * r + 1];
    //            }
    //        }

    //        for (int t = 0; t < 4; t++)
    //        {
    //            if (t % 2 == 0)
    //            {   // T1 and T3: P1 - P2, A2 - A1
    //                // 2M
    //                PHD[t] = phaseDiffLimit(PH[2 * t + 0] - PH[2 * t + 1]);
    //                AHD[t] = phaseDiffLimit(AH[2 * t + 1] - AH[2 * t + 0]);
    //                // 500K
    //                PLD[t] = phaseDiffLimit(PL[2 * t + 0] - PL[2 * t + 1]);
    //                ALD[t] = phaseDiffLimit(AL[2 * t + 1] - AL[2 * t + 0]);
    //            }
    //            else
    //            {   // T2 and T4: P2 - P1, A1 - A2
    //                // 2M
    //                PHD[t] = phaseDiffLimit(PH[2 * t + 1] - PH[2 * t + 0]);
    //                AHD[t] = phaseDiffLimit(AH[2 * t + 0] - AH[2 * t + 1]);
    //                // 500K
    //                PLD[t] = phaseDiffLimit(PL[2 * t + 1] - PL[2 * t + 0]);
    //                ALD[t] = phaseDiffLimit(AL[2 * t + 0] - AL[2 * t + 1]);
    //            }
    //        }

    //        for (int s = 0; s < 2; s++)
    //        {
    //            PHC[s] = (PHD[2 * s] + PHD[2 * s + 1]) / 2;
    //            AHC[s] = (AHD[2 * s] + AHD[2 * s + 1]) / 2;
    //            PLC[s] = (PLD[2 * s] + PLD[2 * s + 1]) / 2;
    //            ALC[s] = (ALD[2 * s] + ALD[2 * s + 1]) / 2;

    //            //// prevent PHC and PLC are negative
    //            //if (PHD[2 * s] < 0 && PHD[2 * s + 1] < 0) PHC[s] += 180;
    //            //if (PLD[2 * s] < 0 && PLD[2 * s + 1] < 0) PLC[s] += 180;

    //            // prevent PHC and PLC are close 179 or -179
    //            if (PHC[s] < -150) PHC[s] += 180;
    //            if (PLC[s] < -150) PLC[s] += 180;
    //            if (PHC[s] > 150) PHC[s] -= 180;
    //            if (PLC[s] > 150) PLC[s] -= 180;
    //        }
    //    }

    //    private double phaseDiffLimit(double v)
    //    {
    //        if (v < -180) return v + 360;
    //        else if (v > 180) return v - 360;
    //        else return v;
    //    }
    //}

    /// <summary>
    /// To display the difference of x, y values for two points.
    /// x is time, y is correlated value.
    /// points are from user click on decodedPlot.
    /// It is mainly for measuring minimum pulse height
    /// </summary>
    public struct BWTwoPointDiff
    {
        public bool IsP1;
        public Point P1;
        public Point P2;
    }

    public class BWLWDDatasetFactory
    {
        public static BWDataset CreateTimeDataset(String uftName)
        {
            BWDataset dataset = new BWDataset();
            String curveName = BWUftTelMemData.ConvertRTCurveName(uftName);
            dataset.Name = curveName;
            dataset.DepthType = BWDepthType.typeTime;
            dataset.DepthUnit = EnumUnit.SECONDS.ToString();
            dataset.TotalColumns = 2;
            dataset.ColumnNames = new string[] { "Time", dataset.Name };
            BWUftData uftData = BWUftTelMemData.FindUftDataInList(uftName, BWUftTelMemData.DefaultUftDataList);
            if (String.Compare(uftData.ToolName, "Mwd", true) == 0) dataset.DataType = BWDataType.typeDataMwd;
            else if (String.Compare(uftData.ToolName, "Gamma", true) == 0) dataset.DataType = BWDataType.typeDataGamma;
            else if (String.Compare(uftData.ToolName, "Resistivity", true) == 0) dataset.DataType = BWDataType.typeDataResistivity;
            else if (String.Compare(uftData.ToolName, "DirRes", true) == 0)
            {
                dataset.TotalColumns = 11;
                dataset.ColumnNames = new string[] { "Time", "DirRes0", "DirRes1", "DirRes2", "DirRes3", "DirRes4", "DirRes5", "DirRes6", "DirRes7", "Theta", "Distance" };
                dataset.DataType = BWDataType.typeDataDirRes;
            }
            dataset.ValueUnit = uftData.Units;

            return dataset;
        }

        public static BWDataset CreateDepthDataset(BWDataset timeDataset, String depthUnit)
        {
            if (timeDataset == null) return null;

            BWDataset depthDataset = new BWDataset(timeDataset);
            depthDataset.DepthType = BWDepthType.typeDepthMD;
            depthDataset.DepthUnit = depthUnit;

            if (timeDataset.DataType == BWDataType.typeDataMwd ||
                timeDataset.DataType == BWDataType.typeDataGamma ||
                timeDataset.DataType == BWDataType.typeDataResistivity)
            {
                depthDataset.TotalColumns = 4;
                depthDataset.ColumnNames = new string[] { "Depth", timeDataset.Name, "OnBottom", "IsBad" };
            }
            else if (timeDataset.DataType == BWDataType.typeDataDirRes)
            {
                //depthDataset.TotalColumns = 11;
                //depthDataset.ColumnNames = new string[] { "Depth", "DirRes0", "DirRes1", "DirRes2", "DirRes3", "DirRes4", "DirRes5", "DirRes6", "DirRes7", "OnBottom", "IsBad" };
                depthDataset.TotalColumns = 11;
                depthDataset.ColumnNames = new string[] { "Depth", "DirRes0", "DirRes1", "DirRes2", "DirRes3", "DirRes4", "DirRes5", "DirRes6", "DirRes7", "Theta", "Distance" };
            }

            return depthDataset;
        }
    }
}
