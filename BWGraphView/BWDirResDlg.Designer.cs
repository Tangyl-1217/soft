namespace BWNSGraphView
{
    partial class BWDirResDlg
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWDirResDlg));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.contextMenuStripPlotProperty = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.plotPropertyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkBoxAddBackRes = new System.Windows.Forms.CheckBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.comboBoxIDirResCurves = new System.Windows.Forms.ComboBox();
            this.panelCurve = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radioButtonHigh2Low = new System.Windows.Forms.RadioButton();
            this.radioButtonLow2High = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxResistivity = new System.Windows.Forms.TextBox();
            this.panelDistance = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBoxb = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.textBoxk = new System.Windows.Forms.TextBox();
            this.comboBoxDirResTool = new System.Windows.Forms.ComboBox();
            this.textBoxCaliFactor = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxTempFactor = new System.Windows.Forms.TextBox();
            this.textBoxTemperature = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxSensorMD = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBoxBitMD = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBoxMD = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.richTextBoxBoundary = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBoxAutoCalcMinMax = new System.Windows.Forms.CheckBox();
            this.checkBoxShowColorBar = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxMinValue = new System.Windows.Forms.TextBox();
            this.buttonMinColor = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBoxReverseColor = new System.Windows.Forms.CheckBox();
            this.textBoxMaxValue = new System.Windows.Forms.TextBox();
            this.buttonMaxColor = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.buttonApply = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.contextMenuStripPlotProperty.SuspendLayout();
            this.panelCurve.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.ContextMenuStrip = this.contextMenuStripPlotProperty;
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            this.splitContainer1.Panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseDown);
            this.splitContainer1.Panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseMove);
            this.splitContainer1.Panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseUp);
            this.splitContainer1.Panel1.Resize += new System.EventHandler(this.Panel1_Resize);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.checkBoxAddBackRes);
            this.splitContainer1.Panel2.Controls.Add(this.buttonSave);
            this.splitContainer1.Panel2.Controls.Add(this.comboBoxIDirResCurves);
            this.splitContainer1.Panel2.Controls.Add(this.panelCurve);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel2.Controls.Add(this.statusStrip1);
            this.splitContainer1.Panel2.Controls.Add(this.buttonApply);
            this.splitContainer1.Panel2.Controls.Add(this.buttonCancel);
            // 
            // contextMenuStripPlotProperty
            // 
            this.contextMenuStripPlotProperty.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotPropertyToolStripMenuItem});
            this.contextMenuStripPlotProperty.Name = "contextMenuStripPlotProperty";
            resources.ApplyResources(this.contextMenuStripPlotProperty, "contextMenuStripPlotProperty");
            // 
            // plotPropertyToolStripMenuItem
            // 
            this.plotPropertyToolStripMenuItem.Name = "plotPropertyToolStripMenuItem";
            resources.ApplyResources(this.plotPropertyToolStripMenuItem, "plotPropertyToolStripMenuItem");
            this.plotPropertyToolStripMenuItem.Click += new System.EventHandler(this.plotPropertyToolStripMenuItem_Click);
            // 
            // checkBoxAddBackRes
            // 
            resources.ApplyResources(this.checkBoxAddBackRes, "checkBoxAddBackRes");
            this.checkBoxAddBackRes.Checked = true;
            this.checkBoxAddBackRes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAddBackRes.Name = "checkBoxAddBackRes";
            this.checkBoxAddBackRes.UseVisualStyleBackColor = true;
            this.checkBoxAddBackRes.CheckedChanged += new System.EventHandler(this.checkBoxAddBackRes_CheckedChanged);
            // 
            // buttonSave
            // 
            resources.ApplyResources(this.buttonSave, "buttonSave");
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // comboBoxIDirResCurves
            // 
            resources.ApplyResources(this.comboBoxIDirResCurves, "comboBoxIDirResCurves");
            this.comboBoxIDirResCurves.FormattingEnabled = true;
            this.comboBoxIDirResCurves.Name = "comboBoxIDirResCurves";
            this.comboBoxIDirResCurves.SelectedIndexChanged += new System.EventHandler(this.comboBoxIDirResCurves_SelectedIndexChanged);
            // 
            // panelCurve
            // 
            this.panelCurve.BackColor = System.Drawing.Color.Wheat;
            this.panelCurve.Controls.Add(this.groupBox3);
            this.panelCurve.Controls.Add(this.panelDistance);
            this.panelCurve.Controls.Add(this.groupBox2);
            this.panelCurve.Controls.Add(this.textBoxTemperature);
            this.panelCurve.Controls.Add(this.label11);
            this.panelCurve.Controls.Add(this.textBoxSensorMD);
            this.panelCurve.Controls.Add(this.label10);
            this.panelCurve.Controls.Add(this.textBoxBitMD);
            this.panelCurve.Controls.Add(this.label9);
            this.panelCurve.Controls.Add(this.textBoxMD);
            this.panelCurve.Controls.Add(this.label8);
            this.panelCurve.Controls.Add(this.richTextBoxBoundary);
            resources.ApplyResources(this.panelCurve, "panelCurve");
            this.panelCurve.Name = "panelCurve";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radioButtonHigh2Low);
            this.groupBox3.Controls.Add(this.radioButtonLow2High);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.textBoxResistivity);
            resources.ApplyResources(this.groupBox3, "groupBox3");
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.TabStop = false;
            // 
            // radioButtonHigh2Low
            // 
            resources.ApplyResources(this.radioButtonHigh2Low, "radioButtonHigh2Low");
            this.radioButtonHigh2Low.Checked = true;
            this.radioButtonHigh2Low.Name = "radioButtonHigh2Low";
            this.radioButtonHigh2Low.TabStop = true;
            this.radioButtonHigh2Low.UseVisualStyleBackColor = true;
            this.radioButtonHigh2Low.CheckedChanged += new System.EventHandler(this.radioButtonHigh2Low_CheckedChanged);
            // 
            // radioButtonLow2High
            // 
            resources.ApplyResources(this.radioButtonLow2High, "radioButtonLow2High");
            this.radioButtonLow2High.Name = "radioButtonLow2High";
            this.radioButtonLow2High.UseVisualStyleBackColor = true;
            this.radioButtonLow2High.CheckedChanged += new System.EventHandler(this.radioButtonLow2High_CheckedChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // textBoxResistivity
            // 
            resources.ApplyResources(this.textBoxResistivity, "textBoxResistivity");
            this.textBoxResistivity.Name = "textBoxResistivity";
            // 
            // panelDistance
            // 
            this.panelDistance.BackColor = System.Drawing.Color.Honeydew;
            resources.ApplyResources(this.panelDistance, "panelDistance");
            this.panelDistance.Name = "panelDistance";
            this.panelDistance.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDistance_Paint);
            this.panelDistance.Resize += new System.EventHandler(this.panelDistance_Resize);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.textBoxb);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.textBoxk);
            this.groupBox2.Controls.Add(this.comboBoxDirResTool);
            this.groupBox2.Controls.Add(this.textBoxCaliFactor);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.textBoxTempFactor);
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            // 
            // textBoxb
            // 
            resources.ApplyResources(this.textBoxb, "textBoxb");
            this.textBoxb.Name = "textBoxb";
            this.textBoxb.ReadOnly = true;
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // textBoxk
            // 
            resources.ApplyResources(this.textBoxk, "textBoxk");
            this.textBoxk.Name = "textBoxk";
            this.textBoxk.ReadOnly = true;
            // 
            // comboBoxDirResTool
            // 
            this.comboBoxDirResTool.FormattingEnabled = true;
            this.comboBoxDirResTool.Items.AddRange(new object[] {
            resources.GetString("comboBoxDirResTool.Items"),
            resources.GetString("comboBoxDirResTool.Items1")});
            resources.ApplyResources(this.comboBoxDirResTool, "comboBoxDirResTool");
            this.comboBoxDirResTool.Name = "comboBoxDirResTool";
            this.comboBoxDirResTool.SelectedIndexChanged += new System.EventHandler(this.comboBoxDirResTool_SelectedIndexChanged);
            // 
            // textBoxCaliFactor
            // 
            resources.ApplyResources(this.textBoxCaliFactor, "textBoxCaliFactor");
            this.textBoxCaliFactor.Name = "textBoxCaliFactor";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // textBoxTempFactor
            // 
            resources.ApplyResources(this.textBoxTempFactor, "textBoxTempFactor");
            this.textBoxTempFactor.Name = "textBoxTempFactor";
            // 
            // textBoxTemperature
            // 
            resources.ApplyResources(this.textBoxTemperature, "textBoxTemperature");
            this.textBoxTemperature.Name = "textBoxTemperature";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // textBoxSensorMD
            // 
            resources.ApplyResources(this.textBoxSensorMD, "textBoxSensorMD");
            this.textBoxSensorMD.Name = "textBoxSensorMD";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // textBoxBitMD
            // 
            resources.ApplyResources(this.textBoxBitMD, "textBoxBitMD");
            this.textBoxBitMD.Name = "textBoxBitMD";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // textBoxMD
            // 
            resources.ApplyResources(this.textBoxMD, "textBoxMD");
            this.textBoxMD.Name = "textBoxMD";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // richTextBoxBoundary
            // 
            this.richTextBoxBoundary.BackColor = System.Drawing.Color.Honeydew;
            this.richTextBoxBoundary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.richTextBoxBoundary, "richTextBoxBoundary");
            this.richTextBoxBoundary.Name = "richTextBoxBoundary";
            this.richTextBoxBoundary.ReadOnly = true;
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.checkBoxAutoCalcMinMax);
            this.groupBox1.Controls.Add(this.checkBoxShowColorBar);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBoxMinValue);
            this.groupBox1.Controls.Add(this.buttonMinColor);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.checkBoxReverseColor);
            this.groupBox1.Controls.Add(this.textBoxMaxValue);
            this.groupBox1.Controls.Add(this.buttonMaxColor);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // checkBoxAutoCalcMinMax
            // 
            resources.ApplyResources(this.checkBoxAutoCalcMinMax, "checkBoxAutoCalcMinMax");
            this.checkBoxAutoCalcMinMax.Checked = true;
            this.checkBoxAutoCalcMinMax.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAutoCalcMinMax.Name = "checkBoxAutoCalcMinMax";
            this.checkBoxAutoCalcMinMax.UseVisualStyleBackColor = true;
            this.checkBoxAutoCalcMinMax.CheckedChanged += new System.EventHandler(this.checkBoxAutoCalcMinMax_CheckedChanged);
            // 
            // checkBoxShowColorBar
            // 
            resources.ApplyResources(this.checkBoxShowColorBar, "checkBoxShowColorBar");
            this.checkBoxShowColorBar.Name = "checkBoxShowColorBar";
            this.checkBoxShowColorBar.UseVisualStyleBackColor = true;
            this.checkBoxShowColorBar.CheckedChanged += new System.EventHandler(this.checkBoxShowColorBar_CheckedChanged);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // textBoxMinValue
            // 
            resources.ApplyResources(this.textBoxMinValue, "textBoxMinValue");
            this.textBoxMinValue.Name = "textBoxMinValue";
            // 
            // buttonMinColor
            // 
            this.buttonMinColor.BackColor = System.Drawing.Color.Green;
            resources.ApplyResources(this.buttonMinColor, "buttonMinColor");
            this.buttonMinColor.Name = "buttonMinColor";
            this.buttonMinColor.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // checkBoxReverseColor
            // 
            resources.ApplyResources(this.checkBoxReverseColor, "checkBoxReverseColor");
            this.checkBoxReverseColor.Name = "checkBoxReverseColor";
            this.checkBoxReverseColor.UseVisualStyleBackColor = true;
            this.checkBoxReverseColor.CheckedChanged += new System.EventHandler(this.checkBoxReverseColor_CheckedChanged);
            // 
            // textBoxMaxValue
            // 
            resources.ApplyResources(this.textBoxMaxValue, "textBoxMaxValue");
            this.textBoxMaxValue.Name = "textBoxMaxValue";
            // 
            // buttonMaxColor
            // 
            this.buttonMaxColor.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.buttonMaxColor, "buttonMaxColor");
            this.buttonMaxColor.Name = "buttonMaxColor";
            this.buttonMaxColor.UseVisualStyleBackColor = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            resources.ApplyResources(this.toolStripStatusLabel1, "toolStripStatusLabel1");
            // 
            // buttonApply
            // 
            resources.ApplyResources(this.buttonApply, "buttonApply");
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
            // 
            // buttonCancel
            // 
            resources.ApplyResources(this.buttonCancel, "buttonCancel");
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // BWDirResDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "BWDirResDlg";
            this.Load += new System.EventHandler(this.BWDirResDlg_Load);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            this.contextMenuStripPlotProperty.ResumeLayout(false);
            this.panelCurve.ResumeLayout(false);
            this.panelCurve.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox checkBoxReverseColor;
        private System.Windows.Forms.Button buttonMaxColor;
        private System.Windows.Forms.TextBox textBoxMaxValue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonMinColor;
        private System.Windows.Forms.TextBox textBoxMinValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBoxShowColorBar;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripPlotProperty;
        private System.Windows.Forms.ToolStripMenuItem plotPropertyToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panelCurve;
        private System.Windows.Forms.CheckBox checkBoxAutoCalcMinMax;
        private System.Windows.Forms.RichTextBox richTextBoxBoundary;
        private System.Windows.Forms.RadioButton radioButtonLow2High;
        private System.Windows.Forms.RadioButton radioButtonHigh2Low;
        private System.Windows.Forms.TextBox textBoxCaliFactor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxResistivity;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxTemperature;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxSensorMD;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBoxBitMD;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBoxMD;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxTempFactor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.ComboBox comboBoxIDirResCurves;
        private System.Windows.Forms.Panel panelDistance;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBoxb;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBoxk;
        private System.Windows.Forms.ComboBox comboBoxDirResTool;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox checkBoxAddBackRes;
    }
}