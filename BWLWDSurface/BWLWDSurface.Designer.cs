namespace BWNSLWDSurface
{
    partial class BWLWDSurface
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

                if (project != null && project.Wits != null) project.Wits.Dispose();
                if (realtime != null) realtime.Dispose();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BWLWDSurface));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainerDataGraphView = new System.Windows.Forms.SplitContainer();
            this.splitContainerDataView = new System.Windows.Forms.SplitContainer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.treeViewProjectData = new System.Windows.Forms.TreeView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.checkBoxTvd = new System.Windows.Forms.CheckBox();
            this.checkBoxDateTime = new System.Windows.Forms.CheckBox();
            this.buttonApply = new System.Windows.Forms.Button();
            this.dataGridViewProjectData = new BWNSUtility.BWDataGridView();
            this.splitContainerDecode = new System.Windows.Forms.SplitContainer();
            this.splitContainerResult = new System.Windows.Forms.SplitContainer();
            this.listViewDecodeResults = new System.Windows.Forms.ListView();
            this.columnHeaderTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderParity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderQuality = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderMinN = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderLocations = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderRawValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderBitStream = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderOffsets = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.checkBoxAutoScroll = new System.Windows.Forms.CheckBox();
            this.buttonPause = new System.Windows.Forms.Button();
            this.buttonStart = new System.Windows.Forms.Button();
            this.splitContainerDecodeRealtime = new System.Windows.Forms.SplitContainer();
            this.splitContainerRealtime = new System.Windows.Forms.SplitContainer();
            this.textBoxMsg = new System.Windows.Forms.TextBox();
            this.labelBitMD = new System.Windows.Forms.Label();
            this.labelPP = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.labelAzi = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.labelMD = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.labelInc = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.buttonStopRealtime = new System.Windows.Forms.Button();
            this.checkBoxEnableSimulation = new System.Windows.Forms.CheckBox();
            this.buttonDrillingMonitor = new System.Windows.Forms.Button();
            this.buttonSetupCurrentDepth = new System.Windows.Forms.Button();
            this.buttonPauseRealtime = new System.Windows.Forms.Button();
            this.buttonStartRealtime = new System.Windows.Forms.Button();
            this.buttonSetupInitialDepths = new System.Windows.Forms.Button();
            this.buttonCommunication = new System.Windows.Forms.Button();
            this.checkBoxEnforeDrilling = new System.Windows.Forms.CheckBox();
            this.buttonSetupStandPipe = new System.Windows.Forms.Button();
            this.buttonSetupHookload = new System.Windows.Forms.Button();
            this.buttonSetupBlockHeight = new System.Windows.Forms.Button();
            this.textBoxDIP_Calc = new System.Windows.Forms.TextBox();
            this.textBoxTMF_Calc = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.textBoxEncoderCounts = new System.Windows.Forms.TextBox();
            this.textBoxTGF_Calc = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxStandPipeVolts = new System.Windows.Forms.TextBox();
            this.labelStandPipeValue = new System.Windows.Forms.Label();
            this.textBoxMTF_Calc = new System.Windows.Forms.TextBox();
            this.labelEncoderCounts = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.textBoxHookloadVolts = new System.Windows.Forms.TextBox();
            this.textBoxHTF_Calc = new System.Windows.Forms.TextBox();
            this.labelStandPipeVolts = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.labelHookloadValue = new System.Windows.Forms.Label();
            this.textBoxAzi_Calc = new System.Windows.Forms.TextBox();
            this.labelBlockHeightValue = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.textBoxBlockHeightValue = new System.Windows.Forms.TextBox();
            this.textBoxInc_Calc = new System.Windows.Forms.TextBox();
            this.textBoxHookloadValue = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.labelHookloadVolts = new System.Windows.Forms.Label();
            this.textBoxHZ = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.textBoxStandPipeValue = new System.Windows.Forms.TextBox();
            this.textBoxHY = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.textBoxGX = new System.Windows.Forms.TextBox();
            this.textBoxHX = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.textBoxGY = new System.Windows.Forms.TextBox();
            this.textBoxGZ = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.groupBoxCurrentData = new System.Windows.Forms.GroupBox();
            this.label41 = new System.Windows.Forms.Label();
            this.textBoxROP = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.textBoxRTResCurve2_BC = new System.Windows.Forms.TextBox();
            this.labelRTResCurve2_BC = new System.Windows.Forms.Label();
            this.textBoxRTResCurve1_BC = new System.Windows.Forms.TextBox();
            this.labelRTResCurve1_BC = new System.Windows.Forms.Label();
            this.textBoxRTResCurve2_CT = new System.Windows.Forms.TextBox();
            this.labelRTResCurve2_CT = new System.Windows.Forms.Label();
            this.textBoxRTResCurve1_CT = new System.Windows.Forms.TextBox();
            this.labelRTResCurve1_CT = new System.Windows.Forms.Label();
            this.textBoxGA = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.textBoxRTResCurve2 = new System.Windows.Forms.TextBox();
            this.labelRTResCurve2 = new System.Windows.Forms.Label();
            this.textBoxRTResCurve1 = new System.Windows.Forms.TextBox();
            this.labelRTResCurve1 = new System.Windows.Forms.Label();
            this.textBoxDIP = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.textBoxMTF = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.textBoxHTF = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.textBoxAzi = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.textBoxInc = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBoxTemp = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBoxRPM = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textBoxBlockPos = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxBitMD = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxMD = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusPulseHeight = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusXY = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusDrilling = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusSpace = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusSend = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusReceive = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusInSlip = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusWitsSerialSend = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusWitsTcpIPSend = new System.Windows.Forms.ToolStripStatusLabel();
            this.contextMenuStripPlotProperty = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.plotPropertyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exportRealtimeDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportMemoryDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportTimeDepthCurveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.importRealtimeDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importMemoryDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importTimeDepthCurveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.exportToLASFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logPrintToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.projectSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.decodeSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editDataFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.dataProcessingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.processResistivityDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reProcessGammaDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fullViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drillingMonitorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.directionalResistivityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.memoryProcessToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.surveyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.witsSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resistivityCalibrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripManualDecode = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.manualDecodeFidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPageDataView = new System.Windows.Forms.TabPage();
            this.tabPageDecode = new System.Windows.Forms.TabPage();
            this.tabControlSurface = new System.Windows.Forms.TabControl();
            this.timerAutoSave = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.splitContainerDataGraphView.Panel1.SuspendLayout();
            this.splitContainerDataGraphView.SuspendLayout();
            this.splitContainerDataView.Panel1.SuspendLayout();
            this.splitContainerDataView.Panel2.SuspendLayout();
            this.splitContainerDataView.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProjectData)).BeginInit();
            this.splitContainerDecode.Panel2.SuspendLayout();
            this.splitContainerDecode.SuspendLayout();
            this.splitContainerResult.Panel1.SuspendLayout();
            this.splitContainerResult.Panel2.SuspendLayout();
            this.splitContainerResult.SuspendLayout();
            this.splitContainerDecodeRealtime.Panel1.SuspendLayout();
            this.splitContainerDecodeRealtime.Panel2.SuspendLayout();
            this.splitContainerDecodeRealtime.SuspendLayout();
            this.splitContainerRealtime.Panel1.SuspendLayout();
            this.splitContainerRealtime.Panel2.SuspendLayout();
            this.splitContainerRealtime.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBoxCurrentData.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.contextMenuStripPlotProperty.SuspendLayout();
            this.menuStripMain.SuspendLayout();
            this.contextMenuStripManualDecode.SuspendLayout();
            this.tabPageDataView.SuspendLayout();
            this.tabPageDecode.SuspendLayout();
            this.tabControlSurface.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerDataGraphView
            // 
            resources.ApplyResources(this.splitContainerDataGraphView, "splitContainerDataGraphView");
            this.splitContainerDataGraphView.Name = "splitContainerDataGraphView";
            // 
            // splitContainerDataGraphView.Panel1
            // 
            this.splitContainerDataGraphView.Panel1.Controls.Add(this.splitContainerDataView);
            // 
            // splitContainerDataGraphView.Panel2
            // 
            this.splitContainerDataGraphView.Panel2.SizeChanged += new System.EventHandler(this.tabPageDataView_SizeChanged);
            this.splitContainerDataGraphView.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tabPageDataView_Paint);
            this.splitContainerDataGraphView.Panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tabPageDataView_MouseDown);
            this.splitContainerDataGraphView.Panel2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.tabPageDataView_MouseMove);
            this.splitContainerDataGraphView.Panel2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.tabPageDataView_MouseUp);
            // 
            // splitContainerDataView
            // 
            resources.ApplyResources(this.splitContainerDataView, "splitContainerDataView");
            this.splitContainerDataView.Name = "splitContainerDataView";
            // 
            // splitContainerDataView.Panel1
            // 
            this.splitContainerDataView.Panel1.Controls.Add(this.panel2);
            this.splitContainerDataView.Panel1.Controls.Add(this.treeViewProjectData);
            // 
            // splitContainerDataView.Panel2
            // 
            this.splitContainerDataView.Panel2.Controls.Add(this.panel1);
            this.splitContainerDataView.Panel2.Controls.Add(this.dataGridViewProjectData);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.buttonDelete);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // buttonDelete
            // 
            resources.ApplyResources(this.buttonDelete, "buttonDelete");
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // treeViewProjectData
            // 
            resources.ApplyResources(this.treeViewProjectData, "treeViewProjectData");
            this.treeViewProjectData.HideSelection = false;
            this.treeViewProjectData.Name = "treeViewProjectData";
            this.treeViewProjectData.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewProjectData_AfterSelect);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.checkBoxTvd);
            this.panel1.Controls.Add(this.checkBoxDateTime);
            this.panel1.Controls.Add(this.buttonApply);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // checkBoxTvd
            // 
            resources.ApplyResources(this.checkBoxTvd, "checkBoxTvd");
            this.checkBoxTvd.Name = "checkBoxTvd";
            this.checkBoxTvd.UseVisualStyleBackColor = true;
            this.checkBoxTvd.CheckedChanged += new System.EventHandler(this.checkBoxTvd_CheckedChanged);
            // 
            // checkBoxDateTime
            // 
            resources.ApplyResources(this.checkBoxDateTime, "checkBoxDateTime");
            this.checkBoxDateTime.Name = "checkBoxDateTime";
            this.checkBoxDateTime.UseVisualStyleBackColor = true;
            this.checkBoxDateTime.CheckedChanged += new System.EventHandler(this.checkBoxDateTime_CheckedChanged);
            // 
            // buttonApply
            // 
            resources.ApplyResources(this.buttonApply, "buttonApply");
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
            // 
            // dataGridViewProjectData
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewProjectData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewProjectData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewProjectData.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewProjectData.DisplayDateTime = true;
            resources.ApplyResources(this.dataGridViewProjectData, "dataGridViewProjectData");
            this.dataGridViewProjectData.Name = "dataGridViewProjectData";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewProjectData.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            // 
            // splitContainerDecode
            // 
            resources.ApplyResources(this.splitContainerDecode, "splitContainerDecode");
            this.splitContainerDecode.Name = "splitContainerDecode";
            // 
            // splitContainerDecode.Panel1
            // 
            this.splitContainerDecode.Panel1.SizeChanged += new System.EventHandler(this.Panel1_SizeChanged);
            this.splitContainerDecode.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            this.splitContainerDecode.Panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseDown);
            this.splitContainerDecode.Panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseMove);
            this.splitContainerDecode.Panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseUp);
            // 
            // splitContainerDecode.Panel2
            // 
            this.splitContainerDecode.Panel2.Controls.Add(this.splitContainerResult);
            // 
            // splitContainerResult
            // 
            resources.ApplyResources(this.splitContainerResult, "splitContainerResult");
            this.splitContainerResult.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainerResult.Name = "splitContainerResult";
            // 
            // splitContainerResult.Panel1
            // 
            this.splitContainerResult.Panel1.Controls.Add(this.listViewDecodeResults);
            // 
            // splitContainerResult.Panel2
            // 
            this.splitContainerResult.Panel2.Controls.Add(this.checkBoxAutoScroll);
            this.splitContainerResult.Panel2.Controls.Add(this.buttonPause);
            this.splitContainerResult.Panel2.Controls.Add(this.buttonStart);
            // 
            // listViewDecodeResults
            // 
            this.listViewDecodeResults.BackColor = System.Drawing.SystemColors.Window;
            this.listViewDecodeResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderTime,
            this.columnHeaderName,
            this.columnHeaderValue,
            this.columnHeaderParity,
            this.columnHeaderQuality,
            this.columnHeaderMinN,
            this.columnHeaderLocations,
            this.columnHeaderRawValue,
            this.columnHeaderBitStream,
            this.columnHeaderOffsets});
            resources.ApplyResources(this.listViewDecodeResults, "listViewDecodeResults");
            this.listViewDecodeResults.FullRowSelect = true;
            this.listViewDecodeResults.HideSelection = false;
            this.listViewDecodeResults.Name = "listViewDecodeResults";
            this.listViewDecodeResults.UseCompatibleStateImageBehavior = false;
            this.listViewDecodeResults.View = System.Windows.Forms.View.Details;
            this.listViewDecodeResults.SelectedIndexChanged += new System.EventHandler(this.listViewDecodeResults_SelectedIndexChanged);
            // 
            // columnHeaderTime
            // 
            resources.ApplyResources(this.columnHeaderTime, "columnHeaderTime");
            // 
            // columnHeaderName
            // 
            resources.ApplyResources(this.columnHeaderName, "columnHeaderName");
            // 
            // columnHeaderValue
            // 
            resources.ApplyResources(this.columnHeaderValue, "columnHeaderValue");
            // 
            // columnHeaderParity
            // 
            resources.ApplyResources(this.columnHeaderParity, "columnHeaderParity");
            // 
            // columnHeaderQuality
            // 
            resources.ApplyResources(this.columnHeaderQuality, "columnHeaderQuality");
            // 
            // columnHeaderMinN
            // 
            resources.ApplyResources(this.columnHeaderMinN, "columnHeaderMinN");
            // 
            // columnHeaderLocations
            // 
            resources.ApplyResources(this.columnHeaderLocations, "columnHeaderLocations");
            // 
            // columnHeaderRawValue
            // 
            resources.ApplyResources(this.columnHeaderRawValue, "columnHeaderRawValue");
            // 
            // columnHeaderBitStream
            // 
            resources.ApplyResources(this.columnHeaderBitStream, "columnHeaderBitStream");
            // 
            // columnHeaderOffsets
            // 
            resources.ApplyResources(this.columnHeaderOffsets, "columnHeaderOffsets");
            // 
            // checkBoxAutoScroll
            // 
            resources.ApplyResources(this.checkBoxAutoScroll, "checkBoxAutoScroll");
            this.checkBoxAutoScroll.Name = "checkBoxAutoScroll";
            this.checkBoxAutoScroll.UseVisualStyleBackColor = true;
            this.checkBoxAutoScroll.CheckedChanged += new System.EventHandler(this.checkBoxAutoScroll_CheckedChanged);
            // 
            // buttonPause
            // 
            resources.ApplyResources(this.buttonPause, "buttonPause");
            this.buttonPause.Name = "buttonPause";
            this.buttonPause.UseVisualStyleBackColor = true;
            this.buttonPause.Click += new System.EventHandler(this.buttonPause_Click);
            // 
            // buttonStart
            // 
            resources.ApplyResources(this.buttonStart, "buttonStart");
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // splitContainerDecodeRealtime
            // 
            resources.ApplyResources(this.splitContainerDecodeRealtime, "splitContainerDecodeRealtime");
            this.splitContainerDecodeRealtime.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainerDecodeRealtime.Name = "splitContainerDecodeRealtime";
            // 
            // splitContainerDecodeRealtime.Panel1
            // 
            this.splitContainerDecodeRealtime.Panel1.Controls.Add(this.splitContainerDecode);
            // 
            // splitContainerDecodeRealtime.Panel2
            // 
            this.splitContainerDecodeRealtime.Panel2.Controls.Add(this.splitContainerRealtime);
            // 
            // splitContainerRealtime
            // 
            resources.ApplyResources(this.splitContainerRealtime, "splitContainerRealtime");
            this.splitContainerRealtime.Name = "splitContainerRealtime";
            // 
            // splitContainerRealtime.Panel1
            // 
            this.splitContainerRealtime.Panel1.Controls.Add(this.textBoxMsg);
            this.splitContainerRealtime.Panel1.Controls.Add(this.labelBitMD);
            this.splitContainerRealtime.Panel1.Controls.Add(this.labelPP);
            this.splitContainerRealtime.Panel1.Controls.Add(this.label11);
            this.splitContainerRealtime.Panel1.Controls.Add(this.labelAzi);
            this.splitContainerRealtime.Panel1.Controls.Add(this.panel3);
            this.splitContainerRealtime.Panel1.Controls.Add(this.label15);
            this.splitContainerRealtime.Panel1.Controls.Add(this.labelMD);
            this.splitContainerRealtime.Panel1.Controls.Add(this.label21);
            this.splitContainerRealtime.Panel1.Controls.Add(this.label19);
            this.splitContainerRealtime.Panel1.Controls.Add(this.label17);
            this.splitContainerRealtime.Panel1.Controls.Add(this.labelInc);
            // 
            // splitContainerRealtime.Panel2
            // 
            this.splitContainerRealtime.Panel2.Controls.Add(this.panel4);
            this.splitContainerRealtime.Panel2.Controls.Add(this.checkBoxEnforeDrilling);
            this.splitContainerRealtime.Panel2.Controls.Add(this.buttonSetupStandPipe);
            this.splitContainerRealtime.Panel2.Controls.Add(this.buttonSetupHookload);
            this.splitContainerRealtime.Panel2.Controls.Add(this.buttonSetupBlockHeight);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxDIP_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxTMF_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label32);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label43);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxEncoderCounts);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxTGF_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label1);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label44);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label5);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxStandPipeVolts);
            this.splitContainerRealtime.Panel2.Controls.Add(this.labelStandPipeValue);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxMTF_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.labelEncoderCounts);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label33);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxHookloadVolts);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxHTF_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.labelStandPipeVolts);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label34);
            this.splitContainerRealtime.Panel2.Controls.Add(this.labelHookloadValue);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxAzi_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.labelBlockHeightValue);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label35);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxBlockHeightValue);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxInc_Calc);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxHookloadValue);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label36);
            this.splitContainerRealtime.Panel2.Controls.Add(this.labelHookloadVolts);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxHZ);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label6);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label31);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxStandPipeValue);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxHY);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label2);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label29);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxGX);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxHX);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label23);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label27);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxGY);
            this.splitContainerRealtime.Panel2.Controls.Add(this.textBoxGZ);
            this.splitContainerRealtime.Panel2.Controls.Add(this.label25);
            this.splitContainerRealtime.Panel2.Controls.Add(this.groupBoxCurrentData);
            this.splitContainerRealtime.Panel2.SizeChanged += new System.EventHandler(this.splitContainerRealtime_Panel2_SizeChanged);
            // 
            // textBoxMsg
            // 
            this.textBoxMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            resources.ApplyResources(this.textBoxMsg, "textBoxMsg");
            this.textBoxMsg.Name = "textBoxMsg";
            this.textBoxMsg.ReadOnly = true;
            // 
            // labelBitMD
            // 
            resources.ApplyResources(this.labelBitMD, "labelBitMD");
            this.labelBitMD.Name = "labelBitMD";
            // 
            // labelPP
            // 
            resources.ApplyResources(this.labelPP, "labelPP");
            this.labelPP.Name = "labelPP";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // labelAzi
            // 
            resources.ApplyResources(this.labelAzi, "labelAzi");
            this.labelAzi.Name = "labelAzi";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Name = "panel3";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // labelMD
            // 
            resources.ApplyResources(this.labelMD, "labelMD");
            this.labelMD.Name = "labelMD";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.Name = "label21";
            // 
            // label19
            // 
            resources.ApplyResources(this.label19, "label19");
            this.label19.Name = "label19";
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // labelInc
            // 
            resources.ApplyResources(this.labelInc, "labelInc");
            this.labelInc.Name = "labelInc";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightGray;
            this.panel4.Controls.Add(this.buttonStopRealtime);
            this.panel4.Controls.Add(this.checkBoxEnableSimulation);
            this.panel4.Controls.Add(this.buttonDrillingMonitor);
            this.panel4.Controls.Add(this.buttonSetupCurrentDepth);
            this.panel4.Controls.Add(this.buttonPauseRealtime);
            this.panel4.Controls.Add(this.buttonStartRealtime);
            this.panel4.Controls.Add(this.buttonSetupInitialDepths);
            this.panel4.Controls.Add(this.buttonCommunication);
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Name = "panel4";
            // 
            // buttonStopRealtime
            // 
            resources.ApplyResources(this.buttonStopRealtime, "buttonStopRealtime");
            this.buttonStopRealtime.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.buttonStopRealtime.Name = "buttonStopRealtime";
            this.buttonStopRealtime.UseVisualStyleBackColor = true;
            // 
            // checkBoxEnableSimulation
            // 
            resources.ApplyResources(this.checkBoxEnableSimulation, "checkBoxEnableSimulation");
            this.checkBoxEnableSimulation.BackColor = System.Drawing.Color.Transparent;
            this.checkBoxEnableSimulation.Name = "checkBoxEnableSimulation";
            this.checkBoxEnableSimulation.UseVisualStyleBackColor = false;
            // 
            // buttonDrillingMonitor
            // 
            resources.ApplyResources(this.buttonDrillingMonitor, "buttonDrillingMonitor");
            this.buttonDrillingMonitor.Name = "buttonDrillingMonitor";
            this.buttonDrillingMonitor.UseVisualStyleBackColor = true;
            // 
            // buttonSetupCurrentDepth
            // 
            resources.ApplyResources(this.buttonSetupCurrentDepth, "buttonSetupCurrentDepth");
            this.buttonSetupCurrentDepth.Name = "buttonSetupCurrentDepth";
            this.buttonSetupCurrentDepth.UseVisualStyleBackColor = true;
            // 
            // buttonPauseRealtime
            // 
            resources.ApplyResources(this.buttonPauseRealtime, "buttonPauseRealtime");
            this.buttonPauseRealtime.Name = "buttonPauseRealtime";
            this.buttonPauseRealtime.UseVisualStyleBackColor = true;
            // 
            // buttonStartRealtime
            // 
            resources.ApplyResources(this.buttonStartRealtime, "buttonStartRealtime");
            this.buttonStartRealtime.Name = "buttonStartRealtime";
            this.buttonStartRealtime.UseVisualStyleBackColor = true;
            // 
            // buttonSetupInitialDepths
            // 
            resources.ApplyResources(this.buttonSetupInitialDepths, "buttonSetupInitialDepths");
            this.buttonSetupInitialDepths.Name = "buttonSetupInitialDepths";
            this.buttonSetupInitialDepths.UseVisualStyleBackColor = true;
            // 
            // buttonCommunication
            // 
            resources.ApplyResources(this.buttonCommunication, "buttonCommunication");
            this.buttonCommunication.Name = "buttonCommunication";
            this.buttonCommunication.UseVisualStyleBackColor = true;
            // 
            // checkBoxEnforeDrilling
            // 
            resources.ApplyResources(this.checkBoxEnforeDrilling, "checkBoxEnforeDrilling");
            this.checkBoxEnforeDrilling.Name = "checkBoxEnforeDrilling";
            this.checkBoxEnforeDrilling.UseVisualStyleBackColor = true;
            // 
            // buttonSetupStandPipe
            // 
            resources.ApplyResources(this.buttonSetupStandPipe, "buttonSetupStandPipe");
            this.buttonSetupStandPipe.Name = "buttonSetupStandPipe";
            this.buttonSetupStandPipe.UseVisualStyleBackColor = true;
            // 
            // buttonSetupHookload
            // 
            resources.ApplyResources(this.buttonSetupHookload, "buttonSetupHookload");
            this.buttonSetupHookload.Name = "buttonSetupHookload";
            this.buttonSetupHookload.UseVisualStyleBackColor = true;
            // 
            // buttonSetupBlockHeight
            // 
            resources.ApplyResources(this.buttonSetupBlockHeight, "buttonSetupBlockHeight");
            this.buttonSetupBlockHeight.Name = "buttonSetupBlockHeight";
            this.buttonSetupBlockHeight.UseVisualStyleBackColor = true;
            // 
            // textBoxDIP_Calc
            // 
            resources.ApplyResources(this.textBoxDIP_Calc, "textBoxDIP_Calc");
            this.textBoxDIP_Calc.Name = "textBoxDIP_Calc";
            // 
            // textBoxTMF_Calc
            // 
            resources.ApplyResources(this.textBoxTMF_Calc, "textBoxTMF_Calc");
            this.textBoxTMF_Calc.Name = "textBoxTMF_Calc";
            // 
            // label32
            // 
            resources.ApplyResources(this.label32, "label32");
            this.label32.Name = "label32";
            // 
            // label43
            // 
            resources.ApplyResources(this.label43, "label43");
            this.label43.Name = "label43";
            // 
            // textBoxEncoderCounts
            // 
            resources.ApplyResources(this.textBoxEncoderCounts, "textBoxEncoderCounts");
            this.textBoxEncoderCounts.Name = "textBoxEncoderCounts";
            // 
            // textBoxTGF_Calc
            // 
            resources.ApplyResources(this.textBoxTGF_Calc, "textBoxTGF_Calc");
            this.textBoxTGF_Calc.Name = "textBoxTGF_Calc";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label44
            // 
            resources.ApplyResources(this.label44, "label44");
            this.label44.Name = "label44";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // textBoxStandPipeVolts
            // 
            resources.ApplyResources(this.textBoxStandPipeVolts, "textBoxStandPipeVolts");
            this.textBoxStandPipeVolts.Name = "textBoxStandPipeVolts";
            // 
            // labelStandPipeValue
            // 
            resources.ApplyResources(this.labelStandPipeValue, "labelStandPipeValue");
            this.labelStandPipeValue.Name = "labelStandPipeValue";
            // 
            // textBoxMTF_Calc
            // 
            resources.ApplyResources(this.textBoxMTF_Calc, "textBoxMTF_Calc");
            this.textBoxMTF_Calc.Name = "textBoxMTF_Calc";
            // 
            // labelEncoderCounts
            // 
            resources.ApplyResources(this.labelEncoderCounts, "labelEncoderCounts");
            this.labelEncoderCounts.Name = "labelEncoderCounts";
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.Name = "label33";
            // 
            // textBoxHookloadVolts
            // 
            resources.ApplyResources(this.textBoxHookloadVolts, "textBoxHookloadVolts");
            this.textBoxHookloadVolts.Name = "textBoxHookloadVolts";
            // 
            // textBoxHTF_Calc
            // 
            resources.ApplyResources(this.textBoxHTF_Calc, "textBoxHTF_Calc");
            this.textBoxHTF_Calc.Name = "textBoxHTF_Calc";
            // 
            // labelStandPipeVolts
            // 
            resources.ApplyResources(this.labelStandPipeVolts, "labelStandPipeVolts");
            this.labelStandPipeVolts.Name = "labelStandPipeVolts";
            // 
            // label34
            // 
            resources.ApplyResources(this.label34, "label34");
            this.label34.Name = "label34";
            // 
            // labelHookloadValue
            // 
            resources.ApplyResources(this.labelHookloadValue, "labelHookloadValue");
            this.labelHookloadValue.Name = "labelHookloadValue";
            // 
            // textBoxAzi_Calc
            // 
            resources.ApplyResources(this.textBoxAzi_Calc, "textBoxAzi_Calc");
            this.textBoxAzi_Calc.Name = "textBoxAzi_Calc";
            // 
            // labelBlockHeightValue
            // 
            resources.ApplyResources(this.labelBlockHeightValue, "labelBlockHeightValue");
            this.labelBlockHeightValue.Name = "labelBlockHeightValue";
            // 
            // label35
            // 
            resources.ApplyResources(this.label35, "label35");
            this.label35.Name = "label35";
            // 
            // textBoxBlockHeightValue
            // 
            resources.ApplyResources(this.textBoxBlockHeightValue, "textBoxBlockHeightValue");
            this.textBoxBlockHeightValue.Name = "textBoxBlockHeightValue";
            // 
            // textBoxInc_Calc
            // 
            resources.ApplyResources(this.textBoxInc_Calc, "textBoxInc_Calc");
            this.textBoxInc_Calc.Name = "textBoxInc_Calc";
            // 
            // textBoxHookloadValue
            // 
            resources.ApplyResources(this.textBoxHookloadValue, "textBoxHookloadValue");
            this.textBoxHookloadValue.Name = "textBoxHookloadValue";
            // 
            // label36
            // 
            resources.ApplyResources(this.label36, "label36");
            this.label36.Name = "label36";
            // 
            // labelHookloadVolts
            // 
            resources.ApplyResources(this.labelHookloadVolts, "labelHookloadVolts");
            this.labelHookloadVolts.Name = "labelHookloadVolts";
            // 
            // textBoxHZ
            // 
            resources.ApplyResources(this.textBoxHZ, "textBoxHZ");
            this.textBoxHZ.Name = "textBoxHZ";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label31
            // 
            resources.ApplyResources(this.label31, "label31");
            this.label31.Name = "label31";
            // 
            // textBoxStandPipeValue
            // 
            resources.ApplyResources(this.textBoxStandPipeValue, "textBoxStandPipeValue");
            this.textBoxStandPipeValue.Name = "textBoxStandPipeValue";
            // 
            // textBoxHY
            // 
            resources.ApplyResources(this.textBoxHY, "textBoxHY");
            this.textBoxHY.Name = "textBoxHY";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label29
            // 
            resources.ApplyResources(this.label29, "label29");
            this.label29.Name = "label29";
            // 
            // textBoxGX
            // 
            resources.ApplyResources(this.textBoxGX, "textBoxGX");
            this.textBoxGX.Name = "textBoxGX";
            // 
            // textBoxHX
            // 
            resources.ApplyResources(this.textBoxHX, "textBoxHX");
            this.textBoxHX.Name = "textBoxHX";
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.Name = "label23";
            // 
            // label27
            // 
            resources.ApplyResources(this.label27, "label27");
            this.label27.Name = "label27";
            // 
            // textBoxGY
            // 
            resources.ApplyResources(this.textBoxGY, "textBoxGY");
            this.textBoxGY.Name = "textBoxGY";
            // 
            // textBoxGZ
            // 
            resources.ApplyResources(this.textBoxGZ, "textBoxGZ");
            this.textBoxGZ.Name = "textBoxGZ";
            // 
            // label25
            // 
            resources.ApplyResources(this.label25, "label25");
            this.label25.Name = "label25";
            // 
            // groupBoxCurrentData
            // 
            this.groupBoxCurrentData.Controls.Add(this.label41);
            this.groupBoxCurrentData.Controls.Add(this.textBoxROP);
            this.groupBoxCurrentData.Controls.Add(this.label42);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve2_BC);
            this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve2_BC);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve1_BC);
            this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve1_BC);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve2_CT);
            this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve2_CT);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve1_CT);
            this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve1_CT);
            this.groupBoxCurrentData.Controls.Add(this.textBoxGA);
            this.groupBoxCurrentData.Controls.Add(this.label30);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve2);
            this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve2);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRTResCurve1);
            this.groupBoxCurrentData.Controls.Add(this.labelRTResCurve1);
            this.groupBoxCurrentData.Controls.Add(this.textBoxDIP);
            this.groupBoxCurrentData.Controls.Add(this.label24);
            this.groupBoxCurrentData.Controls.Add(this.textBoxMTF);
            this.groupBoxCurrentData.Controls.Add(this.label22);
            this.groupBoxCurrentData.Controls.Add(this.textBoxHTF);
            this.groupBoxCurrentData.Controls.Add(this.label20);
            this.groupBoxCurrentData.Controls.Add(this.textBoxAzi);
            this.groupBoxCurrentData.Controls.Add(this.label18);
            this.groupBoxCurrentData.Controls.Add(this.textBoxInc);
            this.groupBoxCurrentData.Controls.Add(this.label16);
            this.groupBoxCurrentData.Controls.Add(this.label13);
            this.groupBoxCurrentData.Controls.Add(this.textBoxTemp);
            this.groupBoxCurrentData.Controls.Add(this.label14);
            this.groupBoxCurrentData.Controls.Add(this.textBoxRPM);
            this.groupBoxCurrentData.Controls.Add(this.label12);
            this.groupBoxCurrentData.Controls.Add(this.label9);
            this.groupBoxCurrentData.Controls.Add(this.textBoxBlockPos);
            this.groupBoxCurrentData.Controls.Add(this.label10);
            this.groupBoxCurrentData.Controls.Add(this.label7);
            this.groupBoxCurrentData.Controls.Add(this.textBoxBitMD);
            this.groupBoxCurrentData.Controls.Add(this.label8);
            this.groupBoxCurrentData.Controls.Add(this.label4);
            this.groupBoxCurrentData.Controls.Add(this.textBoxMD);
            this.groupBoxCurrentData.Controls.Add(this.label3);
            resources.ApplyResources(this.groupBoxCurrentData, "groupBoxCurrentData");
            this.groupBoxCurrentData.Name = "groupBoxCurrentData";
            this.groupBoxCurrentData.TabStop = false;
            // 
            // label41
            // 
            resources.ApplyResources(this.label41, "label41");
            this.label41.Name = "label41";
            // 
            // textBoxROP
            // 
            resources.ApplyResources(this.textBoxROP, "textBoxROP");
            this.textBoxROP.Name = "textBoxROP";
            // 
            // label42
            // 
            resources.ApplyResources(this.label42, "label42");
            this.label42.Name = "label42";
            // 
            // textBoxRTResCurve2_BC
            // 
            resources.ApplyResources(this.textBoxRTResCurve2_BC, "textBoxRTResCurve2_BC");
            this.textBoxRTResCurve2_BC.Name = "textBoxRTResCurve2_BC";
            // 
            // labelRTResCurve2_BC
            // 
            resources.ApplyResources(this.labelRTResCurve2_BC, "labelRTResCurve2_BC");
            this.labelRTResCurve2_BC.Name = "labelRTResCurve2_BC";
            // 
            // textBoxRTResCurve1_BC
            // 
            resources.ApplyResources(this.textBoxRTResCurve1_BC, "textBoxRTResCurve1_BC");
            this.textBoxRTResCurve1_BC.Name = "textBoxRTResCurve1_BC";
            // 
            // labelRTResCurve1_BC
            // 
            resources.ApplyResources(this.labelRTResCurve1_BC, "labelRTResCurve1_BC");
            this.labelRTResCurve1_BC.Name = "labelRTResCurve1_BC";
            // 
            // textBoxRTResCurve2_CT
            // 
            resources.ApplyResources(this.textBoxRTResCurve2_CT, "textBoxRTResCurve2_CT");
            this.textBoxRTResCurve2_CT.Name = "textBoxRTResCurve2_CT";
            // 
            // labelRTResCurve2_CT
            // 
            resources.ApplyResources(this.labelRTResCurve2_CT, "labelRTResCurve2_CT");
            this.labelRTResCurve2_CT.Name = "labelRTResCurve2_CT";
            // 
            // textBoxRTResCurve1_CT
            // 
            resources.ApplyResources(this.textBoxRTResCurve1_CT, "textBoxRTResCurve1_CT");
            this.textBoxRTResCurve1_CT.Name = "textBoxRTResCurve1_CT";
            // 
            // labelRTResCurve1_CT
            // 
            resources.ApplyResources(this.labelRTResCurve1_CT, "labelRTResCurve1_CT");
            this.labelRTResCurve1_CT.Name = "labelRTResCurve1_CT";
            // 
            // textBoxGA
            // 
            resources.ApplyResources(this.textBoxGA, "textBoxGA");
            this.textBoxGA.Name = "textBoxGA";
            // 
            // label30
            // 
            resources.ApplyResources(this.label30, "label30");
            this.label30.Name = "label30";
            // 
            // textBoxRTResCurve2
            // 
            resources.ApplyResources(this.textBoxRTResCurve2, "textBoxRTResCurve2");
            this.textBoxRTResCurve2.Name = "textBoxRTResCurve2";
            // 
            // labelRTResCurve2
            // 
            resources.ApplyResources(this.labelRTResCurve2, "labelRTResCurve2");
            this.labelRTResCurve2.Name = "labelRTResCurve2";
            // 
            // textBoxRTResCurve1
            // 
            resources.ApplyResources(this.textBoxRTResCurve1, "textBoxRTResCurve1");
            this.textBoxRTResCurve1.Name = "textBoxRTResCurve1";
            // 
            // labelRTResCurve1
            // 
            resources.ApplyResources(this.labelRTResCurve1, "labelRTResCurve1");
            this.labelRTResCurve1.Name = "labelRTResCurve1";
            // 
            // textBoxDIP
            // 
            resources.ApplyResources(this.textBoxDIP, "textBoxDIP");
            this.textBoxDIP.Name = "textBoxDIP";
            // 
            // label24
            // 
            resources.ApplyResources(this.label24, "label24");
            this.label24.Name = "label24";
            // 
            // textBoxMTF
            // 
            resources.ApplyResources(this.textBoxMTF, "textBoxMTF");
            this.textBoxMTF.Name = "textBoxMTF";
            // 
            // label22
            // 
            resources.ApplyResources(this.label22, "label22");
            this.label22.Name = "label22";
            // 
            // textBoxHTF
            // 
            resources.ApplyResources(this.textBoxHTF, "textBoxHTF");
            this.textBoxHTF.Name = "textBoxHTF";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.Name = "label20";
            // 
            // textBoxAzi
            // 
            resources.ApplyResources(this.textBoxAzi, "textBoxAzi");
            this.textBoxAzi.Name = "textBoxAzi";
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.Name = "label18";
            // 
            // textBoxInc
            // 
            resources.ApplyResources(this.textBoxInc, "textBoxInc");
            this.textBoxInc.Name = "textBoxInc";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.Name = "label16";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            // 
            // textBoxTemp
            // 
            resources.ApplyResources(this.textBoxTemp, "textBoxTemp");
            this.textBoxTemp.Name = "textBoxTemp";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // textBoxRPM
            // 
            resources.ApplyResources(this.textBoxRPM, "textBoxRPM");
            this.textBoxRPM.Name = "textBoxRPM";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // textBoxBlockPos
            // 
            resources.ApplyResources(this.textBoxBlockPos, "textBoxBlockPos");
            this.textBoxBlockPos.Name = "textBoxBlockPos";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // textBoxBitMD
            // 
            resources.ApplyResources(this.textBoxBitMD, "textBoxBitMD");
            this.textBoxBitMD.Name = "textBoxBitMD";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // textBoxMD
            // 
            resources.ApplyResources(this.textBoxMD, "textBoxMD");
            this.textBoxMD.Name = "textBoxMD";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusPulseHeight,
            this.toolStripStatusXY,
            this.toolStripStatusDrilling,
            this.toolStripStatusSpace,
            this.toolStripStatus,
            this.toolStripStatusSend,
            this.toolStripStatusReceive,
            this.toolStripStatusInSlip,
            this.toolStripStatusWitsSerialSend,
            this.toolStripStatusWitsTcpIPSend});
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
            // 
            // toolStripStatusPulseHeight
            // 
            this.toolStripStatusPulseHeight.BackColor = System.Drawing.Color.Linen;
            this.toolStripStatusPulseHeight.Name = "toolStripStatusPulseHeight";
            resources.ApplyResources(this.toolStripStatusPulseHeight, "toolStripStatusPulseHeight");
            // 
            // toolStripStatusXY
            // 
            this.toolStripStatusXY.BackColor = System.Drawing.Color.Azure;
            this.toolStripStatusXY.Name = "toolStripStatusXY";
            resources.ApplyResources(this.toolStripStatusXY, "toolStripStatusXY");
            // 
            // toolStripStatusDrilling
            // 
            this.toolStripStatusDrilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.toolStripStatusDrilling.Name = "toolStripStatusDrilling";
            resources.ApplyResources(this.toolStripStatusDrilling, "toolStripStatusDrilling");
            // 
            // toolStripStatusSpace
            // 
            this.toolStripStatusSpace.Name = "toolStripStatusSpace";
            resources.ApplyResources(this.toolStripStatusSpace, "toolStripStatusSpace");
            this.toolStripStatusSpace.Spring = true;
            // 
            // toolStripStatus
            // 
            this.toolStripStatus.Name = "toolStripStatus";
            resources.ApplyResources(this.toolStripStatus, "toolStripStatus");
            // 
            // toolStripStatusSend
            // 
            this.toolStripStatusSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.toolStripStatusSend.Name = "toolStripStatusSend";
            resources.ApplyResources(this.toolStripStatusSend, "toolStripStatusSend");
            // 
            // toolStripStatusReceive
            // 
            this.toolStripStatusReceive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.toolStripStatusReceive.Name = "toolStripStatusReceive";
            resources.ApplyResources(this.toolStripStatusReceive, "toolStripStatusReceive");
            // 
            // toolStripStatusInSlip
            // 
            this.toolStripStatusInSlip.Name = "toolStripStatusInSlip";
            resources.ApplyResources(this.toolStripStatusInSlip, "toolStripStatusInSlip");
            // 
            // toolStripStatusWitsSerialSend
            // 
            this.toolStripStatusWitsSerialSend.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripStatusWitsSerialSend.BackgroundImage = global::BWNSLWDSurface.Properties.Resources.lan_port_checkmark;
            resources.ApplyResources(this.toolStripStatusWitsSerialSend, "toolStripStatusWitsSerialSend");
            this.toolStripStatusWitsSerialSend.Name = "toolStripStatusWitsSerialSend";
            // 
            // toolStripStatusWitsTcpIPSend
            // 
            this.toolStripStatusWitsTcpIPSend.BackgroundImage = global::BWNSLWDSurface.Properties.Resources.ip_checkmark;
            resources.ApplyResources(this.toolStripStatusWitsTcpIPSend, "toolStripStatusWitsTcpIPSend");
            this.toolStripStatusWitsTcpIPSend.Name = "toolStripStatusWitsTcpIPSend";
            // 
            // contextMenuStripPlotProperty
            // 
            this.contextMenuStripPlotProperty.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotPropertyToolStripMenuItem});
            this.contextMenuStripPlotProperty.Name = "contextMenuStrip1";
            resources.ApplyResources(this.contextMenuStripPlotProperty, "contextMenuStripPlotProperty");
            // 
            // plotPropertyToolStripMenuItem
            // 
            this.plotPropertyToolStripMenuItem.Name = "plotPropertyToolStripMenuItem";
            resources.ApplyResources(this.plotPropertyToolStripMenuItem, "plotPropertyToolStripMenuItem");
            this.plotPropertyToolStripMenuItem.Click += new System.EventHandler(this.plotPropertyToolStripMenuItem_Click);
            // 
            // menuStripMain
            // 
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            resources.ApplyResources(this.menuStripMain, "menuStripMain");
            this.menuStripMain.Name = "menuStripMain";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.toolStripSeparator2,
            this.exportRealtimeDataToolStripMenuItem,
            this.exportMemoryDataToolStripMenuItem,
            this.exportTimeDepthCurveToolStripMenuItem,
            this.toolStripSeparator4,
            this.importRealtimeDataToolStripMenuItem,
            this.importMemoryDataToolStripMenuItem,
            this.importTimeDepthCurveToolStripMenuItem,
            this.toolStripSeparator3,
            this.exportToLASFileToolStripMenuItem,
            this.logPrintToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            resources.ApplyResources(this.fileToolStripMenuItem, "fileToolStripMenuItem");
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            resources.ApplyResources(this.newToolStripMenuItem, "newToolStripMenuItem");
            this.newToolStripMenuItem.Click += new System.EventHandler(this.OnNewProject);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            resources.ApplyResources(this.openToolStripMenuItem, "openToolStripMenuItem");
            this.openToolStripMenuItem.Click += new System.EventHandler(this.OnOpenProject);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            resources.ApplyResources(this.saveToolStripMenuItem, "saveToolStripMenuItem");
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.OnSaveProject);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
            // 
            // exportRealtimeDataToolStripMenuItem
            // 
            this.exportRealtimeDataToolStripMenuItem.Name = "exportRealtimeDataToolStripMenuItem";
            resources.ApplyResources(this.exportRealtimeDataToolStripMenuItem, "exportRealtimeDataToolStripMenuItem");
            this.exportRealtimeDataToolStripMenuItem.Click += new System.EventHandler(this.exportRealtimeDataToolStripMenuItem_Click);
            // 
            // exportMemoryDataToolStripMenuItem
            // 
            this.exportMemoryDataToolStripMenuItem.Name = "exportMemoryDataToolStripMenuItem";
            resources.ApplyResources(this.exportMemoryDataToolStripMenuItem, "exportMemoryDataToolStripMenuItem");
            this.exportMemoryDataToolStripMenuItem.Click += new System.EventHandler(this.exportMemoryDataToolStripMenuItem_Click);
            // 
            // exportTimeDepthCurveToolStripMenuItem
            // 
            this.exportTimeDepthCurveToolStripMenuItem.Name = "exportTimeDepthCurveToolStripMenuItem";
            resources.ApplyResources(this.exportTimeDepthCurveToolStripMenuItem, "exportTimeDepthCurveToolStripMenuItem");
            this.exportTimeDepthCurveToolStripMenuItem.Click += new System.EventHandler(this.exportTimeDepthCurveToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            resources.ApplyResources(this.toolStripSeparator4, "toolStripSeparator4");
            // 
            // importRealtimeDataToolStripMenuItem
            // 
            this.importRealtimeDataToolStripMenuItem.Name = "importRealtimeDataToolStripMenuItem";
            resources.ApplyResources(this.importRealtimeDataToolStripMenuItem, "importRealtimeDataToolStripMenuItem");
            this.importRealtimeDataToolStripMenuItem.Click += new System.EventHandler(this.importRealtimeDataToolStripMenuItem_Click);
            // 
            // importMemoryDataToolStripMenuItem
            // 
            this.importMemoryDataToolStripMenuItem.Name = "importMemoryDataToolStripMenuItem";
            resources.ApplyResources(this.importMemoryDataToolStripMenuItem, "importMemoryDataToolStripMenuItem");
            this.importMemoryDataToolStripMenuItem.Click += new System.EventHandler(this.importMemoryDataToolStripMenuItem_Click);
            // 
            // importTimeDepthCurveToolStripMenuItem
            // 
            this.importTimeDepthCurveToolStripMenuItem.Name = "importTimeDepthCurveToolStripMenuItem";
            resources.ApplyResources(this.importTimeDepthCurveToolStripMenuItem, "importTimeDepthCurveToolStripMenuItem");
            this.importTimeDepthCurveToolStripMenuItem.Click += new System.EventHandler(this.importTimeDepthCurveToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            resources.ApplyResources(this.toolStripSeparator3, "toolStripSeparator3");
            // 
            // exportToLASFileToolStripMenuItem
            // 
            this.exportToLASFileToolStripMenuItem.Name = "exportToLASFileToolStripMenuItem";
            resources.ApplyResources(this.exportToLASFileToolStripMenuItem, "exportToLASFileToolStripMenuItem");
            this.exportToLASFileToolStripMenuItem.Click += new System.EventHandler(this.exportToLASFileToolStripMenuItem_Click);
            // 
            // logPrintToolStripMenuItem
            // 
            this.logPrintToolStripMenuItem.Name = "logPrintToolStripMenuItem";
            resources.ApplyResources(this.logPrintToolStripMenuItem, "logPrintToolStripMenuItem");
            this.logPrintToolStripMenuItem.Click += new System.EventHandler(this.logPrintToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.projectSettingsToolStripMenuItem,
            this.decodeSettingsToolStripMenuItem,
            this.editDataFilesToolStripMenuItem,
            this.toolStripSeparator1,
            this.dataProcessingToolStripMenuItem,
            this.processResistivityDataToolStripMenuItem,
            this.reProcessGammaDataToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            resources.ApplyResources(this.editToolStripMenuItem, "editToolStripMenuItem");
            // 
            // projectSettingsToolStripMenuItem
            // 
            this.projectSettingsToolStripMenuItem.Name = "projectSettingsToolStripMenuItem";
            resources.ApplyResources(this.projectSettingsToolStripMenuItem, "projectSettingsToolStripMenuItem");
            this.projectSettingsToolStripMenuItem.Click += new System.EventHandler(this.projectSettingsToolStripMenuItem_Click);
            // 
            // decodeSettingsToolStripMenuItem
            // 
            this.decodeSettingsToolStripMenuItem.Name = "decodeSettingsToolStripMenuItem";
            resources.ApplyResources(this.decodeSettingsToolStripMenuItem, "decodeSettingsToolStripMenuItem");
            this.decodeSettingsToolStripMenuItem.Click += new System.EventHandler(this.decodeSettingsToolStripMenuItem_Click);
            // 
            // editDataFilesToolStripMenuItem
            // 
            this.editDataFilesToolStripMenuItem.Name = "editDataFilesToolStripMenuItem";
            resources.ApplyResources(this.editDataFilesToolStripMenuItem, "editDataFilesToolStripMenuItem");
            this.editDataFilesToolStripMenuItem.Click += new System.EventHandler(this.editDataFilesToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            // 
            // dataProcessingToolStripMenuItem
            // 
            this.dataProcessingToolStripMenuItem.Name = "dataProcessingToolStripMenuItem";
            resources.ApplyResources(this.dataProcessingToolStripMenuItem, "dataProcessingToolStripMenuItem");
            this.dataProcessingToolStripMenuItem.Click += new System.EventHandler(this.dataProcessingToolStripMenuItem_Click);
            // 
            // processResistivityDataToolStripMenuItem
            // 
            this.processResistivityDataToolStripMenuItem.Name = "processResistivityDataToolStripMenuItem";
            resources.ApplyResources(this.processResistivityDataToolStripMenuItem, "processResistivityDataToolStripMenuItem");
            this.processResistivityDataToolStripMenuItem.Click += new System.EventHandler(this.processResistivityDataToolStripMenuItem_Click);
            // 
            // reProcessGammaDataToolStripMenuItem
            // 
            this.reProcessGammaDataToolStripMenuItem.Name = "reProcessGammaDataToolStripMenuItem";
            resources.ApplyResources(this.reProcessGammaDataToolStripMenuItem, "reProcessGammaDataToolStripMenuItem");
            this.reProcessGammaDataToolStripMenuItem.Click += new System.EventHandler(this.reProcessGammaDataToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fullViewToolStripMenuItem,
            this.drillingMonitorToolStripMenuItem,
            this.directionalResistivityToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            resources.ApplyResources(this.viewToolStripMenuItem, "viewToolStripMenuItem");
            // 
            // fullViewToolStripMenuItem
            // 
            this.fullViewToolStripMenuItem.Name = "fullViewToolStripMenuItem";
            resources.ApplyResources(this.fullViewToolStripMenuItem, "fullViewToolStripMenuItem");
            this.fullViewToolStripMenuItem.Click += new System.EventHandler(this.fullViewToolStripMenuItem_Click);
            // 
            // drillingMonitorToolStripMenuItem
            // 
            this.drillingMonitorToolStripMenuItem.Name = "drillingMonitorToolStripMenuItem";
            resources.ApplyResources(this.drillingMonitorToolStripMenuItem, "drillingMonitorToolStripMenuItem");
            // 
            // directionalResistivityToolStripMenuItem
            // 
            this.directionalResistivityToolStripMenuItem.Name = "directionalResistivityToolStripMenuItem";
            resources.ApplyResources(this.directionalResistivityToolStripMenuItem, "directionalResistivityToolStripMenuItem");
            this.directionalResistivityToolStripMenuItem.Click += new System.EventHandler(this.directionalResistivityToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.memoryProcessToolStripMenuItem,
            this.surveyToolStripMenuItem,
            this.witsSettingsToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            resources.ApplyResources(this.toolsToolStripMenuItem, "toolsToolStripMenuItem");
            // 
            // memoryProcessToolStripMenuItem
            // 
            this.memoryProcessToolStripMenuItem.Name = "memoryProcessToolStripMenuItem";
            resources.ApplyResources(this.memoryProcessToolStripMenuItem, "memoryProcessToolStripMenuItem");
            this.memoryProcessToolStripMenuItem.Click += new System.EventHandler(this.memoryProcessToolStripMenuItem_Click);
            // 
            // surveyToolStripMenuItem
            // 
            this.surveyToolStripMenuItem.Name = "surveyToolStripMenuItem";
            resources.ApplyResources(this.surveyToolStripMenuItem, "surveyToolStripMenuItem");
            this.surveyToolStripMenuItem.Click += new System.EventHandler(this.surveyToolStripMenuItem_Click);
            // 
            // witsSettingsToolStripMenuItem
            // 
            this.witsSettingsToolStripMenuItem.Name = "witsSettingsToolStripMenuItem";
            resources.ApplyResources(this.witsSettingsToolStripMenuItem, "witsSettingsToolStripMenuItem");
            this.witsSettingsToolStripMenuItem.Click += new System.EventHandler(this.witsSettingsToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.resistivityCalibrationToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            resources.ApplyResources(this.helpToolStripMenuItem, "helpToolStripMenuItem");
            // 
            // resistivityCalibrationToolStripMenuItem
            // 
            this.resistivityCalibrationToolStripMenuItem.Name = "resistivityCalibrationToolStripMenuItem";
            resources.ApplyResources(this.resistivityCalibrationToolStripMenuItem, "resistivityCalibrationToolStripMenuItem");
            this.resistivityCalibrationToolStripMenuItem.Click += new System.EventHandler(this.resistivityCalibrationToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            resources.ApplyResources(this.aboutToolStripMenuItem, "aboutToolStripMenuItem");
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // contextMenuStripManualDecode
            // 
            this.contextMenuStripManualDecode.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manualDecodeFidToolStripMenuItem});
            this.contextMenuStripManualDecode.Name = "contextMenuStripManualDecode";
            resources.ApplyResources(this.contextMenuStripManualDecode, "contextMenuStripManualDecode");
            // 
            // manualDecodeFidToolStripMenuItem
            // 
            this.manualDecodeFidToolStripMenuItem.Name = "manualDecodeFidToolStripMenuItem";
            resources.ApplyResources(this.manualDecodeFidToolStripMenuItem, "manualDecodeFidToolStripMenuItem");
            this.manualDecodeFidToolStripMenuItem.Click += new System.EventHandler(this.manualDecodeFidToolStripMenuItem_Click);
            // 
            // tabPageDataView
            // 
            this.tabPageDataView.Controls.Add(this.splitContainerDataGraphView);
            resources.ApplyResources(this.tabPageDataView, "tabPageDataView");
            this.tabPageDataView.Name = "tabPageDataView";
            this.tabPageDataView.UseVisualStyleBackColor = true;
            this.tabPageDataView.Enter += new System.EventHandler(this.tabPageDataView_Enter);
            // 
            // tabPageDecode
            // 
            this.tabPageDecode.Controls.Add(this.splitContainerDecodeRealtime);
            resources.ApplyResources(this.tabPageDecode, "tabPageDecode");
            this.tabPageDecode.Name = "tabPageDecode";
            this.tabPageDecode.UseVisualStyleBackColor = true;
            this.tabPageDecode.Enter += new System.EventHandler(this.tabPageDecode_Enter);
            // 
            // tabControlSurface
            // 
            this.tabControlSurface.ContextMenuStrip = this.contextMenuStripPlotProperty;
            this.tabControlSurface.Controls.Add(this.tabPageDecode);
            this.tabControlSurface.Controls.Add(this.tabPageDataView);
            resources.ApplyResources(this.tabControlSurface, "tabControlSurface");
            this.tabControlSurface.Name = "tabControlSurface";
            this.tabControlSurface.SelectedIndex = 0;
            this.tabControlSurface.KeyUp += new System.Windows.Forms.KeyEventHandler(this.tabControlSurface_KeyUp);
            // 
            // timerAutoSave
            // 
            this.timerAutoSave.Enabled = true;
            this.timerAutoSave.Interval = 300000;
            this.timerAutoSave.Tick += new System.EventHandler(this.timerAutoSave_Tick);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 115200;
            this.serialPort1.ReadTimeout = 500;
            this.serialPort1.WriteTimeout = 500;
            // 
            // BWLWDSurface
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.tabControlSurface);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStripMain);
            this.Name = "BWLWDSurface";
            this.Load += new System.EventHandler(this.BWLWDSurface_Load);
            this.splitContainerDataGraphView.Panel1.ResumeLayout(false);
            this.splitContainerDataGraphView.ResumeLayout(false);
            this.splitContainerDataView.Panel1.ResumeLayout(false);
            this.splitContainerDataView.Panel2.ResumeLayout(false);
            this.splitContainerDataView.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProjectData)).EndInit();
            this.splitContainerDecode.Panel2.ResumeLayout(false);
            this.splitContainerDecode.ResumeLayout(false);
            this.splitContainerResult.Panel1.ResumeLayout(false);
            this.splitContainerResult.Panel2.ResumeLayout(false);
            this.splitContainerResult.Panel2.PerformLayout();
            this.splitContainerResult.ResumeLayout(false);
            this.splitContainerDecodeRealtime.Panel1.ResumeLayout(false);
            this.splitContainerDecodeRealtime.Panel2.ResumeLayout(false);
            this.splitContainerDecodeRealtime.ResumeLayout(false);
            this.splitContainerRealtime.Panel1.ResumeLayout(false);
            this.splitContainerRealtime.Panel1.PerformLayout();
            this.splitContainerRealtime.Panel2.ResumeLayout(false);
            this.splitContainerRealtime.Panel2.PerformLayout();
            this.splitContainerRealtime.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.groupBoxCurrentData.ResumeLayout(false);
            this.groupBoxCurrentData.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.contextMenuStripPlotProperty.ResumeLayout(false);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.contextMenuStripManualDecode.ResumeLayout(false);
            this.tabPageDataView.ResumeLayout(false);
            this.tabPageDecode.ResumeLayout(false);
            this.tabControlSurface.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem projectSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem decodeSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editDataFilesToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripPlotProperty;
        private System.Windows.Forms.ToolStripMenuItem plotPropertyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem memoryProcessToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fullViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem drillingMonitorToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripManualDecode;
        private System.Windows.Forms.ToolStripMenuItem manualDecodeFidToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.TabPage tabPageDataView;
        private System.Windows.Forms.SplitContainer splitContainerDataGraphView;
        private System.Windows.Forms.SplitContainer splitContainerDataView;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.TreeView treeViewProjectData;
        private System.Windows.Forms.TabPage tabPageDecode;
        private System.Windows.Forms.SplitContainer splitContainerDecode;
        private System.Windows.Forms.SplitContainer splitContainerResult;
        private System.Windows.Forms.ListView listViewDecodeResults;
        private System.Windows.Forms.ColumnHeader columnHeaderTime;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderValue;
        private System.Windows.Forms.ColumnHeader columnHeaderParity;
        private System.Windows.Forms.ColumnHeader columnHeaderQuality;
        private System.Windows.Forms.ColumnHeader columnHeaderMinN;
        private System.Windows.Forms.ColumnHeader columnHeaderLocations;
        private System.Windows.Forms.ColumnHeader columnHeaderRawValue;
        private System.Windows.Forms.ColumnHeader columnHeaderBitStream;
        private System.Windows.Forms.ColumnHeader columnHeaderOffsets;
        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.TabControl tabControlSurface;
        private System.Windows.Forms.Timer timerAutoSave;
        private System.Windows.Forms.ToolStripMenuItem exportRealtimeDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportMemoryDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resistivityCalibrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importRealtimeDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importMemoryDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportToLASFileToolStripMenuItem;
        private BWNSUtility.BWDataGridView dataGridViewProjectData;
        private System.Windows.Forms.CheckBox checkBoxAutoScroll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem dataProcessingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem processResistivityDataToolStripMenuItem;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.CheckBox checkBoxDateTime;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusXY;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusPulseHeight;
        private System.Windows.Forms.ToolStripMenuItem exportTimeDepthCurveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importTimeDepthCurveToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem surveyToolStripMenuItem;
        private System.Windows.Forms.CheckBox checkBoxTvd;
        private System.Windows.Forms.ToolStripMenuItem witsSettingsToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainerDecodeRealtime;
        private System.Windows.Forms.SplitContainer splitContainerRealtime;
        private System.Windows.Forms.TextBox textBoxEncoderCounts;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxStandPipeVolts;
        private System.Windows.Forms.Label labelStandPipeValue;
        private System.Windows.Forms.Label labelEncoderCounts;
        private System.Windows.Forms.TextBox textBoxHookloadVolts;
        private System.Windows.Forms.Label labelStandPipeVolts;
        private System.Windows.Forms.Label labelHookloadValue;
        private System.Windows.Forms.Label labelBlockHeightValue;
        private System.Windows.Forms.TextBox textBoxBlockHeightValue;
        private System.Windows.Forms.TextBox textBoxHookloadValue;
        private System.Windows.Forms.Label labelHookloadVolts;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxStandPipeValue;
        private System.Windows.Forms.GroupBox groupBoxCurrentData;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.TextBox textBoxROP;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.TextBox textBoxRTResCurve2_BC;
        private System.Windows.Forms.Label labelRTResCurve2_BC;
        private System.Windows.Forms.TextBox textBoxRTResCurve1_BC;
        private System.Windows.Forms.Label labelRTResCurve1_BC;
        private System.Windows.Forms.TextBox textBoxRTResCurve2_CT;
        private System.Windows.Forms.Label labelRTResCurve2_CT;
        private System.Windows.Forms.TextBox textBoxRTResCurve1_CT;
        private System.Windows.Forms.Label labelRTResCurve1_CT;
        private System.Windows.Forms.TextBox textBoxGA;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox textBoxRTResCurve2;
        private System.Windows.Forms.Label labelRTResCurve2;
        private System.Windows.Forms.TextBox textBoxRTResCurve1;
        private System.Windows.Forms.Label labelRTResCurve1;
        private System.Windows.Forms.TextBox textBoxDIP;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox textBoxMTF;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox textBoxHTF;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox textBoxAzi;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox textBoxInc;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBoxTemp;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBoxRPM;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBoxBlockPos;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxBitMD;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxMD;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxDIP_Calc;
        private System.Windows.Forms.TextBox textBoxTMF_Calc;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.TextBox textBoxTGF_Calc;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.TextBox textBoxMTF_Calc;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox textBoxHTF_Calc;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.TextBox textBoxAzi_Calc;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.TextBox textBoxInc_Calc;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox textBoxHZ;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.TextBox textBoxHY;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox textBoxGX;
        private System.Windows.Forms.TextBox textBoxHX;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox textBoxGY;
        private System.Windows.Forms.TextBox textBoxGZ;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label labelBitMD;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label labelMD;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label labelPP;
        private System.Windows.Forms.Label labelAzi;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label labelInc;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textBoxMsg;
        private System.Windows.Forms.Button buttonPauseRealtime;
        private System.Windows.Forms.Button buttonStopRealtime;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSend;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusReceive;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusInSlip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusDrilling;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSpace;
        private System.Windows.Forms.Timer timer1;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button buttonSetupStandPipe;
        private System.Windows.Forms.Button buttonSetupHookload;
        private System.Windows.Forms.Button buttonSetupBlockHeight;
        private System.Windows.Forms.Button buttonDrillingMonitor;
        private System.Windows.Forms.ToolStripMenuItem logPrintToolStripMenuItem;
        private System.Windows.Forms.Button buttonStartRealtime;
        private System.Windows.Forms.Button buttonCommunication;
        private System.Windows.Forms.CheckBox checkBoxEnforeDrilling;
        private System.Windows.Forms.Button buttonSetupInitialDepths;
        private System.Windows.Forms.Button buttonSetupCurrentDepth;
        private System.Windows.Forms.CheckBox checkBoxEnableSimulation;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ToolStripMenuItem directionalResistivityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reProcessGammaDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusWitsSerialSend;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusWitsTcpIPSend;
    }
}

