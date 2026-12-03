using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Collections;
using System.Windows.Forms;
using BWNSUtility;

namespace BWNSLWDSurface
{
    public partial class BWDrillingMonitorMessageBitmapDlg : Form
    {
        public BWRealtime Realtime;
        public List<string> RecentDrillerDisplayMessages;
        private int maxRecentDrillerDisplayMessages = 15;

        private bool isChinese;

        public BWDrillingMonitorMessageBitmapDlg()
        {
            InitializeComponent();
            isChinese = true;
        }

        public void PopulateRecentMessages()
        {
            if (RecentDrillerDisplayMessages != null && RecentDrillerDisplayMessages.Count > 0)
            {
                comboBoxMessage.Items.Clear();
                comboBoxMessage.Items.AddRange(RecentDrillerDisplayMessages.ToArray());    
            }
        }

        private void radioButtonChinese_CheckedChanged(object sender, EventArgs e)
        {
            isChinese = radioButtonChinese.Checked;
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;

            BWDrillingMonitorMessage dmData = new BWDrillingMonitorMessage();
            //zimutiqu myzimutiqu = new zimutiqu(textBoxEnglishMessage.Text, isChinese);
            zimutiqu myzimutiqu = new zimutiqu(comboBoxMessage.Text, isChinese);
            dmData.Language = (byte)(isChinese ? 0 : 1);
            dmData.Msg = null;
            dmData.Msg = myzimutiqu.OutByte;
            pictureBox1.Image = myzimutiqu.Bmp;
            textBox1.Text = myzimutiqu.StrShow.ToString();
            if (Realtime != null)
            {
                Realtime.UpdateDrillingMonitorMessage(dmData);
                //Realtime.LWDSurface.UpdateDrillingMonitorMessage(textBoxEnglishMessage.Text);
                Realtime.LWDSurface.UpdateDrillingMonitorMessage(comboBoxMessage.Text);
            }

            if (!String.IsNullOrEmpty(comboBoxMessage.Text))
            {
                addToRecentDrillerDisplayMessages(comboBoxMessage.Text);
            }
        }

        private bool validateInput()
        {
            string msg = string.Empty;
            int ichar = 0;
            bool isChinesecharacter = false;

            foreach (char ch in comboBoxMessage.Text)
            //foreach (char ch in textBoxEnglishMessage.Text)
            {
                if ((int)ch > 127)
                {
                    isChinesecharacter = true;
                    ichar += 2;
                }
                else
                    ichar += 1;
            }

            if (isChinese && ichar > 48 && comboBoxMessage.Text.Length > 24)
            //if (isChinese && ichar > 48 && textBoxEnglishMessage.Text.Length > 24)
            {
                msg = MyStrings.String_Beyond_max_value_allow_CH;
                MessageBox.Show(msg);
                return false;
            }
            else if (ichar > 168 || (!isChinese && isChinesecharacter))
            {
                msg = MyStrings.String_Beyond_max_value_allow_En;
                MessageBox.Show(msg);
                return false;
            }
           
            return true;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void addToRecentDrillerDisplayMessages(string newMsg)
        {
            if (RecentDrillerDisplayMessages == null)
            {
                RecentDrillerDisplayMessages = new List<string>();
                RecentDrillerDisplayMessages.Add(newMsg);
            }
            else
            {
                if (RecentDrillerDisplayMessages.Contains(newMsg))
                {
                    int index = RecentDrillerDisplayMessages.IndexOf(newMsg);
                    RecentDrillerDisplayMessages.RemoveAt(index);
                    RecentDrillerDisplayMessages.Insert(0, newMsg);
                }
                else
                {
                    if (RecentDrillerDisplayMessages.Count >= maxRecentDrillerDisplayMessages)
                    {
                        RecentDrillerDisplayMessages.RemoveAt(RecentDrillerDisplayMessages.Count - 1);
                        RecentDrillerDisplayMessages.Insert(0, newMsg);
                    }
                    else
                    {
                        RecentDrillerDisplayMessages.Insert(0, newMsg);
                    }
                }
            }

            comboBoxMessage.Items.Clear();
            comboBoxMessage.Items.AddRange(RecentDrillerDisplayMessages.ToArray());
        }
    }

    public class zimutiqu
    {
        private string input;

        private StringBuilder sb = new StringBuilder();
        public StringBuilder Sb { get { return sb; } }
        private StringBuilder sb2 = new StringBuilder();
        public StringBuilder Sb2 { get { return sb2; } }
        private StringBuilder strShow=new StringBuilder();
        public StringBuilder StrShow { get { return strShow; } }

        private Bitmap bmp = new Bitmap(200, 136); // 新建位图变量
        public Bitmap Bmp { get { return bmp; } }

        private byte[] outByte;
        public byte[] OutByte { get { return outByte; } }

        string msg = string.Empty;
        
        public zimutiqu(string strInput, bool isChinese)
        {
            input = strInput;
            if (isChinese)
            {
                GetCharBMP(input, 32);
            }
            else
            {
                GetCharBMPEn(input, 16);
                //GetCharBMPEnTest(input, 24);
            }
            CreateCharSetFile();
        }

        public Bitmap GetCharBMP(string str, int size)
        {
            int ichar = 0;
            foreach (char ch in str)
            {
                if ((int)ch > 127)
                    ichar += 2;
                else
                    ichar += 1;
            }

            Rectangle rect = new Rectangle(2, 2, 32, 32);

            if (ichar <= 48)
            {
                StringFormat sf = new StringFormat(); // 设置格式
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Near;
                Graphics g = Graphics.FromImage(bmp);

                Pen pen = new Pen(Brushes.Black, 4);
                g.DrawRectangle(pen, new Rectangle(0, 0, 200, 136));

                int rows = (ichar / 12 <= 0) ? 1 : (ichar / 12 + 1);
                ArrayList list = buildInsertIndexList(str, 12);
                string[] myStr = new string[4];
                int iStart = 0;

                if (ichar <= 12)
                {
                    myStr[0]=str;
                }
                else
                { 
                    for (int i = 0; i <= list.Count; i++)
                    {
                        if (i < 4)
                        {
                            if (i < list.Count)
                            {
                                myStr[i] = str.Substring(iStart, (int)list[i] - iStart);
                                iStart = (int)list[i];
                            }
                            else
                            {
                                myStr[i] = str.Substring((int)list[i - 1], str.Length - (int)list[i - 1]);
                            }
                        }
                    }
                }

                for (int i = 0; i < myStr.Length; i++)
                {
                    if (i < 4)
                    {
                        if (myStr[i] != null)
                        {
                            for (int j = 0; j < myStr[i].Length; j++)
                            {
                                if ((int)myStr[i][j] > 127)
                                {
                                    rect.Width = 32;
                                    g.DrawString(myStr[i][j].ToString(), new Font("Times New Roman", size * 3 / 4, FontStyle.Bold), Brushes.Black, rect, sf); // 向图像变量输出字符 
                                    rect.X += 33;
                                }
                                else
                                {
                                    rect.Width = 16;
                                    g.DrawString(myStr[i][j].ToString(), new Font("Times New Roman", size * 3 / 4, FontStyle.Bold), Brushes.Black, rect, sf); // 向图像变量输出字符 
                                    rect.X += 16;
                                }
                            }
                            rect.X = 2;
                            rect.Y += 33;
                        }
                    }
                }
            }
            else
            {
                msg = MyStrings.String_Beyond_max_value_allow_CH;
                MessageBox.Show(msg);
            }
            return bmp;
        }

        public Bitmap GetCharBMPEn(string str, int size)
        {
            Rectangle rect = new Rectangle(4, 2, 8, 16);
            
            //最多输入168个英文字符
            if (str.Length <= 168 )
            {
                StringFormat sf = new StringFormat(); // 设置格式
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Near;
                Graphics g = Graphics.FromImage(bmp);

                Pen pen = new Pen(Brushes.Black, 4);
                g.DrawRectangle(pen, new Rectangle(0, 0, 200, 136));
                
                ArrayList strList = splitString(str);

                int rows = strList.Count;
                ArrayList list = buildInsertIndexList(str, 23);
                string[] myStr = new string[rows];

                int istr = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = istr; j < ((istr+1<strList.Count)?istr+1:strList.Count); j++)
                    {
                        if (myStr[i] == null )
                        {
                            myStr[i] = strList[j].ToString();
                            istr++;
                        }
                        else if (myStr[i].Length + strList[j].ToString().Length <= 23)
                        {
                            myStr[i] = string.Format("{0} {1}", myStr[i], strList[j].ToString());
                            istr++;
                        }  
                    }
                }

                for (int i = 0; i < myStr.Length; i++)
                {
                    if (myStr[i] != null)
                    {
                        for (int j = 0; j < myStr[i].Length; j++)
                        {
                            rect.Width = 8;
                            g.DrawString(myStr[i][j].ToString(), new Font("宋体", size * 3 / 4, FontStyle.Bold), Brushes.Black, rect, sf); // 向图像变量输出字符 
                            rect.X += 8;
                        }
                        rect.X = 4;
                        rect.Y += 16;
                    }
                }
            }
            else
            {
                msg = MyStrings.String_Beyond_max_value_allow_En;
                MessageBox.Show(msg);
            }
            return bmp;
        }

        public Bitmap GetCharBMPEnTest(string str, int size)
        {
            Rectangle rect = new Rectangle(4, 2, 16, 24);

            //最多输入60个英文字符
            if (str.Length <= 60)
            {
                StringFormat sf = new StringFormat(); // 设置格式
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Near;
                Graphics g = Graphics.FromImage(bmp);

                Pen pen = new Pen(Brushes.Black, 4);
                g.DrawRectangle(pen, new Rectangle(0, 0, 200, 136));

                ArrayList strList = splitString(str);

                int rows = strList.Count;
                ArrayList list = buildInsertIndexList(str, 11);
                string[] myStr = new string[rows];

                int istr = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = istr; j < ((istr + 1 < strList.Count) ? istr + 1 : strList.Count); j++)
                    {
                        if (myStr[i] == null)
                        {
                            myStr[i] = strList[j].ToString();
                            istr++;
                        }
                        else if (myStr[i].Length + strList[j].ToString().Length <= 11)
                        {
                            myStr[i] = string.Format("{0} {1}", myStr[i], strList[j].ToString());
                            istr++;
                        }
                    }
                }

                for (int i = 0; i < myStr.Length; i++)
                {
                    if (myStr[i] != null)
                    {
                        for (int j = 0; j < myStr[i].Length; j++)
                        {
                            rect.Width = 16;
                            g.DrawString(myStr[i][j].ToString(), new Font("宋体", size * 3 / 4, FontStyle.Bold), Brushes.Black, rect, sf); // 向图像变量输出字符 
                            rect.X += 16;
                        }
                        rect.X = 4;
                        rect.Y += 24;
                    }
                }
            }
            else
            {
                msg = MyStrings.String_Beyond_max_value_allow_En;
                MessageBox.Show(msg);
            }
            return bmp;
        }

        public Bitmap GetCharBMPOneChar(string str, int size)
        {
            StringFormat sf = new StringFormat(); // 设置格式
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Near;
            Bitmap bmp = new Bitmap(size, size); // 新建位图变量
            Graphics g = Graphics.FromImage(bmp);
            g.DrawString(str, new Font("宋体", size * 3 / 4), Brushes.Black, new Rectangle(0, 0, size, size), sf); // 向图像变量输出字符
            
            return bmp;
        }

        public void CreateCharSetFile()
        {
            int k = 0;
            int count = 0;
            byte[] data = new byte[32 * 5 * 32];
            byte temp = 0;

            for (int i = 0; i < bmp.Height; i++)
            {
                for (int j = 0; j < bmp.Width; j++)
                {
                    if (bmp.GetPixel(j, i) == Color.FromArgb(0, 0, 0))// 以下几行根据点阵格式计算它的十六进制并写入
                        temp += (byte)Math.Pow(2, (7 - j % 8));//横向取模大~小

                    if (j % 8 == 7)
                    {
                        count++;
                        if (temp.ToString("x").Length == 2)
                            sb.Append("0x" + temp.ToString("x"));
                        else sb.Append("0x0" + temp.ToString("x"));
                        //if (!(j == bmp.Width - 1 && i == bmp.Height - 1 && ch == filePath[filePath.Length - 1]))
                        sb.Append(",");

                        data[i * (bmp.Width / 8) + k] = temp;
                        temp = 0;
                        if (count == 4)
                        {
                            //sb.Append("\r\n");//控制每行输出字节数
                            count = 0;
                        }
                        k++;
                    }
                }
                k = 0;
            }
            //sb.Append("\r\n");//输出一个字符换行
            for (int l = 0; l < bmp.Height; l++)
            {
                //                    
                for (int m = 0; m < bmp.Width / 8; m++)
                {
                    byte btCode = data[l * (bmp.Width / 8) + m];
                    //按字节输出每点的数据。
                    for (int n = 0; n < 8; n++)
                    {
                        if ((btCode & (0x80 >> n)) != 0)
                        {
                            sb2.Append("1");
                            strShow.Append("1");
                        }
                        else
                        {
                            sb2.Append("0");
                            strShow.Append("0");
                        }
                    }
                }
                //sb2.Append("\r\n");
                strShow.Append("\r\n");
            }
            //sb2.Append("\r\n");
            strShow.Append("\r\n");
            //outByte = Encoding.Default.GetBytes(sb.ToString());
            outByte = strToHexByte(sb.ToString());
        }

        public void CreateCharSetFile(string filePath, int size)
        {
            int k = 0;
            int count = 0;
            byte[] data = new byte[size * size];
            byte temp = 0;

            foreach (char ch in filePath)
            {
                int mode = (int)ch;
                Bitmap bmp = GetCharBMP(ch.ToString(), 32); // 获取待分析的字符位图

                for (int i = 0; i < bmp.Height; i++)
                {
                    for (int j = 0; j < bmp.Width; j++)
                    {
                        if (bmp.GetPixel(j, i) == Color.FromArgb(0, 0, 0))// 以下几行根据点阵格式计算它的十六进制并写入
                            temp += (byte)Math.Pow(2, (7 - j % 8));//横向取模大~小

                        if (j % 8 == 7)
                        {
                            count++;
                            if (temp.ToString("x").Length == 2)
                                sb.Append("0x" + temp.ToString("x"));
                            else sb.Append("0x0" + temp.ToString("x"));
                            //if (!(j == bmp.Width - 1 && i == bmp.Height - 1 && ch == filePath[filePath.Length - 1]))
                            sb.Append(",");

                            data[i * (bmp.Width / 8) + k] = temp;
                            temp = 0;
                            if (count == 4)
                            {
                                sb.Append("\r\n");//控制每行输出字节数
                                count = 0;
                            }
                            k++;
                        }
                    }
                    k = 0;
                }
                sb.Append("\r\n");//输出一个字符换行
                for (int l = 0; l < bmp.Height; l++)
                {
                    //                    
                    for (int m = 0; m < bmp.Width / 8; m++)
                    {
                        byte btCode = data[l * (bmp.Width / 8) + m];
                        //按字节输出每点的数据。
                        for (int n = 0; n < 8; n++)
                        {
                            if ((btCode & (0x80 >> n)) != 0)
                            {
                                sb2.Append("1");
                            }
                            else
                            {
                                sb2.Append("0");
                            }
                        }
                    }
                    sb2.Append("\r\n");
                }
                sb2.Append("\r\n");
            }
        }

        public static bool IsChinese(char c)
        {
            return (int)c >= 0x4E00 && (int)c <= 0x9FA5;
        }

        private static ArrayList buildInsertIndexList(string str, int maxLen)
        {
            int nowLen = 0;
            ArrayList list = new ArrayList();
            for (int i = 0; i < str.Length; i++)
            {
                if ((int)str[i]>127)
                {
                    nowLen += 2;
                }
                else
                {
                    nowLen++;
                }

                if (nowLen > maxLen)
                {
                    //nowLen = 0;
                    nowLen = ((nowLen - maxLen) % 2 == 0) ? nowLen - maxLen : nowLen - maxLen + 1;
                    list.Add(i);
                }
                else if (nowLen == maxLen)
                {
                    nowLen = 0;
                    list.Add(i + 1);
                }
            }
            return list;
        }

        private static ArrayList splitString(string str)
        {
            ArrayList temp = new ArrayList();
            string[] split = str.Split(new char[] { ' ' });

            foreach (string s in split)
            {
                if (s.Trim() != "")
                {
                    if (s.Length <= 23)
                    {
                        temp.Add(s.ToUpper());
                    }
                    else
                    {
                        string st = s;
                        while (st.Length > 23)
                        {
                            string temp1 = st.Substring(0, 22).ToUpper() + "-";
                            temp.Add(temp1);
                            st = st.Substring(22);
                        }
                        temp.Add(st.ToUpper());
                    }
                }
            }
            return temp;
        }

        private static byte[] strToHexByte(string hexString)
        {
            hexString = hexString.Replace(",", "");
            if ((hexString.Length % 4) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 4];
            for (int i = 0; i < returnBytes.Length; i++)
            {
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 4, 4), 16);
            }
            return returnBytes;
        }

    }
}
