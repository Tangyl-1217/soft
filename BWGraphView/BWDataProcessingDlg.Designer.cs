namespace BWNSGraphView
{
    partial class BWDataProcessingDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWDataProcessingDlg));
            this.checkedListBoxDatasets = new System.Windows.Forms.CheckedListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.radioButtonMedian = new System.Windows.Forms.RadioButton();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOK = new System.Windows.Forms.Button();
            this.textBoxStartDepth = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxEndDepth = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxStep = new System.Windows.Forms.ComboBox();
            this.comboBoxCutOff = new System.Windows.Forms.ComboBox();
            this.labelCutOff = new System.Windows.Forms.Label();
            this.buttonSaveLAS = new System.Windows.Forms.Button();
            this.buttonUndo = new System.Windows.Forms.Button();
            this.radioButtonMedianFilter = new System.Windows.Forms.RadioButton();
            this.groupBoxDepths = new System.Windows.Forms.GroupBox();
            this.checkBoxInterpolate = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBoxWindowSize = new System.Windows.Forms.ComboBox();
            this.groupBoxWindowSize = new System.Windows.Forms.GroupBox();
            this.groupBoxDepths.SuspendLayout();
            this.groupBoxWindowSize.SuspendLayout();
            this.SuspendLayout();
            // 
            // checkedListBoxDatasets
            // 
            resources.ApplyResources(this.checkedListBoxDatasets, "checkedListBoxDatasets");
            this.checkedListBoxDatasets.CheckOnClick = true;
            this.checkedListBoxDatasets.FormattingEnabled = true;
            this.checkedListBoxDatasets.Name = "checkedListBoxDatasets";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // radioButtonMedian
            // 
            resources.ApplyResources(this.radioButtonMedian, "radioButtonMedian");
            this.radioButtonMedian.Checked = true;
            this.radioButtonMedian.Name = "radioButtonMedian";
            this.radioButtonMedian.TabStop = true;
            this.radioButtonMedian.UseVisualStyleBackColor = true;
            this.radioButtonMedian.CheckedChanged += new System.EventHandler(this.radioButtonMedian_CheckedChanged);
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
            // textBoxStartDepth
            // 
            resources.ApplyResources(this.textBoxStartDepth, "textBoxStartDepth");
            this.textBoxStartDepth.Name = "textBoxStartDepth";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // textBoxEndDepth
            // 
            resources.ApplyResources(this.textBoxEndDepth, "textBoxEndDepth");
            this.textBoxEndDepth.Name = "textBoxEndDepth";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // comboBoxStep
            // 
            resources.ApplyResources(this.comboBoxStep, "comboBoxStep");
            this.comboBoxStep.FormattingEnabled = true;
            this.comboBoxStep.Items.AddRange(new object[] {
            resources.GetString("comboBoxStep.Items"),
            resources.GetString("comboBoxStep.Items1"),
            resources.GetString("comboBoxStep.Items2"),
            resources.GetString("comboBoxStep.Items3"),
            resources.GetString("comboBoxStep.Items4"),
            resources.GetString("comboBoxStep.Items5"),
            resources.GetString("comboBoxStep.Items6")});
            this.comboBoxStep.Name = "comboBoxStep";
            // 
            // comboBoxCutOff
            // 
            resources.ApplyResources(this.comboBoxCutOff, "comboBoxCutOff");
            this.comboBoxCutOff.FormattingEnabled = true;
            this.comboBoxCutOff.Items.AddRange(new object[] {
            resources.GetString("comboBoxCutOff.Items"),
            resources.GetString("comboBoxCutOff.Items1"),
            resources.GetString("comboBoxCutOff.Items2")});
            this.comboBoxCutOff.Name = "comboBoxCutOff";
            // 
            // labelCutOff
            // 
            resources.ApplyResources(this.labelCutOff, "labelCutOff");
            this.labelCutOff.Name = "labelCutOff";
            // 
            // buttonSaveLAS
            // 
            resources.ApplyResources(this.buttonSaveLAS, "buttonSaveLAS");
            this.buttonSaveLAS.Name = "buttonSaveLAS";
            this.buttonSaveLAS.UseVisualStyleBackColor = true;
            this.buttonSaveLAS.Click += new System.EventHandler(this.buttonSaveLAS_Click);
            // 
            // buttonUndo
            // 
            resources.ApplyResources(this.buttonUndo, "buttonUndo");
            this.buttonUndo.Name = "buttonUndo";
            this.buttonUndo.UseVisualStyleBackColor = true;
            this.buttonUndo.Click += new System.EventHandler(this.buttonUndo_Click);
            // 
            // radioButtonMedianFilter
            // 
            resources.ApplyResources(this.radioButtonMedianFilter, "radioButtonMedianFilter");
            this.radioButtonMedianFilter.Name = "radioButtonMedianFilter";
            this.radioButtonMedianFilter.UseVisualStyleBackColor = true;
            // 
            // groupBoxDepths
            // 
            resources.ApplyResources(this.groupBoxDepths, "groupBoxDepths");
            this.groupBoxDepths.Controls.Add(this.checkBoxInterpolate);
            this.groupBoxDepths.Controls.Add(this.label2);
            this.groupBoxDepths.Controls.Add(this.textBoxStartDepth);
            this.groupBoxDepths.Controls.Add(this.label4);
            this.groupBoxDepths.Controls.Add(this.textBoxEndDepth);
            this.groupBoxDepths.Controls.Add(this.label3);
            this.groupBoxDepths.Controls.Add(this.comboBoxStep);
            this.groupBoxDepths.Name = "groupBoxDepths";
            this.groupBoxDepths.TabStop = false;
            // 
            // checkBoxInterpolate
            // 
            resources.ApplyResources(this.checkBoxInterpolate, "checkBoxInterpolate");
            this.checkBoxInterpolate.Name = "checkBoxInterpolate";
            this.checkBoxInterpolate.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // comboBoxWindowSize
            // 
            resources.ApplyResources(this.comboBoxWindowSize, "comboBoxWindowSize");
            this.comboBoxWindowSize.FormattingEnabled = true;
            this.comboBoxWindowSize.Items.AddRange(new object[] {
            resources.GetString("comboBoxWindowSize.Items"),
            resources.GetString("comboBoxWindowSize.Items1"),
            resources.GetString("comboBoxWindowSize.Items2")});
            this.comboBoxWindowSize.Name = "comboBoxWindowSize";
            // 
            // groupBoxWindowSize
            // 
            resources.ApplyResources(this.groupBoxWindowSize, "groupBoxWindowSize");
            this.groupBoxWindowSize.Controls.Add(this.label5);
            this.groupBoxWindowSize.Controls.Add(this.comboBoxWindowSize);
            this.groupBoxWindowSize.Name = "groupBoxWindowSize";
            this.groupBoxWindowSize.TabStop = false;
            // 
            // BWDataProcessingDlg
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxWindowSize);
            this.Controls.Add(this.groupBoxDepths);
            this.Controls.Add(this.radioButtonMedianFilter);
            this.Controls.Add(this.buttonUndo);
            this.Controls.Add(this.buttonSaveLAS);
            this.Controls.Add(this.labelCutOff);
            this.Controls.Add(this.comboBoxCutOff);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.radioButtonMedian);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkedListBoxDatasets);
            this.Name = "BWDataProcessingDlg";
            this.Load += new System.EventHandler(this.BWDataProcessingDlg_Load);
            this.groupBoxDepths.ResumeLayout(false);
            this.groupBoxDepths.PerformLayout();
            this.groupBoxWindowSize.ResumeLayout(false);
            this.groupBoxWindowSize.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckedListBox checkedListBoxDatasets;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton radioButtonMedian;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.TextBox textBoxStartDepth;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxEndDepth;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxStep;
        private System.Windows.Forms.ComboBox comboBoxCutOff;
        private System.Windows.Forms.Label labelCutOff;
        private System.Windows.Forms.Button buttonSaveLAS;
        private System.Windows.Forms.Button buttonUndo;
        private System.Windows.Forms.RadioButton radioButtonMedianFilter;
        private System.Windows.Forms.GroupBox groupBoxDepths;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBoxWindowSize;
        private System.Windows.Forms.GroupBox groupBoxWindowSize;
        private System.Windows.Forms.CheckBox checkBoxInterpolate;
    }
}