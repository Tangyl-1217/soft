using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSProject;
///
///     Number  Date        Developer   Update
///     1       11/26/2012  SW          Use struct BWEncoderSettings

namespace BWNSLWDSurface
{
    public partial class BWRealtimeSetupEncoderDlg : Form
    {
        //public BWRealtimeDlg RealtimeDlg;
        public BWRealtime Realtime;
        public int CurCounts
        {
            get { return int.Parse(textBoxCurrentCounts.Text); }
            set { textBoxCurrentCounts.Text = value.ToString(); }
        }

        public BWEncoderSettings EncoderSettings;

        //public double[] BlockHeightTable;

        public BWRealtimeSetupEncoderDlg()
        {
            InitializeComponent();

            EncoderSettings.BlockHeightTable = null;
        }

        private void BWRealtimeSetupEncoderDlg_Load(object sender, EventArgs e)
        {
            if (EncoderSettings.BlockHeightTable == null || EncoderSettings.BlockHeightTable.Length < 4) return;

            int totalRecords = EncoderSettings.BlockHeightTable.Length / 2;
            dataGridView1.Rows.Add(totalRecords);
            for (int i = 0; i < totalRecords; i++)
            {
                DataGridViewRow row = dataGridView1.Rows[i];
                row.Cells[0].Value = EncoderSettings.BlockHeightTable[2 * i];
                row.Cells[1].Value = EncoderSettings.BlockHeightTable[2 * i + 1];
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (save() == false) return;
            if (Realtime != null)
            {
                Realtime.TimeDepthObj.EncoderSettings = EncoderSettings;
                //Realtime.Project.RealtimeSettings.EncoderSettings = EncoderSettings;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool save()
        {
            if (validateInput() == false) return false;

            int totalRecords = dataGridView1.Rows.Count - 1;
            EncoderSettings.BlockHeightTable = new double[totalRecords * 2];

            for (int i = 0; i < totalRecords; i++)
            {
                DataGridViewRow row = dataGridView1.Rows[i];
                if (row == null) continue;

                double blockHeight = double.Parse(row.Cells[0].Value.ToString());
                double counts = double.Parse(row.Cells[1].Value.ToString());
                EncoderSettings.BlockHeightTable[2 * i] = blockHeight;
                EncoderSettings.BlockHeightTable[2 * i + 1] = counts;
            }

            return true;
        }

        private bool validateInput()
        {
            if (dataGridView1.Rows == null || dataGridView1.Rows.Count < 3)
            {
                //MessageBox.Show("Table should have at least two rows!");
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Table_should_have_at_least_two_rows");
                String msg = MyStrings.String_Table_should_have_at_least_two_rows;
                MessageBox.Show(msg);
                return false;
            }

            int totalRecords = dataGridView1.Rows.Count - 1;
            for (int i = 0; i < totalRecords; i++)
            {
                DataGridViewRow row = dataGridView1.Rows[i];
                if (row == null)
                {
                    MessageBox.Show(String.Format("Row ({0}) is empty!", i + 1));
                    return false;
                }

                double temp = 0;
                if (double.TryParse(row.Cells[0].Value.ToString(), out temp) == false ||
                    double.TryParse(row.Cells[1].Value.ToString(), out temp) == false)
                {
                    MessageBox.Show(String.Format("Row ({0}) has invalid value!", i + 1));
                    return false;
                }
            }

            return true;
        }

        private void buttonSetCounts_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells == null || dataGridView1.SelectedCells.Count == 0) return;

            dataGridView1.SelectedCells[0].OwningRow.Cells[1].Value = int.Parse(textBoxCurrentCounts.Text).ToString();
        }
    }
}
