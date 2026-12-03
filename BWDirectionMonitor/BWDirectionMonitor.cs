using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace BWDirectionMonitor
{
    public partial class BWDirectionMonitor : UserControl
    {
        private int _currentDegree = 0;
        [Browsable(true), DefaultValue(0)]
        public int CurrentDegree
        {
            get { 
                    return _currentDegree; 
                }
            set { 
                    _currentDegree = value;

                    // keep last 5 degrees history
                    for (int i = _degreeArray.Length - 1; i > 0; i--)
                    {
                        _degreeArray[i] = _degreeArray[i - 1];
                    }
                    _degreeArray[0] = _currentDegree;

                    Invalidate(); 
                }
        }

        private Color _drawColor = Color.DarkOrange;
        [Browsable(true), DefaultValue("Color.DarkOrange")]
        public Color DrawColor
        {
            get { return _drawColor; }
            set { _drawColor = value; Invalidate(); }
        }

        private int[] _degreeArray;

        public BWDirectionMonitor()
        {
            _degreeArray = new int[5];
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            InitializeComponent();
            this.BackColor = Color.Transparent;
        }

        private void BWDirectionMonitor_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Graphics g = e.Graphics;
            Rectangle rect = new Rectangle(new Point(0,0), ClientSize);

            // center point
            int left = rect.Left;
            int right = rect.Right;
            int top = rect.Top;
            int bottom = rect.Bottom;
            Point center = new Point((left + right) / 2, (top + bottom) / 2);

            Pen pen = new Pen(_drawColor, 1.0f);

            // draw 6 circles
            double[] radius = new double[6];
            int size = Math.Min(right - left, bottom - top);
            for (int i = 1; i < 7; i++)
            {
                double r = (size - 56) * i / 6.0 / 2.0;
                radius[6 - i] = r;
                int x = center.X - (int)(r);
                int y = center.Y - (int)(r);
                g.DrawEllipse(pen, new Rectangle(x, y, (int)(r * 2), (int)(r * 2)));
            }

            // draw 12 markers
            int n = 8;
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
                g.DrawLine(pen, p1, p2);
            }

            // draw 0, 90, 180, and 270
            Font font = new Font(FontFamily.GenericSerif, 12);
            d = (int)(radius[0]);
            PointF point = new PointF(center.X - font.SizeInPoints / 2, center.Y - d - 1.5f * font.SizeInPoints);
            Brush brush = new SolidBrush(_drawColor);
            g.DrawString("0", font, brush, point);
            point = new PointF(center.X + d, center.Y - font.SizeInPoints / 2);
            g.DrawString("90", font, brush, point);
            point = new PointF(center.X - 3 * font.SizeInPoints / 2, center.Y + d);
            g.DrawString("180", font, brush, point);
            point = new PointF(center.X - d - 2.5f * font.SizeInPoints, center.Y - font.SizeInPoints / 2);
            g.DrawString("270", font, brush, point);

            // draw 5 toolfaces
            for (int i = 0; i < 5; i++)
            {
                double toolface = _degreeArray[i] * Math.PI / 180 - Math.PI / 2;
                R = radius[i];
                double r = radius[i + 1];
                Point C = new Point(center.X + (int)(r * Math.Cos(toolface)), (int)(center.Y + r * Math.Sin(toolface)));
                Point A = new Point(center.X + (int)(R * Math.Cos(toolface)), (int)(center.Y + R * Math.Sin(toolface)));
                int w = (int)(R - r);
                Point B = new Point(C.X + (int)((w / 2) * Math.Cos(toolface - Math.PI / 2)), C.Y + (int)((w / 2) * Math.Sin(toolface - Math.PI / 2)));
                Point D = new Point(C.X + (int)((w / 2) * Math.Cos(toolface + Math.PI / 2)), C.Y + (int)((w / 2) * Math.Sin(toolface + Math.PI / 2)));

                g.FillPolygon(brush, new Point[] { A, B, D });
            }
        }
    }
}
