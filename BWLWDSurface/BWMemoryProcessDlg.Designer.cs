namespace BWNSLWDSurface
{
    partial class BWMemoryProcessDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWMemoryProcessDlg));
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxMemoryFile = new System.Windows.Forms.TextBox();
            this.buttonMemoryFile = new System.Windows.Forms.Button();
            this.listViewRun = new System.Windows.Forms.ListView();
            this.colRun = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStart = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEnd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDuration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listViewCurves = new System.Windows.Forms.ListView();
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRecords = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStart2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEnd2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMin = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMax = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonProcess = new System.Windows.Forms.Button();
            this.buttonTimeDepthFile = new System.Windows.Forms.Button();
            this.textBoxTimeDepthFile = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelDurationUnit = new System.Windows.Forms.Label();
            this.labelToleranceUnit = new System.Windows.Forms.Label();
            this.numericUpDownDuration = new System.Windows.Forms.NumericUpDown();
            this.labelTimeShiftUnit = new System.Windows.Forms.Label();
            this.labelDuration = new System.Windows.Forms.Label();
            this.numericUpDownTolerance = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownTimeShift = new System.Windows.Forms.NumericUpDown();
            this.labelTolerance = new System.Windows.Forms.Label();
            this.labelTimeShift = new System.Windows.Forms.Label();
            this.radioButtonByTimeDepthFile = new System.Windows.Forms.RadioButton();
            this.radioButtonByDuration = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimeShift)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // textBoxMemoryFile
            // 
            resources.ApplyResources(this.textBoxMemoryFile, "textBoxMemoryFile");
            this.textBoxMemoryFile.Name = "textBoxMemoryFile";
            // 
            // buttonMemoryFile
            // 
            resources.ApplyResources(this.buttonMemoryFile, "buttonMemoryFile");
            this.buttonMemoryFile.Name = "buttonMemoryFile";
            this.buttonMemoryFile.UseVisualStyleBackColor = true;
            this.buttonMemoryFile.Click += new System.EventHandler(this.buttonMemoryFile_Click);
            // 
            // listViewRun
            // 
            resources.ApplyResources(this.listViewRun, "listViewRun");
            this.listViewRun.CheckBoxes = true;
            this.listViewRun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRun,
            this.colStart,
            this.colEnd,
            this.colDuration});
            this.listViewRun.FullRowSelect = true;
            this.listViewRun.Name = "listViewRun";
            this.listViewRun.UseCompatibleStateImageBehavior = false;
            this.listViewRun.View = System.Windows.Forms.View.Details;
            this.listViewRun.SelectedIndexChanged += new System.EventHandler(this.listViewRun_SelectedIndexChanged);
            // 
            // colRun
            // 
            resources.ApplyResources(this.colRun, "colRun");
            // 
            // colStart
            // 
            resources.ApplyResources(this.colStart, "colStart");
            // 
            // colEnd
            // 
            resources.ApplyResources(this.colEnd, "colEnd");
            // 
            // colDuration
            // 
            resources.ApplyResources(this.colDuration, "colDuration");
            // 
            // listViewCurves
            // 
            resources.ApplyResources(this.listViewCurves, "listViewCurves");
            this.listViewCurves.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colRecords,
            this.colStart2,
            this.colEnd2,
            this.colMin,
            this.colMax});
            this.listViewCurves.FullRowSelect = true;
            this.listViewCurves.Name = "listViewCurves";
            this.listViewCurves.UseCompatibleStateImageBehavior = false;
            this.listViewCurves.View = System.Windows.Forms.View.Details;
            // 
            // colName
            // 
            resources.ApplyResources(this.colName, "colName");
            // 
            // colRecords
            // 
            resources.ApplyResources(this.colRecords, "colRecords");
            // 
            // colStart2
            // 
            resources.ApplyResources(this.colStart2, "colStart2");
            // 
            // colEnd2
            // 
            resources.ApplyResources(this.colEnd2, "colEnd2");
            // 
            // colMin
            // 
            resources.ApplyResources(this.colMin, "colMin");
            // 
            // colMax
            // 
            resources.ApplyResources(this.colMax, "colMax");
            // 
            // buttonCancel
            // 
            resources.ApplyResources(this.buttonCancel, "buttonCancel");
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonProcess
            // 
            resources.ApplyResources(this.buttonProcess, "buttonProcess");
            this.buttonProcess.Name = "buttonProcess";
            this.buttonProcess.UseVisualStyleBackColor = true;
            this.buttonProcess.Click += new System.EventHandler(this.buttonProcess_Click);
            // 
            // buttonTimeDepthFile
            // 
            resources.ApplyResources(this.buttonTimeDepthFile, "buttonTimeDepthFile");
            this.buttonTimeDepthFile.Name = "buttonTimeDepthFile";
            this.buttonTimeDepthFile.UseVisualStyleBackColor = true;
            this.buttonTimeDepthFile.Click += new System.EventHandler(this.buttonTimeDepthFile_Click);
            // 
            // textBoxTimeDepthFile
            // 
            resources.ApplyResources(this.textBoxTimeDepthFile, "textBoxTimeDepthFile");
            this.textBoxTimeDepthFile.Name = "textBoxTimeDepthFile";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.labelDurationUnit);
            this.groupBox1.Controls.Add(this.labelToleranceUnit);
            this.groupBox1.Controls.Add(this.numericUpDownDuration);
            this.groupBox1.Controls.Add(this.labelTimeShiftUnit);
            this.groupBox1.Controls.Add(this.labelDuration);
            this.groupBox1.Controls.Add(this.numericUpDownTolerance);
            this.groupBox1.Controls.Add(this.numericUpDownTimeShift);
            this.groupBox1.Controls.Add(this.labelTolerance);
            this.groupBox1.Controls.Add(this.labelTimeShift);
            this.groupBox1.Controls.Add(this.radioButtonByTimeDepthFile);
            this.groupBox1.Controls.Add(this.radioButtonByDuration);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // labelDurationUnit
            // 
            resources.ApplyResources(this.labelDurationUnit, "labelDurationUnit");
            this.labelDurationUnit.Name = "labelDurationUnit";
            // 
            // labelToleranceUnit
            // 
            resources.ApplyResources(this.labelToleranceUnit, "labelToleranceUnit");
            this.labelToleranceUnit.Name = "labelToleranceUnit";
            // 
            // numericUpDownDuration
            // 
            resources.ApplyResources(this.numericUpDownDuration, "numericUpDownDuration");
            this.numericUpDownDuration.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numericUpDownDuration.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            -2147483648});
            this.numericUpDownDuration.Name = "numericUpDownDuration";
            this.numericUpDownDuration.ValueChanged += new System.EventHandler(this.numericUpDownDuration_ValueChanged);
            // 
            // labelTimeShiftUnit
            // 
            resources.ApplyResources(this.labelTimeShiftUnit, "labelTimeShiftUnit");
            this.labelTimeShiftUnit.Name = "labelTimeShiftUnit";
            // 
            // labelDuration
            // 
            resources.ApplyResources(this.labelDuration, "labelDuration");
            this.labelDuration.Name = "labelDuration";
            // 
            // numericUpDownTolerance
            // 
            resources.ApplyResources(this.numericUpDownTolerance, "numericUpDownTolerance");
            this.numericUpDownTolerance.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownTolerance.Name = "numericUpDownTolerance";
            this.numericUpDownTolerance.ValueChanged += new System.EventHandler(this.numericUpDownTolerance_ValueChanged);
            // 
            // numericUpDownTimeShift
            // 
            resources.ApplyResources(this.numericUpDownTimeShift, "numericUpDownTimeShift");
            this.numericUpDownTimeShift.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numericUpDownTimeShift.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            -2147483648});
            this.numericUpDownTimeShift.Name = "numericUpDownTimeShift";
            this.numericUpDownTimeShift.ValueChanged += new System.EventHandler(this.numericUpDownTimeShift_ValueChanged);
            // 
            // labelTolerance
            // 
            resources.ApplyResources(this.labelTolerance, "labelTolerance");
            this.labelTolerance.Name = "labelTolerance";
            // 
            // labelTimeShift
            // 
            resources.ApplyResources(this.labelTimeShift, "labelTimeShift");
            this.labelTimeShift.Name = "labelTimeShift";
            // 
            // radioButtonByTimeDepthFile
            // 
            resources.ApplyResources(this.radioButtonByTimeDepthFile, "radioButtonByTimeDepthFile");
            this.radioButtonByTimeDepthFile.Name = "radioButtonByTimeDepthFile";
            this.radioButtonByTimeDepthFile.UseVisualStyleBackColor = true;
            this.radioButtonByTimeDepthFile.CheckedChanged += new System.EventHandler(this.radioButtonByTimeDepthFile_CheckedChanged);
            // 
            // radioButtonByDuration
            // 
            resources.ApplyResources(this.radioButtonByDuration, "radioButtonByDuration");
            this.radioButtonByDuration.Checked = true;
            this.radioButtonByDuration.Name = "radioButtonByDuration";
            this.radioButtonByDuration.TabStop = true;
            this.radioButtonByDuration.UseVisualStyleBackColor = true;
            // 
            // BWMemoryProcessDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonTimeDepthFile);
            this.Controls.Add(this.textBoxTimeDepthFile);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonProcess);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.listViewCurves);
            this.Controls.Add(this.listViewRun);
            this.Controls.Add(this.buttonMemoryFile);
            this.Controls.Add(this.textBoxMemoryFile);
            this.Controls.Add(this.label1);
            this.Name = "BWMemoryProcessDlg";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimeShift)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxMemoryFile;
        private System.Windows.Forms.Button buttonMemoryFile;
        private System.Windows.Forms.ListView listViewRun;
        private System.Windows.Forms.ColumnHeader colRun;
        private System.Windows.Forms.ColumnHeader colStart;
        private System.Windows.Forms.ColumnHeader colEnd;
        private System.Windows.Forms.ListView listViewCurves;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colRecords;
        private System.Windows.Forms.ColumnHeader colStart2;
        private System.Windows.Forms.ColumnHeader colEnd2;
        private System.Windows.Forms.ColumnHeader colMin;
        private System.Windows.Forms.ColumnHeader colMax;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonProcess;
        private System.Windows.Forms.Button buttonTimeDepthFile;
        private System.Windows.Forms.TextBox textBoxTimeDepthFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ColumnHeader colDuration;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelTolerance;
        private System.Windows.Forms.Label labelTimeShift;
        private System.Windows.Forms.RadioButton radioButtonByTimeDepthFile;
        private System.Windows.Forms.RadioButton radioButtonByDuration;
        private System.Windows.Forms.NumericUpDown numericUpDownTolerance;
        private System.Windows.Forms.NumericUpDown numericUpDownTimeShift;
        private System.Windows.Forms.NumericUpDown numericUpDownDuration;
        private System.Windows.Forms.Label labelDuration;
        private System.Windows.Forms.Label labelDurationUnit;
        private System.Windows.Forms.Label labelToleranceUnit;
        private System.Windows.Forms.Label labelTimeShiftUnit;
    }
}