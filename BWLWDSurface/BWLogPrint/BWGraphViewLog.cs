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


namespace BWNSLWDSurface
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

        public virtual void Resize()
        {
            Graphics = ParentControl.CreateGraphics();
            ClientRectangle = ParentControl.ClientRectangle;
            Draw();
        }

        public virtual void Draw()
        {
        }

        public virtual void FullView()
        {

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
            BWXYPlot xyPlot = GetXYPlot(e.Location);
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

        public virtual BWXYPlot GetXYPlot(Point pt)
        {
            return null;
        }

        public virtual void DrawReversibleCrossLines(Point point)
        {
            return;
        }
    }

    public class BWGraphViewLog : BWGraphView
    {
        public BWXYPlot ResPlot
        {
            get { return resPlot; }
            set { resPlot = value; }
        }
        public BWXYPlot GamPlot
        {
            get { return gamPlot; }
            set { gamPlot = value; }
        }
        public BWXYPlot[] XYPlots
        {
            get { return xyPlots; }
        }

        // 2 plots, resistivity, and gamma
        private BWXYPlot resPlot;
        private BWXYPlot gamPlot;

        private BWXYPlot[] xyPlots;

        public BWGraphViewLog()
            : base()
        {
            initialPlots();
        }

        public BWGraphViewLog(Control parentControl)
            : base(parentControl)
        {
            initialPlots();
        }

        public override void Load()
        {
            if (DatasetList == null || DatasetList.Count == 0) return;

            foreach (BWXYPlot plot in xyPlots) plot.RemoveAllDatasets();
            
            foreach (BWDataset dataset in DatasetList)
            {
                if (dataset == null || dataset.TotalRecords == 0) continue;

                if (dataset.DataType == BWDataType.typeDataResistivity)
                {
                    resPlot.AddDataset(dataset);
                }
                else if (dataset.DataType == BWDataType.typeDataGamma)
                {
                    gamPlot.AddDataset(dataset);
                }
            }
        }

        public static void Test()
        {
        }

        public override void FullView()
        {
            if (xyPlots == null) return;

            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot == null) continue;
                plot.FullView();
            }

            RefreshPlots();
        }

        public void RefreshPlots()
        {
            //this.ParentControl.Invalidate(true);
            Draw();
        }
    
        // plot related events, used to change view limits together
        private void SubscribePlotEvents(BWXYPlot plot)
        {
            plot.ViewYChanged += new BWEvent(OnViewYChanged);
        }
        protected void OnViewYChanged(object sender, BWEventArgs e)
        {
            BWXYPlot plot = (BWXYPlot)sender;
            if (plot == null) return;

            double minView = plot.XYPlotSettings.YAxis.ViewMin;
            double maxView = plot.XYPlotSettings.YAxis.ViewMax;

            foreach (BWXYPlot xyplot in xyPlots)
            {
                xyplot.XYPlotSettings.YAxis.ViewMin = minView;
                xyplot.XYPlotSettings.YAxis.ViewMax = maxView;
            }
        }

        // plots related methods
        public override void Resize()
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
        public override void Draw()
        {
            if (ReDraw == false) return;

            foreach (BWXYPlot plot in xyPlots)
            {
                if (plot.Visible == true) plot.Draw();
            }
        }
        public override BWXYPlot GetXYPlot(Point pt)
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

            //ClientRectangle.Inflate(0, -100);
            resPlot = new BWXYPlot(Graphics, ParentControl, ClientRectangle);
            gamPlot = new BWXYPlot(Graphics, ParentControl, ClientRectangle);

            xyPlots[0] = resPlot;
            xyPlots[1] = gamPlot;

            foreach (BWXYPlot plot in xyPlots) SubscribePlotEvents(plot);
        }
        private void initialPlotSettings()
        {
            // setup all axis names
            resPlot.XYPlotSettings.XAxis.Name = "Resistivity";
            resPlot.XYPlotSettings.XAxis.IsLog = true;
            gamPlot.XYPlotSettings.XAxis.Name = "Gamma";

            String[] symbolNames = BWSymbol.GetSymbolList();

            //Override default Resistivity plot settings 
            //H12P_CT
            //H12A_CT
            //H34P_CT
            //H34A_CT
            //L12P_CT
            //L12A_CT
            //L34P_CT
            //L34A_CT
            initialPlotCurveSettings(resPlot, "H12P_CT", Color.Red, 2.0f, Color.Blue, symbolNames[0], 0.2, 200);
            initialPlotCurveSettings(resPlot, "H12A_CT", Color.Yellow, 2.0f, Color.Cyan, symbolNames[1], 0.2, 200);
            initialPlotCurveSettings(resPlot, "H34P_CT", Color.Green, 2.0f, Color.Orange, symbolNames[2], 0.2, 200);
            initialPlotCurveSettings(resPlot, "H34A_CT", Color.Purple, 2.0f, Color.Brown, symbolNames[3], 0.2, 200);
            initialPlotCurveSettings(resPlot, "L12P_CT", Color.Pink, 2.0f, Color.Blue, symbolNames[0], 0.2, 200);
            initialPlotCurveSettings(resPlot, "L12A_CT", Color.Brown, 2.0f, Color.Cyan, symbolNames[1], 0.2, 200);
            initialPlotCurveSettings(resPlot, "L34P_CT", Color.Blue, 2.0f, Color.Orange, symbolNames[2], 0.2, 200);
            initialPlotCurveSettings(resPlot, "L34A_CT", Color.Black, 2.0f, Color.Brown, symbolNames[3], 0.2, 200);
            resPlot.XYPlotSettings.XAxis.ViewMin = 0.2;
            resPlot.XYPlotSettings.XAxis.ViewMax = 200;
            resPlot.XYPlotSettings.YAxis.ReversedScale = true;
            resPlot.XYPlotSettings.YAxis.IsTickVertical = true;

            // Gamma 
            initialPlotCurveSettings(gamPlot, "GA", Color.Blue, 2.0f, Color.Red, symbolNames[0], 0, 200);
            gamPlot.XYPlotSettings.XAxis.ViewMin = 0;
            gamPlot.XYPlotSettings.XAxis.ViewMax = 200;

            gamPlot.XYPlotSettings.YAxis.ReversedScale = true;
            gamPlot.XYPlotSettings.YAxis.IsTickVertical = true;
            
            foreach (BWXYPlot plot in xyPlots)
            {
                plot.Visible = true;
                plot.XYPlotSettings.Landscape = false;
                plot.XYPlotSettings.YAxis.ReversedScale = true;
                plot.XYPlotSettings.YAxis.IsTickVertical = false;
                plot.XYPlotSettings.YAxis.Name = "Depth";
                plot.XYPlotSettings.YAxis.TotalTicks = 10;
                plot.ZoomX = false;
                plot.ZoomY = true;
            }
        }
        private void layoutPlots()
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

            resPlot.Visible = true;
            resPlot.Location = new Point(left, top);
            resPlot.Size = new Size(width / 2, height);

            gamPlot.Visible = true;
            gamPlot.Location = new Point(left + width / 2, top);
            gamPlot.Size = new Size(width / 2, height);
        }
        private void initialPlotCurveSettings(BWXYPlot xyPlot, String curveName, Color color, float width, Color symbolColor, 
            String symbol, double min, double max)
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
                xyPlot.XYPlotSettings.DisplayPropertyList.Add(dp);
            }
        }

        public void LayoutPlots()
        {
            layoutPlots();
        }
    }
}
