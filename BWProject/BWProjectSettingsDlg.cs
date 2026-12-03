using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


///
///     Number  Date        Developer   Update
///     1       1/16/2013   Andy        add checkBoxNewDrillingMonitor to control if use the DrillingMonitorMessageBitmap or not
///     2       1/21/2013   Andy        In load projectsettings, add null estimate when  ProjectSettings.RawDataFileFullName is null

namespace BWNSProject
{
    public partial class BWProjectSettingsDlg : Form
    {
        public BWProjectSettings ProjectSettings;

        public BWProjectSettingsDlg()
        {
            InitializeComponent();
        }

        private void BWProjectSettingsDlg_Load(object sender, EventArgs e)
        {
            if (ProjectSettings != null)
            {
                if (ProjectSettings.ProjectVersion == 2.0f||ProjectSettings.ProjectVersion==3.0f)
                    textBoxProjectFile.Text = System.IO.Path.Combine(ProjectSettings.CurrentWorkingDirectory, ProjectSettings.ProjectName + ".lwddb");
                else
                    textBoxProjectFile.Text = System.IO.Path.Combine(ProjectSettings.CurrentWorkingDirectory, ProjectSettings.ProjectName + ".lwdprj");
                textBoxOperator.Text = ProjectSettings.Operator;
                textBoxArea.Text = ProjectSettings.Area;
                textBoxWell.Text = ProjectSettings.Well;
                textBoxWellbore.Text = ProjectSettings.Wellbore;
                textBoxLongitude.Text = ProjectSettings.Longitude;
                textBoxLatitude.Text = ProjectSettings.Latitude;
                textBoxEngineer.Text = ProjectSettings.Engineer;
                textBoxDate.Text = ProjectSettings.Date.ToShortDateString();

                checkBoxRealtime.Checked = ProjectSettings.IsRealTime;
                textBoxRawDataFileName.Text = ProjectSettings.RawDataFileFullName == null ? "" : ProjectSettings.RawDataFileFullName;
                textBoxTimeDepthFileName.Text = ProjectSettings.TimeDepthFileFullName == null ? "" : ProjectSettings.TimeDepthFileFullName;
                checkBoxAutoSave.Checked = ProjectSettings.AutoSave;
                checkBoxNewTransmissionFormat.Checked = ProjectSettings.UseNewTransmissionFormat;
                //checkBoxNewDrillingMonitor.Checked = ProjectSettings.UseNewDrillingMonitor;
                //checkBoxNewTransmissionFormat.Checked = BWNSUtility.BWUtility.UseNewTransmissionFormat;
                checkBoxRTPhaseLimit.Checked = ProjectSettings.UseNewPhaseLimit;
            }
        }

        private void checkBoxRealtime_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = checkBoxRealtime.Checked;
            textBoxRawDataFileName.Enabled = !enabled;
            textBoxTimeDepthFileName.Enabled = !enabled;
            buttonRawDataFile.Enabled = !enabled;
            buttonTimeDepthFile.Enabled = !enabled;
        }

        private void buttonRawDataFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.FileName = textBoxRawDataFileName.Text;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                textBoxRawDataFileName.Text = dlg.FileName;
            }
        }

        private void buttonTimeDepthFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.FileName = textBoxTimeDepthFileName.Text;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                textBoxTimeDepthFileName.Text = dlg.FileName;
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (ProjectSettings != null)
            {
                ProjectSettings.Operator = textBoxOperator.Text;
                ProjectSettings.Area = textBoxArea.Text;
                ProjectSettings.Well = textBoxWell.Text;
                ProjectSettings.Wellbore = textBoxWellbore.Text;
                ProjectSettings.Longitude = textBoxLongitude.Text;
                ProjectSettings.Latitude = textBoxLatitude.Text;
                ProjectSettings.Engineer = textBoxEngineer.Text;
                ProjectSettings.Date = DateTime.Parse(textBoxDate.Text);

                ProjectSettings.IsRealTime = checkBoxRealtime.Checked;
                ProjectSettings.RawDataFileFullName = textBoxRawDataFileName.Text;
                ProjectSettings.TimeDepthFileFullName = textBoxTimeDepthFileName.Text;
                ProjectSettings.AutoSave = checkBoxAutoSave.Checked;
                ProjectSettings.UseNewTransmissionFormat = checkBoxNewTransmissionFormat.Checked;
                ProjectSettings.UseNewPhaseLimit = checkBoxRTPhaseLimit.Checked;
                //ProjectSettings.UseNewDrillingMonitor = checkBoxNewDrillingMonitor.Checked;
                BWNSUtility.BWUtility.UseNewTransmissionFormat = checkBoxNewTransmissionFormat.Checked;
                BWNSUtility.BWUtility.UseNewPhaseLimit = checkBoxRTPhaseLimit.Checked;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
