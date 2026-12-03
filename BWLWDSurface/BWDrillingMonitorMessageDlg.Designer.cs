namespace BWNSLWDSurface
{
    partial class BWDrillingMonitorMessageDlg
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.radioButtonChinese = new System.Windows.Forms.RadioButton();
            this.radioButtonEnglish = new System.Windows.Forms.RadioButton();
            this.comboBoxChineseMessage = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxN = new System.Windows.Forms.TextBox();
            this.labelN = new System.Windows.Forms.Label();
            this.textBoxEnglishMessage = new System.Windows.Forms.TextBox();
            this.labelEnglishMessage = new System.Windows.Forms.Label();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSend = new System.Windows.Forms.Button();
            this.groupBoxChinese = new System.Windows.Forms.GroupBox();
            this.groupBoxChinese.SuspendLayout();
            this.SuspendLayout();
            // 
            // radioButtonChinese
            // 
            this.radioButtonChinese.AutoSize = true;
            this.radioButtonChinese.Checked = true;
            this.radioButtonChinese.Location = new System.Drawing.Point(13, 13);
            this.radioButtonChinese.Name = "radioButtonChinese";
            this.radioButtonChinese.Size = new System.Drawing.Size(63, 17);
            this.radioButtonChinese.TabIndex = 0;
            this.radioButtonChinese.TabStop = true;
            this.radioButtonChinese.Text = "Chinese";
            this.radioButtonChinese.UseVisualStyleBackColor = true;
            this.radioButtonChinese.CheckedChanged += new System.EventHandler(this.radioButtonChinese_CheckedChanged);
            // 
            // radioButtonEnglish
            // 
            this.radioButtonEnglish.AutoSize = true;
            this.radioButtonEnglish.Location = new System.Drawing.Point(161, 13);
            this.radioButtonEnglish.Name = "radioButtonEnglish";
            this.radioButtonEnglish.Size = new System.Drawing.Size(59, 17);
            this.radioButtonEnglish.TabIndex = 1;
            this.radioButtonEnglish.Text = "English";
            this.radioButtonEnglish.UseVisualStyleBackColor = true;
            // 
            // comboBoxChineseMessage
            // 
            this.comboBoxChineseMessage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxChineseMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxChineseMessage.FormattingEnabled = true;
            this.comboBoxChineseMessage.ItemHeight = 16;
            this.comboBoxChineseMessage.Items.AddRange(new object[] {
           "0.",
            "1.开泵循环",
            "2.开泵，不加压转动转盘",
            "3.开转盘，进眼N遍",
            "4.开转盘划眼N遍，停泵测斜",
            "5.控制下钻速度",
            "6.控制钻进速度，每根保持N分钟",
            "7.控制钻压，工具面对准N",
            "8.控制钻时，每米N分钟以上",
            "9.接单根",
            "10.接单根，等待定向",
            "11.接单根，转盘钻进",
            "12.接单根，先转N米，等待定向",
            "13.接完单根，开转盘，等待数据再钻进",
            "14.接立柱",
            "15.上提一米测斜",
            "16.上提N米，停泵1分钟，重新开泵测斜",
            "17.上下活动，循环等信号",
            "18.下钻",
            "19.下钻到底前来柱开泵打通",
            "20.循环，起钻",
            "21.循环，准备短起",
            "22.循环等指令",
            "23.钻压N吨",
            "24.短起N柱",
            "25.加N吨压，转盘转进",
            "26.剩N米转盘钻进",
            "27.复合钻进N米",
            "28.转盘转速N",
            "29.泵冲调至N",
            "30.排量调至N",
            "31.到底别划眼，直接测斜",
            "32.活动钻具",
            "33.划眼",
            "34.停泵1分钟再开泵",
            "35.最后3柱1柱1打通",
            "35.最后3柱1柱1打通"});
            this.comboBoxChineseMessage.Location = new System.Drawing.Point(10, 39);
            this.comboBoxChineseMessage.Name = "comboBoxChineseMessage";
            this.comboBoxChineseMessage.Size = new System.Drawing.Size(422, 24);
            this.comboBoxChineseMessage.TabIndex = 2;
            this.comboBoxChineseMessage.SelectedIndexChanged += new System.EventHandler(this.comboBoxChineseMessage_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Message";
            // 
            // textBoxN
            // 
            this.textBoxN.Location = new System.Drawing.Point(59, 73);
            this.textBoxN.Name = "textBoxN";
            this.textBoxN.Size = new System.Drawing.Size(100, 20);
            this.textBoxN.TabIndex = 4;
            this.textBoxN.Visible = false;
            // 
            // labelN
            // 
            this.labelN.AutoSize = true;
            this.labelN.Location = new System.Drawing.Point(10, 76);
            this.labelN.Name = "labelN";
            this.labelN.Size = new System.Drawing.Size(24, 13);
            this.labelN.TabIndex = 5;
            this.labelN.Text = "N =";
            this.labelN.Visible = false;
            // 
            // textBoxEnglishMessage
            // 
            this.textBoxEnglishMessage.Location = new System.Drawing.Point(16, 172);
            this.textBoxEnglishMessage.Name = "textBoxEnglishMessage";
            this.textBoxEnglishMessage.Size = new System.Drawing.Size(438, 20);
            this.textBoxEnglishMessage.TabIndex = 6;
            this.textBoxEnglishMessage.Visible = false;
            // 
            // labelEnglishMessage
            // 
            this.labelEnglishMessage.AutoSize = true;
            this.labelEnglishMessage.Location = new System.Drawing.Point(13, 156);
            this.labelEnglishMessage.Name = "labelEnglishMessage";
            this.labelEnglishMessage.Size = new System.Drawing.Size(50, 13);
            this.labelEnglishMessage.TabIndex = 7;
            this.labelEnglishMessage.Text = "Message";
            this.labelEnglishMessage.Visible = false;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(379, 242);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonSend
            // 
            this.buttonSend.Location = new System.Drawing.Point(298, 242);
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Size = new System.Drawing.Size(75, 23);
            this.buttonSend.TabIndex = 9;
            this.buttonSend.Text = "Send";
            this.buttonSend.UseVisualStyleBackColor = true;
            this.buttonSend.Click += new System.EventHandler(this.buttonSend_Click);
            // 
            // groupBoxChinese
            // 
            this.groupBoxChinese.Controls.Add(this.label1);
            this.groupBoxChinese.Controls.Add(this.comboBoxChineseMessage);
            this.groupBoxChinese.Controls.Add(this.textBoxN);
            this.groupBoxChinese.Controls.Add(this.labelN);
            this.groupBoxChinese.Location = new System.Drawing.Point(16, 36);
            this.groupBoxChinese.Name = "groupBoxChinese";
            this.groupBoxChinese.Size = new System.Drawing.Size(438, 107);
            this.groupBoxChinese.TabIndex = 10;
            this.groupBoxChinese.TabStop = false;
            // 
            // BWDrillingMonitorMessageDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(466, 277);
            this.Controls.Add(this.groupBoxChinese);
            this.Controls.Add(this.buttonSend);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.labelEnglishMessage);
            this.Controls.Add(this.textBoxEnglishMessage);
            this.Controls.Add(this.radioButtonEnglish);
            this.Controls.Add(this.radioButtonChinese);
            this.Name = "BWDrillingMonitorMessageDlg";
            this.Text = "Drilling Monitor Message Dialog";
            this.groupBoxChinese.ResumeLayout(false);
            this.groupBoxChinese.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioButtonChinese;
        private System.Windows.Forms.RadioButton radioButtonEnglish;
        private System.Windows.Forms.ComboBox comboBoxChineseMessage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxN;
        private System.Windows.Forms.Label labelN;
        private System.Windows.Forms.TextBox textBoxEnglishMessage;
        private System.Windows.Forms.Label labelEnglishMessage;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.GroupBox groupBoxChinese;
    }
}