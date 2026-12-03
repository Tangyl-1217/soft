using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Windows.Forms;

using BWNSXYPlot;

///
///     Number  Date        Developer   Update
///     1       12/19/2012  Andy        Add GWDC Logo and company name when print head file
///

namespace BWNSLWDSurface
{
    public class BWPrintImage
    {
        public BWGraphViewLog GvLog;

        //public double StartDepth = 0;
        //public double EndDepth = 1000;
        public bool IsMetric = true;
        public double Scale = 500;

        public BWLogConfig LogConfig;

        private PrintDocument printDoc;
        private PrintPreviewDialog printPreviewDlg;
        private PageSetupDialog pageSetupDlg;
        private PrintDialog printDlg;

        private Graphics gOriginal;
        private Rectangle rectOriginal;
        private Rectangle rectNew;

        // not used
        private int totalPages=0 ;
        private int pageCount = 1;

        public BWPrintImage()
        {
            GvLog = null;

            printDoc = new PrintDocument();
            printDoc.BeginPrint += new PrintEventHandler(printDoc_BeginPrint);
            printDoc.PrintPage += new PrintPageEventHandler(printDoc_PrintPage);
            printDoc.EndPrint += new PrintEventHandler(printDoc_EndPrint); 
            printDoc.OriginAtMargins = true;

            printPreviewDlg = new PrintPreviewDialog();
            pageSetupDlg = new PageSetupDialog();
            printDlg = new PrintDialog();
        }

        public void Print()
        {
            if (GvLog == null) return;

            printDlg.Document = printDoc;

            //printDlg.AllowCurrentPage = true;           //add
            //printDlg.AllowSomePages = true;
            //printDlg.AllowPrintToFile = true;

            pageSetupDlg.Document = printDoc;
            pageSetupDlg.ShowDialog();

            if (printDlg.ShowDialog() == DialogResult.OK)
            {
                printDoc.DocumentName = "BW Graphics View";

                printDoc.Print();
            }

        }

        public void PrintPreview()
        {
            if (GvLog == null) return;

            printPreviewDlg.Document = printDoc;
            pageSetupDlg.Document = printDoc;
            pageSetupDlg.ShowDialog();

            printPreviewDlg.ShowDialog();

        }

        private void printDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            // calculate new rectangle
            PageSettings ps = pageSetupDlg.PageSettings;
            int width = (int)(ps.PaperSize.Width - ps.Margins.Left - ps.Margins.Right);
            int height = (int)(ps.PaperSize.Height - ps.Margins.Top - ps.Margins.Bottom);

            width = ps.PrinterResolution.X * width / 100;
            double depth = LogConfig.EndDepth - LogConfig.StartDepth;
            depth /= Scale;
            if (IsMetric == true) depth *= 3.2808 * 12;             // meter -> in
            else depth *= 12;                                       // ft -> in
            height = (int)(ps.PrinterResolution.Y * depth);

            if (GvLog != null && GvLog.ResPlot != null)
            {   // get the difference in height between rectClientArea and rectPlotArea
                int topMargin = 0;
                int botMargin = 0;
                GvLog.ResPlot.CalculateMarginsY(out topMargin, out botMargin);
                height += (topMargin + botMargin) * ps.PrinterResolution.Y / 72;
            }

            int left = ps.Margins.Left * ps.PrinterResolution.X / 100;
            int top = ps.Margins.Top * ps.PrinterResolution.Y / 100;
            top += 2 * ps.PrinterResolution.Y;

            if (ps.Landscape == true)
            {
                rectNew = new Rectangle(left, top, height, width);
            }
            else
            {
                rectNew = new Rectangle(left, top, width, height);
            }
        }

        private void printDoc_EndPrint(object sender, PrintEventArgs e)
        {
        }

        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (GvLog == null) return;
            ////if (pageCount < totalPages) e.HasMorePages = true;
            ////else e.HasMorePages = false;

            //printHeader(e.Graphics);

            //drawLogView(e.Graphics);

            //pageCount++;
            int y = 0;
            newPrintHeader(e.Graphics,out y);
            //if((rectNew.Top+rectNew.Height)>e.PageBounds.Height)
            drawLogView(e.Graphics,e,y);
      
            
        }

        private void drawLogView(Graphics g, PrintPageEventArgs e,int y)
        {
            // original graph and rectangle
            gOriginal = GvLog.Graphics;
            rectOriginal = GvLog.ClientRectangle;

            // swap to new graph and rectangle
            GvLog.Graphics = g;
            g.PageUnit = GraphicsUnit.Pixel;
            g.PageScale = 1;
            GvLog.ClientRectangle = rectNew;
            GvLog.LayoutPlots();

            //totalPages = (y + tempPlot[0].Size.Height) / e.MarginBounds.Height >= 1 ? (y + tempPlot[0].Size.Height) / e.MarginBounds.Height : 1;

            foreach (BWXYPlot plot in GvLog.XYPlots)
            {
                if (plot.Visible == true)
                { 
                    plot.Graphics = GvLog.Graphics;
                }
            }

            BWXYPlot.IsPrinting = true;
            
            GvLog.Draw();

            // swap back to original graph and rectangle
            GvLog.Graphics = gOriginal;
            GvLog.ClientRectangle = rectOriginal;
            GvLog.LayoutPlots();
            foreach (BWXYPlot plot in GvLog.XYPlots)
            {
                if (plot.Visible == true)
                {
                    plot.Graphics = GvLog.Graphics;
                    plot.CalculateClientRectangle();
                }
            }
            BWXYPlot.IsPrinting = false;
        }

        private void drawLogView(Graphics g)
        {
            // original graph and rectangle
            gOriginal = GvLog.Graphics;
            rectOriginal = GvLog.ClientRectangle;

            // swap to new graph and rectangle
            GvLog.Graphics = g;
            g.PageUnit = GraphicsUnit.Pixel;
            g.PageScale = 1;
            GvLog.ClientRectangle = rectNew;
            GvLog.LayoutPlots();
            foreach (BWXYPlot plot in GvLog.XYPlots)
            {
                if (plot.Visible == true)
                {
                    plot.Graphics = GvLog.Graphics;
                }
            } 
            BWXYPlot.IsPrinting = true;
            GvLog.Draw();
            
            // swap back to original graph and rectangle
            GvLog.Graphics = gOriginal;
            GvLog.ClientRectangle = rectOriginal;
            GvLog.LayoutPlots();
            foreach (BWXYPlot plot in GvLog.XYPlots)
            {
                if (plot.Visible == true)
                {
                    plot.Graphics = GvLog.Graphics;
                    plot.CalculateClientRectangle();
                }
            }
            BWXYPlot.IsPrinting = false;
        }

        private int printHeader(Graphics g)
        {
            int y = 0;

            PageSettings ps = pageSetupDlg.PageSettings;
            int width = (int)(ps.PaperSize.Width - ps.Margins.Left - ps.Margins.Right);
            int height = (int)(ps.PaperSize.Height - ps.Margins.Top - ps.Margins.Bottom);

            width = ps.PrinterResolution.X * width / 100;

            int left = ps.Margins.Left * ps.PrinterResolution.X / 100;
            int top = ps.Margins.Top * ps.PrinterResolution.Y / 100;

            Point location = new Point(left, top);
            Size size = new Size(width, 2 * ps.PrinterResolution.Y);
            Rectangle rectHeader = new Rectangle(location, size);

            Pen penHeader = new Pen(Color.Black, 0);
            g.PageUnit = GraphicsUnit.Pixel;
            g.PageScale = 1;
            //g.DrawRectangle(penHeader, rectHeader);

            int x = left + width / 2;
            y = top;
            String text = "GW-LWD Memory Curves";
            Font font = new Font(FontFamily.GenericSansSerif, 16);
            Brush brush = new SolidBrush(Color.Black);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = "Unit: " + (IsMetric ? "m" : "ft");
            font = new Font(FontFamily.GenericSansSerif, 14);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = "Scale: 1:" + Scale.ToString();
            //font = new Font(FontFamily.GenericSansSerif, 14);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = LogConfig.WellName;
            //font = new Font(FontFamily.GenericSansSerif, 14);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = LogConfig.WellLocation;
            //font = new Font(FontFamily.GenericSansSerif, 14);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = DateTime.Now.ToShortDateString();
            //font = new Font(FontFamily.GenericSansSerif, 14);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            return y;
        }

        /// <summary>
        /// add logo & picture when print head
        /// </summary>
        private int newPrintHeader(Graphics g,out int iHeight)
        {
            int y = 0;

            PageSettings ps = pageSetupDlg.PageSettings;
            int width = (int)(ps.PaperSize.Width - ps.Margins.Left - ps.Margins.Right);
            int height = (int)(ps.PaperSize.Height - ps.Margins.Top - ps.Margins.Bottom);

            width = ps.PrinterResolution.X * width / 100;

            int left = ps.Margins.Left * ps.PrinterResolution.X / 100;
            int top = ps.Margins.Top * ps.PrinterResolution.Y / 100;

            Point location = new Point(left, top);
            Size size = new Size(width, 2 * ps.PrinterResolution.Y);
            Rectangle rectHeader = new Rectangle(location, size);

            Pen penHeader = new Pen(Color.Black, 0);
            g.PageUnit = GraphicsUnit.Pixel;
            g.PageScale = 1;
            //g.DrawRectangle(penHeader, rectHeader);

            string docFileName = Application.StartupPath + @"\Logo.jpg";
            Image img = Image.FromFile(docFileName);
            getResultIntoImage(ref img, 0, 0, g);
            g.DrawImage(img, location);

            docFileName = Application.StartupPath + @"\GWDC.jpg";
            Image imglogo = Image.FromFile(docFileName);
            location = new Point(width - imglogo.Width * ps.PrinterResolution.X / 100 + left, top);
            getResultIntoImage(ref imglogo, 0, 0, g);
            g.DrawImage(imglogo, location);

            y = top + img.Height * ps.PrinterResolution.Y / 100;
            int x = left + width / 2;

            Font font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Italic);
            Brush brush = new SolidBrush(Color.Black);

            string text ="Well: "+LogConfig.WellName;
            //font = new Font(FontFamily.GenericSansSerif, 14);
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text ="Location: "+ LogConfig.WellLocation;
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = string.Format("Scale: 1:{0}", Scale.ToString()); 
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;

            text = string.Format("Depth: {0}--{1}   Unit: {2} ", LogConfig.StartDepth, LogConfig.EndDepth,(IsMetric ? "m" : "ft"));
            BWXYPlot.DrawString(g, text, font, brush, new Point(x, y), false, StringAlignment.Center, 1);
            y += font.Height * ps.PrinterResolution.Y / 72;
            iHeight = y;
            return y;
        }

        /// <summary>
        /// 把logo填充到图片模块
        /// </summary>
        private void getResultIntoImage(ref Image temp,int x,int y,Graphics g)
        {
            g = Graphics.FromImage(temp);
            
            g.DrawImage(temp, x, y, temp.Width, temp.Height);
            g.Dispose();
        }
    }
}
