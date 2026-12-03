using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSXYPlot;
using BWNSDecodeSettings;

///
///     Number  Date        Developer   Update
///     1       12/03/2012  LiZhao         The  drilling monitor can show normally when user resize it 
///

namespace BWNSLWDSurface
{
    public partial class BWDrillingMonitorDlg : Form
    {
        public BWRFDData RfdData;

        private BWXYPlotRFD xyPlot;

        public BWDrillingMonitorDlg()
        {
            InitializeComponent();
            RfdData.Initial();
        }
        Control parentControl;
        Graphics g;
        private void BWDrillingMonitorDlg_Load(object sender, EventArgs e)
        {
            if (Screen.AllScreens.Length >= 2)
            {
                this.Location = Screen.AllScreens[1].WorkingArea.Location;
                this.Size = Screen.AllScreens[1].WorkingArea.Size;
            }

            parentControl = this.panel1;
            g = parentControl.CreateGraphics();
            xyPlot = new BWXYPlotRFD(g, parentControl, parentControl.ClientRectangle);

            refreshDisplay();
        }

        private void refreshDisplay()
        {
            labelTime.Text = RfdData.Time.ToLongTimeString();
            labelMD.Text = RfdData.MD.ToString("F2");
            labelInc.Text = RfdData.Inc.ToString("F2");
            labelAzi.Text = RfdData.Azi.ToString("F2");
            labelPP.Text = RfdData.PP.ToString("F2");
            labelBitMD.Text = RfdData.BitMD.ToString("F2");
            if (RfdData.Message != String.Empty)
            {
                textBoxMsg.Text = RfdData.Message;
            }

            if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HTF ||
                RfdData.LastUpdatedData == BWEnumLastUpdatedData.MTF)
            {
                xyPlot.RfdData = RfdData;
                xyPlot.Draw();
            }
        }
        //modify by Lizhao
        private void BWDrillingMonitorDlg_Resize(object sender, System.EventArgs e)
        {
            //if (xyPlot == null) return;

            //xyPlot.Location = panel1.ClientRectangle.Location;
            //xyPlot.Size = panel1.ClientRectangle.Size;
            //xyPlot.CalculateClientRectangle();
            if (xyPlot == null) return;
            parentControl = this.panel1;
            g = parentControl.CreateGraphics();
            xyPlot = new BWXYPlotRFD(g, parentControl, parentControl.ClientRectangle);
            xyPlot.RfdData = RfdData;
            xyPlot.Draw();
        }

        private void panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            xyPlot.RfdData = RfdData;
            xyPlot.Draw();
        }

        public void Update(BWDecodedRealtimeData rtData)
        {
            DateTime minDateTime = new DateTime(1970, 1, 1);
            RfdData.Time = minDateTime.AddSeconds(rtData.LastUpdateTime);
            double inc = rtData.GetValueByCurveName("INC");
            double azi = rtData.GetValueByCurveName("AZI");
            if (BWDecodedRealtimeData.IsNoReading(inc) == false) RfdData.Inc = inc;
            if (BWDecodedRealtimeData.IsNoReading(azi) == false) RfdData.Azi = azi;
            //RfdData.Inc = rtData.INC_c;
            //RfdData.Azi = rtData.AZI_c;
            RfdData.MD = rtData.MD;
            RfdData.PP = rtData.PP;
            RfdData.BitMD = rtData.BitMD;

            if (rtData.LastUpdatedData == BWEnumLastUpdatedData.HTF ||
                rtData.LastUpdatedData == BWEnumLastUpdatedData.MTF ||
                rtData.LastUpdatedData == BWEnumLastUpdatedData.HZ)
            {
                RfdData.LastUpdatedData = rtData.LastUpdatedData;
            }

            //if (rtData.IsHighInc)
            if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HTF)
            {
                double gtf = rtData.GetValueByCurveName("HTF");
                //double gtf = rtData.HTF_c;
                if (BWDecodedRealtimeData.IsNoReading(gtf) == false) RfdData.AppendGTF(gtf);
            }
            else if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.MTF)
            {
                double mtf = rtData.GetValueByCurveName("MTF");
                //double mtf = rtData.MTF_c;
                if (BWDecodedRealtimeData.IsNoReading(mtf) == false) RfdData.AppendMTF(mtf);
            }
            else if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HZ)
            {
                RfdData.Inc = rtData.INC_c;
                RfdData.Azi = rtData.AZI_c;
                if (RfdData.Inc > 5)
                {
                    RfdData.AppendGTF(rtData.HTF_c);
                    RfdData.LastUpdatedData = BWEnumLastUpdatedData.HTF;
                }
                else
                {
                    RfdData.AppendMTF(rtData.MTF_c);
                    RfdData.LastUpdatedData = BWEnumLastUpdatedData.MTF;
                }
            }

            if (rtData.Message != String.Empty)
            {
                RfdData.Message = String.Format("{0}: {1}", RfdData.Time.ToLongTimeString(), rtData.Message);
            }

            refreshDisplay();

            // prevent update HTF/MTF for next refresh
            rtData.LastUpdatedData = BWEnumLastUpdatedData.Other;
            RfdData.LastUpdatedData = BWEnumLastUpdatedData.Other;
        }
    }

    public struct BWRFDData
    {
        public DateTime Time;
        public double MD;
        public double Inc;
        public double Azi;
        public double PP;
        public double BitMD;
        public double[] GTFs;
        public double[] MTFs;
        public String Message;
        public BWEnumLastUpdatedData LastUpdatedData;

        public const int NumOfTFs = 5;
        public void Initial()
        {
            Time = DateTime.Now;
            MD = 0;
            Inc = 0;
            Azi = 0;
            PP = 0;
            BitMD = 0;
            GTFs = new double[NumOfTFs];
            MTFs = new double[NumOfTFs];
            Message = "";

            LastUpdatedData = BWEnumLastUpdatedData.Other;

            //for (int i = 0; i < NumOfTFs; i++)
            //{
            //    GTFs[i] = i * 5;
            //    MTFs[i] = i * 45;
            //}
        }

        public void AppendGTF(double gtf)
        {
            for (int i = 0; i < NumOfTFs - 1; i++) GTFs[i] = GTFs[i + 1];
            GTFs[NumOfTFs - 1] = gtf;
        }
        public void AppendMTF(double mtf)
        {
            for (int i = 0; i < NumOfTFs - 1; i++) MTFs[i] = MTFs[i + 1];
            MTFs[NumOfTFs - 1] = mtf;
        }
    }

    public class BWXYPlotRFD : BWXYPlot
    {
        public BWRFDData RfdData;

        // constructors
        public BWXYPlotRFD(Graphics g, Control parentControl, Rectangle rect)
            : base(g, parentControl, rect)
        {
            //PlotType = BWPlotType.XYPlot;
            //XYPlotSettings.XAxis.Name = "Time";
            //ZoomX = true;
            //ZoomY = false;

        }

        // public methods
        public override void Draw()
        {
            Graphics = ParentControl.CreateGraphics();

            //CalculateClientRectangle();
            if (Graphics == null) return;
            // control may be minimized
            if (rectClientArea.Width < 10 || rectClientArea.Height < 10) return;

            Graphics.SetClip(rectClientArea);
            Graphics.Clear(Color.Black);

            // center point
            int left = rectClientArea.Left;
            int right = rectClientArea.Right;
            int top = rectClientArea.Top;
            int bottom = rectClientArea.Bottom;
            Point center = new Point((left + right) / 2, (top + bottom) / 2);

            Pen pen = new Pen(Color.White, 1.0f);
            //BWXYPlot.DrawLine(Graphics, pen, new Point(left, center.Y), new Point(right, center.Y));
            //BWXYPlot.DrawLine(Graphics, pen, new Point(center.X, top), new Point(center.X, bottom));

            // draw 6 circles
            double[] radius = new double[6];
            int size = Math.Min(right - left, bottom - top);
            for (int i = 3; i < 9; i++)
            {
                double r = size * i / 10.0 / 2;
                radius[8 - i] = r;
                int x = center.X - (int)(r);
                int y = center.Y - (int)(r);
                BWXYPlot.DrawEllipse(Graphics, pen, new Rectangle(x, y, (int)(r * 2), (int)(r * 2)));
            }

            // draw markers
            int n = 12;
            double R = radius[0];
            double r5 = radius[5];
            int d = 8;
            pen.Width = 1;
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            for (int i = 0; i < n; i++)
            {
                double theta = i * 2 * Math.PI / n;
                Point p1 = new Point((int)(center.X + R * Math.Cos(theta)), (int)(center.Y + R * Math.Sin(theta)));
                //Point p2 = new Point((int)(center.X + (R+d) * Math.Cos(theta)), (int)(center.Y + (R+d) * Math.Sin(theta)));
                Point p2 = new Point((int)(center.X + (r5) * Math.Cos(theta)), (int)(center.Y + (r5) * Math.Sin(theta)));
                BWXYPlot.DrawLine(Graphics, pen, p1, p2);
            }
            pen.Width = 1;

            // draw a rectangle
            int s = (int)(radius[5]);
            Rectangle rectC = new Rectangle(center.X - s * 8 / 10, center.Y - s * 3 / 10, s * 8 / 5, s * 3 / 5);
            //BWXYPlot.DrawRectangle(Graphics, pen, rectC);

            // draw 0, 90, 180, and 270
            Font font = new Font(FontFamily.GenericSerif, 12);
            d = (int)(radius[0]);
            Point point = new Point(center.X, center.Y - d);
            Brush brush = new SolidBrush(Color.White);
            BWXYPlot.DrawString(Graphics, "0", font, brush, point, false, StringAlignment.Center, 7);
            point = new Point(center.X + d, center.Y);
            BWXYPlot.DrawString(Graphics, "90", font, brush, point, false, StringAlignment.Center, 3);
            point = new Point(center.X, center.Y + d);
            BWXYPlot.DrawString(Graphics, "180", font, brush, point, false, StringAlignment.Center, 1);
            point = new Point(center.X - d, center.Y);
            BWXYPlot.DrawString(Graphics, "270", font, brush, point, false, StringAlignment.Center, 5);

            // draw toolface string
            String tf = String.Empty;
            //if (RfdData.Inc > 5)
            if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HTF)
            {
                tf = "G   " + RfdData.GTFs[4].ToString("F2");
            }
            else if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.MTF)
            {
                tf = "M   " + RfdData.MTFs[4].ToString("F2");
            }
            font = new Font(FontFamily.GenericSerif, rectC.Height * 4 / 10 + 1);
            BWXYPlot.DrawString(Graphics, tf, font, brush, center, false, StringAlignment.Center, 4);

            // draw 5 toolfaces
            double[] tfs = (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HTF) ? RfdData.GTFs : RfdData.MTFs;
            for (int i = 0; i < 5; i++)
            {
                double toolface = tfs[i] * Math.PI / 180 - Math.PI / 2;
                R = radius[i];
                double r = radius[i + 1];
                Point C = new Point(center.X + (int)(r * Math.Cos(toolface)), (int)(center.Y + r * Math.Sin(toolface)));
                Point A = new Point(center.X + (int)(R * Math.Cos(toolface)), (int)(center.Y + R * Math.Sin(toolface)));
                int w = (int)(R - r);
                Point B = new Point(C.X + (int)((w / 2) * Math.Cos(toolface - Math.PI / 2)), C.Y + (int)((w / 2) * Math.Sin(toolface - Math.PI / 2)));
                Point D = new Point(C.X + (int)((w / 2) * Math.Cos(toolface + Math.PI / 2)), C.Y + (int)((w / 2) * Math.Sin(toolface + Math.PI / 2)));

                Graphics.FillPolygon(brush, new Point[] { A, B, D });
            }
        }

        public override void CalculateClientRectangle()
        {
            rectClientArea = new Rectangle(Location, Size);
            rectPlotArea = rectClientArea;
        }
    }

    public class BWDrillingMonitor
    {
        public BWRFDData RfdData;

        private BWXYPlotRFD xyPlot;

        private Control parentControl;
        private Label labelMD;
        private Label labelInc;
        private Label labelAzi;
        private Label labelPP;
        private Label labelBitMD;
        private TextBox textBoxMsg;

        public BWDrillingMonitor(Control parentControlPanel, Label lbMD, Label lbInc,
            Label lbAzi, Label lbPP, Label lbBitMD, TextBox tbMsg)
        {
            parentControl = parentControlPanel;
            labelMD = lbMD;
            labelInc = lbInc;
            labelAzi = lbAzi;
            labelPP = lbPP;
            labelBitMD = lbBitMD;
            textBoxMsg = tbMsg;

            parentControl.Paint += new PaintEventHandler(Paint);
            parentControl.Resize += new EventHandler(Resize);

            RfdData.Initial();
        }

        public void Load()
        {
            Graphics g = parentControl.CreateGraphics();
            xyPlot = new BWXYPlotRFD(g, parentControl, parentControl.ClientRectangle);

            refreshDisplay();
        }

        private void refreshDisplay()
        {
            labelMD.Text = RfdData.MD.ToString("F2");
            labelInc.Text = RfdData.Inc.ToString("F2");
            labelAzi.Text = RfdData.Azi.ToString("F2");
            labelPP.Text = RfdData.PP.ToString("F2");
            labelBitMD.Text = RfdData.BitMD.ToString("F2");
            if (RfdData.Message != String.Empty)
            {
                textBoxMsg.Text = RfdData.Message;
            }

            if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HTF ||
                RfdData.LastUpdatedData == BWEnumLastUpdatedData.MTF)
            {
                xyPlot.RfdData = RfdData;
                xyPlot.Draw();
            }
        }

        private void Resize(object sender, System.EventArgs e)
        {
            if (xyPlot == null) return;

            xyPlot.Location = parentControl.ClientRectangle.Location;
            xyPlot.Size = parentControl.ClientRectangle.Size;
            xyPlot.CalculateClientRectangle();
            xyPlot.Draw();
        }

        private void Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            //xyPlot.Graphics = e.Graphics;
            xyPlot.RfdData = RfdData;
            xyPlot.Draw();
        }

        public void Update(BWDecodedRealtimeData rtData)
        {
            DateTime minDateTime = new DateTime(1970, 1, 1);
            RfdData.Time = minDateTime.AddSeconds(rtData.LastUpdateTime);
            double inc = rtData.GetValueByCurveName("INC");
            double azi = rtData.GetValueByCurveName("AZI");
            if (BWDecodedRealtimeData.IsNoReading(inc) == false) RfdData.Inc = inc;
            if (BWDecodedRealtimeData.IsNoReading(azi) == false) RfdData.Azi = azi;
            //RfdData.Inc = rtData.INC_c;
            //RfdData.Azi = rtData.AZI_c;
            RfdData.MD = rtData.MD;
            RfdData.PP = rtData.PP;
            RfdData.BitMD = rtData.BitMD;

            if (rtData.LastUpdatedData == BWEnumLastUpdatedData.HTF ||
                rtData.LastUpdatedData == BWEnumLastUpdatedData.MTF ||
                rtData.LastUpdatedData == BWEnumLastUpdatedData.HZ ||
                rtData.LastUpdatedData == BWEnumLastUpdatedData.Other)
            {
                RfdData.LastUpdatedData = rtData.LastUpdatedData;
            }

            //if (rtData.IsHighInc)
            if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HTF)
            {
                double gtf = rtData.GetValueByCurveName("HTF");
                //double gtf = rtData.HTF_c;
                if (BWDecodedRealtimeData.IsNoReading(gtf) == false) RfdData.AppendGTF(gtf);
            }
            else if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.MTF)
            {
                double mtf = rtData.GetValueByCurveName("MTF");
                //double mtf = rtData.MTF_c;
                if (BWDecodedRealtimeData.IsNoReading(mtf) == false) RfdData.AppendMTF(mtf);
            }
            else if (RfdData.LastUpdatedData == BWEnumLastUpdatedData.HZ)
            {
                RfdData.Inc = rtData.INC_c;
                RfdData.Azi = rtData.AZI_c;
                if (RfdData.Inc > 5)
                {
                    RfdData.AppendGTF(rtData.HTF_c);
                    RfdData.LastUpdatedData = BWEnumLastUpdatedData.HTF;
                }
                else
                {
                    RfdData.AppendMTF(rtData.MTF_c);
                    RfdData.LastUpdatedData = BWEnumLastUpdatedData.MTF;
                }
            }

            if (rtData.Message != String.Empty)
            {
                RfdData.Message = String.Format("{0}: {1}", RfdData.Time.ToLongTimeString(), rtData.Message);
            }

            refreshDisplay();

            // prevent update HTF/MTF for next refresh
            rtData.LastUpdatedData = BWEnumLastUpdatedData.Other;
            RfdData.LastUpdatedData = BWEnumLastUpdatedData.Other;
        }

        public void UpdateMessage(String msg)
        {
            textBoxMsg.Text = msg;
        }
    }
}
