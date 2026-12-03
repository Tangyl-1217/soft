using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSProject;
using BWNSUtility;

///
///     Number  Date        Developer   Update
///     1       12/03/2012  LiZhao          The MD and Tvd must be strictly increasing when user create the MD-Tvd table.
///

namespace BWNSLWDSurface
{
    public partial class BWSurveyDlg : Form
    {
        public BWProject Project;
        public BWSurveyDlg()
        {
            InitializeComponent();
        }

        private void BWSurveyDlg_Load(object sender, EventArgs e)
        {
            int nCols = 3;
            String[] colNames = { "MD", "Inc", "Azi" };
            double[] data = null;
            DateTime startTime = DateTime.MinValue;

            // survey list
            if (Project != null && Project.SurveyList != null && Project.SurveyList.Count > 0)
            {
                int totalRecords = Project.SurveyList.Count;
                data = new double[totalRecords * nCols];

                for (int i = 0; i < totalRecords; i++)
                {
                    data[nCols * i] = Project.SurveyList[i].Md;
                    data[nCols * i + 1] = Project.SurveyList[i].Incl;
                    data[nCols * i + 2] = Project.SurveyList[i].Azim;
                }

                bwDataGridViewSurveyList.SetData(nCols, colNames, data, startTime);
                setColumnProperty(bwDataGridViewSurveyList);
            }

            // MdTvd Table
            nCols = 4;
            colNames = new string[]{"MD", "Tvd", "North", "East"};
            if (Project != null && Project.MdTvdTable != null && Project.MdTvdTable.TotalRecords > 0)
            {
                int totalRecords = 0;
                Project.MdTvdTable.GetData(out totalRecords, out data);

                bwDataGridViewMdTvdTable.SetData(nCols, colNames, data, startTime);
                setColumnProperty(bwDataGridViewMdTvdTable);
            }

            // tie in
            textBoxTvd.Text = Project.TieIn.TVD.ToString("F2");
            textBoxNorth.Text = Project.TieIn.NS.ToString("F2");
            textBoxEast.Text = Project.TieIn.EW.ToString("F2");
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;

            int totalRecords = 0;
            double[] surveys = null;
            bwDataGridViewSurveyList.GetData(out surveys, out totalRecords);
            int nCols = 3;

            if (totalRecords == 0 || surveys == null) return;
            double tieInNorth = double.Parse(textBoxNorth.Text);
            double tieInEast = double.Parse(textBoxEast.Text);
            double tieInTvd = double.Parse(textBoxTvd.Text);
            Point3D lastPt = new Point3D(tieInNorth, tieInEast, tieInTvd);

            double md = surveys[nCols * 0 + 0];
            double inc = surveys[nCols * 0 + 1];
            double azi = surveys[nCols * 0 + 2];
            int type = (int)BWSurveyType.StandardSurvey;
            BasicSurvey lastSurvey = new BasicSurvey(md, inc, azi, type);

            int totalColumns = 4;   // md, tvd, north, east
            double[] mdTvdTable = new double[totalColumns * totalRecords];
            mdTvdTable[totalColumns * 0 + 0] = md;
            mdTvdTable[totalColumns * 0 + 1] = lastPt.Tvd;
            mdTvdTable[totalColumns * 0 + 2] = lastPt.NS;
            mdTvdTable[totalColumns * 0 + 3] = lastPt.EW;
            for (int i = 1; i < totalRecords; i++)
            {
                md = surveys[nCols*i+0];
                inc = surveys[nCols*i+1];
                azi = surveys[nCols*i+2];
                BasicSurvey curSurvey = new BasicSurvey(md, inc, azi, type);

                Point3D deltaPt = BWWellPath.SurveyToLocation(lastSurvey, curSurvey);
                Point3D curPt = new Point3D(lastPt.NS + deltaPt.NS, lastPt.EW + deltaPt.EW, lastPt.Tvd + deltaPt.Tvd);
                mdTvdTable[totalColumns * i + 0] = md;
                mdTvdTable[totalColumns * i + 1] = curPt.Tvd;
                mdTvdTable[totalColumns * i + 2] = curPt.NS;
                mdTvdTable[totalColumns * i + 3] = curPt.EW;

                lastSurvey = curSurvey;
                lastPt = curPt;
            }

            String[] colNames = new string[]{"MD", "Tvd", "North", "East"};
            DateTime startTime = DateTime.MinValue;
            bwDataGridViewMdTvdTable.SetData(totalColumns, colNames, mdTvdTable, startTime);
            setColumnProperty(bwDataGridViewMdTvdTable);
        }

        private void setColumnProperty(BWDataGridView dgv)
        {
            //dgv.Columns[0].Width = 40;
            //dgv.Columns[0].DefaultCellStyle.Format = "N0";
            //dgv.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                dgv.Columns[i].Width = 60;
                dgv.Columns[i].DefaultCellStyle.Format = "N2";
                dgv.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            int totalRecords = 0;
            double[] data = null;

            // survey list
            bwDataGridViewSurveyList.GetData(out data, out totalRecords);
            if (data != null && totalRecords > 0)
            {
                Project.SurveyList.Clear();
                int totalColumns = 3;
                for (int i = 0; i < totalRecords; i++)
                {
                    BasicSurvey survey = new BasicSurvey();
                    survey.Md = data[totalColumns * i + 0];
                    survey.Incl = data[totalColumns * i + 1];
                    survey.Azim = data[totalColumns * i + 2];
                    survey.Type = BWSurveyType.StandardSurvey;
                    Project.SurveyList.Add(survey);
                }
            }

            // md tvd table
            bwDataGridViewMdTvdTable.GetData(out data, out totalRecords);
            double[] tvdArray;
            //judge the Tvd is or not strictly increasing added by lizhao
            tvdArray = new double[totalRecords];
            int j = 0;
            for (int i = 0; i < totalRecords; i++)
            {

                tvdArray[j] = data[i * 4 + 1];
                j++;
            }
            if (fun(tvdArray, totalRecords) == false)
            {
                String msg = MyStrings.String_The_Tvd_must_be_strictly_increasing;
                MessageBox.Show(msg);
                return;
            }
            if (Project.MdTvdTable == null)
            {
                Project.MdTvdTable = new BWNSDataset.BWDataset();
                Project.MdTvdTable.Name = "MdTvdTable";
            }

            Project.MdTvdTable.SetData(4, totalRecords, data);

            // tie in
            BWTieIn tieIn = new BWTieIn();
            tieIn.NS = double.Parse(textBoxNorth.Text);
            tieIn.EW = double.Parse(textBoxEast.Text);
            tieIn.TVD = double.Parse(textBoxTvd.Text);
            Project.TieIn = tieIn;

            this.DialogResult = DialogResult.OK;
            this.Close();            
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // judge the array is or not strictly increasing
        bool fun(double[] a, int n)
        {
            if (n == 1)
                return true;
            if (n == 2)
                return a[n - 1] > a[n - 2];
            return fun(a, n - 1) && (a[n - 1] > a[n - 2]);
        }

        private bool validateInput()
        {
            int totalRecords = 0;
            double[] surveys = null;
            bwDataGridViewSurveyList.GetData(out surveys, out totalRecords);
            int nCols = 3;
            //judge the MD is or not strictly increasing added by lizhao
            double[] mdArray;
            mdArray = new double[totalRecords];
            int j = 0;
            for (int i = 0; i < totalRecords; i++)
            {

                mdArray[j] = surveys[i * 3];
                j++;

            }
            if (fun(mdArray, totalRecords) == false)
            {
                String msg = MyStrings.String_The_MD_must_be_strictly_increasing;
                MessageBox.Show(msg);
                return false;
            }
            if (totalRecords == 0 || surveys == null)
            {
                String msg = "Survey list can not be empty!";
                MessageBox.Show(msg);
                return false;
            }

            //double tieInNorth = double.Parse(textBoxNorth.Text);
            //double tieInEast = double.Parse(textBoxEast.Text);
            double tieInTvd = double.Parse(textBoxTvd.Text);

            double md = surveys[nCols * 0 + 0];
            //double inc = surveys[nCols * 0 + 1];
            //double azi = surveys[nCols * 0 + 2];

            if (tieInTvd < md)
            {
                String msg = MyStrings.String_The_tie_in_Tvd_you_entered_is_less_than_the_first_MD;
                msg += "\r\n" + MyStrings.String_Are_you_sure_its_correct;
                DialogResult dr = MessageBox.Show(msg, MyStrings.String_Warning, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (dr == DialogResult.Yes) return true;
                else return false;
            }

            return true;
        }
    }
}
