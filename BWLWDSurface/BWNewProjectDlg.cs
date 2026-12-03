using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;                    // for Path
using BWNSUtility;

namespace BWNSLWDSurface
{
    public partial class BWNewProjectDlg : Form
    {
        // private member
        private String projectName;
        private String projectFolder;

        // public property
        public String ProjectName
        {
            get { return projectName; }
            set { projectName = value; }
        }
        public String ProjectFolder
        {
            get { return projectFolder; }
            set { projectFolder = value; }
        }
        public String LengthUnit
        {
            get { return this.comboBoxDistanceUnit.Text; }
            set { this.comboBoxDistanceUnit.Text = value; }
        }
        public String SonicUnit
        {
            get { return this.comboBoxSonicUnit.Text; }
            set { this.comboBoxSonicUnit.Text = value; }
        }

        // constructor
        public BWNewProjectDlg()
        {
            InitializeComponent();

            projectName = String.Empty;
            projectFolder = String.Empty;
        }

        // public method
        public void InitialDialog()
        {
            this.textBoxProjectName.Text = projectName;
            this.textBoxProjectLocation.Text = projectFolder;
            this.comboBoxDistanceUnit.SelectedIndex = 1;
            this.comboBoxSonicUnit.SelectedIndex = 1;
        }

        public void SaveDialog()
        {
            projectName = this.textBoxProjectName.Text;
            projectFolder = this.textBoxProjectLocation.Text;
        }

        // private method
        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (ValidateInput() == false) return;
            SaveDialog();
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void buttonProjectLocation_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            dlg.SelectedPath = projectFolder;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                this.textBoxProjectLocation.Text = dlg.SelectedPath;
            }
        }

        private bool ValidateInput()
        {
            projectName = this.textBoxProjectName.Text;
            projectFolder = this.textBoxProjectLocation.Text;

            if (BWUtility.ValidateStringTextControl("Project name", projectName, -1) == false ||
                BWUtility.ValidateStringTextControl("Project folder", projectFolder, -1) == false)
            {
                return false;
            }

            // project directory is required existed
            if (Directory.Exists(projectFolder) == false)
            {
                //String msg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Create_new_directory");
                //String title = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Directory_Doesn't_Exist");
                String msg = MyStrings.String_Create_new_directory;
                String title = MyStrings.String_Directory_Doesnot_Exist;
                DialogResult dr = MessageBox.Show(msg, title, MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        DirectoryInfo di = Directory.CreateDirectory(projectFolder);
                    }
                    catch (Exception e)
                    {
                        //String errorMsg = BWNSLWDSurface.BWLWDSurface.ResourceManager.GetString("String_Fail_to_create_new_directory") + ": " + e.ToString();
                        String errorMsg = MyStrings.String_Fail_to_create_new_directory + ": " + e.ToString();
                        MessageBox.Show(errorMsg);
                        return false;
                    }
                }
                else return false;
            }

            // ask overwrite if .lwdprj and/or .lwddb file(s) already exist
            String fileFullName = Path.Combine(projectFolder, projectName);
            String fileFullName1 = fileFullName + ".lwdprj";
            String fileFullName2 = fileFullName + ".lwddb";
            if (File.Exists(fileFullName1) == true || File.Exists(fileFullName2) == true)
            {
                String msg = MyStrings.String_Overwrite_the_existing_project;
                String caption = MyStrings.String_Overwrite_existing_project;
                DialogResult dr = MessageBox.Show(msg, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    if (BWFile.Delete(fileFullName1) == false) return false;
                    if (BWFile.Delete(fileFullName2) == false) return false;
                }
                else
                {
                    return false;
                }
            }

            return true;
        }
    }
}