namespace PFNSPZS
{
    partial class PFPZSMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PFPZSMainForm));
            this.contextMenuGraphProperty = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.plotPropertyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewPropertyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuAddRemove = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageStatus = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.textBoxPseudoEnd = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBoxPseudoStart = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBoxActualTieInTvd = new System.Windows.Forms.TextBox();
            this.textBoxActualTieInEast = new System.Windows.Forms.TextBox();
            this.textBoxActualTieInNorth = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.textBoxSrcTieInTvd = new System.Windows.Forms.TextBox();
            this.textBoxSrcTieInEast = new System.Windows.Forms.TextBox();
            this.textBoxSrcTieInNorth = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.textBoxActualTvd = new System.Windows.Forms.TextBox();
            this.textBoxGeoTvd = new System.Windows.Forms.TextBox();
            this.textBoxActualEast = new System.Windows.Forms.TextBox();
            this.textBoxGeoEast = new System.Windows.Forms.TextBox();
            this.textBoxActualNorth = new System.Windows.Forms.TextBox();
            this.textBoxGeoNorth = new System.Windows.Forms.TextBox();
            this.textBoxGeographicOrigin = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.textBoxSourceTvd = new System.Windows.Forms.TextBox();
            this.textBoxSourceEast = new System.Windows.Forms.TextBox();
            this.textBoxSourceNorth = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxNumOfBeds = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.pfFileTextBoxGeology = new PFNSUtility.PFFileTextBox();
            this.PictureLogo = new System.Windows.Forms.PictureBox();
            this.groupBoxUnit = new System.Windows.Forms.GroupBox();
            this.comboBoxSonicUnit = new System.Windows.Forms.ComboBox();
            this.comboBoxDistanceUnit = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.textBoxActualSurveyFile = new PFNSUtility.PFFileTextBox();
            this.textBoxSourceSurveyFile = new PFNSUtility.PFFileTextBox();
            this.textBoxConfigFileFullName = new PFNSUtility.PFFileTextBox();
            this.textBoxProject = new System.Windows.Forms.TextBox();
            this.textBoxActualDB = new PFNSUtility.PFFileTextBox();
            this.textBoxSourceDB = new PFNSUtility.PFFileTextBox();
            this.textBoxModelDB = new PFNSUtility.PFFileTextBox();
            this.labelActualSurvey = new System.Windows.Forms.Label();
            this.labelSourceSurvey = new System.Windows.Forms.Label();
            this.buttonLoadSourceSurvey = new System.Windows.Forms.Button();
            this.buttonLoadActualSurvey = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.listBoxOtherWells = new System.Windows.Forms.ListBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonActualDB = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonSourceDB = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonModelDB = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPagePZS = new System.Windows.Forms.TabPage();
            this.statusStripPZSView = new System.Windows.Forms.StatusStrip();
            this.PZSViewStatusViewType = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusMouseMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusMD = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusTVD = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusRVD = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusSrcMD = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusX = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusY = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusSurvey = new System.Windows.Forms.ToolStripStatusLabel();
            this.PZSViewStatusDipCalc = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusDebug = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabPage3D = new System.Windows.Forms.TabPage();
            this.pfOpenGLCtrl1 = new PFNSOpenGL.PFOpenGLCtrl();
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.importGeologyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportGeologyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importGeoModToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportGeoModToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importMarkerBedsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportMarkerBedsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.importTargetsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportTargetsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.saveAsImageFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparatorStartRecentProject = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparatorEndRecentProject = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editWeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editBedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editTargetToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.selectTstCurveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectReferenceBedsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.specifyHoleSizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.specifyToolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.plotTemplatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graphTemplatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.sourceDatabaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sourceSurveyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actualDatabaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actualSurveyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.primaryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tripleComboToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifiedFullViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quadComboToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modelQuadComboToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gammaDirectionalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userDefinePlotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fullViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modelResisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modelGammaLargeResisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modelGammaSmallResisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resisOnlyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gammaResisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enhancedFullViewLargeRTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enhancedFullViewLargeGammaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imagePlotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fullViewToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.calculateWellPathToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectCurvesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.processingMessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            this.mapViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.threeDViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mouseModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.noneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zoomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.movePlotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.selectTargetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addTargetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adjustTargetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adjustTargetInclinationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteTargetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.selectBedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addMarkerBedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formatBedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.selectGMPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addGMPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moveGMPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteGMPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifyFaultToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifyBedDipToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dipAsRegionalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zeroFaultToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.undoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toggleChangesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteAllGMPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.setFixedRVDLocationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vectorModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resistivityCalculationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importHeaderIntoModelDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewDebugFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewTallyFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.licenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStripMainForm = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.dipPickingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuGraphProperty.SuspendLayout();
            this.contextMenuAddRemove.SuspendLayout();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPageStatus.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureLogo)).BeginInit();
            this.groupBoxUnit.SuspendLayout();
            this.tabPagePZS.SuspendLayout();
            this.statusStripPZSView.SuspendLayout();
            this.tabPage3D.SuspendLayout();
            this.mainMenu.SuspendLayout();
            this.statusStripMainForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuGraphProperty
            // 
            this.contextMenuGraphProperty.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotPropertyToolStripMenuItem,
            this.viewPropertyToolStripMenuItem});
            this.contextMenuGraphProperty.Name = "contextMenuStrip1";
            this.contextMenuGraphProperty.Size = new System.Drawing.Size(164, 48);
            this.contextMenuGraphProperty.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuGraphProperty_Opening);
            this.contextMenuGraphProperty.Closing += new System.Windows.Forms.ToolStripDropDownClosingEventHandler(this.contextMenuGraphProperty_Closing);
            // 
            // plotPropertyToolStripMenuItem
            // 
            this.plotPropertyToolStripMenuItem.Name = "plotPropertyToolStripMenuItem";
            this.plotPropertyToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
            this.plotPropertyToolStripMenuItem.Text = "Plot Property ...";
            this.plotPropertyToolStripMenuItem.Click += new System.EventHandler(this.OnShowPlotSettingDialog);
            // 
            // viewPropertyToolStripMenuItem
            // 
            this.viewPropertyToolStripMenuItem.Name = "viewPropertyToolStripMenuItem";
            this.viewPropertyToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
            this.viewPropertyToolStripMenuItem.Text = "Graph Property ...";
            this.viewPropertyToolStripMenuItem.Click += new System.EventHandler(this.OnShowViewPropertyDialog);
            // 
            // contextMenuAddRemove
            // 
            this.contextMenuAddRemove.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem,
            this.removeToolStripMenuItem});
            this.contextMenuAddRemove.Name = "contextMenuStripAddDelete";
            this.contextMenuAddRemove.Size = new System.Drawing.Size(114, 48);
            // 
            // addToolStripMenuItem
            // 
            this.addToolStripMenuItem.Name = "addToolStripMenuItem";
            this.addToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
            this.addToolStripMenuItem.Text = "Add ...";
            this.addToolStripMenuItem.Click += new System.EventHandler(this.OnAddWellToOtherWells);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
            this.removeToolStripMenuItem.Text = "Remove";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.OnRemoveWellFromOtherWells);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 5000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabControl1);
            this.splitContainer1.Panel1.Controls.Add(this.mainMenu);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.statusStripMainForm);
            this.splitContainer1.Size = new System.Drawing.Size(891, 779);
            this.splitContainer1.SplitterDistance = 750;
            this.splitContainer1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageStatus);
            this.tabControl1.Controls.Add(this.tabPagePZS);
            this.tabControl1.Controls.Add(this.tabPage3D);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 24);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(891, 726);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Visible = false;
            this.tabControl1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.tabPagePZS_KeyUp);
            this.tabControl1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tabPagePZS_KeyDown);
            // 
            // tabPageStatus
            // 
            this.tabPageStatus.Controls.Add(this.groupBox1);
            this.tabPageStatus.Controls.Add(this.label10);
            this.tabPageStatus.Controls.Add(this.textBoxActualSurveyFile);
            this.tabPageStatus.Controls.Add(this.textBoxSourceSurveyFile);
            this.tabPageStatus.Controls.Add(this.textBoxConfigFileFullName);
            this.tabPageStatus.Controls.Add(this.textBoxProject);
            this.tabPageStatus.Controls.Add(this.textBoxActualDB);
            this.tabPageStatus.Controls.Add(this.textBoxSourceDB);
            this.tabPageStatus.Controls.Add(this.textBoxModelDB);
            this.tabPageStatus.Controls.Add(this.labelActualSurvey);
            this.tabPageStatus.Controls.Add(this.labelSourceSurvey);
            this.tabPageStatus.Controls.Add(this.buttonLoadSourceSurvey);
            this.tabPageStatus.Controls.Add(this.buttonLoadActualSurvey);
            this.tabPageStatus.Controls.Add(this.label9);
            this.tabPageStatus.Controls.Add(this.listBoxOtherWells);
            this.tabPageStatus.Controls.Add(this.label8);
            this.tabPageStatus.Controls.Add(this.label4);
            this.tabPageStatus.Controls.Add(this.buttonActualDB);
            this.tabPageStatus.Controls.Add(this.label3);
            this.tabPageStatus.Controls.Add(this.buttonSourceDB);
            this.tabPageStatus.Controls.Add(this.label2);
            this.tabPageStatus.Controls.Add(this.buttonModelDB);
            this.tabPageStatus.Controls.Add(this.label1);
            this.tabPageStatus.Location = new System.Drawing.Point(4, 22);
            this.tabPageStatus.Name = "tabPageStatus";
            this.tabPageStatus.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStatus.Size = new System.Drawing.Size(883, 700);
            this.tabPageStatus.TabIndex = 0;
            this.tabPageStatus.Text = "Setup Status";
            this.tabPageStatus.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.PictureLogo);
            this.groupBox1.Controls.Add(this.groupBoxUnit);
            this.groupBox1.Location = new System.Drawing.Point(7, 304);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(868, 394);
            this.groupBox1.TabIndex = 37;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Project Summary";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.textBox2);
            this.groupBox4.Controls.Add(this.label24);
            this.groupBox4.Controls.Add(this.label23);
            this.groupBox4.Controls.Add(this.textBox1);
            this.groupBox4.Controls.Add(this.label22);
            this.groupBox4.Controls.Add(this.textBoxPseudoEnd);
            this.groupBox4.Controls.Add(this.label14);
            this.groupBox4.Controls.Add(this.textBoxPseudoStart);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Location = new System.Drawing.Point(573, 31);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(232, 256);
            this.groupBox4.TabIndex = 39;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Calculation Parameters";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(117, 163);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 9;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(31, 166);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(32, 13);
            this.label24.TabIndex = 8;
            this.label24.Text = "Step:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(6, 142);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(65, 13);
            this.label23.TabIndex = 7;
            this.label23.Text = "Resistivity";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(117, 105);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 6;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(31, 108);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(32, 13);
            this.label22.TabIndex = 5;
            this.label22.Text = "Step:";
            // 
            // textBoxPseudoEnd
            // 
            this.textBoxPseudoEnd.Location = new System.Drawing.Point(117, 78);
            this.textBoxPseudoEnd.Name = "textBoxPseudoEnd";
            this.textBoxPseudoEnd.ReadOnly = true;
            this.textBoxPseudoEnd.Size = new System.Drawing.Size(100, 20);
            this.textBoxPseudoEnd.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(31, 81);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(59, 13);
            this.label14.TabIndex = 3;
            this.label14.Text = "End depth:";
            // 
            // textBoxPseudoStart
            // 
            this.textBoxPseudoStart.Location = new System.Drawing.Point(117, 50);
            this.textBoxPseudoStart.Name = "textBoxPseudoStart";
            this.textBoxPseudoStart.ReadOnly = true;
            this.textBoxPseudoStart.Size = new System.Drawing.Size(100, 20);
            this.textBoxPseudoStart.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(31, 53);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(62, 13);
            this.label13.TabIndex = 1;
            this.label13.Text = "Start depth:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 26);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Pseudolog";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textBoxActualTieInTvd);
            this.groupBox3.Controls.Add(this.textBoxActualTieInEast);
            this.groupBox3.Controls.Add(this.textBoxActualTieInNorth);
            this.groupBox3.Controls.Add(this.label26);
            this.groupBox3.Controls.Add(this.textBoxSrcTieInTvd);
            this.groupBox3.Controls.Add(this.textBoxSrcTieInEast);
            this.groupBox3.Controls.Add(this.textBoxSrcTieInNorth);
            this.groupBox3.Controls.Add(this.label27);
            this.groupBox3.Controls.Add(this.label25);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.textBoxActualTvd);
            this.groupBox3.Controls.Add(this.textBoxGeoTvd);
            this.groupBox3.Controls.Add(this.textBoxActualEast);
            this.groupBox3.Controls.Add(this.textBoxGeoEast);
            this.groupBox3.Controls.Add(this.textBoxActualNorth);
            this.groupBox3.Controls.Add(this.textBoxGeoNorth);
            this.groupBox3.Controls.Add(this.textBoxGeographicOrigin);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.textBoxSourceTvd);
            this.groupBox3.Controls.Add(this.textBoxSourceEast);
            this.groupBox3.Controls.Add(this.textBoxSourceNorth);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Location = new System.Drawing.Point(6, 31);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(520, 256);
            this.groupBox3.TabIndex = 38;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Locations";
            // 
            // textBoxActualTieInTvd
            // 
            this.textBoxActualTieInTvd.Location = new System.Drawing.Point(320, 224);
            this.textBoxActualTieInTvd.Name = "textBoxActualTieInTvd";
            this.textBoxActualTieInTvd.ReadOnly = true;
            this.textBoxActualTieInTvd.Size = new System.Drawing.Size(100, 20);
            this.textBoxActualTieInTvd.TabIndex = 45;
            // 
            // textBoxActualTieInEast
            // 
            this.textBoxActualTieInEast.Location = new System.Drawing.Point(214, 224);
            this.textBoxActualTieInEast.Name = "textBoxActualTieInEast";
            this.textBoxActualTieInEast.ReadOnly = true;
            this.textBoxActualTieInEast.Size = new System.Drawing.Size(100, 20);
            this.textBoxActualTieInEast.TabIndex = 44;
            // 
            // textBoxActualTieInNorth
            // 
            this.textBoxActualTieInNorth.Location = new System.Drawing.Point(108, 224);
            this.textBoxActualTieInNorth.Name = "textBoxActualTieInNorth";
            this.textBoxActualTieInNorth.ReadOnly = true;
            this.textBoxActualTieInNorth.Size = new System.Drawing.Size(100, 20);
            this.textBoxActualTieInNorth.TabIndex = 43;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(18, 227);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(61, 13);
            this.label26.TabIndex = 42;
            this.label26.Text = "Actual well:";
            // 
            // textBoxSrcTieInTvd
            // 
            this.textBoxSrcTieInTvd.Location = new System.Drawing.Point(320, 198);
            this.textBoxSrcTieInTvd.Name = "textBoxSrcTieInTvd";
            this.textBoxSrcTieInTvd.ReadOnly = true;
            this.textBoxSrcTieInTvd.Size = new System.Drawing.Size(100, 20);
            this.textBoxSrcTieInTvd.TabIndex = 41;
            // 
            // textBoxSrcTieInEast
            // 
            this.textBoxSrcTieInEast.Location = new System.Drawing.Point(214, 198);
            this.textBoxSrcTieInEast.Name = "textBoxSrcTieInEast";
            this.textBoxSrcTieInEast.ReadOnly = true;
            this.textBoxSrcTieInEast.Size = new System.Drawing.Size(100, 20);
            this.textBoxSrcTieInEast.TabIndex = 40;
            // 
            // textBoxSrcTieInNorth
            // 
            this.textBoxSrcTieInNorth.Location = new System.Drawing.Point(108, 198);
            this.textBoxSrcTieInNorth.Name = "textBoxSrcTieInNorth";
            this.textBoxSrcTieInNorth.ReadOnly = true;
            this.textBoxSrcTieInNorth.Size = new System.Drawing.Size(100, 20);
            this.textBoxSrcTieInNorth.TabIndex = 39;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(18, 203);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(65, 13);
            this.label27.TabIndex = 38;
            this.label27.Text = "Source well:";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(6, 180);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(39, 13);
            this.label25.TabIndex = 37;
            this.label25.Text = "Tie-in";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(18, 156);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(49, 13);
            this.label21.TabIndex = 25;
            this.label21.Text = "Geology:";
            // 
            // textBoxActualTvd
            // 
            this.textBoxActualTvd.Location = new System.Drawing.Point(320, 128);
            this.textBoxActualTvd.Name = "textBoxActualTvd";
            this.textBoxActualTvd.ReadOnly = true;
            this.textBoxActualTvd.Size = new System.Drawing.Size(100, 20);
            this.textBoxActualTvd.TabIndex = 23;
            // 
            // textBoxGeoTvd
            // 
            this.textBoxGeoTvd.Location = new System.Drawing.Point(320, 153);
            this.textBoxGeoTvd.Name = "textBoxGeoTvd";
            this.textBoxGeoTvd.ReadOnly = true;
            this.textBoxGeoTvd.Size = new System.Drawing.Size(100, 20);
            this.textBoxGeoTvd.TabIndex = 36;
            // 
            // textBoxActualEast
            // 
            this.textBoxActualEast.Location = new System.Drawing.Point(214, 128);
            this.textBoxActualEast.Name = "textBoxActualEast";
            this.textBoxActualEast.ReadOnly = true;
            this.textBoxActualEast.Size = new System.Drawing.Size(100, 20);
            this.textBoxActualEast.TabIndex = 22;
            // 
            // textBoxGeoEast
            // 
            this.textBoxGeoEast.Location = new System.Drawing.Point(214, 153);
            this.textBoxGeoEast.Name = "textBoxGeoEast";
            this.textBoxGeoEast.ReadOnly = true;
            this.textBoxGeoEast.Size = new System.Drawing.Size(100, 20);
            this.textBoxGeoEast.TabIndex = 35;
            // 
            // textBoxActualNorth
            // 
            this.textBoxActualNorth.Location = new System.Drawing.Point(108, 128);
            this.textBoxActualNorth.Name = "textBoxActualNorth";
            this.textBoxActualNorth.ReadOnly = true;
            this.textBoxActualNorth.Size = new System.Drawing.Size(100, 20);
            this.textBoxActualNorth.TabIndex = 21;
            // 
            // textBoxGeoNorth
            // 
            this.textBoxGeoNorth.Location = new System.Drawing.Point(108, 153);
            this.textBoxGeoNorth.Name = "textBoxGeoNorth";
            this.textBoxGeoNorth.ReadOnly = true;
            this.textBoxGeoNorth.Size = new System.Drawing.Size(100, 20);
            this.textBoxGeoNorth.TabIndex = 34;
            // 
            // textBoxGeographicOrigin
            // 
            this.textBoxGeographicOrigin.Location = new System.Drawing.Point(9, 54);
            this.textBoxGeographicOrigin.Name = "textBoxGeographicOrigin";
            this.textBoxGeographicOrigin.ReadOnly = true;
            this.textBoxGeographicOrigin.Size = new System.Drawing.Size(485, 20);
            this.textBoxGeographicOrigin.TabIndex = 24;
            this.textBoxGeographicOrigin.LostFocus += new System.EventHandler(this.textBoxGeographicOrigin_LostFocus);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(18, 131);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(61, 13);
            this.label16.TabIndex = 20;
            this.label16.Text = "Actual well:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(271, 13);
            this.label7.TabIndex = 23;
            this.label7.Text = "Description of model geographic location (origin of map):";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(317, 86);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(29, 13);
            this.label17.TabIndex = 19;
            this.label17.Text = "Tvd:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(211, 86);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(31, 13);
            this.label18.TabIndex = 18;
            this.label18.Text = "East:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(105, 86);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(36, 13);
            this.label19.TabIndex = 17;
            this.label19.Text = "North:";
            // 
            // textBoxSourceTvd
            // 
            this.textBoxSourceTvd.Location = new System.Drawing.Point(320, 102);
            this.textBoxSourceTvd.Name = "textBoxSourceTvd";
            this.textBoxSourceTvd.ReadOnly = true;
            this.textBoxSourceTvd.Size = new System.Drawing.Size(100, 20);
            this.textBoxSourceTvd.TabIndex = 16;
            // 
            // textBoxSourceEast
            // 
            this.textBoxSourceEast.Location = new System.Drawing.Point(214, 102);
            this.textBoxSourceEast.Name = "textBoxSourceEast";
            this.textBoxSourceEast.ReadOnly = true;
            this.textBoxSourceEast.Size = new System.Drawing.Size(100, 20);
            this.textBoxSourceEast.TabIndex = 15;
            // 
            // textBoxSourceNorth
            // 
            this.textBoxSourceNorth.Location = new System.Drawing.Point(108, 102);
            this.textBoxSourceNorth.Name = "textBoxSourceNorth";
            this.textBoxSourceNorth.ReadOnly = true;
            this.textBoxSourceNorth.Size = new System.Drawing.Size(100, 20);
            this.textBoxSourceNorth.TabIndex = 14;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(18, 107);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(65, 13);
            this.label20.TabIndex = 13;
            this.label20.Text = "Source well:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.textBoxNumOfBeds);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.pfFileTextBoxGeology);
            this.groupBox2.Location = new System.Drawing.Point(179, 287);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(347, 94);
            this.groupBox2.TabIndex = 37;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Geology";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(11, 22);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 13);
            this.label11.TabIndex = 40;
            this.label11.Text = "Geology file:";
            // 
            // textBoxNumOfBeds
            // 
            this.textBoxNumOfBeds.Location = new System.Drawing.Point(100, 68);
            this.textBoxNumOfBeds.Name = "textBoxNumOfBeds";
            this.textBoxNumOfBeds.ReadOnly = true;
            this.textBoxNumOfBeds.Size = new System.Drawing.Size(100, 20);
            this.textBoxNumOfBeds.TabIndex = 39;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(9, 74);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(85, 13);
            this.label15.TabIndex = 38;
            this.label15.Text = "Number of beds:";
            // 
            // pfFileTextBoxGeology
            // 
            this.pfFileTextBoxGeology.Location = new System.Drawing.Point(6, 41);
            this.pfFileTextBoxGeology.Name = "pfFileTextBoxGeology";
            this.pfFileTextBoxGeology.ReadOnly = true;
            this.pfFileTextBoxGeology.Size = new System.Drawing.Size(327, 20);
            this.pfFileTextBoxGeology.TabIndex = 16;
            // 
            // PictureLogo
            // 
            this.PictureLogo.BackgroundImage = global::PFNSPZS.Properties.Resources.PathfinderLogo;
            this.PictureLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PictureLogo.Location = new System.Drawing.Point(582, 301);
            this.PictureLogo.Name = "PictureLogo";
            this.PictureLogo.Size = new System.Drawing.Size(199, 80);
            this.PictureLogo.TabIndex = 36;
            this.PictureLogo.TabStop = false;
            // 
            // groupBoxUnit
            // 
            this.groupBoxUnit.Controls.Add(this.comboBoxSonicUnit);
            this.groupBoxUnit.Controls.Add(this.comboBoxDistanceUnit);
            this.groupBoxUnit.Controls.Add(this.label5);
            this.groupBoxUnit.Controls.Add(this.label6);
            this.groupBoxUnit.Location = new System.Drawing.Point(6, 287);
            this.groupBoxUnit.Name = "groupBoxUnit";
            this.groupBoxUnit.Size = new System.Drawing.Size(167, 94);
            this.groupBoxUnit.TabIndex = 22;
            this.groupBoxUnit.TabStop = false;
            this.groupBoxUnit.Text = "Units";
            // 
            // comboBoxSonicUnit
            // 
            this.comboBoxSonicUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSonicUnit.Enabled = false;
            this.comboBoxSonicUnit.FormattingEnabled = true;
            this.comboBoxSonicUnit.Items.AddRange(new object[] {
            "us/ft",
            "us/m"});
            this.comboBoxSonicUnit.Location = new System.Drawing.Point(76, 61);
            this.comboBoxSonicUnit.Name = "comboBoxSonicUnit";
            this.comboBoxSonicUnit.Size = new System.Drawing.Size(77, 21);
            this.comboBoxSonicUnit.TabIndex = 23;
            this.comboBoxSonicUnit.SelectedIndexChanged += new System.EventHandler(this.comboBoxSonicUnit_OnSelectionChanged);
            // 
            // comboBoxDistanceUnit
            // 
            this.comboBoxDistanceUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDistanceUnit.Enabled = false;
            this.comboBoxDistanceUnit.FormattingEnabled = true;
            this.comboBoxDistanceUnit.Items.AddRange(new object[] {
            "feet",
            "meter"});
            this.comboBoxDistanceUnit.Location = new System.Drawing.Point(76, 30);
            this.comboBoxDistanceUnit.Name = "comboBoxDistanceUnit";
            this.comboBoxDistanceUnit.Size = new System.Drawing.Size(77, 21);
            this.comboBoxDistanceUnit.TabIndex = 21;
            this.comboBoxDistanceUnit.SelectedIndexChanged += new System.EventHandler(this.comboBoxDistanceUnit_OnSelectionChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 20;
            this.label5.Text = "Distance:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Slowness:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(580, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 13);
            this.label10.TabIndex = 35;
            this.label10.Text = "Additional wells:";
            // 
            // textBoxActualSurveyFile
            // 
            this.textBoxActualSurveyFile.Location = new System.Drawing.Point(110, 251);
            this.textBoxActualSurveyFile.Name = "textBoxActualSurveyFile";
            this.textBoxActualSurveyFile.ReadOnly = true;
            this.textBoxActualSurveyFile.Size = new System.Drawing.Size(328, 20);
            this.textBoxActualSurveyFile.TabIndex = 34;
            // 
            // textBoxSourceSurveyFile
            // 
            this.textBoxSourceSurveyFile.Location = new System.Drawing.Point(110, 177);
            this.textBoxSourceSurveyFile.Name = "textBoxSourceSurveyFile";
            this.textBoxSourceSurveyFile.ReadOnly = true;
            this.textBoxSourceSurveyFile.Size = new System.Drawing.Size(328, 20);
            this.textBoxSourceSurveyFile.TabIndex = 32;
            // 
            // textBoxConfigFileFullName
            // 
            this.textBoxConfigFileFullName.Location = new System.Drawing.Point(110, 111);
            this.textBoxConfigFileFullName.Name = "textBoxConfigFileFullName";
            this.textBoxConfigFileFullName.ReadOnly = true;
            this.textBoxConfigFileFullName.Size = new System.Drawing.Size(328, 20);
            this.textBoxConfigFileFullName.TabIndex = 26;
            this.textBoxConfigFileFullName.Text = "config file name";
            // 
            // textBoxProject
            // 
            this.textBoxProject.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxProject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxProject.Location = new System.Drawing.Point(110, 15);
            this.textBoxProject.Name = "textBoxProject";
            this.textBoxProject.ReadOnly = true;
            this.textBoxProject.Size = new System.Drawing.Size(328, 13);
            this.textBoxProject.TabIndex = 18;
            // 
            // textBoxActualDB
            // 
            this.textBoxActualDB.Location = new System.Drawing.Point(110, 219);
            this.textBoxActualDB.Name = "textBoxActualDB";
            this.textBoxActualDB.ReadOnly = true;
            this.textBoxActualDB.Size = new System.Drawing.Size(328, 20);
            this.textBoxActualDB.TabIndex = 15;
            // 
            // textBoxSourceDB
            // 
            this.textBoxSourceDB.Location = new System.Drawing.Point(110, 145);
            this.textBoxSourceDB.Name = "textBoxSourceDB";
            this.textBoxSourceDB.ReadOnly = true;
            this.textBoxSourceDB.Size = new System.Drawing.Size(328, 20);
            this.textBoxSourceDB.TabIndex = 12;
            // 
            // textBoxModelDB
            // 
            this.textBoxModelDB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxModelDB.Location = new System.Drawing.Point(110, 76);
            this.textBoxModelDB.Name = "textBoxModelDB";
            this.textBoxModelDB.ReadOnly = true;
            this.textBoxModelDB.Size = new System.Drawing.Size(328, 13);
            this.textBoxModelDB.TabIndex = 9;
            // 
            // labelActualSurvey
            // 
            this.labelActualSurvey.AutoSize = true;
            this.labelActualSurvey.Location = new System.Drawing.Point(8, 251);
            this.labelActualSurvey.Name = "labelActualSurvey";
            this.labelActualSurvey.Size = new System.Drawing.Size(90, 13);
            this.labelActualSurvey.TabIndex = 33;
            this.labelActualSurvey.Text = "Actual survey file:";
            // 
            // labelSourceSurvey
            // 
            this.labelSourceSurvey.AutoSize = true;
            this.labelSourceSurvey.Location = new System.Drawing.Point(8, 177);
            this.labelSourceSurvey.Name = "labelSourceSurvey";
            this.labelSourceSurvey.Size = new System.Drawing.Size(94, 13);
            this.labelSourceSurvey.TabIndex = 31;
            this.labelSourceSurvey.Text = "Source survey file:";
            // 
            // buttonLoadSourceSurvey
            // 
            this.buttonLoadSourceSurvey.Location = new System.Drawing.Point(444, 172);
            this.buttonLoadSourceSurvey.Name = "buttonLoadSourceSurvey";
            this.buttonLoadSourceSurvey.Size = new System.Drawing.Size(89, 23);
            this.buttonLoadSourceSurvey.TabIndex = 30;
            this.buttonLoadSourceSurvey.Text = "Load Survey ...";
            this.buttonLoadSourceSurvey.UseVisualStyleBackColor = true;
            this.buttonLoadSourceSurvey.Click += new System.EventHandler(this.buttonLoadSourceSurvey_Click);
            // 
            // buttonLoadActualSurvey
            // 
            this.buttonLoadActualSurvey.Location = new System.Drawing.Point(444, 246);
            this.buttonLoadActualSurvey.Name = "buttonLoadActualSurvey";
            this.buttonLoadActualSurvey.Size = new System.Drawing.Size(89, 23);
            this.buttonLoadActualSurvey.TabIndex = 29;
            this.buttonLoadActualSurvey.Text = "Load Survey ...";
            this.buttonLoadActualSurvey.UseVisualStyleBackColor = true;
            this.buttonLoadActualSurvey.Click += new System.EventHandler(this.buttonLoadActualSurvey_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(580, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(165, 13);
            this.label9.TabIndex = 28;
            this.label9.Text = "(right mouse click to add/remove)";
            // 
            // listBoxOtherWells
            // 
            this.listBoxOtherWells.FormattingEnabled = true;
            this.listBoxOtherWells.Location = new System.Drawing.Point(580, 44);
            this.listBoxOtherWells.Name = "listBoxOtherWells";
            this.listBoxOtherWells.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBoxOtherWells.Size = new System.Drawing.Size(199, 225);
            this.listBoxOtherWells.TabIndex = 27;
            this.listBoxOtherWells.MouseHover += new System.EventHandler(this.listBoxOtherWells_MouseHover);
            this.listBoxOtherWells.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxOtherWells_MouseDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 111);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(88, 13);
            this.label8.TabIndex = 25;
            this.label8.Text = "Configuration file:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Model:";
            // 
            // buttonActualDB
            // 
            this.buttonActualDB.Enabled = false;
            this.buttonActualDB.Location = new System.Drawing.Point(444, 217);
            this.buttonActualDB.Name = "buttonActualDB";
            this.buttonActualDB.Size = new System.Drawing.Size(75, 23);
            this.buttonActualDB.TabIndex = 16;
            this.buttonActualDB.Text = "Browse ...";
            this.buttonActualDB.UseVisualStyleBackColor = true;
            this.buttonActualDB.Click += new System.EventHandler(this.buttonActualDB_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 222);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Actual database:";
            // 
            // buttonSourceDB
            // 
            this.buttonSourceDB.Enabled = false;
            this.buttonSourceDB.Location = new System.Drawing.Point(444, 143);
            this.buttonSourceDB.Name = "buttonSourceDB";
            this.buttonSourceDB.Size = new System.Drawing.Size(75, 23);
            this.buttonSourceDB.TabIndex = 13;
            this.buttonSourceDB.Text = "Browse ...";
            this.buttonSourceDB.UseVisualStyleBackColor = true;
            this.buttonSourceDB.Click += new System.EventHandler(this.buttonSourceDB_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Source database:";
            // 
            // buttonModelDB
            // 
            this.buttonModelDB.Location = new System.Drawing.Point(444, 74);
            this.buttonModelDB.Name = "buttonModelDB";
            this.buttonModelDB.Size = new System.Drawing.Size(75, 23);
            this.buttonModelDB.TabIndex = 10;
            this.buttonModelDB.Text = "Browse ...";
            this.buttonModelDB.UseVisualStyleBackColor = true;
            this.buttonModelDB.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Model database:";
            // 
            // tabPagePZS
            // 
            this.tabPagePZS.ContextMenuStrip = this.contextMenuGraphProperty;
            this.tabPagePZS.Controls.Add(this.statusStripPZSView);
            this.tabPagePZS.Location = new System.Drawing.Point(4, 22);
            this.tabPagePZS.Name = "tabPagePZS";
            this.tabPagePZS.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePZS.Size = new System.Drawing.Size(883, 700);
            this.tabPagePZS.TabIndex = 1;
            this.tabPagePZS.Text = "Pay Zone Steering";
            this.tabPagePZS.UseVisualStyleBackColor = true;
            this.tabPagePZS.DoubleClick += new System.EventHandler(this.tabPagePZS_DoubleClick);
            this.tabPagePZS.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.tabPagePZS_MouseWheel);
            this.tabPagePZS.Paint += new System.Windows.Forms.PaintEventHandler(this.tabPagePZS_Paint);
            this.tabPagePZS.MouseMove += new System.Windows.Forms.MouseEventHandler(this.tabPagePZS_MouseMove);
            this.tabPagePZS.Click += new System.EventHandler(this.tabPagePZS_Click);
            this.tabPagePZS.GotFocus += new System.EventHandler(this.tabPagePZS_GotFocus);
            this.tabPagePZS.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tabPagePZS_MouseDown);
            this.tabPagePZS.Resize += new System.EventHandler(this.tabPagePZS_Resize);
            this.tabPagePZS.MouseUp += new System.Windows.Forms.MouseEventHandler(this.tabPagePZS_MouseUp);
            // 
            // statusStripPZSView
            // 
            this.statusStripPZSView.BackColor = System.Drawing.SystemColors.Control;
            this.statusStripPZSView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PZSViewStatusViewType,
            this.PZSViewStatusMouseMode,
            this.PZSViewStatusMD,
            this.PZSViewStatusTVD,
            this.PZSViewStatusRVD,
            this.PZSViewStatusSrcMD,
            this.PZSViewStatusX,
            this.PZSViewStatusY,
            this.PZSViewStatusSurvey,
            this.PZSViewStatusDipCalc,
            this.toolStripStatusDebug});
            this.statusStripPZSView.Location = new System.Drawing.Point(3, 675);
            this.statusStripPZSView.Name = "statusStripPZSView";
            this.statusStripPZSView.Size = new System.Drawing.Size(877, 22);
            this.statusStripPZSView.TabIndex = 0;
            this.statusStripPZSView.Text = "statusStrip2";
            // 
            // PZSViewStatusViewType
            // 
            this.PZSViewStatusViewType.BackColor = System.Drawing.Color.Wheat;
            this.PZSViewStatusViewType.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top)
                        | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)
                        | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.PZSViewStatusViewType.Name = "PZSViewStatusViewType";
            this.PZSViewStatusViewType.Size = new System.Drawing.Size(61, 17);
            this.PZSViewStatusViewType.Text = "ViewType:";
            // 
            // PZSViewStatusMouseMode
            // 
            this.PZSViewStatusMouseMode.BackColor = System.Drawing.Color.MistyRose;
            this.PZSViewStatusMouseMode.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top)
                        | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)
                        | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.PZSViewStatusMouseMode.Name = "PZSViewStatusMouseMode";
            this.PZSViewStatusMouseMode.Size = new System.Drawing.Size(72, 17);
            this.PZSViewStatusMouseMode.Text = "MouseMode:";
            // 
            // PZSViewStatusMD
            // 
            this.PZSViewStatusMD.BackColor = System.Drawing.Color.LightBlue;
            this.PZSViewStatusMD.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.PZSViewStatusMD.Name = "PZSViewStatusMD";
            this.PZSViewStatusMD.Size = new System.Drawing.Size(30, 17);
            this.PZSViewStatusMD.Text = "MD:";
            // 
            // PZSViewStatusTVD
            // 
            this.PZSViewStatusTVD.BackColor = System.Drawing.Color.LightBlue;
            this.PZSViewStatusTVD.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.PZSViewStatusTVD.Name = "PZSViewStatusTVD";
            this.PZSViewStatusTVD.Size = new System.Drawing.Size(34, 17);
            this.PZSViewStatusTVD.Text = "TVD:";
            // 
            // PZSViewStatusRVD
            // 
            this.PZSViewStatusRVD.BackColor = System.Drawing.Color.LightBlue;
            this.PZSViewStatusRVD.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.PZSViewStatusRVD.Name = "PZSViewStatusRVD";
            this.PZSViewStatusRVD.Size = new System.Drawing.Size(35, 17);
            this.PZSViewStatusRVD.Text = "RVD:";
            // 
            // PZSViewStatusSrcMD
            // 
            this.PZSViewStatusSrcMD.BackColor = System.Drawing.Color.LightBlue;
            this.PZSViewStatusSrcMD.Name = "PZSViewStatusSrcMD";
            this.PZSViewStatusSrcMD.Size = new System.Drawing.Size(41, 17);
            this.PZSViewStatusSrcMD.Text = "SrcMD:";
            // 
            // PZSViewStatusX
            // 
            this.PZSViewStatusX.BackColor = System.Drawing.Color.LightGreen;
            this.PZSViewStatusX.Name = "PZSViewStatusX";
            this.PZSViewStatusX.Size = new System.Drawing.Size(17, 17);
            this.PZSViewStatusX.Text = "X:";
            // 
            // PZSViewStatusY
            // 
            this.PZSViewStatusY.BackColor = System.Drawing.Color.LightGreen;
            this.PZSViewStatusY.Name = "PZSViewStatusY";
            this.PZSViewStatusY.Size = new System.Drawing.Size(17, 17);
            this.PZSViewStatusY.Text = "Y:";
            // 
            // PZSViewStatusSurvey
            // 
            this.PZSViewStatusSurvey.BackColor = System.Drawing.Color.Yellow;
            this.PZSViewStatusSurvey.Name = "PZSViewStatusSurvey";
            this.PZSViewStatusSurvey.Size = new System.Drawing.Size(45, 17);
            this.PZSViewStatusSurvey.Text = "Survey:";
            // 
            // PZSViewStatusDipCalc
            // 
            this.PZSViewStatusDipCalc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.PZSViewStatusDipCalc.Name = "PZSViewStatusDipCalc";
            this.PZSViewStatusDipCalc.Size = new System.Drawing.Size(0, 17);
            // 
            // toolStripStatusDebug
            // 
            this.toolStripStatusDebug.Name = "toolStripStatusDebug";
            this.toolStripStatusDebug.Size = new System.Drawing.Size(13, 17);
            this.toolStripStatusDebug.Text = "0";
            // 
            // tabPage3D
            // 
            this.tabPage3D.Controls.Add(this.pfOpenGLCtrl1);
            this.tabPage3D.Location = new System.Drawing.Point(4, 22);
            this.tabPage3D.Name = "tabPage3D";
            this.tabPage3D.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3D.Size = new System.Drawing.Size(883, 700);
            this.tabPage3D.TabIndex = 2;
            this.tabPage3D.Text = "OpenGL 3D";
            this.tabPage3D.UseVisualStyleBackColor = true;
            // 
            // pfOpenGLCtrl1
            // 
            this.pfOpenGLCtrl1.ActiveMD = -1;
            this.pfOpenGLCtrl1.BackColor = System.Drawing.Color.Transparent;
            this.pfOpenGLCtrl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pfOpenGLCtrl1.DrawRenderTime = false;
            this.pfOpenGLCtrl1.FrameRate = 10F;
            this.pfOpenGLCtrl1.GDIEnabled = false;
            this.pfOpenGLCtrl1.Location = new System.Drawing.Point(3, 3);
            this.pfOpenGLCtrl1.Max2DViewMD = -1;
            this.pfOpenGLCtrl1.Max3DViewMD = 0;
            this.pfOpenGLCtrl1.Min2DViewMD = -1;
            this.pfOpenGLCtrl1.Min3DViewMD = 0;
            this.pfOpenGLCtrl1.Name = "pfOpenGLCtrl1";
            this.pfOpenGLCtrl1.Size = new System.Drawing.Size(877, 694);
            this.pfOpenGLCtrl1.TabIndex = 0;
            this.pfOpenGLCtrl1.OpenGLDraw += new System.Windows.Forms.PaintEventHandler(this.pfOpenGLCtrl1_OpenGLDraw);
            // 
            // mainMenu
            // 
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.mouseModeToolStripMenuItem,
            this.toolToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Size = new System.Drawing.Size(891, 24);
            this.mainMenu.TabIndex = 1;
            this.mainMenu.Text = "mainMenu";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.toolStripSeparator1,
            this.importGeologyToolStripMenuItem,
            this.exportGeologyToolStripMenuItem,
            this.importGeoModToolStripMenuItem,
            this.exportGeoModToolStripMenuItem,
            this.importMarkerBedsToolStripMenuItem,
            this.exportMarkerBedsToolStripMenuItem,
            this.toolStripSeparator6,
            this.importTargetsToolStripMenuItem,
            this.exportTargetsToolStripMenuItem,
            this.toolStripSeparator7,
            this.saveAsImageFileToolStripMenuItem,
            this.printToolStripMenuItem,
            this.toolStripSeparatorStartRecentProject,
            this.toolStripSeparatorEndRecentProject,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(35, 20);
            this.fileToolStripMenuItem.Text = "File";
            this.fileToolStripMenuItem.Click += new System.EventHandler(this.fileToolStripMenuItem_Click);
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.newToolStripMenuItem.Text = "New ...";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.OnNewProject);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.openToolStripMenuItem.Text = "Open ...";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.OnOpenProject);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Enabled = false;
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.OnSaveProject);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(180, 6);
            // 
            // importGeologyToolStripMenuItem
            // 
            this.importGeologyToolStripMenuItem.Enabled = false;
            this.importGeologyToolStripMenuItem.Name = "importGeologyToolStripMenuItem";
            this.importGeologyToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.importGeologyToolStripMenuItem.Text = "Import Geology ...";
            this.importGeologyToolStripMenuItem.Click += new System.EventHandler(this.OnImportGeology);
            // 
            // exportGeologyToolStripMenuItem
            // 
            this.exportGeologyToolStripMenuItem.Enabled = false;
            this.exportGeologyToolStripMenuItem.Name = "exportGeologyToolStripMenuItem";
            this.exportGeologyToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.exportGeologyToolStripMenuItem.Text = "Export Geology ...";
            this.exportGeologyToolStripMenuItem.Click += new System.EventHandler(this.OnExportGeology);
            // 
            // importGeoModToolStripMenuItem
            // 
            this.importGeoModToolStripMenuItem.Enabled = false;
            this.importGeoModToolStripMenuItem.Name = "importGeoModToolStripMenuItem";
            this.importGeoModToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.importGeoModToolStripMenuItem.Text = "Import GeoMod ...";
            this.importGeoModToolStripMenuItem.Click += new System.EventHandler(this.OnImportGeoMod);
            // 
            // exportGeoModToolStripMenuItem
            // 
            this.exportGeoModToolStripMenuItem.Enabled = false;
            this.exportGeoModToolStripMenuItem.Name = "exportGeoModToolStripMenuItem";
            this.exportGeoModToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.exportGeoModToolStripMenuItem.Text = "Export GeoMod ...";
            this.exportGeoModToolStripMenuItem.Click += new System.EventHandler(this.OnExportGeoMod);
            // 
            // importMarkerBedsToolStripMenuItem
            // 
            this.importMarkerBedsToolStripMenuItem.Enabled = false;
            this.importMarkerBedsToolStripMenuItem.Name = "importMarkerBedsToolStripMenuItem";
            this.importMarkerBedsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.importMarkerBedsToolStripMenuItem.Text = "Import Marker Beds ...";
            this.importMarkerBedsToolStripMenuItem.Click += new System.EventHandler(this.OnImportMarkerBeds);
            // 
            // exportMarkerBedsToolStripMenuItem
            // 
            this.exportMarkerBedsToolStripMenuItem.Enabled = false;
            this.exportMarkerBedsToolStripMenuItem.Name = "exportMarkerBedsToolStripMenuItem";
            this.exportMarkerBedsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.exportMarkerBedsToolStripMenuItem.Text = "Export Marker Beds ...";
            this.exportMarkerBedsToolStripMenuItem.Click += new System.EventHandler(this.OnExportMarkerBeds);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(180, 6);
            // 
            // importTargetsToolStripMenuItem
            // 
            this.importTargetsToolStripMenuItem.Enabled = false;
            this.importTargetsToolStripMenuItem.Name = "importTargetsToolStripMenuItem";
            this.importTargetsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.importTargetsToolStripMenuItem.Text = "Import Targets ...";
            this.importTargetsToolStripMenuItem.Click += new System.EventHandler(this.OnImportTargets);
            // 
            // exportTargetsToolStripMenuItem
            // 
            this.exportTargetsToolStripMenuItem.Enabled = false;
            this.exportTargetsToolStripMenuItem.Name = "exportTargetsToolStripMenuItem";
            this.exportTargetsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.exportTargetsToolStripMenuItem.Text = "Export Targets ...";
            this.exportTargetsToolStripMenuItem.Click += new System.EventHandler(this.OnExportTargets);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(180, 6);
            // 
            // saveAsImageFileToolStripMenuItem
            // 
            this.saveAsImageFileToolStripMenuItem.Enabled = false;
            this.saveAsImageFileToolStripMenuItem.Name = "saveAsImageFileToolStripMenuItem";
            this.saveAsImageFileToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.saveAsImageFileToolStripMenuItem.Text = "Save as Image File";
            this.saveAsImageFileToolStripMenuItem.Click += new System.EventHandler(this.saveAsImageFileToolStripMenuItem_Click);
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.Enabled = false;
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.printToolStripMenuItem.Text = "Print";
            this.printToolStripMenuItem.Click += new System.EventHandler(this.printToolStripMenuItem_Click);
            // 
            // toolStripSeparatorStartRecentProject
            // 
            this.toolStripSeparatorStartRecentProject.Name = "toolStripSeparatorStartRecentProject";
            this.toolStripSeparatorStartRecentProject.Size = new System.Drawing.Size(180, 6);
            // 
            // toolStripSeparatorEndRecentProject
            // 
            this.toolStripSeparatorEndRecentProject.Name = "toolStripSeparatorEndRecentProject";
            this.toolStripSeparatorEndRecentProject.Size = new System.Drawing.Size(180, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.OnExit);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editWeToolStripMenuItem,
            this.editBedToolStripMenuItem,
            this.editTargetToolStripMenuItem1,
            this.toolStripSeparator2,
            this.selectTstCurveToolStripMenuItem,
            this.selectReferenceBedsToolStripMenuItem,
            this.specifyHoleSizeToolStripMenuItem,
            this.specifyToolsToolStripMenuItem,
            this.toolStripSeparator9,
            this.plotTemplatesToolStripMenuItem,
            this.graphTemplatesToolStripMenuItem,
            this.toolStripSeparator10,
            this.toolStripMenuItem2});
            this.editToolStripMenuItem.Enabled = false;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // editWeToolStripMenuItem
            // 
            this.editWeToolStripMenuItem.Name = "editWeToolStripMenuItem";
            this.editWeToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.editWeToolStripMenuItem.Text = "Edit Well ...";
            this.editWeToolStripMenuItem.Click += new System.EventHandler(this.editWeToolStripMenuItem_Click);
            // 
            // editBedToolStripMenuItem
            // 
            this.editBedToolStripMenuItem.Name = "editBedToolStripMenuItem";
            this.editBedToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.editBedToolStripMenuItem.Text = "Edit Bed ...";
            this.editBedToolStripMenuItem.Click += new System.EventHandler(this.editBedToolStripMenuItem_Click);
            // 
            // editTargetToolStripMenuItem1
            // 
            this.editTargetToolStripMenuItem1.Name = "editTargetToolStripMenuItem1";
            this.editTargetToolStripMenuItem1.Size = new System.Drawing.Size(197, 22);
            this.editTargetToolStripMenuItem1.Text = "Edit Target ...";
            this.editTargetToolStripMenuItem1.Click += new System.EventHandler(this.editTargetToolStripMenuItem1_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(194, 6);
            // 
            // selectTstCurveToolStripMenuItem
            // 
            this.selectTstCurveToolStripMenuItem.Name = "selectTstCurveToolStripMenuItem";
            this.selectTstCurveToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.selectTstCurveToolStripMenuItem.Text = "Select Tst Curve ...";
            this.selectTstCurveToolStripMenuItem.Click += new System.EventHandler(this.selectTstCurveToolStripMenuItem_Click);
            // 
            // selectReferenceBedsToolStripMenuItem
            // 
            this.selectReferenceBedsToolStripMenuItem.Name = "selectReferenceBedsToolStripMenuItem";
            this.selectReferenceBedsToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.selectReferenceBedsToolStripMenuItem.Text = "Select Reference Beds ...";
            this.selectReferenceBedsToolStripMenuItem.Click += new System.EventHandler(this.selectReferenceBedsToolStripMenuItem_Click);
            // 
            // specifyHoleSizeToolStripMenuItem
            // 
            this.specifyHoleSizeToolStripMenuItem.Name = "specifyHoleSizeToolStripMenuItem";
            this.specifyHoleSizeToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.specifyHoleSizeToolStripMenuItem.Text = "Specify Hole Size ...";
            this.specifyHoleSizeToolStripMenuItem.Click += new System.EventHandler(this.specifyHoleSizeToolStripMenuItem_Click);
            // 
            // specifyToolsToolStripMenuItem
            // 
            this.specifyToolsToolStripMenuItem.Name = "specifyToolsToolStripMenuItem";
            this.specifyToolsToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.specifyToolsToolStripMenuItem.Text = "Specify Tools ...";
            this.specifyToolsToolStripMenuItem.Click += new System.EventHandler(this.specifyToolsToolStripMenuItem_Click);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(194, 6);
            // 
            // plotTemplatesToolStripMenuItem
            // 
            this.plotTemplatesToolStripMenuItem.Name = "plotTemplatesToolStripMenuItem";
            this.plotTemplatesToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.plotTemplatesToolStripMenuItem.Text = "Plot Templates ...";
            this.plotTemplatesToolStripMenuItem.Click += new System.EventHandler(this.plotTemplatesToolStripMenuItem_Click);
            // 
            // graphTemplatesToolStripMenuItem
            // 
            this.graphTemplatesToolStripMenuItem.Name = "graphTemplatesToolStripMenuItem";
            this.graphTemplatesToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.graphTemplatesToolStripMenuItem.Text = "Graph Templates ...";
            this.graphTemplatesToolStripMenuItem.Click += new System.EventHandler(this.graphTemplatesToolStripMenuItem_Click);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(194, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sourceDatabaseToolStripMenuItem,
            this.sourceSurveyToolStripMenuItem,
            this.actualDatabaseToolStripMenuItem,
            this.actualSurveyToolStripMenuItem});
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(197, 22);
            this.toolStripMenuItem2.Text = "Remove File";
            // 
            // sourceDatabaseToolStripMenuItem
            // 
            this.sourceDatabaseToolStripMenuItem.Name = "sourceDatabaseToolStripMenuItem";
            this.sourceDatabaseToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.sourceDatabaseToolStripMenuItem.Text = "Source Database ";
            this.sourceDatabaseToolStripMenuItem.Click += new System.EventHandler(this.sourceDatabaseToolStripMenuItem_Click);
            // 
            // sourceSurveyToolStripMenuItem
            // 
            this.sourceSurveyToolStripMenuItem.Name = "sourceSurveyToolStripMenuItem";
            this.sourceSurveyToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.sourceSurveyToolStripMenuItem.Text = "Source Survey";
            this.sourceSurveyToolStripMenuItem.Click += new System.EventHandler(this.sourceSurveyToolStripMenuItem_Click);
            // 
            // actualDatabaseToolStripMenuItem
            // 
            this.actualDatabaseToolStripMenuItem.Name = "actualDatabaseToolStripMenuItem";
            this.actualDatabaseToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.actualDatabaseToolStripMenuItem.Text = "Actual Database";
            this.actualDatabaseToolStripMenuItem.Click += new System.EventHandler(this.actualDatabaseToolStripMenuItem_Click);
            // 
            // actualSurveyToolStripMenuItem
            // 
            this.actualSurveyToolStripMenuItem.Name = "actualSurveyToolStripMenuItem";
            this.actualSurveyToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.actualSurveyToolStripMenuItem.Text = "Actual Survey";
            this.actualSurveyToolStripMenuItem.Click += new System.EventHandler(this.actualSurveyToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.viewTypeToolStripMenuItem,
            this.fullViewToolStripMenuItem1,
            this.calculateWellPathToolStripMenuItem,
            this.selectCurvesToolStripMenuItem,
            this.processingMessageToolStripMenuItem,
            this.toolStripSeparator12,
            this.mapViewToolStripMenuItem,
            this.threeDViewToolStripMenuItem});
            this.viewToolStripMenuItem.Enabled = false;
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.primaryToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(239, 22);
            this.toolStripMenuItem1.Text = "Graph View";
            // 
            // primaryToolStripMenuItem
            // 
            this.primaryToolStripMenuItem.CheckOnClick = true;
            this.primaryToolStripMenuItem.Name = "primaryToolStripMenuItem";
            this.primaryToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.primaryToolStripMenuItem.Text = "Primary";
            this.primaryToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // viewTypeToolStripMenuItem
            // 
            this.viewTypeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tripleComboToolStripMenuItem,
            this.modifiedFullViewToolStripMenuItem,
            this.quadComboToolStripMenuItem,
            this.modelQuadComboToolStripMenuItem,
            this.gammaDirectionalToolStripMenuItem,
            this.userDefinePlotToolStripMenuItem,
            this.fullViewToolStripMenuItem,
            this.modelResisToolStripMenuItem,
            this.modelGammaLargeResisToolStripMenuItem,
            this.modelGammaSmallResisToolStripMenuItem,
            this.resisOnlyToolStripMenuItem,
            this.gammaResisToolStripMenuItem,
            this.enhancedFullViewLargeRTToolStripMenuItem,
            this.enhancedFullViewLargeGammaToolStripMenuItem,
            this.imagePlotToolStripMenuItem});
            this.viewTypeToolStripMenuItem.Enabled = false;
            this.viewTypeToolStripMenuItem.Name = "viewTypeToolStripMenuItem";
            this.viewTypeToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.viewTypeToolStripMenuItem.Text = "View Type";
            this.viewTypeToolStripMenuItem.Visible = false;
            // 
            // tripleComboToolStripMenuItem
            // 
            this.tripleComboToolStripMenuItem.Name = "tripleComboToolStripMenuItem";
            this.tripleComboToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.tripleComboToolStripMenuItem.Text = "Triple Combo";
            this.tripleComboToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // modifiedFullViewToolStripMenuItem
            // 
            this.modifiedFullViewToolStripMenuItem.Name = "modifiedFullViewToolStripMenuItem";
            this.modifiedFullViewToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.modifiedFullViewToolStripMenuItem.Text = "Modified Full View";
            this.modifiedFullViewToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // quadComboToolStripMenuItem
            // 
            this.quadComboToolStripMenuItem.Name = "quadComboToolStripMenuItem";
            this.quadComboToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.quadComboToolStripMenuItem.Text = "Quad Combo";
            this.quadComboToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // modelQuadComboToolStripMenuItem
            // 
            this.modelQuadComboToolStripMenuItem.Name = "modelQuadComboToolStripMenuItem";
            this.modelQuadComboToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.modelQuadComboToolStripMenuItem.Text = "Model Quad Combo";
            this.modelQuadComboToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // gammaDirectionalToolStripMenuItem
            // 
            this.gammaDirectionalToolStripMenuItem.Name = "gammaDirectionalToolStripMenuItem";
            this.gammaDirectionalToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.gammaDirectionalToolStripMenuItem.Text = "Gamma Directional";
            this.gammaDirectionalToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // userDefinePlotToolStripMenuItem
            // 
            this.userDefinePlotToolStripMenuItem.Name = "userDefinePlotToolStripMenuItem";
            this.userDefinePlotToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.userDefinePlotToolStripMenuItem.Text = "User Define Plot";
            this.userDefinePlotToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // fullViewToolStripMenuItem
            // 
            this.fullViewToolStripMenuItem.Name = "fullViewToolStripMenuItem";
            this.fullViewToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.fullViewToolStripMenuItem.Text = "Full View";
            this.fullViewToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // modelResisToolStripMenuItem
            // 
            this.modelResisToolStripMenuItem.Name = "modelResisToolStripMenuItem";
            this.modelResisToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.modelResisToolStripMenuItem.Text = "Model Resis";
            this.modelResisToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // modelGammaLargeResisToolStripMenuItem
            // 
            this.modelGammaLargeResisToolStripMenuItem.Name = "modelGammaLargeResisToolStripMenuItem";
            this.modelGammaLargeResisToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.modelGammaLargeResisToolStripMenuItem.Text = "Model Gamma Large Resis";
            this.modelGammaLargeResisToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // modelGammaSmallResisToolStripMenuItem
            // 
            this.modelGammaSmallResisToolStripMenuItem.Name = "modelGammaSmallResisToolStripMenuItem";
            this.modelGammaSmallResisToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.modelGammaSmallResisToolStripMenuItem.Text = "Model Gamma Small Resis";
            this.modelGammaSmallResisToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // resisOnlyToolStripMenuItem
            // 
            this.resisOnlyToolStripMenuItem.Name = "resisOnlyToolStripMenuItem";
            this.resisOnlyToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.resisOnlyToolStripMenuItem.Text = "Resis Only";
            this.resisOnlyToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // gammaResisToolStripMenuItem
            // 
            this.gammaResisToolStripMenuItem.Name = "gammaResisToolStripMenuItem";
            this.gammaResisToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.gammaResisToolStripMenuItem.Text = "Gamma Resis";
            this.gammaResisToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // enhancedFullViewLargeRTToolStripMenuItem
            // 
            this.enhancedFullViewLargeRTToolStripMenuItem.Name = "enhancedFullViewLargeRTToolStripMenuItem";
            this.enhancedFullViewLargeRTToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.enhancedFullViewLargeRTToolStripMenuItem.Text = "Enhanced Full View Large RT";
            this.enhancedFullViewLargeRTToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // enhancedFullViewLargeGammaToolStripMenuItem
            // 
            this.enhancedFullViewLargeGammaToolStripMenuItem.Name = "enhancedFullViewLargeGammaToolStripMenuItem";
            this.enhancedFullViewLargeGammaToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.enhancedFullViewLargeGammaToolStripMenuItem.Text = "Enhanced Full View Large Gamma";
            this.enhancedFullViewLargeGammaToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // imagePlotToolStripMenuItem
            // 
            this.imagePlotToolStripMenuItem.Name = "imagePlotToolStripMenuItem";
            this.imagePlotToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.imagePlotToolStripMenuItem.Text = "Image Plot";
            this.imagePlotToolStripMenuItem.Click += new System.EventHandler(this.OnChangeViewType);
            // 
            // fullViewToolStripMenuItem1
            // 
            this.fullViewToolStripMenuItem1.Name = "fullViewToolStripMenuItem1";
            this.fullViewToolStripMenuItem1.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.fullViewToolStripMenuItem1.Size = new System.Drawing.Size(239, 22);
            this.fullViewToolStripMenuItem1.Text = "Full View";
            this.fullViewToolStripMenuItem1.Click += new System.EventHandler(this.OnFullView);
            // 
            // calculateWellPathToolStripMenuItem
            // 
            this.calculateWellPathToolStripMenuItem.Name = "calculateWellPathToolStripMenuItem";
            this.calculateWellPathToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.calculateWellPathToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.calculateWellPathToolStripMenuItem.Text = "Calculate Well Path";
            this.calculateWellPathToolStripMenuItem.Click += new System.EventHandler(this.OnCalculateWellPath);
            // 
            // selectCurvesToolStripMenuItem
            // 
            this.selectCurvesToolStripMenuItem.Name = "selectCurvesToolStripMenuItem";
            this.selectCurvesToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.selectCurvesToolStripMenuItem.Text = "Export Curves ...";
            this.selectCurvesToolStripMenuItem.Click += new System.EventHandler(this.OnExportPseudologCurves);
            // 
            // processingMessageToolStripMenuItem
            // 
            this.processingMessageToolStripMenuItem.Name = "processingMessageToolStripMenuItem";
            this.processingMessageToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.processingMessageToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.processingMessageToolStripMenuItem.Text = "Open Message Window ...";
            this.processingMessageToolStripMenuItem.Click += new System.EventHandler(this.OnViewMessageWindow);
            // 
            // toolStripSeparator12
            // 
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            this.toolStripSeparator12.Size = new System.Drawing.Size(236, 6);
            // 
            // mapViewToolStripMenuItem
            // 
            this.mapViewToolStripMenuItem.Name = "mapViewToolStripMenuItem";
            this.mapViewToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.mapViewToolStripMenuItem.Text = "Map View ...";
            this.mapViewToolStripMenuItem.Click += new System.EventHandler(this.OnMapView);
            // 
            // threeDViewToolStripMenuItem
            // 
            this.threeDViewToolStripMenuItem.Name = "threeDViewToolStripMenuItem";
            this.threeDViewToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.threeDViewToolStripMenuItem.Text = "3D View ...";
            this.threeDViewToolStripMenuItem.Click += new System.EventHandler(this.On3DView);
            // 
            // mouseModeToolStripMenuItem
            // 
            this.mouseModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.noneToolStripMenuItem,
            this.zoomToolStripMenuItem,
            this.panToolStripMenuItem,
            this.selectToolStripMenuItem,
            this.movePlotToolStripMenuItem,
            this.toolStripSeparator3,
            this.selectTargetToolStripMenuItem,
            this.addTargetToolStripMenuItem,
            this.adjustTargetToolStripMenuItem,
            this.adjustTargetInclinationToolStripMenuItem,
            this.deleteTargetToolStripMenuItem,
            this.toolStripSeparator4,
            this.selectBedToolStripMenuItem,
            this.addMarkerBedToolStripMenuItem,
            this.formatBedToolStripMenuItem,
            this.toolStripSeparator8,
            this.selectGMPToolStripMenuItem,
            this.addGMPToolStripMenuItem,
            this.moveGMPToolStripMenuItem,
            this.deleteGMPToolStripMenuItem,
            this.modifyFaultToolStripMenuItem,
            this.modifyBedDipToolStripMenuItem,
            this.dipAsRegionalToolStripMenuItem,
            this.zeroFaultToolStripMenuItem,
            this.undoToolStripMenuItem,
            this.redoToolStripMenuItem,
            this.toggleChangesToolStripMenuItem,
            this.deleteAllGMPToolStripMenuItem,
            this.toolStripSeparator5,
            this.dipPickingToolStripMenuItem,
            this.toolStripSeparator11,
            this.setFixedRVDLocationToolStripMenuItem,
            this.vectorModeToolStripMenuItem,
            this.resistivityCalculationToolStripMenuItem});
            this.mouseModeToolStripMenuItem.Enabled = false;
            this.mouseModeToolStripMenuItem.Name = "mouseModeToolStripMenuItem";
            this.mouseModeToolStripMenuItem.Size = new System.Drawing.Size(79, 20);
            this.mouseModeToolStripMenuItem.Text = "Mouse Mode";
            this.mouseModeToolStripMenuItem.MouseHover += new System.EventHandler(this.mouseModeToolStripMenuItem_MouseHover);
            // 
            // noneToolStripMenuItem
            // 
            this.noneToolStripMenuItem.Name = "noneToolStripMenuItem";
            this.noneToolStripMenuItem.ShortcutKeyDisplayString = "N";
            this.noneToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.noneToolStripMenuItem.Text = "None";
            this.noneToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // zoomToolStripMenuItem
            // 
            this.zoomToolStripMenuItem.Name = "zoomToolStripMenuItem";
            this.zoomToolStripMenuItem.ShortcutKeyDisplayString = "Shift+Mouse";
            this.zoomToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.zoomToolStripMenuItem.Text = "Zoom";
            this.zoomToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // panToolStripMenuItem
            // 
            this.panToolStripMenuItem.Name = "panToolStripMenuItem";
            this.panToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Mouse";
            this.panToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.panToolStripMenuItem.Text = "Pan";
            this.panToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // selectToolStripMenuItem
            // 
            this.selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            this.selectToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.selectToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.selectToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.selectToolStripMenuItem.Text = "Select";
            this.selectToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // movePlotToolStripMenuItem
            // 
            this.movePlotToolStripMenuItem.Name = "movePlotToolStripMenuItem";
            this.movePlotToolStripMenuItem.ShortcutKeyDisplayString = "M";
            this.movePlotToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.movePlotToolStripMenuItem.Text = "Move Plot";
            this.movePlotToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(234, 6);
            // 
            // selectTargetToolStripMenuItem
            // 
            this.selectTargetToolStripMenuItem.Name = "selectTargetToolStripMenuItem";
            this.selectTargetToolStripMenuItem.ShortcutKeyDisplayString = "S";
            this.selectTargetToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.selectTargetToolStripMenuItem.Text = "Select Target";
            this.selectTargetToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // addTargetToolStripMenuItem
            // 
            this.addTargetToolStripMenuItem.Name = "addTargetToolStripMenuItem";
            this.addTargetToolStripMenuItem.ShortcutKeyDisplayString = "A";
            this.addTargetToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.addTargetToolStripMenuItem.Text = "Add Target";
            this.addTargetToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // adjustTargetToolStripMenuItem
            // 
            this.adjustTargetToolStripMenuItem.Name = "adjustTargetToolStripMenuItem";
            this.adjustTargetToolStripMenuItem.ShortcutKeyDisplayString = "T";
            this.adjustTargetToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.adjustTargetToolStripMenuItem.Text = "Adjust Target TVD";
            this.adjustTargetToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // adjustTargetInclinationToolStripMenuItem
            // 
            this.adjustTargetInclinationToolStripMenuItem.Name = "adjustTargetInclinationToolStripMenuItem";
            this.adjustTargetInclinationToolStripMenuItem.ShortcutKeyDisplayString = "I";
            this.adjustTargetInclinationToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.adjustTargetInclinationToolStripMenuItem.Text = "Adjust Target Inclination";
            this.adjustTargetInclinationToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // deleteTargetToolStripMenuItem
            // 
            this.deleteTargetToolStripMenuItem.Name = "deleteTargetToolStripMenuItem";
            this.deleteTargetToolStripMenuItem.ShortcutKeyDisplayString = "D";
            this.deleteTargetToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.deleteTargetToolStripMenuItem.Text = "Delete Target";
            this.deleteTargetToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(234, 6);
            // 
            // selectBedToolStripMenuItem
            // 
            this.selectBedToolStripMenuItem.Name = "selectBedToolStripMenuItem";
            this.selectBedToolStripMenuItem.ShortcutKeyDisplayString = "S";
            this.selectBedToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.selectBedToolStripMenuItem.Text = "Select Bed";
            this.selectBedToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // addMarkerBedToolStripMenuItem
            // 
            this.addMarkerBedToolStripMenuItem.Name = "addMarkerBedToolStripMenuItem";
            this.addMarkerBedToolStripMenuItem.ShortcutKeyDisplayString = "A";
            this.addMarkerBedToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.addMarkerBedToolStripMenuItem.Text = "Add Marker Bed";
            this.addMarkerBedToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // formatBedToolStripMenuItem
            // 
            this.formatBedToolStripMenuItem.Name = "formatBedToolStripMenuItem";
            this.formatBedToolStripMenuItem.ShortcutKeyDisplayString = "F";
            this.formatBedToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.formatBedToolStripMenuItem.Text = "Format Marker Bed";
            this.formatBedToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(234, 6);
            // 
            // selectGMPToolStripMenuItem
            // 
            this.selectGMPToolStripMenuItem.Name = "selectGMPToolStripMenuItem";
            this.selectGMPToolStripMenuItem.ShortcutKeyDisplayString = "S";
            this.selectGMPToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.selectGMPToolStripMenuItem.Text = "Select GMP";
            this.selectGMPToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // addGMPToolStripMenuItem
            // 
            this.addGMPToolStripMenuItem.Name = "addGMPToolStripMenuItem";
            this.addGMPToolStripMenuItem.ShortcutKeyDisplayString = "A";
            this.addGMPToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.addGMPToolStripMenuItem.Text = "Add GMP";
            this.addGMPToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // moveGMPToolStripMenuItem
            // 
            this.moveGMPToolStripMenuItem.Name = "moveGMPToolStripMenuItem";
            this.moveGMPToolStripMenuItem.ShortcutKeyDisplayString = "M";
            this.moveGMPToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.moveGMPToolStripMenuItem.Text = "Move GMP";
            this.moveGMPToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // deleteGMPToolStripMenuItem
            // 
            this.deleteGMPToolStripMenuItem.Name = "deleteGMPToolStripMenuItem";
            this.deleteGMPToolStripMenuItem.ShortcutKeyDisplayString = "D";
            this.deleteGMPToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.deleteGMPToolStripMenuItem.Text = "Delete GMP";
            this.deleteGMPToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // modifyFaultToolStripMenuItem
            // 
            this.modifyFaultToolStripMenuItem.Name = "modifyFaultToolStripMenuItem";
            this.modifyFaultToolStripMenuItem.ShortcutKeyDisplayString = "F";
            this.modifyFaultToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.modifyFaultToolStripMenuItem.Text = "Modify Fault";
            this.modifyFaultToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // modifyBedDipToolStripMenuItem
            // 
            this.modifyBedDipToolStripMenuItem.Name = "modifyBedDipToolStripMenuItem";
            this.modifyBedDipToolStripMenuItem.ShortcutKeyDisplayString = "B";
            this.modifyBedDipToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.modifyBedDipToolStripMenuItem.Text = "Modify Bed Dip";
            this.modifyBedDipToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // dipAsRegionalToolStripMenuItem
            // 
            this.dipAsRegionalToolStripMenuItem.Name = "dipAsRegionalToolStripMenuItem";
            this.dipAsRegionalToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.dipAsRegionalToolStripMenuItem.Text = "Dip As Regional";
            this.dipAsRegionalToolStripMenuItem.Click += new System.EventHandler(this.dipAsRegionalToolStripMenuItem_Click);
            // 
            // zeroFaultToolStripMenuItem
            // 
            this.zeroFaultToolStripMenuItem.Name = "zeroFaultToolStripMenuItem";
            this.zeroFaultToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.zeroFaultToolStripMenuItem.Text = "Zero Fault";
            this.zeroFaultToolStripMenuItem.Click += new System.EventHandler(this.zeroFaultToolStripMenuItem_Click);
            // 
            // undoToolStripMenuItem
            // 
            this.undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            this.undoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.undoToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.undoToolStripMenuItem.Text = "Undo";
            this.undoToolStripMenuItem.Click += new System.EventHandler(this.undoToolStripMenuItem_Click);
            // 
            // redoToolStripMenuItem
            // 
            this.redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            this.redoToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.redoToolStripMenuItem.Text = "Redo";
            this.redoToolStripMenuItem.Click += new System.EventHandler(this.redoToolStripMenuItem_Click);
            // 
            // toggleChangesToolStripMenuItem
            // 
            this.toggleChangesToolStripMenuItem.CheckOnClick = true;
            this.toggleChangesToolStripMenuItem.Name = "toggleChangesToolStripMenuItem";
            this.toggleChangesToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.toggleChangesToolStripMenuItem.Text = "Toggle Changes";
            this.toggleChangesToolStripMenuItem.Click += new System.EventHandler(this.toggleChangesToolStripMenuItem_Click);
            // 
            // deleteAllGMPToolStripMenuItem
            // 
            this.deleteAllGMPToolStripMenuItem.Name = "deleteAllGMPToolStripMenuItem";
            this.deleteAllGMPToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.deleteAllGMPToolStripMenuItem.Text = "Delete All GMP";
            this.deleteAllGMPToolStripMenuItem.Click += new System.EventHandler(this.deleteAllGMPToolStripMenuItem_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(234, 6);
            // 
            // dipPickingToolStripMenuItem
            // 
            this.dipPickingToolStripMenuItem.Name = "dipPickingToolStripMenuItem";
            this.dipPickingToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.dipPickingToolStripMenuItem.Text = "Dip Picking ...";
            this.dipPickingToolStripMenuItem.Click += new System.EventHandler(dipPickingToolStripMenuItem_Click);
            // 
            // toolStripSeparator11
            // 
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new System.Drawing.Size(234, 6);
            // 
            // setFixedRVDLocationToolStripMenuItem
            // 
            this.setFixedRVDLocationToolStripMenuItem.Name = "setFixedRVDLocationToolStripMenuItem";
            this.setFixedRVDLocationToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.setFixedRVDLocationToolStripMenuItem.Text = "Set Fixed RVD Location";
            this.setFixedRVDLocationToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // vectorModeToolStripMenuItem
            // 
            this.vectorModeToolStripMenuItem.Name = "vectorModeToolStripMenuItem";
            this.vectorModeToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.vectorModeToolStripMenuItem.Text = "Vector Mode";
            this.vectorModeToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // resistivityCalculationToolStripMenuItem
            // 
            this.resistivityCalculationToolStripMenuItem.Name = "resistivityCalculationToolStripMenuItem";
            this.resistivityCalculationToolStripMenuItem.ShortcutKeyDisplayString = "Alt+Mouse";
            this.resistivityCalculationToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.resistivityCalculationToolStripMenuItem.Text = "Resistivity Calculation";
            this.resistivityCalculationToolStripMenuItem.Click += new System.EventHandler(this.OnChangeMouseMode);
            // 
            // toolToolStripMenuItem
            // 
            this.toolToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionsToolStripMenuItem,
            this.importHeaderIntoModelDBToolStripMenuItem});
            this.toolToolStripMenuItem.Enabled = false;
            this.toolToolStripMenuItem.Name = "toolToolStripMenuItem";
            this.toolToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.toolToolStripMenuItem.Text = "Tools";
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.optionsToolStripMenuItem.Text = "Options ...";
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.OnToolsOptions);
            // 
            // importHeaderIntoModelDBToolStripMenuItem
            // 
            this.importHeaderIntoModelDBToolStripMenuItem.Name = "importHeaderIntoModelDBToolStripMenuItem";
            this.importHeaderIntoModelDBToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.importHeaderIntoModelDBToolStripMenuItem.Text = "Import Header into Model DB";
            this.importHeaderIntoModelDBToolStripMenuItem.Click += new System.EventHandler(this.importHeaderIntoModelDBToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewDebugFileToolStripMenuItem,
            this.viewTallyFileToolStripMenuItem,
            this.viewDataToolStripMenuItem,
            this.licenseInfoToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // viewDebugFileToolStripMenuItem
            // 
            this.viewDebugFileToolStripMenuItem.Name = "viewDebugFileToolStripMenuItem";
            this.viewDebugFileToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.viewDebugFileToolStripMenuItem.Text = "View Debug File ...";
            this.viewDebugFileToolStripMenuItem.Click += new System.EventHandler(this.viewDebugFileToolStripMenuItem_Click);
            // 
            // viewTallyFileToolStripMenuItem
            // 
            this.viewTallyFileToolStripMenuItem.Name = "viewTallyFileToolStripMenuItem";
            this.viewTallyFileToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.viewTallyFileToolStripMenuItem.Text = "View Tally File ...";
            this.viewTallyFileToolStripMenuItem.Click += new System.EventHandler(this.viewTallyFileToolStripMenuItem_Click);
            // 
            // viewDataToolStripMenuItem
            // 
            this.viewDataToolStripMenuItem.Name = "viewDataToolStripMenuItem";
            this.viewDataToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.viewDataToolStripMenuItem.Text = "View Data ...";
            this.viewDataToolStripMenuItem.Click += new System.EventHandler(this.viewDataToolStripMenuItem_Click);
            // 
            // licenseInfoToolStripMenuItem
            // 
            this.licenseInfoToolStripMenuItem.Name = "licenseInfoToolStripMenuItem";
            this.licenseInfoToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.licenseInfoToolStripMenuItem.Text = "License Info ...";
            this.licenseInfoToolStripMenuItem.Click += new System.EventHandler(this.licenseInfoToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.aboutToolStripMenuItem.Text = "About ...";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // statusStripMainForm
            // 
            this.statusStripMainForm.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStripMainForm.Location = new System.Drawing.Point(0, 3);
            this.statusStripMainForm.Name = "statusStripMainForm";
            this.statusStripMainForm.Size = new System.Drawing.Size(891, 22);
            this.statusStripMainForm.TabIndex = 0;
            this.statusStripMainForm.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 17);
            // 
            // PFPZSMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(891, 779);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PFPZSMainForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "PathFinder Pay Zone Steering Main Form";
            this.Load += new System.EventHandler(this.PFPZSMainForm_Load);
            this.contextMenuGraphProperty.ResumeLayout(false);
            this.contextMenuAddRemove.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPageStatus.ResumeLayout(false);
            this.tabPageStatus.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureLogo)).EndInit();
            this.groupBoxUnit.ResumeLayout(false);
            this.groupBoxUnit.PerformLayout();
            this.tabPagePZS.ResumeLayout(false);
            this.tabPagePZS.PerformLayout();
            this.statusStripPZSView.ResumeLayout(false);
            this.statusStripPZSView.PerformLayout();
            this.tabPage3D.ResumeLayout(false);
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.statusStripMainForm.ResumeLayout(false);
            this.statusStripMainForm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuGraphProperty;
        private System.Windows.Forms.ToolStripMenuItem plotPropertyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewPropertyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tripleComboToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifiedFullViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quadComboToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modelQuadComboToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gammaDirectionalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userDefinePlotToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fullViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modelResisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modelGammaLargeResisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modelGammaSmallResisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resisOnlyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gammaResisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enhancedFullViewLargeRTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enhancedFullViewLargeGammaToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStripMainForm;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuAddRemove;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mapViewToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorStartRecentProject;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorEndRecentProject;
        private System.Windows.Forms.ToolStripMenuItem imagePlotToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fullViewToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mouseModeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem noneToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zoomToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem panToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem selectTargetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addTargetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adjustTargetToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem selectGMPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addGMPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteGMPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem moveGMPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifyFaultToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifyBedDipToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adjustTargetInclinationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calculateWellPathToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importGeologyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editBedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportGeologyToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem setFixedRVDLocationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem importTargetsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportTargetsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem editTargetToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem selectTstCurveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vectorModeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectCurvesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem processingMessageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewDebugFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addMarkerBedToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripMenuItem specifyHoleSizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripMenuItem plotTemplatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem graphTemplatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem primaryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem undoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toggleChangesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem sourceDatabaseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sourceSurveyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actualDatabaseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actualSurveyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editWeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsImageFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteTargetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importHeaderIntoModelDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem dipAsRegionalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewTallyFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importGeoModToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportGeoModToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zeroFaultToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem specifyToolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resistivityCalculationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem licenseInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteAllGMPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importMarkerBedsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportMarkerBedsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem movePlotToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formatBedToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private System.Windows.Forms.ToolStripMenuItem threeDViewToolStripMenuItem;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageStatus;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox textBoxPseudoEnd;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBoxPseudoStart;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox textBoxActualTieInTvd;
        private System.Windows.Forms.TextBox textBoxActualTieInEast;
        private System.Windows.Forms.TextBox textBoxActualTieInNorth;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox textBoxSrcTieInTvd;
        private System.Windows.Forms.TextBox textBoxSrcTieInEast;
        private System.Windows.Forms.TextBox textBoxSrcTieInNorth;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textBoxActualTvd;
        private System.Windows.Forms.TextBox textBoxGeoTvd;
        private System.Windows.Forms.TextBox textBoxActualEast;
        private System.Windows.Forms.TextBox textBoxGeoEast;
        private System.Windows.Forms.TextBox textBoxActualNorth;
        private System.Windows.Forms.TextBox textBoxGeoNorth;
        private System.Windows.Forms.TextBox textBoxGeographicOrigin;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox textBoxSourceTvd;
        private System.Windows.Forms.TextBox textBoxSourceEast;
        private System.Windows.Forms.TextBox textBoxSourceNorth;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxNumOfBeds;
        private System.Windows.Forms.Label label15;
        private PFNSUtility.PFFileTextBox pfFileTextBoxGeology;
        private System.Windows.Forms.PictureBox PictureLogo;
        private System.Windows.Forms.GroupBox groupBoxUnit;
        private System.Windows.Forms.ComboBox comboBoxSonicUnit;
        private System.Windows.Forms.ComboBox comboBoxDistanceUnit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label10;
        private PFNSUtility.PFFileTextBox textBoxActualSurveyFile;
        private PFNSUtility.PFFileTextBox textBoxSourceSurveyFile;
        private PFNSUtility.PFFileTextBox textBoxConfigFileFullName;
        private System.Windows.Forms.TextBox textBoxProject;
        private PFNSUtility.PFFileTextBox textBoxActualDB;
        private PFNSUtility.PFFileTextBox textBoxSourceDB;
        private PFNSUtility.PFFileTextBox textBoxModelDB;
        private System.Windows.Forms.Label labelActualSurvey;
        private System.Windows.Forms.Label labelSourceSurvey;
        private System.Windows.Forms.Button buttonLoadSourceSurvey;
        private System.Windows.Forms.Button buttonLoadActualSurvey;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ListBox listBoxOtherWells;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonActualDB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonSourceDB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonModelDB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPagePZS;
        private System.Windows.Forms.StatusStrip statusStripPZSView;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusViewType;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusMouseMode;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusMD;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusTVD;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusRVD;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusSrcMD;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusX;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusY;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusSurvey;
        private System.Windows.Forms.ToolStripStatusLabel PZSViewStatusDipCalc;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusDebug;
        private System.Windows.Forms.TabPage tabPage3D;
        private PFNSOpenGL.PFOpenGLCtrl pfOpenGLCtrl1;
        private System.Windows.Forms.ToolStripMenuItem selectBedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectReferenceBedsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dipPickingToolStripMenuItem;
    }
}

