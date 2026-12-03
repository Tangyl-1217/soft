using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
//using System.Text.RegularExpressions;

namespace BWNSProject
{
    public partial class BWTCPIPSettingsDlg : Form
    {
        public String Server;
        public int Port;

        public BWTCPIPSettingsDlg()
        {
            InitializeComponent();

            Server = "127.0.0.1";
            Port = 8080;
        }

        private void BWTCPIPSettingsDlg_Load(object sender, EventArgs e)
        {
            textBoxServer.Text = Server;
            textBoxPort.Text = Port.ToString();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;

            Server = textBoxServer.Text;
            Port = int.Parse(textBoxPort.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool validateInput()
        {
            String server = textBoxServer.Text;
            int port = 0;

            //String num = "(25[0-5]|2[0-4]//d|[0-1]//d{2}[1-9]?//d)";
            //if (Regex.IsMatch(server, ("^" + num + "//." + num + "//." + num + "//." + num + "$")) == false) return false;

            char ipSeparator = '.';
            string[] ips = server.Split(ipSeparator);
            if (ips.Length != 4) return false;

            int temp;
            foreach (String ip in ips)
            {
                if (int.TryParse(ip, out temp) == false) return false;
                if (temp > 255) return false;
            }

            // check port number
            if (int.TryParse(textBoxPort.Text, out port) == false) return false;
            if (port <= 1024) return false;

            return true;
        }
    }
}
