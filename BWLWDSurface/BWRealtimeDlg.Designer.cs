namespace BWNSLWDSurface
{
    //partial class BWRealtimeDlg_NotUsed
    //{
    //    /// <summary>
    //    /// Required designer variable.
    //    /// </summary>
    //    private System.ComponentModel.IContainer components = null;

    //    /// <summary>
    //    /// Clean up any resources being used.
    //    /// </summary>
    //    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    //    protected override void Dispose(bool disposing)
    //    {
    //        if (disposing && (components != null))
    //        {
    //            components.Dispose();
    //        }
    //        base.Dispose(disposing);
    //    }

    //    #region Windows Form Designer generated code

    //    /// <summary>
    //    /// Required method for Designer support - do not modify
    //    /// the contents of this method with the code editor.
    //    /// </summary>
    //    private void InitializeComponent()
    //    {
    //        this.components = new System.ComponentModel.Container();
    //        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWRealtimeDlg_NotUsed));
    //        this.buttonCommunication = new System.Windows.Forms.Button();
    //        this.buttonStart = new System.Windows.Forms.Button();
    //        this.buttonStop = new System.Windows.Forms.Button();
    //        this.listViewTimeDepth = new System.Windows.Forms.ListView();
    //        this.colTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colMD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colBitMD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colInc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colAzi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colHTF = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colMTF = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colDIP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colRes1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colRes2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.colGA = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
    //        this.timer1 = new System.Windows.Forms.Timer(this.components);
    //        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
    //        this.toolStripStatus = new System.Windows.Forms.ToolStripStatusLabel();
    //        this.toolStripStatusSend = new System.Windows.Forms.ToolStripStatusLabel();
    //        this.toolStripStatusReceive = new System.Windows.Forms.ToolStripStatusLabel();
    //        this.toolStripStatusLabelInSlip = new System.Windows.Forms.ToolStripStatusLabel();
    //        this.toolStripStatusLabelDrilling = new System.Windows.Forms.ToolStripStatusLabel();
    //        this.label1 = new System.Windows.Forms.Label();
    //        this.labelHookloadValue = new System.Windows.Forms.Label();
    //        this.labelHookloadVolts = new System.Windows.Forms.Label();
    //        this.labelEncoderCounts = new System.Windows.Forms.Label();
    //        this.labelBlockHeightValue = new System.Windows.Forms.Label();
    //        this.label6 = new System.Windows.Forms.Label();
    //        this.buttonSetupBlockHeight = new System.Windows.Forms.Button();
    //        this.buttonSetupInitialDepths = new System.Windows.Forms.Button();
    //        this.buttonSetupHookload = new System.Windows.Forms.Button();
    //        this.buttonCancel = new System.Windows.Forms.Button();
    //        this.buttonPause = new System.Windows.Forms.Button();
    //        this.checkBoxEnableSimulation = new System.Windows.Forms.CheckBox();
    //        this.buttonSetupStandPipe = new System.Windows.Forms.Button();
    //        this.labelStandPipeVolts = new System.Windows.Forms.Label();
    //        this.labelStandPipeValue = new System.Windows.Forms.Label();
    //        this.label5 = new System.Windows.Forms.Label();
    //        this.groupBoxCurrentData = new System.Windows.Forms.GroupBox();
    //        this.label41 = new System.Windows.Forms.Label();
    //        this.textBoxROP = new System.Windows.Forms.TextBox();
    //        this.label42 = new System.Windows.Forms.Label();
    //        this.textBoxRTResCurve2_BC = new System.Windows.Forms.TextBox();
    //        this.labelRTResCurve2_BC = new System.Windows.Forms.Label();
    //        this.textBoxRTResCurve1_BC = new System.Windows.Forms.TextBox();
    //        this.labelRTResCurve1_BC = new System.Windows.Forms.Label();
    //        this.textBoxRTResCurve2_CT = new System.Windows.Forms.TextBox();
    //        this.labelRTResCurve2_CT = new System.Windows.Forms.Label();
    //        this.textBoxRTResCurve1_CT = new System.Windows.Forms.TextBox();
    //        this.labelRTResCurve1_CT = new System.Windows.Forms.Label();
    //        this.textBoxGA = new System.Windows.Forms.TextBox();
    //        this.label30 = new System.Windows.Forms.Label();
    //        this.textBoxRTResCurve2 = new System.Windows.Forms.TextBox();
    //        this.labelRTResCurve2 = new System.Windows.Forms.Label();
    //        this.textBoxRTResCurve1 = new System.Windows.Forms.TextBox();
    //        this.labelRTResCurve1 = new System.Windows.Forms.Label();
    //        this.textBoxDIP = new System.Windows.Forms.TextBox();
    //        this.label24 = new System.Windows.Forms.Label();
    //        this.textBoxMTF = new System.Windows.Forms.TextBox();
    //        this.label22 = new System.Windows.Forms.Label();
    //        this.textBoxHTF = new System.Windows.Forms.TextBox();
    //        this.label20 = new System.Windows.Forms.Label();
    //        this.textBoxAzi = new System.Windows.Forms.TextBox();
    //        this.label18 = new System.Windows.Forms.Label();
    //        this.textBoxInc = new System.Windows.Forms.TextBox();
    //        this.label16 = new System.Windows.Forms.Label();
    //        this.label13 = new System.Windows.Forms.Label();
    //        this.textBoxTemp = new System.Windows.Forms.TextBox();
    //        this.label14 = new System.Windows.Forms.Label();
    //        this.textBoxRPM = new System.Windows.Forms.TextBox();
    //        this.label12 = new System.Windows.Forms.Label();
    //        this.label9 = new System.Windows.Forms.Label();
    //        this.textBoxBlockPos = new System.Windows.Forms.TextBox();
    //        this.label10 = new System.Windows.Forms.Label();
    //        this.label7 = new System.Windows.Forms.Label();
    //        this.textBoxBitMD = new System.Windows.Forms.TextBox();
    //        this.label8 = new System.Windows.Forms.Label();
    //        this.label4 = new System.Windows.Forms.Label();
    //        this.textBoxMD = new System.Windows.Forms.TextBox();
    //        this.label3 = new System.Windows.Forms.Label();
    //        this.label2 = new System.Windows.Forms.Label();
    //        this.textBoxGX = new System.Windows.Forms.TextBox();
    //        this.textBoxGY = new System.Windows.Forms.TextBox();
    //        this.label23 = new System.Windows.Forms.Label();
    //        this.textBoxGZ = new System.Windows.Forms.TextBox();
    //        this.label25 = new System.Windows.Forms.Label();
    //        this.textBoxHX = new System.Windows.Forms.TextBox();
    //        this.label27 = new System.Windows.Forms.Label();
    //        this.textBoxHY = new System.Windows.Forms.TextBox();
    //        this.label29 = new System.Windows.Forms.Label();
    //        this.textBoxHZ = new System.Windows.Forms.TextBox();
    //        this.label31 = new System.Windows.Forms.Label();
    //        this.textBoxDIP_Calc = new System.Windows.Forms.TextBox();
    //        this.label32 = new System.Windows.Forms.Label();
    //        this.textBoxMTF_Calc = new System.Windows.Forms.TextBox();
    //        this.label33 = new System.Windows.Forms.Label();
    //        this.textBoxHTF_Calc = new System.Windows.Forms.TextBox();
    //        this.label34 = new System.Windows.Forms.Label();
    //        this.textBoxAzi_Calc = new System.Windows.Forms.TextBox();
    //        this.label35 = new System.Windows.Forms.Label();
    //        this.textBoxInc_Calc = new System.Windows.Forms.TextBox();
    //        this.label36 = new System.Windows.Forms.Label();
    //        this.buttonSetupCurrentDepth = new System.Windows.Forms.Button();
    //        this.textBoxTMF_Calc = new System.Windows.Forms.TextBox();
    //        this.label43 = new System.Windows.Forms.Label();
    //        this.textBoxTGF_Calc = new System.Windows.Forms.TextBox();
    //        this.label44 = new System.Windows.Forms.Label();
    //        this.buttonDrillingMonitor = new System.Windows.Forms.Button();
    //        this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
    //        this.textBoxHookloadValue = new System.Windows.Forms.TextBox();
    //        this.textBoxStandPipeValue = new System.Windows.Forms.TextBox();
    //        this.textBoxBlockHeightValue = new System.Windows.Forms.TextBox();
    //        this.textBoxEncoderCounts = new System.Windows.Forms.TextBox();
    //        this.textBoxStandPipeVolts = new System.Windows.Forms.TextBox();
    //        this.textBoxHookloadVolts = new System.Windows.Forms.TextBox();
    //        this.checkBoxEnforceDrilling = new System.Windows.Forms.CheckBox();
    //        this.statusStrip1.SuspendLayout();
    //        this.groupBoxCurrentData.SuspendLayout();
    //        this.SuspendLayout();
    //        // 
    //        // buttonCommunication
    //        // 
    //        resources.ApplyResources(this.buttonCommunication, "buttonCommunication");
    //        this.buttonCommunication.Name = "buttonCommunication";
    //        this.buttonCommunication.UseVisualStyleBackColor = true;
    //        this.buttonCommunication.Click += new System.EventHandler(this.buttonCommunication_Click);
    //        // 
    //        // buttonStart
    //        // 
    //        resources.ApplyResources(this.buttonStart, "buttonStart");
    //        this.buttonStart.Name = "buttonStart";
    //        this.buttonStart.UseVisualStyleBackColor = true;
    //        this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
    //        // 
    //        // buttonStop
    //        // 
    //        resources.ApplyResources(this.buttonStop, "buttonStop");
    //        this.buttonStop.Name = "buttonStop";
    //        this.buttonStop.UseVisualStyleBackColor = true;
    //        this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
    //        // 
    //        // listViewTimeDepth
    //        // 
    //        this.listViewTimeDepth.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
    //        this.colTime,
    //        this.colMD,
    //        this.colBitMD,
    //        this.colInc,
    //        this.colAzi,
    //        this.colHTF,
    //        this.colMTF,
    //        this.colDIP,
    //        this.colRes1,
    //        this.colRes2,
    //        this.colGA});
    //        resources.ApplyResources(this.listViewTimeDepth, "listViewTimeDepth");
    //        this.listViewTimeDepth.Name = "listViewTimeDepth";
    //        this.listViewTimeDepth.UseCompatibleStateImageBehavior = false;
    //        this.listViewTimeDepth.View = System.Windows.Forms.View.Details;
    //        // 
    //        // colTime
    //        // 
    //        resources.ApplyResources(this.colTime, "colTime");
    //        // 
    //        // colMD
    //        // 
    //        resources.ApplyResources(this.colMD, "colMD");
    //        // 
    //        // colBitMD
    //        // 
    //        resources.ApplyResources(this.colBitMD, "colBitMD");
    //        // 
    //        // colInc
    //        // 
    //        resources.ApplyResources(this.colInc, "colInc");
    //        // 
    //        // colAzi
    //        // 
    //        resources.ApplyResources(this.colAzi, "colAzi");
    //        // 
    //        // colHTF
    //        // 
    //        resources.ApplyResources(this.colHTF, "colHTF");
    //        // 
    //        // colMTF
    //        // 
    //        resources.ApplyResources(this.colMTF, "colMTF");
    //        // 
    //        // colDIP
    //        // 
    //        resources.ApplyResources(this.colDIP, "colDIP");
    //        // 
    //        // colRes1
    //        // 
    //        resources.ApplyResources(this.colRes1, "colRes1");
    //        // 
    //        // colRes2
    //        // 
    //        resources.ApplyResources(this.colRes2, "colRes2");
    //        // 
    //        // colGA
    //        // 
    //        resources.ApplyResources(this.colGA, "colGA");
    //        // 
    //        // timer1
    //        // 
    //        this.timer1.Interval = 5000;
    //        this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
    //        // 
    //        // statusStrip1
    //        // 
    //        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
    //        this.toolStripStatus,
    //        this.toolStripStatusSend,
    //        this.toolStripStatusReceive,
    //        this.toolStripStatusLabelInSlip,
    //        this.toolStripStatusLabelDrilling});
    //        resources.ApplyResources(this.statusStrip1, "statusStrip1");
    //        this.statusStrip1.Name = "statusStrip1";
    //        // 
    //        // toolStripStatus
    //        // 
    //        this.toolStripStatus.BackColor = System.Drawing.SystemColors.Control;
    //        this.toolStripStatus.Name = "toolStripStatus";
    //        resources.ApplyResources(this.toolStripStatus, "toolStripStatus");
    //        // 
    //        // toolStripStatusSend
    //        // 
    //        this.toolStripStatusSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
    //        this.toolStripStatusSend.Name = "toolStripStatusSend";
    //        resources.ApplyResources(this.toolStripStatusSend, "toolStripStatusSend");
    //        // 
    //        // toolStripStatusReceive
    //        // 
    //        this.toolStripStatusReceive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
    //        this.toolStripStatusReceive.Name = "toolStripStatusReceive";
    //        resources.ApplyResources(this.toolStripStatusReceive, "toolStripStatusReceive");
    //        // 
    //        // toolStripStatusLabelInSlip
    //        // 
    //        this.toolStripStatusLabelInSlip.Name = "toolStripStatusLabelInSlip";
    //        resources.ApplyResources(this.toolStripStatusLabelInSlip, "toolStripStatusLabelInSlip");
    //        // 
    //        // toolStripStatusLabelDrilling
    //        // 
    //        this.toolStripStatusLabelDrilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
    //        this.toolStripStatusLabelDrilling.Name = "toolStripStatusLabelDrilling";
    //        resources.ApplyResources(this.toolStripStatusLabelDrilling, "toolStripStatusLabelDrilling");
    //        // 
    //        // label1
    //        // 
    //        resources.ApplyResources(this.label1, "label1");
    //        this.label1.Name = "label1";
    //        // 
    //        // labelHookloadValue
    //        // 
    //        resources.ApplyResources(this.labelHookloadValue, "labelHookloadValue");
    //        this.labelHookloadValue.Name = "labelHookloadValue";
    //        // 
    //        // labelHookloadVolts
    //        // 
    //        resources.ApplyResources(this.labelHookloadVolts, "labelHookloadVolts");
    //        this.labelHookloadVolts.Name = "labelHookloadVolts";
    //        // 
    //        // labelEncoderCounts
    //        // 
    //        resources.ApplyResources(this.labelEncoderCounts, "labelEncoderCounts");
    //        this.labelEncoderCounts.Name = "labelEncoderCounts";
    //        // 
    //        // labelBlockHeightValue
    //        // 
    //        resources.ApplyResources(this.labelBlockHeightValue, "labelBlockHeightValue");
    //        this.labelBlockHeightValue.Name = "labelBlockHeightValue";
    //        // 
    //        // label6
    //        // 
    //        resources.ApplyResources(this.label6, "label6");
    //        this.label6.Name = "label6";
    //        // 
    //        // buttonSetupBlockHeight
    //        // 
    //        resources.ApplyResources(this.buttonSetupBlockHeight, "buttonSetupBlockHeight");
    //        this.buttonSetupBlockHeight.Name = "buttonSetupBlockHeight";
    //        this.buttonSetupBlockHeight.UseVisualStyleBackColor = true;
    //        this.buttonSetupBlockHeight.Click += new System.EventHandler(this.buttonSetupBlockHeight_Click);
    //        // 
    //        // buttonSetupInitialDepths
    //        // 
    //        resources.ApplyResources(this.buttonSetupInitialDepths, "buttonSetupInitialDepths");
    //        this.buttonSetupInitialDepths.Name = "buttonSetupInitialDepths";
    //        this.buttonSetupInitialDepths.UseVisualStyleBackColor = true;
    //        this.buttonSetupInitialDepths.Click += new System.EventHandler(this.buttonSetupInitialDepths_Click);
    //        // 
    //        // buttonSetupHookload
    //        // 
    //        resources.ApplyResources(this.buttonSetupHookload, "buttonSetupHookload");
    //        this.buttonSetupHookload.Name = "buttonSetupHookload";
    //        this.buttonSetupHookload.UseVisualStyleBackColor = true;
    //        this.buttonSetupHookload.Click += new System.EventHandler(this.buttonSetupHookload_Click);
    //        // 
    //        // buttonCancel
    //        // 
    //        resources.ApplyResources(this.buttonCancel, "buttonCancel");
    //        this.buttonCancel.Name = "buttonCancel";
    //        this.buttonCancel.UseVisualStyleBackColor = true;
    //        this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
    //        // 
    //        // buttonPause
    //        // 
    //        resources.ApplyResources(this.buttonPause, "buttonPause");
    //        this.buttonPause.Name = "buttonPause";
    //        this.buttonPause.UseVisualStyleBackColor = true;
    //        this.buttonPause.Click += new System.EventHandler(this.buttonPause_Click);
    //        // 
    //        // checkBoxEnableSimulation
    //        // 
    //        resources.ApplyResources(this.checkBoxEnableSimulation, "checkBoxEnableSimulation");
    //        this.checkBoxEnableSimulation.Name = "checkBoxEnableSimulation";
    //        this.checkBoxEnableSimulation.UseVisualStyleBackColor = true;
    //        this.checkBoxEnableSimulation.CheckedChanged += new System.EventHandler(this.checkBoxEnableSimulation_CheckedChanged);
    //        // 
    //        // buttonSetupStandPipe
    //        // 
    //        resources.ApplyResources(this.buttonSetupStandPipe, "buttonSetupStandPipe");
    //        this.buttonSetupStandPipe.Name = "buttonSetupStandPipe";
    //        this.buttonSetupStandPipe.UseVisualStyleBackColor = true;
    //        this.buttonSetupStandPipe.Click += new System.EventHandler(this.buttonSetupStandPipe_Click);
    //        // 
    //        // labelStandPipeVolts
    //        // 
    //        resources.ApplyResources(this.labelStandPipeVolts, "labelStandPipeVolts");
    //        this.labelStandPipeVolts.Name = "labelStandPipeVolts";
    //        // 
    //        // labelStandPipeValue
    //        // 
    //        resources.ApplyResources(this.labelStandPipeValue, "labelStandPipeValue");
    //        this.labelStandPipeValue.Name = "labelStandPipeValue";
    //        // 
    //        // label5
    //        // 
    //        resources.ApplyResources(this.label5, "label5");
    //        this.label5.Name = "label5";
    //        // 
    //        // groupBoxCurrentData
    //        // 
    //        this.groupBoxCurrentData.Controls.Add(this.label41);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxROP);
    //        this.groupBoxCurrentData.Controls.Add(this.label42);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve2_BC);
    //        this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve2_BC);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve1_BC);
    //        this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve1_BC);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve2_CT);
    //        this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve2_CT);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve1_CT);
    //        this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve1_CT);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxGA);
    //        this.groupBoxCurrentData.Controls.Add(this.label30);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve2);
    //        this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve2);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve1);
    //        this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve1);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxDIP);
    //        this.groupBoxCurrentData.Controls.Add(this.label24);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxMTF);
    //        this.groupBoxCurrentData.Controls.Add(this.label22);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxHTF);
    //        this.groupBoxCurrentData.Controls.Add(this.label20);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxAzi);
    //        this.groupBoxCurrentData.Controls.Add(this.label18);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxInc);
    //        this.groupBoxCurrentData.Controls.Add(this.label16);
    //        this.groupBoxCurrentData.Controls.Add(this.label13);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxTemp);
    //        this.groupBoxCurrentData.Controls.Add(this.label14);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxRPM);
    //        this.groupBoxCurrentData.Controls.Add(this.label12);
    //        this.groupBoxCurrentData.Controls.Add(this.label9);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxBlockPos);
    //        this.groupBoxCurrentData.Controls.Add(this.label10);
    //        this.groupBoxCurrentData.Controls.Add(this.label7);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxBitMD);
    //        this.groupBoxCurrentData.Controls.Add(this.label8);
    //        this.groupBoxCurrentData.Controls.Add(this.label4);
    //        this.groupBoxCurrentData.Controls.Add(this.textBoxMD);
    //        this.groupBoxCurrentData.Controls.Add(this.label3);
    //        resources.ApplyResources(this.groupBoxCurrentData, "groupBoxCurrentData");
    //        this.groupBoxCurrentData.Name = "groupBoxCurrentData";
    //        this.groupBoxCurrentData.TabStop = false;
    //        // 
    //        // label41
    //        // 
    //        resources.ApplyResources(this.label41, "label41");
    //        this.label41.Name = "label41";
    //        // 
    //        // textBoxROP
    //        // 
    //        resources.ApplyResources(this.textBoxROP, "textBoxROP");
    //        this.textBoxROP.Name = "textBoxROP";
    //        // 
    //        // label42
    //        // 
    //        resources.ApplyResources(this.label42, "label42");
    //        this.label42.Name = "label42";
    //        // 
    //        // textBoxRTResCurve2_BC
    //        // 
    //        resources.ApplyResources(this.textBoxRTResCurve2_BC, "textBoxRTResCurve2_BC");
    //        this.textBoxRTResCurve2_BC.Name = "textBoxRTResCurve2_BC";
    //        // 
    //        // labelRTResCurve2_BC
    //        // 
    //        resources.ApplyResources(this.labelRTResCurve2_BC, "labelRTResCurve2_BC");
    //        this.labelRTResCurve2_BC.Name = "labelRTResCurve2_BC";
    //        // 
    //        // textBoxRTResCurve1_BC
    //        // 
    //        resources.ApplyResources(this.textBoxRTResCurve1_BC, "textBoxRTResCurve1_BC");
    //        this.textBoxRTResCurve1_BC.Name = "textBoxRTResCurve1_BC";
    //        // 
    //        // labelRTResCurve1_BC
    //        // 
    //        resources.ApplyResources(this.labelRTResCurve1_BC, "labelRTResCurve1_BC");
    //        this.labelRTResCurve1_BC.Name = "labelRTResCurve1_BC";
    //        // 
    //        // textBoxRTResCurve2_CT
    //        // 
    //        resources.ApplyResources(this.textBoxRTResCurve2_CT, "textBoxRTResCurve2_CT");
    //        this.textBoxRTResCurve2_CT.Name = "textBoxRTResCurve2_CT";
    //        // 
    //        // labelRTResCurve2_CT
    //        // 
    //        resources.ApplyResources(this.labelRTResCurve2_CT, "labelRTResCurve2_CT");
    //        this.labelRTResCurve2_CT.Name = "labelRTResCurve2_CT";
    //        // 
    //        // textBoxRTResCurve1_CT
    //        // 
    //        resources.ApplyResources(this.textBoxRTResCurve1_CT, "textBoxRTResCurve1_CT");
    //        this.textBoxRTResCurve1_CT.Name = "textBoxRTResCurve1_CT";
    //        // 
    //        // labelRTResCurve1_CT
    //        // 
    //        resources.ApplyResources(this.labelRTResCurve1_CT, "labelRTResCurve1_CT");
    //        this.labelRTResCurve1_CT.Name = "labelRTResCurve1_CT";
    //        // 
    //        // textBoxGA
    //        // 
    //        resources.ApplyResources(this.textBoxGA, "textBoxGA");
    //        this.textBoxGA.Name = "textBoxGA";
    //        // 
    //        // label30
    //        // 
    //        resources.ApplyResources(this.label30, "label30");
    //        this.label30.Name = "label30";
    //        // 
    //        // textBoxRTResCurve2
    //        // 
    //        resources.ApplyResources(this.textBoxRTResCurve2, "textBoxRTResCurve2");
    //        this.textBoxRTResCurve2.Name = "textBoxRTResCurve2";
    //        // 
    //        // labelRTResCurve2
    //        // 
    //        resources.ApplyResources(this.labelRTResCurve2, "labelRTResCurve2");
    //        this.labelRTResCurve2.Name = "labelRTResCurve2";
    //        // 
    //        // textBoxRTResCurve1
    //        // 
    //        resources.ApplyResources(this.textBoxRTResCurve1, "textBoxRTResCurve1");
    //        this.textBoxRTResCurve1.Name = "textBoxRTResCurve1";
    //        // 
    //        // labelRTResCurve1
    //        // 
    //        resources.ApplyResources(this.labelRTResCurve1, "labelRTResCurve1");
    //        this.labelRTResCurve1.Name = "labelRTResCurve1";
    //        // 
    //        // textBoxDIP
    //        // 
    //        resources.ApplyResources(this.textBoxDIP, "textBoxDIP");
    //        this.textBoxDIP.Name = "textBoxDIP";
    //        // 
    //        // label24
    //        // 
    //        resources.ApplyResources(this.label24, "label24");
    //        this.label24.Name = "label24";
    //        // 
    //        // textBoxMTF
    //        // 
    //        resources.ApplyResources(this.textBoxMTF, "textBoxMTF");
    //        this.textBoxMTF.Name = "textBoxMTF";
    //        // 
    //        // label22
    //        // 
    //        resources.ApplyResources(this.label22, "label22");
    //        this.label22.Name = "label22";
    //        // 
    //        // textBoxHTF
    //        // 
    //        resources.ApplyResources(this.textBoxHTF, "textBoxHTF");
    //        this.textBoxHTF.Name = "textBoxHTF";
    //        // 
    //        // label20
    //        // 
    //        resources.ApplyResources(this.label20, "label20");
    //        this.label20.Name = "label20";
    //        // 
    //        // textBoxAzi
    //        // 
    //        resources.ApplyResources(this.textBoxAzi, "textBoxAzi");
    //        this.textBoxAzi.Name = "textBoxAzi";
    //        // 
    //        // label18
    //        // 
    //        resources.ApplyResources(this.label18, "label18");
    //        this.label18.Name = "label18";
    //        // 
    //        // textBoxInc
    //        // 
    //        resources.ApplyResources(this.textBoxInc, "textBoxInc");
    //        this.textBoxInc.Name = "textBoxInc";
    //        // 
    //        // label16
    //        // 
    //        resources.ApplyResources(this.label16, "label16");
    //        this.label16.Name = "label16";
    //        // 
    //        // label13
    //        // 
    //        resources.ApplyResources(this.label13, "label13");
    //        this.label13.Name = "label13";
    //        // 
    //        // textBoxTemp
    //        // 
    //        resources.ApplyResources(this.textBoxTemp, "textBoxTemp");
    //        this.textBoxTemp.Name = "textBoxTemp";
    //        // 
    //        // label14
    //        // 
    //        resources.ApplyResources(this.label14, "label14");
    //        this.label14.Name = "label14";
    //        // 
    //        // textBoxRPM
    //        // 
    //        resources.ApplyResources(this.textBoxRPM, "textBoxRPM");
    //        this.textBoxRPM.Name = "textBoxRPM";
    //        // 
    //        // label12
    //        // 
    //        resources.ApplyResources(this.label12, "label12");
    //        this.label12.Name = "label12";
    //        // 
    //        // label9
    //        // 
    //        resources.ApplyResources(this.label9, "label9");
    //        this.label9.Name = "label9";
    //        // 
    //        // textBoxBlockPos
    //        // 
    //        resources.ApplyResources(this.textBoxBlockPos, "textBoxBlockPos");
    //        this.textBoxBlockPos.Name = "textBoxBlockPos";
    //        // 
    //        // label10
    //        // 
    //        resources.ApplyResources(this.label10, "label10");
    //        this.label10.Name = "label10";
    //        // 
    //        // label7
    //        // 
    //        resources.ApplyResources(this.label7, "label7");
    //        this.label7.Name = "label7";
    //        // 
    //        // textBoxBitMD
    //        // 
    //        resources.ApplyResources(this.textBoxBitMD, "textBoxBitMD");
    //        this.textBoxBitMD.Name = "textBoxBitMD";
    //        // 
    //        // label8
    //        // 
    //        resources.ApplyResources(this.label8, "label8");
    //        this.label8.Name = "label8";
    //        // 
    //        // label4
    //        // 
    //        resources.ApplyResources(this.label4, "label4");
    //        this.label4.Name = "label4";
    //        // 
    //        // textBoxMD
    //        // 
    //        resources.ApplyResources(this.textBoxMD, "textBoxMD");
    //        this.textBoxMD.Name = "textBoxMD";
    //        // 
    //        // label3
    //        // 
    //        resources.ApplyResources(this.label3, "label3");
    //        this.label3.Name = "label3";
    //        // 
    //        // label2
    //        // 
    //        resources.ApplyResources(this.label2, "label2");
    //        this.label2.Name = "label2";
    //        // 
    //        // textBoxGX
    //        // 
    //        resources.ApplyResources(this.textBoxGX, "textBoxGX");
    //        this.textBoxGX.Name = "textBoxGX";
    //        // 
    //        // textBoxGY
    //        // 
    //        resources.ApplyResources(this.textBoxGY, "textBoxGY");
    //        this.textBoxGY.Name = "textBoxGY";
    //        // 
    //        // label23
    //        // 
    //        resources.ApplyResources(this.label23, "label23");
    //        this.label23.Name = "label23";
    //        // 
    //        // textBoxGZ
    //        // 
    //        resources.ApplyResources(this.textBoxGZ, "textBoxGZ");
    //        this.textBoxGZ.Name = "textBoxGZ";
    //        // 
    //        // label25
    //        // 
    //        resources.ApplyResources(this.label25, "label25");
    //        this.label25.Name = "label25";
    //        // 
    //        // textBoxHX
    //        // 
    //        resources.ApplyResources(this.textBoxHX, "textBoxHX");
    //        this.textBoxHX.Name = "textBoxHX";
    //        // 
    //        // label27
    //        // 
    //        resources.ApplyResources(this.label27, "label27");
    //        this.label27.Name = "label27";
    //        // 
    //        // textBoxHY
    //        // 
    //        resources.ApplyResources(this.textBoxHY, "textBoxHY");
    //        this.textBoxHY.Name = "textBoxHY";
    //        // 
    //        // label29
    //        // 
    //        resources.ApplyResources(this.label29, "label29");
    //        this.label29.Name = "label29";
    //        // 
    //        // textBoxHZ
    //        // 
    //        resources.ApplyResources(this.textBoxHZ, "textBoxHZ");
    //        this.textBoxHZ.Name = "textBoxHZ";
    //        // 
    //        // label31
    //        // 
    //        resources.ApplyResources(this.label31, "label31");
    //        this.label31.Name = "label31";
    //        // 
    //        // textBoxDIP_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxDIP_Calc, "textBoxDIP_Calc");
    //        this.textBoxDIP_Calc.Name = "textBoxDIP_Calc";
    //        // 
    //        // label32
    //        // 
    //        resources.ApplyResources(this.label32, "label32");
    //        this.label32.Name = "label32";
    //        // 
    //        // textBoxMTF_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxMTF_Calc, "textBoxMTF_Calc");
    //        this.textBoxMTF_Calc.Name = "textBoxMTF_Calc";
    //        // 
    //        // label33
    //        // 
    //        resources.ApplyResources(this.label33, "label33");
    //        this.label33.Name = "label33";
    //        // 
    //        // textBoxHTF_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxHTF_Calc, "textBoxHTF_Calc");
    //        this.textBoxHTF_Calc.Name = "textBoxHTF_Calc";
    //        // 
    //        // label34
    //        // 
    //        resources.ApplyResources(this.label34, "label34");
    //        this.label34.Name = "label34";
    //        // 
    //        // textBoxAzi_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxAzi_Calc, "textBoxAzi_Calc");
    //        this.textBoxAzi_Calc.Name = "textBoxAzi_Calc";
    //        // 
    //        // label35
    //        // 
    //        resources.ApplyResources(this.label35, "label35");
    //        this.label35.Name = "label35";
    //        // 
    //        // textBoxInc_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxInc_Calc, "textBoxInc_Calc");
    //        this.textBoxInc_Calc.Name = "textBoxInc_Calc";
    //        // 
    //        // label36
    //        // 
    //        resources.ApplyResources(this.label36, "label36");
    //        this.label36.Name = "label36";
    //        // 
    //        // buttonSetupCurrentDepth
    //        // 
    //        resources.ApplyResources(this.buttonSetupCurrentDepth, "buttonSetupCurrentDepth");
    //        this.buttonSetupCurrentDepth.Name = "buttonSetupCurrentDepth";
    //        this.buttonSetupCurrentDepth.UseVisualStyleBackColor = true;
    //        this.buttonSetupCurrentDepth.Click += new System.EventHandler(this.buttonSetupCurrentDepth_Click);
    //        // 
    //        // textBoxTMF_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxTMF_Calc, "textBoxTMF_Calc");
    //        this.textBoxTMF_Calc.Name = "textBoxTMF_Calc";
    //        // 
    //        // label43
    //        // 
    //        resources.ApplyResources(this.label43, "label43");
    //        this.label43.Name = "label43";
    //        // 
    //        // textBoxTGF_Calc
    //        // 
    //        resources.ApplyResources(this.textBoxTGF_Calc, "textBoxTGF_Calc");
    //        this.textBoxTGF_Calc.Name = "textBoxTGF_Calc";
    //        // 
    //        // label44
    //        // 
    //        resources.ApplyResources(this.label44, "label44");
    //        this.label44.Name = "label44";
    //        // 
    //        // buttonDrillingMonitor
    //        // 
    //        resources.ApplyResources(this.buttonDrillingMonitor, "buttonDrillingMonitor");
    //        this.buttonDrillingMonitor.Name = "buttonDrillingMonitor";
    //        this.buttonDrillingMonitor.UseVisualStyleBackColor = true;
    //        this.buttonDrillingMonitor.Click += new System.EventHandler(this.buttonDrillingMonitor_Click);
    //        // 
    //        // serialPort1
    //        // 
    //        this.serialPort1.BaudRate = 115200;
    //        this.serialPort1.ReadTimeout = 500;
    //        this.serialPort1.WriteTimeout = 500;
    //        // 
    //        // textBoxHookloadValue
    //        // 
    //        resources.ApplyResources(this.textBoxHookloadValue, "textBoxHookloadValue");
    //        this.textBoxHookloadValue.Name = "textBoxHookloadValue";
    //        // 
    //        // textBoxStandPipeValue
    //        // 
    //        resources.ApplyResources(this.textBoxStandPipeValue, "textBoxStandPipeValue");
    //        this.textBoxStandPipeValue.Name = "textBoxStandPipeValue";
    //        // 
    //        // textBoxBlockHeightValue
    //        // 
    //        resources.ApplyResources(this.textBoxBlockHeightValue, "textBoxBlockHeightValue");
    //        this.textBoxBlockHeightValue.Name = "textBoxBlockHeightValue";
    //        // 
    //        // textBoxEncoderCounts
    //        // 
    //        resources.ApplyResources(this.textBoxEncoderCounts, "textBoxEncoderCounts");
    //        this.textBoxEncoderCounts.Name = "textBoxEncoderCounts";
    //        // 
    //        // textBoxStandPipeVolts
    //        // 
    //        resources.ApplyResources(this.textBoxStandPipeVolts, "textBoxStandPipeVolts");
    //        this.textBoxStandPipeVolts.Name = "textBoxStandPipeVolts";
    //        // 
    //        // textBoxHookloadVolts
    //        // 
    //        resources.ApplyResources(this.textBoxHookloadVolts, "textBoxHookloadVolts");
    //        this.textBoxHookloadVolts.Name = "textBoxHookloadVolts";
    //        // 
    //        // checkBoxEnforceDrilling
    //        // 
    //        resources.ApplyResources(this.checkBoxEnforceDrilling, "checkBoxEnforceDrilling");
    //        this.checkBoxEnforceDrilling.Name = "checkBoxEnforceDrilling";
    //        this.checkBoxEnforceDrilling.UseVisualStyleBackColor = true;
    //        this.checkBoxEnforceDrilling.CheckedChanged += new System.EventHandler(this.checkBoxEnforceDrilling_CheckedChanged);
    //        // 
    //        // BWRealtimeDlg
    //        // 
    //        resources.ApplyResources(this, "$this");
    //        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
    //        this.Controls.Add(this.checkBoxEnforceDrilling);
    //        this.Controls.Add(this.textBoxEncoderCounts);
    //        this.Controls.Add(this.textBoxStandPipeVolts);
    //        this.Controls.Add(this.textBoxHookloadVolts);
    //        this.Controls.Add(this.textBoxBlockHeightValue);
    //        this.Controls.Add(this.textBoxStandPipeValue);
    //        this.Controls.Add(this.textBoxHookloadValue);
    //        this.Controls.Add(this.buttonDrillingMonitor);
    //        this.Controls.Add(this.textBoxTMF_Calc);
    //        this.Controls.Add(this.label43);
    //        this.Controls.Add(this.textBoxTGF_Calc);
    //        this.Controls.Add(this.label44);
    //        this.Controls.Add(this.buttonSetupCurrentDepth);
    //        this.Controls.Add(this.textBoxDIP_Calc);
    //        this.Controls.Add(this.label32);
    //        this.Controls.Add(this.textBoxMTF_Calc);
    //        this.Controls.Add(this.label33);
    //        this.Controls.Add(this.textBoxHTF_Calc);
    //        this.Controls.Add(this.label34);
    //        this.Controls.Add(this.textBoxAzi_Calc);
    //        this.Controls.Add(this.label35);
    //        this.Controls.Add(this.textBoxInc_Calc);
    //        this.Controls.Add(this.label36);
    //        this.Controls.Add(this.textBoxHZ);
    //        this.Controls.Add(this.label31);
    //        this.Controls.Add(this.textBoxHY);
    //        this.Controls.Add(this.label29);
    //        this.Controls.Add(this.textBoxHX);
    //        this.Controls.Add(this.label27);
    //        this.Controls.Add(this.textBoxGZ);
    //        this.Controls.Add(this.label25);
    //        this.Controls.Add(this.textBoxGY);
    //        this.Controls.Add(this.label23);
    //        this.Controls.Add(this.textBoxGX);
    //        this.Controls.Add(this.label2);
    //        this.Controls.Add(this.groupBoxCurrentData);
    //        this.Controls.Add(this.labelStandPipeVolts);
    //        this.Controls.Add(this.labelStandPipeValue);
    //        this.Controls.Add(this.label5);
    //        this.Controls.Add(this.buttonSetupStandPipe);
    //        this.Controls.Add(this.checkBoxEnableSimulation);
    //        this.Controls.Add(this.buttonPause);
    //        this.Controls.Add(this.buttonCancel);
    //        this.Controls.Add(this.buttonSetupHookload);
    //        this.Controls.Add(this.buttonSetupInitialDepths);
    //        this.Controls.Add(this.buttonSetupBlockHeight);
    //        this.Controls.Add(this.labelEncoderCounts);
    //        this.Controls.Add(this.labelBlockHeightValue);
    //        this.Controls.Add(this.label6);
    //        this.Controls.Add(this.labelHookloadVolts);
    //        this.Controls.Add(this.labelHookloadValue);
    //        this.Controls.Add(this.label1);
    //        this.Controls.Add(this.statusStrip1);
    //        this.Controls.Add(this.listViewTimeDepth);
    //        this.Controls.Add(this.buttonStop);
    //        this.Controls.Add(this.buttonStart);
    //        this.Controls.Add(this.buttonCommunication);
    //        this.Name = "BWRealtimeDlg";
    //        this.Load += new System.EventHandler(this.BWRealtimeDlg_Load);
    //        this.statusStrip1.ResumeLayout(false);
    //        this.statusStrip1.PerformLayout();
    //        this.groupBoxCurrentData.ResumeLayout(false);
    //        this.groupBoxCurrentData.PerformLayout();
    //        this.ResumeLayout(false);
    //        this.PerformLayout();

    //    }

    //    #endregion

    //    private System.Windows.Forms.Button buttonCommunication;
    //    private System.Windows.Forms.Button buttonStart;
    //    private System.Windows.Forms.Button buttonStop;
    //    private System.Windows.Forms.ListView listViewTimeDepth;
    //    private System.Windows.Forms.ColumnHeader colTime;
    //    private System.Windows.Forms.ColumnHeader colInc;
    //    private System.Windows.Forms.ColumnHeader colAzi;
    //    private System.Windows.Forms.Timer timer1;
    //    private System.Windows.Forms.StatusStrip statusStrip1;
    //    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSend;
    //    private System.Windows.Forms.Label label1;
    //    private System.Windows.Forms.Label labelHookloadValue;
    //    private System.Windows.Forms.Label labelHookloadVolts;
    //    private System.Windows.Forms.Label labelEncoderCounts;
    //    private System.Windows.Forms.Label labelBlockHeightValue;
    //    private System.Windows.Forms.Label label6;
    //    private System.Windows.Forms.ColumnHeader colMD;
    //    private System.Windows.Forms.ColumnHeader colBitMD;
    //    private System.Windows.Forms.Button buttonSetupBlockHeight;
    //    private System.Windows.Forms.Button buttonSetupInitialDepths;
    //    private System.Windows.Forms.Button buttonSetupHookload;
    //    private System.Windows.Forms.Button buttonCancel;
    //    private System.Windows.Forms.Button buttonPause;
    //    private System.Windows.Forms.CheckBox checkBoxEnableSimulation;
    //    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusReceive;
    //    private System.Windows.Forms.Button buttonSetupStandPipe;
    //    private System.Windows.Forms.Label labelStandPipeVolts;
    //    private System.Windows.Forms.Label labelStandPipeValue;
    //    private System.Windows.Forms.Label label5;
    //    private System.Windows.Forms.GroupBox groupBoxCurrentData;
    //    private System.Windows.Forms.TextBox textBoxGA;
    //    private System.Windows.Forms.Label label30;
    //    private System.Windows.Forms.TextBox textBoxRTResCurve2;
    //    private System.Windows.Forms.Label labelRTResCurve2;
    //    private System.Windows.Forms.TextBox textBoxRTResCurve1;
    //    private System.Windows.Forms.Label labelRTResCurve1;
    //    private System.Windows.Forms.TextBox textBoxDIP;
    //    private System.Windows.Forms.Label label24;
    //    private System.Windows.Forms.TextBox textBoxMTF;
    //    private System.Windows.Forms.Label label22;
    //    private System.Windows.Forms.TextBox textBoxHTF;
    //    private System.Windows.Forms.Label label20;
    //    private System.Windows.Forms.TextBox textBoxAzi;
    //    private System.Windows.Forms.Label label18;
    //    private System.Windows.Forms.TextBox textBoxInc;
    //    private System.Windows.Forms.Label label16;
    //    private System.Windows.Forms.Label label13;
    //    private System.Windows.Forms.TextBox textBoxTemp;
    //    private System.Windows.Forms.Label label14;
    //    private System.Windows.Forms.TextBox textBoxRPM;
    //    private System.Windows.Forms.Label label12;
    //    private System.Windows.Forms.Label label9;
    //    private System.Windows.Forms.TextBox textBoxBlockPos;
    //    private System.Windows.Forms.Label label10;
    //    private System.Windows.Forms.Label label7;
    //    private System.Windows.Forms.TextBox textBoxBitMD;
    //    private System.Windows.Forms.Label label8;
    //    private System.Windows.Forms.Label label4;
    //    private System.Windows.Forms.TextBox textBoxMD;
    //    private System.Windows.Forms.Label label3;
    //    private System.Windows.Forms.ColumnHeader colHTF;
    //    private System.Windows.Forms.ColumnHeader colMTF;
    //    private System.Windows.Forms.ColumnHeader colDIP;
    //    private System.Windows.Forms.ColumnHeader colRes1;
    //    private System.Windows.Forms.ColumnHeader colRes2;
    //    private System.Windows.Forms.ColumnHeader colGA;
    //    private System.Windows.Forms.Label label2;
    //    private System.Windows.Forms.TextBox textBoxGX;
    //    private System.Windows.Forms.TextBox textBoxGY;
    //    private System.Windows.Forms.Label label23;
    //    private System.Windows.Forms.TextBox textBoxGZ;
    //    private System.Windows.Forms.Label label25;
    //    private System.Windows.Forms.TextBox textBoxHX;
    //    private System.Windows.Forms.Label label27;
    //    private System.Windows.Forms.TextBox textBoxHY;
    //    private System.Windows.Forms.Label label29;
    //    private System.Windows.Forms.TextBox textBoxHZ;
    //    private System.Windows.Forms.Label label31;
    //    private System.Windows.Forms.TextBox textBoxDIP_Calc;
    //    private System.Windows.Forms.Label label32;
    //    private System.Windows.Forms.TextBox textBoxMTF_Calc;
    //    private System.Windows.Forms.Label label33;
    //    private System.Windows.Forms.TextBox textBoxHTF_Calc;
    //    private System.Windows.Forms.Label label34;
    //    private System.Windows.Forms.TextBox textBoxAzi_Calc;
    //    private System.Windows.Forms.Label label35;
    //    private System.Windows.Forms.TextBox textBoxInc_Calc;
    //    private System.Windows.Forms.Label label36;
    //    private System.Windows.Forms.ToolStripStatusLabel toolStripStatus;
    //    private System.Windows.Forms.TextBox textBoxRTResCurve2_BC;
    //    private System.Windows.Forms.Label labelRTResCurve2_BC;
    //    private System.Windows.Forms.TextBox textBoxRTResCurve1_BC;
    //    private System.Windows.Forms.Label labelRTResCurve1_BC;
    //    private System.Windows.Forms.TextBox textBoxRTResCurve2_CT;
    //    private System.Windows.Forms.Label labelRTResCurve2_CT;
    //    private System.Windows.Forms.TextBox textBoxRTResCurve1_CT;
    //    private System.Windows.Forms.Label labelRTResCurve1_CT;
    //    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelInSlip;
    //    private System.Windows.Forms.Button buttonSetupCurrentDepth;
    //    private System.Windows.Forms.Label label41;
    //    private System.Windows.Forms.TextBox textBoxROP;
    //    private System.Windows.Forms.Label label42;
    //    private System.Windows.Forms.TextBox textBoxTMF_Calc;
    //    private System.Windows.Forms.Label label43;
    //    private System.Windows.Forms.TextBox textBoxTGF_Calc;
    //    private System.Windows.Forms.Label label44;
    //    private System.Windows.Forms.Button buttonDrillingMonitor;
    //    private System.IO.Ports.SerialPort serialPort1;
    //    private System.Windows.Forms.TextBox textBoxHookloadValue;
    //    private System.Windows.Forms.TextBox textBoxStandPipeValue;
    //    private System.Windows.Forms.TextBox textBoxBlockHeightValue;
    //    private System.Windows.Forms.TextBox textBoxEncoderCounts;
    //    private System.Windows.Forms.TextBox textBoxStandPipeVolts;
    //    private System.Windows.Forms.TextBox textBoxHookloadVolts;
    //    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelDrilling;
    //    private System.Windows.Forms.CheckBox checkBoxEnforceDrilling;
    //}
}