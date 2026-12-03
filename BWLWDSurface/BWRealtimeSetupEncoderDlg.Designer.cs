namespace BWNSLWDSurface
{
    partial class BWRealtimeSetupEncoderDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWRealtimeSetupEncoderDlg));
            this.groupBoxEncoder = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ColHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCounts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSetCounts = new System.Windows.Forms.Button();
            this.textBoxCurrentCounts = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBoxEncoder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxEncoder
            // 
            this.groupBoxEncoder.Controls.Add(this.dataGridView1);
            resources.ApplyResources(this.groupBoxEncoder, "groupBoxEncoder");
            this.groupBoxEncoder.Name = "groupBoxEncoder";
            this.groupBoxEncoder.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColHeight,
            this.ColCounts});
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.Name = "dataGridView1";
            // 
            // ColHeight
            // 
            resources.ApplyResources(this.ColHeight, "ColHeight");
            this.ColHeight.Name = "ColHeight";
            // 
            // ColCounts
            // 
            resources.ApplyResources(this.ColCounts, "ColCounts");
            this.ColCounts.Name = "ColCounts";
            // 
            // buttonOK
            // 
            resources.ApplyResources(this.buttonOK, "buttonOK");
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            resources.ApplyResources(this.buttonCancel, "buttonCancel");
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonSetCounts
            // 
            resources.ApplyResources(this.buttonSetCounts, "buttonSetCounts");
            this.buttonSetCounts.Name = "buttonSetCounts";
            this.buttonSetCounts.UseVisualStyleBackColor = true;
            this.buttonSetCounts.Click += new System.EventHandler(this.buttonSetCounts_Click);
            // 
            // textBoxCurrentCounts
            // 
            resources.ApplyResources(this.textBoxCurrentCounts, "textBoxCurrentCounts");
            this.textBoxCurrentCounts.Name = "textBoxCurrentCounts";
            this.textBoxCurrentCounts.ReadOnly = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // BWRealtimeSetupEncoderDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonSetCounts);
            this.Controls.Add(this.textBoxCurrentCounts);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.groupBoxEncoder);
            this.Name = "BWRealtimeSetupEncoderDlg";
            this.Load += new System.EventHandler(this.BWRealtimeSetupEncoderDlg_Load);
            this.groupBoxEncoder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxEncoder;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSetCounts;
        private System.Windows.Forms.TextBox textBoxCurrentCounts;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCounts;
    }
}