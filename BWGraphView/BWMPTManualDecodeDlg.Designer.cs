namespace BWNSMPTDecode
{
    partial class BWMPTManualDecodeDlg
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxMinN = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxQuality = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxValue = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxRawValue = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxPulseOffsets = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxPulseLocations = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.numericUpDownPulseHeight = new System.Windows.Forms.NumericUpDown();
            this.buttonRightShift = new System.Windows.Forms.Button();
            this.buttonLeftShift = new System.Windows.Forms.Button();
            this.radioButtonManuallySet = new System.Windows.Forms.RadioButton();
            this.radioButtonAdjustMinPulseHeight = new System.Windows.Forms.RadioButton();
            this.radioButtonMoveTimeSlots = new System.Windows.Forms.RadioButton();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPulseHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel2.Controls.Add(this.buttonOK);
            this.splitContainer1.Panel2.Controls.Add(this.buttonCancel);
            this.splitContainer1.Panel2.Controls.Add(this.numericUpDownPulseHeight);
            this.splitContainer1.Panel2.Controls.Add(this.buttonRightShift);
            this.splitContainer1.Panel2.Controls.Add(this.buttonLeftShift);
            this.splitContainer1.Panel2.Controls.Add(this.radioButtonManuallySet);
            this.splitContainer1.Panel2.Controls.Add(this.radioButtonAdjustMinPulseHeight);
            this.splitContainer1.Panel2.Controls.Add(this.radioButtonMoveTimeSlots);
            this.splitContainer1.Size = new System.Drawing.Size(534, 486);
            this.splitContainer1.SplitterDistance = 277;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxMinN);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBoxQuality);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBoxValue);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBoxRawValue);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxPulseOffsets);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBoxPulseLocations);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(221, 181);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Result";
            // 
            // textBoxMinN
            // 
            this.textBoxMinN.Location = new System.Drawing.Point(101, 147);
            this.textBoxMinN.Name = "textBoxMinN";
            this.textBoxMinN.ReadOnly = true;
            this.textBoxMinN.Size = new System.Drawing.Size(114, 20);
            this.textBoxMinN.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 150);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "M in N";
            // 
            // textBoxQuality
            // 
            this.textBoxQuality.Location = new System.Drawing.Point(101, 121);
            this.textBoxQuality.Name = "textBoxQuality";
            this.textBoxQuality.ReadOnly = true;
            this.textBoxQuality.Size = new System.Drawing.Size(114, 20);
            this.textBoxQuality.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Quality";
            // 
            // textBoxValue
            // 
            this.textBoxValue.Location = new System.Drawing.Point(101, 95);
            this.textBoxValue.Name = "textBoxValue";
            this.textBoxValue.ReadOnly = true;
            this.textBoxValue.Size = new System.Drawing.Size(114, 20);
            this.textBoxValue.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Value";
            // 
            // textBoxRawValue
            // 
            this.textBoxRawValue.Location = new System.Drawing.Point(101, 69);
            this.textBoxRawValue.Name = "textBoxRawValue";
            this.textBoxRawValue.ReadOnly = true;
            this.textBoxRawValue.Size = new System.Drawing.Size(114, 20);
            this.textBoxRawValue.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Raw value";
            // 
            // textBoxPulseOffsets
            // 
            this.textBoxPulseOffsets.Location = new System.Drawing.Point(101, 43);
            this.textBoxPulseOffsets.Name = "textBoxPulseOffsets";
            this.textBoxPulseOffsets.ReadOnly = true;
            this.textBoxPulseOffsets.Size = new System.Drawing.Size(114, 20);
            this.textBoxPulseOffsets.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Pulse offsets";
            // 
            // textBoxPulseLocations
            // 
            this.textBoxPulseLocations.Location = new System.Drawing.Point(101, 17);
            this.textBoxPulseLocations.Name = "textBoxPulseLocations";
            this.textBoxPulseLocations.ReadOnly = true;
            this.textBoxPulseLocations.Size = new System.Drawing.Size(114, 20);
            this.textBoxPulseLocations.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pulse locations";
            // 
            // buttonOK
            // 
            this.buttonOK.Location = new System.Drawing.Point(366, 170);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 7;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(447, 170);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // numericUpDownPulseHeight
            // 
            this.numericUpDownPulseHeight.Location = new System.Drawing.Point(398, 44);
            this.numericUpDownPulseHeight.Name = "numericUpDownPulseHeight";
            this.numericUpDownPulseHeight.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownPulseHeight.TabIndex = 5;
            this.numericUpDownPulseHeight.ValueChanged += new System.EventHandler(this.numericUpDownPulseHeight_ValueChanged);
            // 
            // buttonRightShift
            // 
            this.buttonRightShift.Location = new System.Drawing.Point(464, 12);
            this.buttonRightShift.Name = "buttonRightShift";
            this.buttonRightShift.Size = new System.Drawing.Size(54, 23);
            this.buttonRightShift.TabIndex = 4;
            this.buttonRightShift.Text = ">";
            this.buttonRightShift.UseVisualStyleBackColor = true;
            this.buttonRightShift.Click += new System.EventHandler(this.buttonRightShift_Click);
            // 
            // buttonLeftShift
            // 
            this.buttonLeftShift.Location = new System.Drawing.Point(398, 12);
            this.buttonLeftShift.Name = "buttonLeftShift";
            this.buttonLeftShift.Size = new System.Drawing.Size(57, 23);
            this.buttonLeftShift.TabIndex = 3;
            this.buttonLeftShift.Text = "<";
            this.buttonLeftShift.UseVisualStyleBackColor = true;
            this.buttonLeftShift.Click += new System.EventHandler(this.buttonLeftShift_Click);
            // 
            // radioButtonManuallySet
            // 
            this.radioButtonManuallySet.AutoSize = true;
            this.radioButtonManuallySet.Location = new System.Drawing.Point(256, 74);
            this.radioButtonManuallySet.Name = "radioButtonManuallySet";
            this.radioButtonManuallySet.Size = new System.Drawing.Size(84, 17);
            this.radioButtonManuallySet.TabIndex = 2;
            this.radioButtonManuallySet.Text = "Manually set";
            this.radioButtonManuallySet.UseVisualStyleBackColor = true;
            this.radioButtonManuallySet.CheckedChanged += new System.EventHandler(this.radioButtonManuallySet_CheckedChanged);
            // 
            // radioButtonAdjustMinPulseHeight
            // 
            this.radioButtonAdjustMinPulseHeight.AutoSize = true;
            this.radioButtonAdjustMinPulseHeight.Location = new System.Drawing.Point(256, 44);
            this.radioButtonAdjustMinPulseHeight.Name = "radioButtonAdjustMinPulseHeight";
            this.radioButtonAdjustMinPulseHeight.Size = new System.Drawing.Size(133, 17);
            this.radioButtonAdjustMinPulseHeight.TabIndex = 1;
            this.radioButtonAdjustMinPulseHeight.Text = "Adjust min pulse height";
            this.radioButtonAdjustMinPulseHeight.UseVisualStyleBackColor = true;
            this.radioButtonAdjustMinPulseHeight.CheckedChanged += new System.EventHandler(this.radioButtonAdjustMinPulseHeight_CheckedChanged);
            // 
            // radioButtonMoveTimeSlots
            // 
            this.radioButtonMoveTimeSlots.AutoSize = true;
            this.radioButtonMoveTimeSlots.Checked = true;
            this.radioButtonMoveTimeSlots.Location = new System.Drawing.Point(256, 15);
            this.radioButtonMoveTimeSlots.Name = "radioButtonMoveTimeSlots";
            this.radioButtonMoveTimeSlots.Size = new System.Drawing.Size(98, 17);
            this.radioButtonMoveTimeSlots.TabIndex = 0;
            this.radioButtonMoveTimeSlots.TabStop = true;
            this.radioButtonMoveTimeSlots.Text = "Move time slots";
            this.radioButtonMoveTimeSlots.UseVisualStyleBackColor = true;
            this.radioButtonMoveTimeSlots.CheckedChanged += new System.EventHandler(this.radioButtonMoveTimeSlots_CheckedChanged);
            // 
            // BWMPTManualDecodeDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 486);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "BWMPTManualDecodeDlg";
            this.Text = "Manual Decoding";
            this.Load += new System.EventHandler(this.BWMPTManualDecodeDlg_Load);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPulseHeight)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.NumericUpDown numericUpDownPulseHeight;
        private System.Windows.Forms.Button buttonRightShift;
        private System.Windows.Forms.Button buttonLeftShift;
        private System.Windows.Forms.RadioButton radioButtonManuallySet;
        private System.Windows.Forms.RadioButton radioButtonAdjustMinPulseHeight;
        private System.Windows.Forms.RadioButton radioButtonMoveTimeSlots;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxMinN;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxQuality;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxValue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxRawValue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxPulseOffsets;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxPulseLocations;
        private System.Windows.Forms.Label label1;
    }
}