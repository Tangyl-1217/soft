using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BWNSLWDSurface
{
    public partial class BWLicenseInfoDlg : Form
    {
        public String LicenseInfo;
        
        public BWLicenseInfoDlg()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BWLicenseInfoDlg_Load(object sender, EventArgs e)
        {
            //labelMessage.Text = LicenseInfo;

            //String user = String.Empty;
            //String hostID = String.Empty;
            //SWNSLicense.SWLicense.ComputerNameAndID(ref user, ref hostID);
            //textBoxHostID.Text = hostID;
        }
    }
}
