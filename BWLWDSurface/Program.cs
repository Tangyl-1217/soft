using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BWNSLWDSurface
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new BWLWDSurface());
            }
            catch (Exception ex)
            {
                String msg = "";
                msg += ex.StackTrace;
                msg += "\r\n" + ex.Message;
                MessageBox.Show(msg);
            }
        }
    }
}
