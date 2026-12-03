namespace BWNSLWDSurface
{
    partial class BWNewProjectDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWNewProjectDlg));
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxProjectName = new System.Windows.Forms.TextBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxProjectLocation = new System.Windows.Forms.TextBox();
            this.buttonProjectLocation = new System.Windows.Forms.Button();
            this.groupBoxUnit = new System.Windows.Forms.GroupBox();
            this.comboBoxSonicUnit = new System.Windows.Forms.ComboBox();
            this.comboBoxDistanceUnit = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBoxUnit.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // textBoxProjectName
            // 
            resources.ApplyResources(this.textBoxProjectName, "textBoxProjectName");
            this.textBoxProjectName.Name = "textBoxProjectName";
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // textBoxProjectLocation
            // 
            resources.ApplyResources(this.textBoxProjectLocation, "textBoxProjectLocation");
            this.textBoxProjectLocation.Name = "textBoxProjectLocation";
            // 
            // buttonProjectLocation
            // 
            resources.ApplyResources(this.buttonProjectLocation, "buttonProjectLocation");
            this.buttonProjectLocation.Name = "buttonProjectLocation";
            this.buttonProjectLocation.UseVisualStyleBackColor = true;
            this.buttonProjectLocation.Click += new System.EventHandler(this.buttonProjectLocation_Click);
            // 
            // groupBoxUnit
            // 
            this.groupBoxUnit.Controls.Add(this.comboBoxSonicUnit);
            this.groupBoxUnit.Controls.Add(this.comboBoxDistanceUnit);
            this.groupBoxUnit.Controls.Add(this.label3);
            this.groupBoxUnit.Controls.Add(this.label4);
            resources.ApplyResources(this.groupBoxUnit, "groupBoxUnit");
            this.groupBoxUnit.Name = "groupBoxUnit";
            this.groupBoxUnit.TabStop = false;
            // 
            // comboBoxSonicUnit
            // 
            this.comboBoxSonicUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSonicUnit.FormattingEnabled = true;
            this.comboBoxSonicUnit.Items.AddRange(new object[] {
            resources.GetString("comboBoxSonicUnit.Items"),
            resources.GetString("comboBoxSonicUnit.Items1")});
            resources.ApplyResources(this.comboBoxSonicUnit, "comboBoxSonicUnit");
            this.comboBoxSonicUnit.Name = "comboBoxSonicUnit";
            // 
            // comboBoxDistanceUnit
            // 
            this.comboBoxDistanceUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDistanceUnit.FormattingEnabled = true;
            this.comboBoxDistanceUnit.Items.AddRange(new object[] {
            resources.GetString("comboBoxDistanceUnit.Items"),
            resources.GetString("comboBoxDistanceUnit.Items1")});
            resources.ApplyResources(this.comboBoxDistanceUnit, "comboBoxDistanceUnit");
            this.comboBoxDistanceUnit.Name = "comboBoxDistanceUnit";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // BWNewProjectDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBoxUnit);
            this.Controls.Add(this.buttonProjectLocation);
            this.Controls.Add(this.textBoxProjectLocation);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.textBoxProjectName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BWNewProjectDlg";
            this.groupBoxUnit.ResumeLayout(false);
            this.groupBoxUnit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxProjectName;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxProjectLocation;
        private System.Windows.Forms.Button buttonProjectLocation;
        private System.Windows.Forms.GroupBox groupBoxUnit;
        private System.Windows.Forms.ComboBox comboBoxSonicUnit;
        private System.Windows.Forms.ComboBox comboBoxDistanceUnit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}