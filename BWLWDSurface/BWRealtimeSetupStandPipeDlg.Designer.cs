namespace BWNSLWDSurface
{
    partial class BWRealtimeSetupStandPipeDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWRealtimeSetupStandPipeDlg));
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOK = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxCurrentVolts = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonSetHighVolts = new System.Windows.Forms.Button();
            this.buttonSetLowVolts = new System.Windows.Forms.Button();
            this.textBoxThreshold = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxHighValue = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxHighVolts = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxLowValue = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxLowVolts = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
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
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.textBoxCurrentVolts);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.buttonSetHighVolts);
            this.groupBox1.Controls.Add(this.buttonSetLowVolts);
            this.groupBox1.Controls.Add(this.textBoxThreshold);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBoxHighValue);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBoxHighVolts);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxLowValue);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBoxLowVolts);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // textBoxCurrentVolts
            // 
            resources.ApplyResources(this.textBoxCurrentVolts, "textBoxCurrentVolts");
            this.textBoxCurrentVolts.Name = "textBoxCurrentVolts";
            this.textBoxCurrentVolts.ReadOnly = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // buttonSetHighVolts
            // 
            resources.ApplyResources(this.buttonSetHighVolts, "buttonSetHighVolts");
            this.buttonSetHighVolts.Name = "buttonSetHighVolts";
            this.buttonSetHighVolts.UseVisualStyleBackColor = true;
            this.buttonSetHighVolts.Click += new System.EventHandler(this.buttonSetHighVolts_Click);
            // 
            // buttonSetLowVolts
            // 
            resources.ApplyResources(this.buttonSetLowVolts, "buttonSetLowVolts");
            this.buttonSetLowVolts.Name = "buttonSetLowVolts";
            this.buttonSetLowVolts.UseVisualStyleBackColor = true;
            this.buttonSetLowVolts.Click += new System.EventHandler(this.buttonSetLowVolts_Click);
            // 
            // textBoxThreshold
            // 
            resources.ApplyResources(this.textBoxThreshold, "textBoxThreshold");
            this.textBoxThreshold.Name = "textBoxThreshold";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // textBoxHighValue
            // 
            resources.ApplyResources(this.textBoxHighValue, "textBoxHighValue");
            this.textBoxHighValue.Name = "textBoxHighValue";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // textBoxHighVolts
            // 
            resources.ApplyResources(this.textBoxHighVolts, "textBoxHighVolts");
            this.textBoxHighVolts.Name = "textBoxHighVolts";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // textBoxLowValue
            // 
            resources.ApplyResources(this.textBoxLowValue, "textBoxLowValue");
            this.textBoxLowValue.Name = "textBoxLowValue";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // textBoxLowVolts
            // 
            resources.ApplyResources(this.textBoxLowVolts, "textBoxLowVolts");
            this.textBoxLowVolts.Name = "textBoxLowVolts";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // BWRealtimeSetupStandPipeDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.groupBox1);
            this.Name = "BWRealtimeSetupStandPipeDlg";
            this.Load += new System.EventHandler(this.BWRealtimeSetupStandPipeDlg_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxCurrentVolts;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonSetHighVolts;
        private System.Windows.Forms.Button buttonSetLowVolts;
        private System.Windows.Forms.TextBox textBoxThreshold;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxHighValue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxHighVolts;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxLowValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxLowVolts;
        private System.Windows.Forms.Label label1;
    }
}