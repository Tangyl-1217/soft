namespace BWNSLWDSurface
{
    partial class BWRealtimeSetupDepthDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWRealtimeSetupDepthDlg));
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOK = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxBlockHeight = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxCounts = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxBitMD = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxMD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonOnBottom = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonCancel
            // 
            resources.ApplyResources(this.buttonCancel, "buttonCancel");
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonOK
            // 
            resources.ApplyResources(this.buttonOK, "buttonOK");
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxBlockHeight);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxCounts);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBoxBitMD);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBoxMD);
            this.groupBox1.Controls.Add(this.label1);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // textBoxBlockHeight
            // 
            resources.ApplyResources(this.textBoxBlockHeight, "textBoxBlockHeight");
            this.textBoxBlockHeight.Name = "textBoxBlockHeight";
            this.textBoxBlockHeight.TextChanged += new System.EventHandler(this.textBoxBlockHeight_TextChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // textBoxCounts
            // 
            resources.ApplyResources(this.textBoxCounts, "textBoxCounts");
            this.textBoxCounts.Name = "textBoxCounts";
            this.textBoxCounts.ReadOnly = true;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // textBoxBitMD
            // 
            resources.ApplyResources(this.textBoxBitMD, "textBoxBitMD");
            this.textBoxBitMD.Name = "textBoxBitMD";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // textBoxMD
            // 
            resources.ApplyResources(this.textBoxMD, "textBoxMD");
            this.textBoxMD.Name = "textBoxMD";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // buttonOnBottom
            // 
            resources.ApplyResources(this.buttonOnBottom, "buttonOnBottom");
            this.buttonOnBottom.Name = "buttonOnBottom";
            this.buttonOnBottom.UseVisualStyleBackColor = true;
            this.buttonOnBottom.Click += new System.EventHandler(this.buttonOnBottom_Click);
            // 
            // BWRealtimeSetupDepthDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonOnBottom);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.groupBox1);
            this.Name = "BWRealtimeSetupDepthDlg";
            this.Load += new System.EventHandler(this.BWRealtimeSetupDepthDlg_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxBlockHeight;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxCounts;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxBitMD;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxMD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonOnBottom;
    }
}