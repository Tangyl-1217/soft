using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using PFNSDB;
using PFNSGraphView;
using PFNSXYPlot;
using PFNSDataset;
using PFNSUtility;
using PFNSProject;
using PFNSMapObject;
using PFNSTarget;
using PFNSGeology;
using PFNSLicense;
using System.IO;
using System.Xml;
using PFNSOpenGL;


namespace PFNSPZS
{
    public partial class PFPZSMainForm : Form
    {
        //private PFProject project;
        private PFProject Project
        {
            get
            {
                System.Diagnostics.Debug.Assert(PFProject.TheProject != null);
                return PFProject.TheProject;
            }
        }
        private bool doNotHaveProject
        {
            get { return PFProject.TheProject == null; }
        }

        private PFGraphViewPZS graphicsViewPZS;
        private PFGraphViewPZS graphicsViewPZSPrimary, graphicsViewPZSSecondary;
        private bool IsPrimary; //true if graphicsViewPZS = graphicsViewPZSPrimary
        private PFGraphViewMap graphicsViewMap;
        private PFFormMapView mapView;
        private PFForm3DView form3DView;

        private String projectsDirectory;
        private String currentWorkingDirectory;
        private String lastProjectName;

        private PFPZSSettings pzsSettings;

        private PZSPlotTemplates plotTemplates;
        private PZSGraphTemplates graphTemplates;

        public PFSerialization SerialObject;

        //flags used at switching views
        //private bool isPseudologChanged = false;
        private bool isRVDChanged = false;

        private Int32 timerStarted = 0;

        private static PFLicense license;

        public PFPZSMainForm()
        {
            InitializeComponent();

//            project = null;
            PFProject.closeProject();

            // use double buffer
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);

            graphicsViewPZSPrimary = new PFGraphViewPZS(this.tabPagePZS);
            graphicsViewPZSSecondary = new PFGraphViewPZS(this.tabPagePZS);
            graphicsViewPZS = graphicsViewPZSPrimary;
            mapView = new PFFormMapView();
            graphicsViewMap = mapView.GvMap;
            form3DView = new PFForm3DView();

            projectsDirectory = String.Empty;
            currentWorkingDirectory = String.Empty;
            lastProjectName = String.Empty;
            pzsSettings = new PFPZSSettings();

            plotTemplates = new PZSPlotTemplates();
            graphTemplates = new PZSGraphTemplates();
        }

        private void PFPZSMainForm_Load(object sender, EventArgs e)
        {
            // check license
            if (checkLicense() == false) return;

            bool loadOld = pzsSettings.Load();
            string[] args2 = Environment.GetCommandLineArgs();
            if (args2.Length > 1 && String.Compare(Path.GetExtension(args2[1]), ".pzscfg", true) == 0)
            {
                OpenProject(args2[1]);
            }

            plotTemplates = PZSPlotTemplates.Load();
            graphTemplates = PZSGraphTemplates.Load();

            AppForms.mainForm = this;
        }

        #region Setup Status page
        private void EnableMenuItems(bool enable)
        {
            editToolStripMenuItem.Enabled = enable;
            viewToolStripMenuItem.Enabled = enable;
            mouseModeToolStripMenuItem.Enabled = enable;
            toolToolStripMenuItem.Enabled = enable;

            saveToolStripMenuItem.Enabled = enable;
            importGeologyToolStripMenuItem.Enabled = enable;
            exportGeologyToolStripMenuItem.Enabled = enable;
            importGeoModToolStripMenuItem.Enabled = enable;
            exportGeoModToolStripMenuItem.Enabled = enable;
            importMarkerBedsToolStripMenuItem.Enabled = enable;
            exportMarkerBedsToolStripMenuItem.Enabled = enable;
            importTargetsToolStripMenuItem.Enabled = enable;
            exportTargetsToolStripMenuItem.Enabled = enable;
            saveAsImageFileToolStripMenuItem.Enabled = enable;
            printToolStripMenuItem.Enabled = enable;

            tabControl1.Visible = enable;
        }

        private void loadPageSetup()
        {
            if (Project == null ||
                Project.ModelWell == null ||
                Project.ProjectSettings == null) return;

            EnableMenuItems(true);

            // project
            this.Text = "PathFinder Pay Zone Steering Main Form --- " + Project.ProjectName;
            this.textBoxProject.Text = Project.ProjectName;
            this.textBoxModelDB.Text = Project.ModelWell.FileFullName;
            this.textBoxConfigFileFullName.Text = Project.GetConfigFileFullName();

            // source and actual well
            this.textBoxSourceDB.Text = Project.ProjectSettings.SourceWellFileFullName;
            this.textBoxActualDB.Text = Project.ProjectSettings.ActualWellFileFullName;
            this.buttonSourceDB.Enabled = true;
            this.buttonActualDB.Enabled = true;
            bool visible = false;
            visible = Project.ProjectSettings.SrcSurveyFileFullName != String.Empty;
            this.labelSourceSurvey.Visible = visible;
            this.textBoxSourceSurveyFile.Visible = visible;
            visible = Project.ProjectSettings.ActSurveyFileFullName != String.Empty;
            this.labelActualSurvey.Visible = visible;
            this.textBoxActualSurveyFile.Visible = visible;
            this.textBoxSourceSurveyFile.Text = Project.ProjectSettings.SrcSurveyFileFullName;
            this.textBoxActualSurveyFile.Text = Project.ProjectSettings.ActSurveyFileFullName;

            // units
            this.comboBoxDistanceUnit.Text = Project.ProjectSettings.LengthUnit;
            this.comboBoxSonicUnit.Text = Project.ProjectSettings.SonicUnit;
            this.textBoxGeographicOrigin.Text = Project.ProjectSettings.ProjLocDesc;

            // additional well list
            this.listBoxOtherWells.Items.Clear();
            if (Project.AdditionalWellList != null)
            {
                foreach (PFWell well in Project.AdditionalWellList)
                {
                    //String fileFullName = well.SurveyFileFullName;
                    //String wellName = Path.GetFileNameWithoutExtension(fileFullName);
                    this.listBoxOtherWells.Items.Add(well.Name);
                }
            }

            DisplayProjectSummary();
        }

        //private void savePageSetup()
        //{
        //    if (project == null || project.ProjectSettings == null) return;

        //    // from page control to page class
        //    setupPage.ProjectName = this.textBoxProject.Text;
        //    setupPage.ModelDBFileFullName = this.textBoxModelDB.Text;
        //    setupPage.SourceDBFileFullName = this.textBoxSourceDB.Text;
        //    setupPage.ActulaDBFileFullName = this.textBoxActualDB.Text;
        //    setupPage.LengthUnit = this.comboBoxDistanceUnit.Text;
        //    setupPage.SonicUnit = this.comboBoxSonicUnit.Text;
        //    setupPage.TieInReferencePointDescription = this.textBoxGeographicOrigin.Text;

        //    // from page class to project
        //    //setupPage.Save();
        //    //project.ProjectName = projectName;
        //    //project.ModelWell.FileFullName = modelDBFileFullName;
        //    project.ActualWell.FileFullName = actualDBFileFullName;
        //    project.SourceWell.FileFullName = sourceDBFileFullName;
        //    project.ProjectSettings.LengthUnit = lengthUnit;
        //    project.ProjectSettings.SonicUnit = sonicUnit;
        //    project.ProjectSettings.TieInDesc = tieInReferencePointDescription;
        //}

        private void buttonSourceDB_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.InitialDirectory = currentWorkingDirectory;
            dlg.Filter = "Access DB files (*.pzsdb)|*.pzsdb";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (Project.ChangeSourceDB(dlg.FileName) == true)
                {   // successfully changed the DB
                    textBoxSourceDB.Text = dlg.FileName;

                    // check if the survey file has been specified
                    if (Project.SourceWell != null && Project.SourceWell.SurveyList != null)
                    {
                        PFEventArgs pe = new PFEventArgs(PFEventNumber.Dataset);
                        // comment out, because the event also fired in ChangeDB()
                        //project.OnChangeWell(project.SourceWell, pe);
                    }
                }
            }
        }

        private void buttonActualDB_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.InitialDirectory = currentWorkingDirectory;
            dlg.Filter = "Access DB files (*.pzsdb)|*.pzsdb";
            dlg.FilterIndex = 0;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (Project.ChangeActualDB(dlg.FileName) == true)
                {   // successfully changed the DB
                    textBoxActualDB.Text = dlg.FileName;

                    // check if the survey file has been specified
                    if (Project.ActualWell != null && Project.ActualWell.SurveyList != null)
                    {
                        PFEventArgs pe = new PFEventArgs(PFEventNumber.Dataset);
                        // comment out, because the event also fired in ChangeDB()
                        //project.OnChangeWell(project.ActualWell, pe);
                    }
                }
            }
        }

        private void buttonLoadSourceSurvey_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            if (Project.LoadSourceSurvey() == true)
            {
                labelSourceSurvey.Visible = true;
                textBoxSourceSurveyFile.Visible = true;
                textBoxSourceSurveyFile.Text = Project.SourceWell.SurveyFileFullName;

                //update source well summary
                textBoxSourceNorth.Text = Project.SourceWell.WellLocation.North.ToString();
                textBoxSourceEast.Text = Project.SourceWell.WellLocation.East.ToString();
                textBoxSourceTvd.Text = Project.SourceWell.WellLocation.Tvd.ToString();
                textBoxSrcTieInNorth.Text = Project.SourceWell.TieIn.NS.ToString();
                textBoxSrcTieInEast.Text = Project.SourceWell.TieIn.EW.ToString();
                textBoxSrcTieInTvd.Text = Project.SourceWell.TieIn.TVD.ToString();

                // check if the database file has been specified
                if (Project.SourceWell != null && Project.SourceWell.DatasetList != null)
                {
                    PFEventArgs pe = new PFEventArgs(PFEventNumber.Survey);
                    // comment out, because the event also fired in ChangeDB()
                    //project.OnChangeWell(project.SourceWell, pe);
                }
            }
        }

        private void buttonLoadActualSurvey_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            if (Project.LoadActualSurvey() == true)
            {
                labelActualSurvey.Visible = true;
                textBoxActualSurveyFile.Visible = true;
                textBoxActualSurveyFile.Text = Project.ActualWell.SurveyFileFullName;

                //update actual well summary
                textBoxActualNorth.Text = Project.ActualWell.WellLocation.North.ToString();
                textBoxActualEast.Text = Project.ActualWell.WellLocation.East.ToString();
                textBoxActualTvd.Text = Project.ActualWell.WellLocation.Tvd.ToString();
                textBoxActualTieInNorth.Text = Project.ActualWell.TieIn.NS.ToString();
                textBoxActualTieInEast.Text = Project.ActualWell.TieIn.EW.ToString();
                textBoxActualTieInTvd.Text = Project.ActualWell.TieIn.TVD.ToString();

                // check if the database file has been specified
                if (Project.ActualWell != null && Project.ActualWell.DatasetList != null)
                {
                    PFEventArgs pe = new PFEventArgs(PFEventNumber.Survey);
                    // comment out, because the event also fired in ChangeDB()
                    //project.OnChangeWell(project.ActualWell, pe);
                }
            }
        }

        private void comboBoxDistanceUnit_OnSelectionChanged(object sender, EventArgs e)
        {
            Project.ProjectSettings.LengthUnit = this.comboBoxDistanceUnit.Text;
        }

        private void comboBoxSonicUnit_OnSelectionChanged(object sender, EventArgs e)
        {
            Project.ProjectSettings.SonicUnit = this.comboBoxSonicUnit.Text;
        }

        private void textBoxGeographicOrigin_LostFocus(object sender, EventArgs e)
        {
            Project.ProjectSettings.ProjLocDesc = this.textBoxGeographicOrigin.Text;
        }

        private void listBoxOtherWells_MouseHover(object sender, EventArgs e)
        {
            //Point v = this.listBoxOtherWells.PointToClient(Cursor.Position);
            //int index = listBoxOtherWells.IndexFromPoint(v);
            //ToolTip tt = new ToolTip();
            //String caption = index.ToString();
            //tt.SetToolTip(listBoxOtherWells, caption);
            //tt.InitialDelay = 100;
            //tt.AutoPopDelay = 5000;
            //tt.Show(caption, listBoxOtherWells);
        }

        private void listBoxOtherWells_MouseDown(object sender, MouseEventArgs me)
        {
            if (me.Button == MouseButtons.Right)
            {
                if (this.listBoxOtherWells.SelectedItems.Count <= 0)
                {
                    this.contextMenuAddRemove.Items[1].Visible = false;
                }
                else
                {
                    this.contextMenuAddRemove.Items[1].Visible = true;
                }
                this.contextMenuAddRemove.Show(Cursor.Position);
            }
        }
        #endregion

        #region PZS page
        private void tabPagePZS_GotFocus(object sender, System.EventArgs e)
        {
        }

        private void tabPagePZS_Paint(object sender, PaintEventArgs e)
        {
            graphicsViewPZS.Draw();
        }

        private void tabPagePZS_Resize(object sender, EventArgs e)
        {
            //if (graphicsViewPZS != null) graphicsViewPZS.Resize();
            if (graphicsViewPZSPrimary   != null) graphicsViewPZSPrimary.Resize();
            if (graphicsViewPZSSecondary != null) graphicsViewPZSSecondary.Resize();
        }

        private void tabPagePZS_Click(object sender, EventArgs e)
        {
            //graphicsViewPZS.Click(e);
        }

        private void tabPagePZS_DoubleClick(object sender, EventArgs e)
        {
            //graphicsViewPZS.DoubleClick(e);
        }

        private void tabPagePZS_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            graphicsViewPZS.OnMouseDown(e);
        }

        private void tabPagePZS_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Reset();
            sw.Start();
            graphicsViewPZS.OnMouseUp(e);
            toolStripStatusDebug.Text = ((double)sw.ElapsedMilliseconds / 1000).ToString();

            //if (graphicsViewPZS.MouseMode == PFGraphMouseMode.AddDipPickPoint ||
            //    graphicsViewPZS.MouseMode == PFGraphMouseMode.MoveDipPickPoint ||
            //    graphicsViewPZS.MouseMode == PFGraphMouseMode.DeleteDipPickPoint)
            //{
            //    PFXYPlot plot = graphicsViewPZS.GetXYPlot(e.Location);
            //    if (plot != null && plot.PlotType == PFPlotType.XYPlotImage)
            //    {
            //        PFXYPlotImage imagePlot = (PFXYPlotImage)plot;
            //        if (imagePlot != null)
            //        {
            //            String text = imagePlot.GetDipPickResult();
            //            this.PZSViewStatusDipCalc.Text = text;
            //        }
            //    }
            //}
        }

        private void tabPagePZS_MouseMove(object sender, MouseEventArgs e)
        {
            DateTime t1 = DateTime.Now;
            // prevent from form repainting
            if (Project.ProjectSettings.IsTargetsWellPathInteractive == false) graphicsViewPZS.ReDraw = false;
            graphicsViewPZS.OnMouseMove(e);
            graphicsViewPZS.ReDraw = true;
            DateTime t2 = DateTime.Now;

            PFXYPlot plot = graphicsViewPZS.GetXYPlot(e.Location);
            if (plot != null)
            {
                double x = PFUtility.FormatFloatingNumber(plot.GetXValue(e.Location), 4);
                double y = PFUtility.FormatFloatingNumber(plot.GetYValue(e.Location), 4);
                double md = -1;
                double tvd = -1;
                double rvd = -1;
                double srcMd = -1;
                //if (plot.PlotType == PFPlotType.XYPlotMD)
                if (plot.BasePlotType() == PFPlotType.XYPlotMD)
                {
                    md = x;
                    tvd = graphicsViewPZS.MDToTVD(md);
                    rvd = graphicsViewPZS.MDToRVD(md);
                }
                else if (plot.PlotType == PFPlotType.XYPlotWellPath)
                {
                    md = x;
                    tvd = y;
                    rvd = graphicsViewPZS.MDToRVD(md);
                }
                else if (plot.PlotType == PFPlotType.XYPlotRvd)
                {
                    rvd = y;
                }

                srcMd = graphicsViewPZS.RVDToSrcMD(rvd);
                md = PFUtility.FormatFloatingNumber(md, 4);
                tvd = PFUtility.FormatFloatingNumber(tvd, 4);
                rvd = PFUtility.FormatFloatingNumber(rvd, 4);
                srcMd = PFUtility.FormatFloatingNumber(srcMd, 4);

                this.PZSViewStatusMD.Text = "MD: " + md;
                this.PZSViewStatusTVD.Text = "TVD: " + tvd;
                this.PZSViewStatusRVD.Text = "RVD: " + rvd;
                this.PZSViewStatusSrcMD.Text = "SrcMd: " + srcMd;
                this.PZSViewStatusX.Text = "X: " + x;
                this.PZSViewStatusY.Text = "Y: " + y;

                System.Diagnostics.Debug.Assert(PFProject.TheProject != null);
                if (md > 0 && PFProject.TheProject != null && PFProject.TheProject.ActualWell != null)
                {
                    Pathfinder.Survey survey = PFProject.TheProject.ActualWell.GetClosestSurveyAtMD(md);
                    double north = PFUtility.FormatFloatingNumber(survey.North, 4);
                    double east = PFUtility.FormatFloatingNumber(survey.East, 4);
                    double inc = PFUtility.FormatFloatingNumber(survey.Incl, 4);
                    double azi = PFUtility.FormatFloatingNumber(survey.Azim, 4);
                    double dls = PFUtility.FormatFloatingNumber(survey.Dls, 4);
                    Pathfinder.SurveyType type = survey.Type;
                    String label = "N:" + north + " E:" + east + " Inc:" + inc;
                    label += " Azimuth:" + azi + " Dls:" + dls + " " + type;
                    this.PZSViewStatusSurvey.Text = label;
                }
            }
            DateTime t3 = DateTime.Now;
            TimeSpan ts = t2 - t1;
            TimeSpan ts2 = t3 - t2;

            //System.Diagnostics.Debug.WriteLine("tabPagePZS_MouseMove():");
            //System.Diagnostics.Debug.WriteLine("graphicsViewPZS_MouseMove(): " + ts);
            //System.Diagnostics.Debug.WriteLine("other: " + ts2);
        }

        private void tabPagePZS_MouseWheel(object sender, MouseEventArgs e)
        {
            // this event handler doesn't work!
           graphicsViewPZS.OnMouseWheel(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            graphicsViewPZS.OnMouseWheel(e);
        }

        private void tabPagePZS_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            graphicsViewPZS.OnKeyDown(e);
        }

        private void tabPagePZS_KeyUp(object sender, KeyEventArgs e)
        {
            if (graphicsViewPZS == null) return;

            ToolStripMenuItem menu = noneToolStripMenuItem;
            foreach (ToolStripItem item in mouseModeToolStripMenuItem.DropDownItems)
            {
                if (item.GetType() == typeof(ToolStripMenuItem))
                {
                    if (((ToolStripMenuItem)item).Checked)
                    {
                        menu = (ToolStripMenuItem)item;
                        break;
                    }
                }
            }

            PFGraphMouseModeGroup mouseGroup = graphicsViewPZS.GetCurrentMouseGroup();
            switch (e.KeyCode)
            {
                case Keys.V:
                    IsPrimary = !IsPrimary;
                    SetupViews();
                    graphicsViewPZS.LayoutPlots();
                    UpdatePZSView();
                    graphicsViewPZS.ParentControl.Invalidate();
                    break;
                case Keys.J:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupOther:
                            menu = selectTargetToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            menu = addMarkerBedToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupMarkerBed:
                            menu = selectGMPToolStripMenuItem; ;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = noneToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.N:
                    menu = noneToolStripMenuItem;
                    break;
                case Keys.E:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            editTargetToolStripMenuItem1_Click(this, null);
                            break;
                        case PFGraphMouseModeGroup.MouseGroupMarkerBed:
                            editBedToolStripMenuItem_Click(this, null);
                            break;
                        default:
                            editWeToolStripMenuItem_Click(this, null);
                            break;
                    }
                    break;
                case Keys.S:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            menu = selectTargetToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = selectGMPToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.A:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            menu = addTargetToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = addGMPToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.T:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            menu = adjustTargetToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            toggleChangesToolStripMenuItem_Click(sender, e);
                            break;
                    }
                    break;
                case Keys.I:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            menu = adjustTargetInclinationToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.D:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupTarget:
                            menu = deleteTargetToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = deleteGMPToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.M:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupOther:
                            menu = movePlotToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = moveGMPToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.F:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = modifyFaultToolStripMenuItem;
                            break;
                        case PFGraphMouseModeGroup.MouseGroupMarkerBed:
                            menu = formatBedToolStripMenuItem;
                            break;
                    }
                    break;
                case Keys.B:
                    switch (mouseGroup)
                    {
                        case PFGraphMouseModeGroup.MouseGroupGMP:
                            menu = modifyBedDipToolStripMenuItem;
                            break;
                    }
                    break;
            }
            menu.Checked = true;
            OnChangeMouseMode(menu, null);

            graphicsViewPZS.OnKeyUp(e);
        }

        private void OnRVDLocationChanged(Object sender, PFEventArgs e)
        {
            isRVDChanged = true;
        }

        //private void OnPseudologChanged(Object sender, PFEventArgs e)
        //{
        //    isPseudologChanged = true;
        //}

        #endregion

        #region OpenGL 3D page
        private void pfOpenGLCtrl1_OpenGLDraw(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            //this.pfOpenGLCtrl1.Project = Project;
            this.pfOpenGLCtrl1.OpenGL_Draw(sender, e);

        }
        #endregion

        #region context menu
        private void contextMenuGraphProperty_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //for (int i = 0; i < mouseModeToolStripMenuItem.DropDownItems.Count; i++)
            //{
            //    contextMenuGraphProperty.Items.Add(mouseModeToolStripMenuItem.DropDownItems[i]);
            //}
            contextMenuGraphProperty.Items.Add(mouseModeToolStripMenuItem);
        }

        private void contextMenuGraphProperty_Closing(object sender, System.Windows.Forms.ToolStripDropDownClosingEventArgs e)
        {
            //for (int i = 0; i < contextMenuGraphProperty.Items.Count; i++)
            //{
            //    if (i > 1)
            //    mouseModeToolStripMenuItem.DropDownItems.Add(contextMenuGraphProperty.Items[i]);
            //}
            mainMenu.Items.Insert(3, mouseModeToolStripMenuItem);
        }

        private void OnShowPlotSettingDialog(object sender, EventArgs e)
        {
            graphicsViewPZS.ShowPlotSettingDialog(plotTemplates);
        }

        private void OnShowViewPropertyDialog(object sender, EventArgs e)
        {
            graphicsViewPZS.ShowViewPropertyDialog(graphTemplates);

            //PFGraphViewPZS temp = IsPrimary ? graphicsViewPZSSecondary : graphicsViewPZSPrimary;
            //temp.SynchCalculationMembers(graphicsViewPZS.GvPZSProperty);
        }

        private void OnAddWellToOtherWells(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            Project.AddWellToAdditionalWellList(this.listBoxOtherWells);
        }

        private void OnRemoveWellFromOtherWells(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            Project.RemoveWellFromAdditionalWellList(this.listBoxOtherWells);
        }
        #endregion

        #region View menu
        private void SetupViews()
        {
            primaryToolStripMenuItem.Checked = IsPrimary;
            if (IsPrimary)
            {
                graphicsViewPZS = graphicsViewPZSPrimary;
                graphicsViewPZSPrimary.Active = true;
                graphicsViewPZSSecondary.Active = false;
                this.PZSViewStatusViewType.Text = "GraphViewType: Primary";
            }
            else
            {
                graphicsViewPZS = graphicsViewPZSSecondary;
                graphicsViewPZSPrimary.Active = false ;
                graphicsViewPZSSecondary.Active = true;
                this.PZSViewStatusViewType.Text = "GraphViewType: Secondary";
            }
            addCheckMarkWhenClick(mouseModeToolStripMenuItem);            
        }

        //Update view in case some parameters are changed. Should be called when switching views
        private void UpdatePZSView()
        {
            PFGraphViewPZS temp = IsPrimary ? graphicsViewPZSSecondary : graphicsViewPZSPrimary;
            graphicsViewPZS.SynchCalculationMembers(temp.GvPZSProperty);
            if (isRVDChanged)
            {
                if (graphicsViewPZS != null) graphicsViewPZS.OnRvdLocationChanged();
                isRVDChanged = false;
            }
        }

        private void OnChangeViewType(object sender, EventArgs e)
        {
            //graphicsViewPZS.OnChangeViewType(sender, e);
            ToolStripMenuItem menuItem = (ToolStripMenuItem)sender;
            if (menuItem.Checked) IsPrimary = true;
            else IsPrimary = false; 
            SetupViews();
            graphicsViewPZS.LayoutPlots();
            UpdatePZSView();
            //this.PZSViewStatusViewType.Text = "ViewType: " + menuItem.Text;
        }

        private void OnFullView(object sender, EventArgs e)
        {
            graphicsViewPZS.FullView();
            //ToolStripItem menuItem = (ToolStripItem)sender;
            //this.PZSViewStatusMouseMode.Text = "MouseMode: " + menuItem.Text;
        }

        private void OnMapView(object sender, EventArgs e)
        {
            mapView = new PFFormMapView();
            attachMapview();
            mapView.GvMap.Subscribe(Project, graphicsViewPZS);
            mapView.FormClosed += new FormClosedEventHandler(mapView_FormClosed);
            mapView.Show();
            this.mapViewToolStripMenuItem.Enabled = false;
        }

        private void On3DView(object sender, EventArgs e)
        {
            form3DView = new PFForm3DView();
            form3DView.Project = Project;

            form3DView.FormClosed += new FormClosedEventHandler(form3DView_FormClosed);
            form3DView.Subscribe(Project, graphicsViewPZS);

            form3DView.Show();
            this.threeDViewToolStripMenuItem.Enabled = false;
        }

        private void attachMapview()
        {
            if (graphicsViewMap != null)
            {
                mapView.GvMap.MouseMode = graphicsViewMap.MouseMode;
                mapView.GvMap.MapObjectsFileFullName = graphicsViewMap.MapObjectsFileFullName;
                if (graphicsViewMap.MapViewPlot != null)
                {
                    mapView.GvMap.MapViewPlot.XYPlotSettings = graphicsViewMap.MapViewPlot.XYPlotSettings;
                    mapView.GvMap.MapViewPlot.Visible = graphicsViewMap.MapViewPlot.Visible;
                    mapView.GvMap.MapViewPlot.Title = graphicsViewMap.MapViewPlot.Title;
                    mapView.GvMap.MapViewPlot.MapObjectList = graphicsViewMap.MapViewPlot.MapObjectList;
                    //mapView.GvMap.MapViewPlot.Geology = graphicsViewMap.MapViewPlot.Geology;
                }
            }
            graphicsViewMap = mapView.GvMap;

//            mapView.GvMap.Project = project;
        }

        private void OnCalculateWellPath(object sender, EventArgs e)
        {
            if (this.graphicsViewPZS == null) return;

            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Reset();
            sw.Start();
            graphicsViewPZS.ReCalculateWellPath();
            toolStripStatusDebug.Text = ((double)sw.ElapsedMilliseconds / 1000).ToString();
        }
        
        private void OnExportPseudologCurves(object sender, EventArgs e)
        {
            if (this.graphicsViewPZS == null) return;

            graphicsViewPZS.ExportPseudologCurves();
        }

        private void OnViewMessageWindow(object sender, EventArgs e)
        {
            if (this.graphicsViewPZS == null) return;

            graphicsViewPZS.ViewMessageWindow();
        }

        private void mouseModeToolStripMenuItem_MouseHover(object sender, System.EventArgs e)
        {
            System.Diagnostics.Debug.Assert(PFProject.TheProject != null);
            if (graphicsViewPZS == null ||
                PFProject.TheProject == null ||
                PFProject.TheProject.Geology == null ||
                PFProject.TheProject.Geology.PathGeoMod == null) return;

            bool CanUndo = PFProject.TheProject.Geology.PathGeoMod.CanUndo;
            bool CanRedo = PFProject.TheProject.Geology.PathGeoMod.CanRedo;
            this.undoToolStripMenuItem.Enabled = CanUndo;
            this.redoToolStripMenuItem.Enabled = CanRedo;

            //addCheckMarkWhenClick(mouseModeToolStripMenuItem);
        }
        #endregion

        #region Mouse Mode
        private void OnChangeMouseMode(object sender, EventArgs e)
        {
            graphicsViewPZS.OnChangeMouseMode(sender, e);
            ToolStripMenuItem menuItem = (ToolStripMenuItem)sender;
            this.PZSViewStatusMouseMode.Text = "MouseMode: " + menuItem.Text;
            addCheckMarkWhenClick(mouseModeToolStripMenuItem);
            //addCheckMarkWhenClick(menuItem);
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.UndoModifyGeology();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.RedoModifyGeology();
        }

        private void toggleChangesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.ToggleGeologyModification();
        }

        private void deleteAllGMPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.DeleteAllGMP();
        }

        private void dipAsRegionalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.SetDipAsRegional();
        }

        private void zeroFaultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.SetZeroFault();
        }

        private void dipPickingToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            graphicsViewPZS.ShowDipPickingDialog();
        }

        private void addCheckMarkWhenClick(ToolStripMenuItem menuItem)
        {
            String mouseModeText = graphicsViewPZS.MouseMode.ToString();
            foreach (ToolStripItem item in mouseModeToolStripMenuItem.DropDownItems)
            {
                if (item.Text != String.Empty)
                {
                    String displayText = item.Text.Replace(" ", "");
                    // assume display text and enum text differs only by spaces
                    bool match = (String.Compare(displayText, mouseModeText, true) == 0);
                    ToolStripMenuItem tempItem = (ToolStripMenuItem)item;
                    if (tempItem != null) tempItem.Checked = match;
                }
            }
            //noneToolStripMenuItem.Checked = false;
            //zoomToolStripMenuItem.Checked = false;
            //panToolStripMenuItem.Checked = false;
            //selectToolStripMenuItem.Checked = false;

            //selectTargetToolStripMenuItem.Checked = false;
            //addTargetToolStripMenuItem.Checked = false;
            //adjustTargetToolStripMenuItem.Checked = false;
            //adjustTargetInclinationToolStripMenuItem.Checked = false;

            //addMarkerBedToolStripMenuItem.Checked = false;

            //selectGMPToolStripMenuItem.Checked = false;
            //addGMPToolStripMenuItem.Checked = false;
            //deleteGMPToolStripMenuItem.Checked = false;
            //moveGMPToolStripMenuItem.Checked = false;
            //modifyFaultToolStripMenuItem.Checked = false;
            //modifyBedDipToolStripMenuItem.Checked = false;

            //setFixedRVDLocationToolStripMenuItem.Checked = false;
            //vectorModeToolStripMenuItem.Checked = false;

            //menuItem.Checked = true;
        }
        #endregion

        #region Tools menu
#if false
        private void OnLasToAccessDB(object sender, EventArgs e)
        {
            PFLasToAccessDBDlg dlg = new PFLasToAccessDBDlg();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                PFLas las = new PFLas(dlg.LasFileFullName);
                if (las.LoadFile() == false)
                {
                    String msg = "Failed to load Las file!";
                    MessageBox.Show(msg);
                    return;
                }

                String accessDBFileFullName = Path.Combine(dlg.AccessDBFileDirectory, dlg.AccessDBFileName);
                using (PFAccessWellDB accessDB = new PFAccessWellDB(accessDBFileFullName))
                {
                    if (accessDB.New() == false)
                    {
                        String msg = "Failed to create access DB file!";
                        MessageBox.Show(msg);
                        return;
                    }

                    if (accessDB.Open(PFConnectionMode.Exclusive))
                    //                if (accessDB.Open())
                    {
                        PFDBConversion.LasToAccessDB(las, accessDB);
                        accessDB.Close();
                    }
                }
            }
        }

        private void OnAccessDBToLas(object sender, EventArgs e)
        {
            PFAccessDBToLasDlg dlg = new PFAccessDBToLasDlg();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                String lasFileFullName = Path.Combine(dlg.LasFileDirectory, dlg.LasFileName);
                if (lasFileFullName.LastIndexOf('.') < 0) lasFileFullName += ".las";
                PFLas las = new PFLas(lasFileFullName);

                using (PFAccessWellDB accessDB = new PFAccessWellDB(dlg.AccessDBFileFullName))
                {
                    if (!accessDB.Open(PFConnectionMode.ReadOnly)) return;

                    PFDBConversion.AccessDBToLas(accessDB, las);
                    las.SaveFile(lasFileFullName);
                    accessDB.Close();
                }
            }
        }

        private void OnSurveyFileToAccessDB(object sender, EventArgs e)
        {
            PFSurveyFileToAccessDBDlg dlg = new PFSurveyFileToAccessDBDlg();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                String accessDBFileFullName = Path.Combine(dlg.AccessDBFileDirectory, dlg.AccessDBFileName);

                using (PFAccessWellDB accessDB = new PFAccessWellDB(accessDBFileFullName))
                {
                    if (File.Exists(accessDBFileFullName) == false)
                    {
                        if (accessDB.New() == false)
                        {
                            String msg = "Failed to create access DB file!";
                            MessageBox.Show(msg);
                            return;
                        }
                    }
                    //                else
                    {
                        if (accessDB.Open(PFConnectionMode.Exclusive) == false)
                        {
                            String msg = "Failed to open the access DB file!";
                            MessageBox.Show(msg);
                            return;
                        }
                    }

                    PFDBConversion.SurveyFileToAccessDB(dlg.SurveyFileFullName, accessDB);
                    accessDB.Close();
                }
            }
        }

        private void OnAccessDBToSurveyFile(object sender, EventArgs e)
        {
            PFAccessDBToSurveyFileDlg dlg = new PFAccessDBToSurveyFileDlg();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                String surveyFileFullName = Path.Combine(dlg.SurveyFileDirectory, dlg.SurveyFileName);

                using (PFAccessWellDB accessDB = new PFAccessWellDB(dlg.AccessDBFileFullName))
                {
                    if (accessDB.Open(PFConnectionMode.Exclusive))
                    {
                        String depthUnit = accessDB.DepthUnit;
                        PFDBConversion.AccessDBToSurveyFile(accessDB, surveyFileFullName, depthUnit);
                        accessDB.Close();
                    }
                    
                }
            }
        }

        private void OnLasAccessDB(object sender, EventArgs e)
        {
            PFLasDBDlg dlg = new PFLasDBDlg();

            if (dlg.ShowDialog() == DialogResult.OK)
            {
            }
            
        }
#endif

        private void OnToolsOptions(object sender, EventArgs e)
        {
            PFToolsOptionDlg dlg = new PFToolsOptionDlg(this);
            dlg.ProjectListDirectory = projectsDirectory;
            dlg.CurrentWorkingDirectory = currentWorkingDirectory;
            dlg.SurveyColors = pzsSettings.SurveyColors;
            dlg.InitialDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                SaveToolsOptions(dlg);
            }
        }

        public void SaveToolsOptions(PFToolsOptionDlg dlg)
        {
            projectsDirectory = dlg.ProjectListDirectory;
            currentWorkingDirectory = dlg.CurrentWorkingDirectory;

            pzsSettings.ProjectsDirectory = projectsDirectory;
            pzsSettings.CurrentWorkingDirectory = currentWorkingDirectory;
            pzsSettings.SurveyColors = dlg.SurveyColors;
            SurveyColorsChanged();
        }

        private void SurveyColorsChanged()
        {
            PFSurveyColors newColors = pzsSettings.SurveyColors;
            if (graphicsViewMap != null)
            {
                graphicsViewMap.SurveyColors = newColors;
                graphicsViewMap.MapViewPlot.XYPlotSettings.SurveyColors = newColors;
                graphicsViewMap.Draw();
            }

            if (graphicsViewPZS != null)
            {
                graphicsViewPZS.SurveyColors = newColors;
                foreach (PFXYPlot xyPlot in graphicsViewPZS.XYPlots)
                {
                    if (xyPlot != null)
                    {
                        xyPlot.XYPlotSettings.SurveyColors = graphicsViewPZS.SurveyColors;
                    }
                }
                graphicsViewPZS.Draw();
            }
        }
        #endregion

        #region File menu
        private bool SaveCurrentProject()
        {
            //no project is opened
            if (!tabControl1.Visible) return true;

            // save current project
            if (Project != null)
            {
                DialogResult dr = MessageBox.Show("Save current project?", "New Project",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    this.OnSaveProject(this, null);
                }
                else if (dr == DialogResult.Cancel)
                {
                    return false;
                }
            }
            return true;
        }

        private void OnNewProject(object sender, EventArgs e)
        {
            if (!SaveCurrentProject()) return;

            CloseProject();

            PFNewProjectDlg dlg = new PFNewProjectDlg();
            dlg.ProjectFolder = projectsDirectory;
            dlg.InitialDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                //// save current project
                //if (project != null)
                //{
                //    DialogResult dr = MessageBox.Show("Save current project?", "New Project",
                //        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                //    if (dr == DialogResult.Yes)
                //    {
                //        this.OnSaveProject(this, e);
                //    }
                //    else if (dr == DialogResult.Cancel)
                //    {
                //        return;
                //    }
                //}

                String projectName = dlg.ProjectName;
                currentWorkingDirectory = dlg.ProjectFolder;
                //String projectName = projectName;
                String modelDBFileFullName = Path.Combine(currentWorkingDirectory, projectName + ".pzsdb");
                PFProject.createProject(projectName, currentWorkingDirectory);
                if (Project.New(dlg.LengthUnit) == false) return;
                if (Project.Load() == false) return;
                Project.ProjectSettings.LengthUnit = dlg.LengthUnit;
                Project.ProjectSettings.SonicUnit = dlg.SonicUnit;
                Project.ProjectSettings.ProjLocDesc = dlg.ProjLocDesc;
                Project.ProjectSettings.ProjLocNADNorth = dlg.ProjLocNADNorth;
                Project.ProjectSettings.ProjLocNADEast = dlg.ProjLocNADEast;
                Pathfinder.Unit unit = Project.ProjectSettings.LengthUnit;
                Pathfinder.Target.UnitsFeet = (unit == Pathfinder.Unit.Distance.FEET);
                loadPageSetup();

                pzsSettings.LastProjectName = projectName;
                pzsSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                pzsSettings.AddToRecentProjectList(Project.GetConfigFileFullName());

                // refresh views
                graphicsViewPZSPrimary = new PFGraphViewPZS(this.tabPagePZS);
                graphicsViewPZSSecondary = new PFGraphViewPZS(this.tabPagePZS);
                graphicsViewPZS = graphicsViewPZSPrimary;
                IsPrimary = true;
                SetupViews();
                //graphicsViewPZS.PlotTemplates = plotTemplates;
                graphicsViewMap = new PFGraphViewMap();
                refreshView();
            }
        }

        private void OnOpenProject(object sender, EventArgs e)
        {
            if (!SaveCurrentProject()) return;

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.InitialDirectory = this.projectsDirectory;
            dlg.Filter = "PZS configuration files (*.pzscfg)|*.pzscfg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                CloseProject();
                OpenProject(dlg.FileName);
            }
        }

        private void OnSaveProject(object sender, EventArgs e)
        {
            /// Serialization code
            String configFile = Project.GetConfigFileFullName();
            SerialObject = new PFSerialization();

            // transport project's property to projectsettings
            Project.Save();

            SerialObject.ProjectSettings = Project.ProjectSettings;
            SerialObject.ModelWell = Project.ModelWell;
            SerialObject.SourceWell = Project.SourceWell;
            SerialObject.ActualWell = Project.ActualWell;
            SerialObject.AdditionalWellList = Project.AdditionalWellList;
            SerialObject.GeometryObjectList = Project.GeometryObjectList;
            SerialObject.TargetList = Project.TargetList;
            SerialObject.Geology = Project.Geology;
            //SerialObject.ImageRHOBDIDataset = Project.ImageRHOBDIDataset;
            //SerialObject.HoleSizeDataset = Project.HoleSizeDataset;
            //SerialObject.IsInch = Project.IsInch;
            //SerialObject.RHOBDI = Project.RHOBDI;
            //SerialObject.IPEDI = Project.IPEDI;
            SerialObject.HoleSizeImageDI = Project.HoleSizeImageDI;
            SerialObject.ResTool = (int)(Project.ResTool);
            SerialObject.EvaluateCurves = Project.EvaluateCurves;
            SerialObject.RtCurveName = Project.RtCurveName;
            SerialObject.ResCalcTolerance = Project.ResCalcTolerance;
            SerialObject.resStep = Project.ResStep;

            SerialObject.GvPZS = graphicsViewPZSPrimary;
            SerialObject.GvPZSSecondary = graphicsViewPZSSecondary;
            SerialObject.GvMap = mapView.GvMap;
            SerialObject.IsPrimary = IsPrimary;

            //// XML serialization
            //TextWriter tw = new StreamWriter(configFile);
            //XmlSerializer serializer = new XmlSerializer(typeof(PFSerialization));
            //serializer.Serialize(tw, SerialObject);

            // Binary Serialization
            Stream stream = new FileStream(configFile, FileMode.Create);
            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                formatter.Serialize(stream, SerialObject);
            }
            catch (SerializationException se)
            {
                String debugMsg = "Error: PFPZSMainForm::OnSaveProject(): " + se.Message;
                PFUtility.DebugLog(debugMsg);
            }

            stream.Close();
            stream.Dispose();

            /// Serialization code


            // database need not save

            //// save projectSettings
            //if (project != null)
            //{
            //    project.Save();
            //}

            //if (this.mapView != null)
            //{
            //    mapView.Save();
            //}

            // save pzsSettings
            if (pzsSettings != null)
            {
                pzsSettings.LastProjectName = Project.ProjectName;
                pzsSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                pzsSettings.MainForm.Location = Location;
                pzsSettings.MainForm.Size = Size;
                pzsSettings.Save();
            }
        }

        private void CloseProject()
        {
            PFProject.closeProject();
            EnableMenuItems(false);
        }

        private void DeserializeViews()
        {
            // PZS view
            // create a new primary PZS view
            graphicsViewPZSPrimary = new PFGraphViewPZS(this.tabPagePZS);
            graphicsViewPZSPrimary.NumMDPlots = 0;
            graphicsViewPZSPrimary.NumRVDPlots = 0;

            // create a new secondary PZS view
            graphicsViewPZSSecondary = new PFGraphViewPZS(this.tabPagePZS);
            graphicsViewPZSSecondary.NumMDPlots = 0;
            graphicsViewPZSSecondary.NumRVDPlots = 0;

            IsPrimary = SerialObject.IsPrimary;

            for (int ii = 0; ii < 2; ii++)
            {
                PFGraphViewPZS toView, fromView;
                if (ii == 0)
                {
                    toView = graphicsViewPZSPrimary;
                    fromView = SerialObject.GvPZS;
                }
                else
                {
                    if (SerialObject.GvPZSSecondary != null)
                    {
                        toView = graphicsViewPZSSecondary;
                        fromView = SerialObject.GvPZSSecondary;
                    }
                    //loading from old project file before implementing templates
                    else
                    {
                        graphicsViewPZSSecondary.CloneSerialized(graphicsViewPZSPrimary);
                        break;
                    }
                }

                if (fromView != null)
                {
                    toView.hideAllPlots();
                    toView.MouseMode = PFGraphMouseMode.None; //fromView.MouseMode;
                    toView.ViewOption = fromView.ViewOption;
                    if (fromView.GvPZSProperty != null)
                    {
                        toView.GvPZSProperty = fromView.GvPZSProperty;
                        toView.GvPZSProperty.UseFixedRvdLocation = true;
                    }

                    if (fromView.XYPlots != null)
                    {
                        for (int i = 0; i < fromView.XYPlots.Length; i++)
                        {
                            PFXYPlot plot = fromView.XYPlots[i];
                            if (plot == null) continue;

                            // toView.XYPlots[i] == null??

                            //determine where to put the plot based on the plot type.
                            //see PFGraphViewPZS.createPlot() for details.
                            PFXYPlot slot = toView.XYPlots[i];
                            switch (plot.PlotType)
                            {
                                case PFPlotType.XYPlotWellPath:
                                    slot = toView.XYPlots[i];
                                    break;
                                case PFPlotType.XYPlotRvd:
                                    slot = toView.XYPlots[toView.NumRVDPlots + PFGraphViewPZS.fixedPlotsOnView];
                                    if (plot.Visible) ++toView.NumRVDPlots;
                                    break;
                                case PFPlotType.XYPlotMD:
                                case PFPlotType.XYPlotImage:
                                    slot = toView.XYPlots[toView.NumMDPlots + PFGraphViewPZS.fixedPlotsOnView + PFGraphViewPZS.maxPlotsOnView / 2];
                                    if (plot.Visible) ++toView.NumMDPlots;
                                    break;
                            }
                            //slot.PlotType = plot.PlotType;
                            slot.Location = plot.Location;
                            slot.Size = plot.Size;
                            slot.Visible = plot.Visible;

                            if (plot.DatasetList != null)
                            {
                                slot.DatasetList = plot.DatasetList;
                            }
                            if (plot.XYPlotSettings != null)
                            {
                                if (plot.XYPlotSettings.DisplayPropertyList == null)
                                {
                                    slot.XYPlotSettings.DisplayPropertyList = new List<PFDisplayProperty>();
                                }
                                slot.XYPlotSettings = plot.XYPlotSettings;
                            }
                            slot.SetPlotTitle();
                        }
                    }
                }
            }
            graphicsViewPZSPrimary.SetShowGMPFlags();
            graphicsViewPZSSecondary.SetShowGMPFlags();
            graphicsViewPZSPrimary.RVDChanged += new PFEvent(OnRVDLocationChanged);
            //graphicsViewPZSPrimary.PseudologChanged += new PFEvent(OnPseudologChanged);
            graphicsViewPZSSecondary.RVDChanged += new PFEvent(OnRVDLocationChanged);
            //graphicsViewPZSSecondary.PseudologChanged += new PFEvent(OnPseudologChanged);
            graphicsViewPZSPrimary.Resize();
            graphicsViewPZSSecondary.Resize();
        }

        private void OpenProject(String fileFullName)
        {
            // prevent open project from recent project and doucle click project file
            if (license == null || license.HasPZSLicense == false) return;

            PFProject.closeProject();

            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Reset();
            sw.Start();
            
            String projectName = Path.GetFileNameWithoutExtension(fileFullName);
            currentWorkingDirectory = Path.GetDirectoryName(fileFullName);            
            String modelDBFileFullName = Path.Combine(currentWorkingDirectory, projectName + ".pzsdb");
            
            // Binary deserialization
            String configFile = Path.ChangeExtension(modelDBFileFullName, ".pzscfg");
            Stream stream = new FileStream(configFile, FileMode.Open);
            using (new WaitCursor())
            {
                using (PFStartUpForm f = new PFStartUpForm())
                {
                    f.MessageText = "Loading project: " + Path.GetFileNameWithoutExtension(fileFullName) + "......";
                    f.Show();
                    f.Refresh();
                    try
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        SerialObject = (PFSerialization)formatter.Deserialize(stream);

                        //overwrite the project and model filenames by actual .pzscfg file name in case of rename both .pzscfg and model DB name.
                        SerialObject.ProjectSettings.FileFullName = fileFullName;
                        SerialObject.ModelWell.FileFullName = modelDBFileFullName;
                        /// Deserialization code

                        //validate settings loaded
                        if (!SerialObject.ValidateSettings(currentWorkingDirectory)) return;

                        PFProject.createProject(projectName, currentWorkingDirectory);
                        Project.ProjectSettings = SerialObject.ProjectSettings;

                        if (SerialObject.AdditionalWellList != null)
                        {
                            Project.AdditionalWellList = SerialObject.AdditionalWellList;
                        }

                        if (SerialObject.GeometryObjectList != null)
                        {
                            Project.GeometryObjectList = SerialObject.GeometryObjectList;
                        }

                        if (SerialObject.TargetList != null)
                        {
                            Project.TargetList = SerialObject.TargetList;
                            Project.ActualWell.SetTargetList(Project.TargetList);
                        }

                        if (SerialObject.Geology != null)
                        {
                            Project.Geology = SerialObject.Geology;
                        }

                        Project.HoleSizeImageDI = SerialObject.HoleSizeImageDI;
                        Project.ResTool = (Pathfinder.ResistivityTools)SerialObject.ResTool;
                        Project.EvaluateCurves = SerialObject.EvaluateCurves;
                        Project.RtCurveName = SerialObject.RtCurveName;
                        Project.ResCalcTolerance = SerialObject.ResCalcTolerance;
                        Project.ResStep = SerialObject.resStep;

                        DeserializeViews();

                        // Map view
                        // create a new Map view
                        graphicsViewMap = new PFGraphViewMap();
                        if (SerialObject.GvMap != null)
                        {
                            graphicsViewMap.MouseMode = SerialObject.GvMap.MouseMode;
                            graphicsViewMap.MapObjectsFileFullName = SerialObject.GvMap.MapObjectsFileFullName;
                            if (SerialObject.GvMap.MapViewPlot != null)
                            {
                                graphicsViewMap.MapViewPlot = SerialObject.GvMap.MapViewPlot;
                                if (SerialObject.GvMap.MapViewPlot.XYPlotSettings != null)
                                {
                                    if (SerialObject.GvMap.MapViewPlot.XYPlotSettings.DisplayPropertyList == null)
                                    {
                                        SerialObject.GvMap.MapViewPlot.XYPlotSettings.DisplayPropertyList = new List<PFDisplayProperty>();
                                    }
                                    graphicsViewMap.MapViewPlot.XYPlotSettings = SerialObject.GvMap.MapViewPlot.XYPlotSettings;
                                }
                                graphicsViewMap.MapViewPlot.Visible = SerialObject.GvMap.MapViewPlot.Visible;
                                graphicsViewMap.MapViewPlot.Title = SerialObject.GvMap.MapViewPlot.Title;
                                graphicsViewMap.MapViewPlot.MapObjectList = SerialObject.GvMap.MapViewPlot.MapObjectList;
                            }
                        }

                        // source and actual well Inc Azimuth curve names
                        if (SerialObject.SourceWell != null)
                        {
                            Project.SourceWell.IncCurveName = SerialObject.SourceWell.IncCurveName;
                            Project.SourceWell.AziCurveName = SerialObject.SourceWell.AziCurveName;
                        }

                        if (SerialObject.ActualWell != null)
                        {
                            Project.ActualWell.IncCurveName = SerialObject.ActualWell.IncCurveName;
                            Project.ActualWell.AziCurveName = SerialObject.ActualWell.AziCurveName;
                        }

                        long tt2 = sw.ElapsedMilliseconds;
                        sw.Reset();
                        sw.Start();

                        if (Project.Open() == false) return;
                        long tt1 = sw.ElapsedMilliseconds;
                        if (Project.Load() == false) return;
                        tt2 = sw.ElapsedMilliseconds;

                        // source and actual well properties
                        if (SerialObject.SourceWell != null)
                        {
                            Project.SourceWell.WellLocation = SerialObject.SourceWell.WellLocation;
                            Project.SourceWell.TieIn = SerialObject.SourceWell.TieIn;
                            Project.SourceWell.TstCurveName = SerialObject.SourceWell.TstCurveName;
                            //project.SourceWell.IncCurveName = SerialObject.SourceWell.IncCurveName;
                            //project.SourceWell.AziCurveName = SerialObject.SourceWell.AziCurveName;
                            Project.SourceWell.ExtrapTrend = SerialObject.SourceWell.ExtrapTrend;
                            Project.SourceWell.ExtrapStraight = SerialObject.SourceWell.ExtrapStraight;
                        }

                        if (SerialObject.ActualWell != null)
                        {
                            Project.ActualWell.WellLocation = SerialObject.ActualWell.WellLocation;
                            Project.ActualWell.TieIn = SerialObject.ActualWell.TieIn;
                            //project.ActualWell.IncCurveName = SerialObject.ActualWell.IncCurveName;
                            //project.ActualWell.AziCurveName = SerialObject.ActualWell.AziCurveName;
                            Project.ActualWell.ExtrapTrend = SerialObject.ActualWell.ExtrapTrend;
                            Project.ActualWell.ExtrapStraight = SerialObject.ActualWell.ExtrapStraight;
                            Project.ActualWell.DipPickList = SerialObject.ActualWell.DipPickList;
                        }

                        pzsSettings.CurrentWorkingDirectory = currentWorkingDirectory;
                        pzsSettings.LastProjectName = projectName;
                        pzsSettings.AddToRecentProjectList(Project.GetConfigFileFullName());

                        loadPageSetup();
                        // refresh views
                        refreshView();
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                    }
                    finally
                    {
                        stream.Close();
                    }
                } // end using form              
            }// end of using new waitcursor

            //toolStripStatusDebug.Text = ((double)sw.ElapsedMilliseconds / 1000).ToString();
        }

        private void DisplayProjectSummary()
        {
            //origins
            textBoxSourceNorth.Text = Project.SourceWell.WellLocation.North.ToString();
            textBoxSourceEast.Text = Project.SourceWell.WellLocation.East.ToString();
            textBoxSourceTvd.Text = Project.SourceWell.WellLocation.Tvd.ToString();
            textBoxActualNorth.Text = Project.ActualWell.WellLocation.North.ToString();
            textBoxActualEast.Text = Project.ActualWell.WellLocation.East.ToString();
            textBoxActualTvd.Text = Project.ActualWell.WellLocation.Tvd.ToString();
            textBoxGeoNorth.Text = Project.Geology == null ? "" : Project.Geology.GeologyOrigin.North.ToString();
            textBoxGeoEast.Text = Project.Geology == null ? "" : Project.Geology.GeologyOrigin.East.ToString();
            textBoxGeoTvd.Text = Project.Geology == null ? "" : Project.Geology.GeologyOrigin.Tvd.ToString();

            //tie-in
            textBoxSrcTieInNorth.Text = Project.SourceWell.TieIn.NS.ToString();
            textBoxSrcTieInEast.Text = Project.SourceWell.TieIn.EW.ToString();
            textBoxSrcTieInTvd.Text = Project.SourceWell.TieIn.TVD.ToString();
            textBoxActualTieInNorth.Text = Project.ActualWell.TieIn.NS.ToString();
            textBoxActualTieInEast.Text = Project.ActualWell.TieIn.EW.ToString();
            textBoxActualTieInTvd.Text = Project.ActualWell.TieIn.TVD.ToString();

            //geology
            pfFileTextBoxGeology.Text = Project.Geology == null ? "" : Project.Geology.FileFullName;
            textBoxNumOfBeds.Text = (Project.Geology == null || Project.Geology.GeologyBedList == null) ? "0" : Project.Geology.GeologyBedList.Count.ToString();
        }

        private void OnExit(object sender, EventArgs e)
        {
            base.Close();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (tabControl1.Visible)
            {
                DialogResult dr = MessageBox.Show("Save project?", "Exit",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    this.OnSaveProject(this, e);
                }
                else if (dr == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }

            base.OnClosing(e);
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = fileToolStripMenuItem.DropDownItems.Count - 1; i > 2; i--)
            {
                ToolStripItem item = fileToolStripMenuItem.DropDownItems[i];
                if (item.Text.Length > 1 && item.Text[1] == '.')
                {
                    fileToolStripMenuItem.DropDownItems.Remove(item);
                }
            }

            int startIndex = fileToolStripMenuItem.DropDownItems.IndexOf(toolStripSeparatorStartRecentProject) + 1;
            int maxRecentProjects = 10;
            int count = Math.Min(maxRecentProjects, pzsSettings.RecentProjectList.Count);
            for (int i = 0; i < count; i++)
            {
                String file = (i + 1).ToString() + ". " + pzsSettings.RecentProjectList[i];
                ToolStripMenuItem item = new ToolStripMenuItem(file);
                item.Click += new EventHandler(OnClickRecentProject);
                fileToolStripMenuItem.DropDownItems.Insert(i + startIndex, item);
            }
        }

        private void OnClickRecentProject(object sender, EventArgs e)
        {
            if (!SaveCurrentProject()) return;

            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            if (item.Text == String.Empty) return;

            String file = item.Text.Substring(3);
            if (File.Exists(file) == false)
            {
                MessageBox.Show("Project file doesn't exist!");
                return;
            }

            CloseProject();
            OpenProject(file);
        }

        private void OnImportGeology(object sender, EventArgs e)
        {
            if (Project == null) return;

            if(Project.ImportGeology())
            {
                PFEventArgs pe = new PFEventArgs(PFEventNumber.Add);
                //if (graphicsViewPZS != null) graphicsViewPZS.OnGeologyChanged(sender, pe);
                //if (graphicsViewMap != null) graphicsViewMap.OnGeologyChanged(sender, pe);
                Project.OnChangeGeology(Project, pe);

                //update summary
                textBoxGeoNorth.Text = Project.Geology.GeologyOrigin.North.ToString();
                textBoxGeoEast.Text = Project.Geology.GeologyOrigin.East.ToString();
                textBoxGeoTvd.Text = Project.Geology.GeologyOrigin.Tvd.ToString();
                pfFileTextBoxGeology.Text = Project.Geology.FileFullName;
                textBoxNumOfBeds.Text = Project.Geology.GeologyBedList == null ? "0" : Project.Geology.GeologyBedList.Count.ToString();
            }

        }

        private void OnExportGeology(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.ExportGeology();
        }

        private void OnImportGeoMod(object sender, EventArgs e)
        {
            if (Project == null) return;

            if (Project.ImportGeologyModification())
            {
                PFEventArgs pe = new PFEventArgs(PFEventNumber.Add);
                //if (graphicsViewPZS != null) graphicsViewPZS.OnGeologyChanged(sender, pe);
                //if (graphicsViewMap != null) graphicsViewMap.OnGeologyChanged(sender, pe);
                Project.OnChangeGeology(Project, pe);
            }
        }

        private void OnExportGeoMod(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.ExportGeologyModification();
        }

        private void OnImportMarkerBeds(object sender, EventArgs e)
        {
            if (Project == null) return;

            if (Project.ImportMarkerBeds())
            {
                PFEventArgs pe = new PFEventArgs(PFEventNumber.Add);
                Project.OnChangeGeology(Project, pe);
                //if (graphicsViewPZS != null) graphicsViewPZS.OnGeologyChanged(sender, pe);
                //if (graphicsViewMap != null) graphicsViewMap.OnGeologyChanged(sender, pe);
            }
        }

        private void OnExportMarkerBeds(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.ExportMarkerBeds();

        }

        private void OnImportTargets(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.ImportTargets();

            //PFLoadTargetDlg dlg = new PFLoadTargetDlg();
            //if (dlg.ShowDialog() == DialogResult.OK)
            //{
            //    List<PFTarget> tempList = dlg.TargetList;
            //    // check duplicated name
            //    if (project.TargetList == null)
            //    {
            //        project.TargetList = new List<PFTarget>();
            //    }

            //    project.AddDataObjects(tempList, project.TargetList);
            //    project.ActualWell.SetTargetList(project.TargetList);
            //    project.OnChangeTargets(this, new PFEventArgs(PFEventNumber.Combination));
            //}
        }

        private void OnExportTargets(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.ExportTargets();
            //SaveFileDialog dlg = new SaveFileDialog();
            ////dlg.InitialDirectory = 
            //if (dlg.ShowDialog() == DialogResult.OK)
            //{
            //    if (project == null) return;
            //    PFMapObject.WriteTextMapObjectFile(dlg.FileName,
            //        project.ProjectSettings.ProjLocDesc,
            //        project.ProjectSettings.LengthUnit,
            //        project.GeometryObjectList);
            //}
        }

        private void saveAsImageFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS == null) return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Bitmap File(*.bmp)|*.bmp" +
                        "|GIF File(*.gif)|*.gif" +
                        "|JPEG File(*.jpg)|*.jpg" +
                        "|PNG File(*.png)|*.png" +
                        "|WMF File(*.wmf)|*.wmf" +
                        "|EMF File(*.emf)|*.emf";
            dlg.InitialDirectory = Project.CurrentWorkingDirectory;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                PFSaveToImageFile image = new PFSaveToImageFile();
                image.GvPZS = graphicsViewPZS;
                image.FileFullName = dlg.FileName;
                image.SaveToImageFile();
            }
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (graphicsViewPZS != null)
            {
                PFPrintImage print = new PFPrintImage();
                print.GvPZS = graphicsViewPZS;

                print.Print();
                //print.PrintPreview();
            }
        }

        private void refreshView()
        {
            SetupViews();
            if (graphicsViewPZSPrimary != null)
            {
                DateTime t1 = DateTime.Now;
                
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Start();
                graphicsViewPZSPrimary.Load();
                double t = sw.ElapsedMilliseconds;

                graphicsViewPZSPrimary.SurveyColors = pzsSettings.SurveyColors;
                graphicsViewPZSPrimary.Subscribe(graphicsViewMap);
            }
            if (graphicsViewPZSSecondary != null)
            {
                graphicsViewPZSSecondary.Load();
                graphicsViewPZSSecondary.SurveyColors = pzsSettings.SurveyColors;
                graphicsViewPZSSecondary.Subscribe(graphicsViewMap);
            }

            if (graphicsViewPZS != null)
            {
                this.PZSViewStatusMouseMode.Text = "MouseMode: " + graphicsViewPZS.MouseMode.ToString();
            }

            if (graphicsViewMap != null)
            {
                graphicsViewMap.SurveyColors = pzsSettings.SurveyColors;
                if (graphicsViewMap.MapViewPlot != null && graphicsViewMap.MapViewPlot.XYPlotSettings != null)
                {
                    graphicsViewMap.MapViewPlot.XYPlotSettings.SurveyColors = graphicsViewMap.SurveyColors;
                }

                if (mapView != null && mapView.IsDisposed == false)
                {
                    attachMapview();
                }

                if (graphicsViewMap.ParentControl != null) graphicsViewMap.ParentControl.Invalidate();
            }

            //pfOpenGLCtrl1.Project = Project;
            //pfOpenGLCtrl1.Initial();

        }
        #endregion

        #region Edit menu
        private void editWeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null) return;

            PFEditWellDlg dlg = new PFEditWellDlg();
            dlg.WellList = Project.GetWellList();
            dlg.Project = Project;
            if (dlg.InitialDialog() == false) return;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                textBoxSourceNorth.Text = Project.SourceWell.WellLocation.North.ToString();
                textBoxSourceEast.Text = Project.SourceWell.WellLocation.East.ToString();
                textBoxSourceTvd.Text = Project.SourceWell.WellLocation.Tvd.ToString();
                textBoxActualNorth.Text = Project.ActualWell.WellLocation.North.ToString();
                textBoxActualEast.Text = Project.ActualWell.WellLocation.East.ToString();
                textBoxActualTvd.Text = Project.ActualWell.WellLocation.Tvd.ToString();

                //tie-in
                textBoxSrcTieInNorth.Text = Project.SourceWell.TieIn.NS.ToString();
                textBoxSrcTieInEast.Text = Project.SourceWell.TieIn.EW.ToString();
                textBoxSrcTieInTvd.Text = Project.SourceWell.TieIn.TVD.ToString();
                textBoxActualTieInNorth.Text = Project.ActualWell.TieIn.NS.ToString();
                textBoxActualTieInEast.Text = Project.ActualWell.TieIn.EW.ToString();
                textBoxActualTieInTvd.Text = Project.ActualWell.TieIn.TVD.ToString();
            }
        }

        private void editBedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project != null)
            {
                Project.EditBed();
            }
        }

        private void editTargetToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Project == null) return;

            PFEditTargetDlg dlg = new PFEditTargetDlg();
            dlg.Project = Project;

            if (dlg.InitialDialog() == false) return;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
            //    PFEventArgs pe = new PFEventArgs(PFEventNumber.Update);
            //    Project.OnChangeTargets(sender, pe);
            }
        }

        private void selectTstCurveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.SelectTstCurve();

            if (graphicsViewPZS != null)
            {
                PFEventArgs pe = new PFEventArgs(PFEventNumber.Update);
                graphicsViewPZS.OnTstCurveChanged(sender, pe);
            }
        }

        private void selectReferenceBedsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null) return;

            Project.SelectReferenceBeds();

            if (graphicsViewPZS != null)
            {
                graphicsViewPZS.Draw();
            }
        }

        private bool checkImageDIArray(List<String> imageCurveNameList)
        {
            if (Project == null || 
                imageCurveNameList == null ||
                imageCurveNameList.Count <= 0) return true;

            int n = imageCurveNameList.Count;

            PFImageDI[] imageDIArray = Project.HoleSizeImageDI.ImageDIArray;
            if (imageDIArray == null || imageDIArray.Length != n) return false;

            foreach (PFImageDI imageDI in imageDIArray)
            {
                String name = imageDI.CurveName;
                if (imageCurveNameList.IndexOf(name) == -1) return false;
            }

            return true;
        }

        private void specifyHoleSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null) return;
            if (graphicsViewPZS == null || graphicsViewPZS.DatasetList == null) return;

            PFHoleSizeDlg dlg = new PFHoleSizeDlg();

            // check if Project.HoleSizeImageDI.ImageDIArray contains all image curves
            List<String> imageCurveNameList = new List<String>();
            foreach (PFDataset ds in graphicsViewPZS.DatasetList)
            {
                if (ds.DataType == PFDataType.typeDataImage)
                {
                    imageCurveNameList.Add(ds.Name);
                }
            }

            PFImageDI[] imageDIArray = Project.HoleSizeImageDI.ImageDIArray;
            if (checkImageDIArray(imageCurveNameList) == false)
            {
                imageDIArray = new PFImageDI[imageCurveNameList.Count];
                for (int i = 0; i < imageCurveNameList.Count; i++)
                {
                    imageDIArray[i].CurveName = imageCurveNameList[i];
                    imageDIArray[i].ImageDI = 0.0;
                }
            }

            PFHoleSizeAndImageDI hsid = Project.HoleSizeImageDI;
            hsid.ImageDIArray = imageDIArray;
            Project.HoleSizeImageDI = hsid;

            dlg.HoleSizeImageDI = Project.HoleSizeImageDI;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Project.HoleSizeImageDI = dlg.HoleSizeImageDI;

                PFEventArgs pe = new PFEventArgs(PFEventNumber.Update);
                graphicsViewPZS.OnChangeHoleSize(sender, pe);
            }
        }

        private void specifyToolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null || Project.SourceWell == null) return;

            PFResToolsDlg dlg = new PFResToolsDlg();
            dlg.ResTool = Project.ResTool;
            dlg.EvaluateCurves = Project.EvaluateCurves;
            dlg.RtCurveName = Project.RtCurveName;
            dlg.RtCurveNames = Project.SourceWell.GetAllRtCurveNames();
            dlg.Tolerance = Project.ResCalcTolerance;
            dlg.step = Project.ResStep;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Project.ResTool = dlg.ResTool;
                Project.EvaluateCurves = dlg.EvaluateCurves;
                Project.RtCurveName = dlg.RtCurveName;
                Project.ResCalcTolerance = dlg.Tolerance;
                Project.ResStep = dlg.step;
            }
        }

        private void sourceDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            Project.RemoveSourceDB();
            textBoxSourceDB.Text = String.Empty;

            PFEventArgs pe = new PFEventArgs(PFEventNumber.Dataset);
            Project.OnChangeWell(Project.SourceWell, pe);
        }

        private void sourceSurveyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            Project.RemoveSourceSurvey();
            textBoxSourceSurveyFile.Text = String.Empty;

            PFEventArgs pe = new PFEventArgs(PFEventNumber.Survey);
            Project.OnChangeWell(Project.SourceWell, pe);
        }

        private void actualDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            Project.RemoveActualDB();
            textBoxActualDB.Text = String.Empty;
            
            PFEventArgs pe = new PFEventArgs(PFEventNumber.Dataset);
            Project.OnChangeWell(Project.ActualWell, pe);

        }

        private void actualSurveyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null)
            {
                MessageBox.Show("Please create or open a project first!");
                return;
            }

            Project.RemoveActualSurvey();
            textBoxActualSurveyFile.Text = String.Empty;

            PFEventArgs pe = new PFEventArgs(PFEventNumber.Survey);
            Project.OnChangeWell(Project.ActualWell, pe);

        }
        #endregion

        #region Help menu
        // view debug file
        private void viewDebugFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String programDir = Path.GetDirectoryName(Application.ExecutablePath);
            String filefullName = Path.Combine(programDir, PFUtility.PFPZSDebugFileName);

            //String text = String.Empty;
            //if (File.Exists(filefullName))
            //{
            //    StreamReader sr = new StreamReader(filefullName);
            //    text = sr.ReadToEnd();
            //    //text += sr.ReadLine();
            //    sr.Close();
            //}
            //else
            //{
            //    text = "Debug file: " + filefullName + " doesn't exist!";
            //}

            PFFileViewDlg dlg = new PFFileViewDlg(filefullName);
            //dlg.SetText(text);
            dlg.Show();
        }

        private void viewTallyFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null) return;

            String filefullName = Path.Combine(Project.CurrentWorkingDirectory, Project.ProjectName + ".dat");

            //String text = String.Empty;
            //if (File.Exists(filefullName))
            //{
            //    StreamReader sr = new StreamReader(filefullName);
            //    text = sr.ReadToEnd();
            //    //text += sr.ReadLine();
            //    sr.Close();
            //}
            //else
            //{
            //    text = "Debug file: " + filefullName + " doesn't exist!";
            //}

            PFFileViewDlg dlg = new PFFileViewDlg(filefullName);
            //dlg.SetText(text);
            dlg.Show();
        }

        private void viewDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Project == null) return;

            PFDataView dataView = new PFDataView();
            dataView.GvPZS = graphicsViewPZS;
            dataView.InitialDialog();
            dataView.Show();
        }

        private void licenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PFLicense license = PFPZSMainForm.license;
            if (license == null) return;

            // use message box
            //String msg = String.Empty;
            //if (license.HasFullPZSLicense) msg += "\nPZS License";
            //else if (license.HasPartialPZSLicense) msg += "\nPZS Light Version";
            ////else msg += "\nInvalid PZS License!";

            //if (license.IsDemoLicense)
            //{
            //    msg += "\nDemo License";
            //    msg += "\nDays Left: " + license.DaysLeft.ToString();
            //}

            //MessageBox.Show(msg, "License Information");

            // use dialog
            PFLicenseDlg dlg = new PFLicenseDlg();
            dlg.License = license;
            dlg.ShowDialog();
            newToolStripMenuItem.Enabled = license.HasPZSLicense;
            openToolStripMenuItem.Enabled = license.HasPZSLicense;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String msg = String.Empty;
            msg += "Company Name: \t" + Application.CompanyName;
            msg += "\nProduct Name: \t" + Application.ProductName;
            msg += "\nProduct Version: \t" + Application.ProductVersion;

            String progFileFullName = Application.ExecutablePath;
            //DateTime dt = new DateTime();
            if (File.Exists(progFileFullName) == true)
            {
                FileInfo fi = new FileInfo(progFileFullName);
                //msg += "\nProduct Creation Time: " + fi.CreationTime;
                //msg += "\nProduct Last Access Time: " + fi.LastAccessTime;
                msg += "\nProduct Last Write Time: \t" + fi.LastWriteTime;
            }

            MessageBox.Show(msg);
        }
        #endregion

        // delegate and events
        // these events are defined by Windows Form
        void mapView_Load(object sender, EventArgs e)
        {
            //throw new Exception("The method or operation is not implemented.");
        }

        void mapView_VisibleChanged(object sender, EventArgs e)
        {
            //this.mapViewToolStripMenuItem.Enabled = true;
        }

        public void mapView_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.mapViewToolStripMenuItem.Enabled = true;
            mapView.GvMap.UnSubscribe(Project, graphicsViewPZS);
        }
        
        // defined by SW, replaced by mapView_FormClosed
        void mapView_OnClose(object sender, PFEventArgs e)
        {
            this.mapViewToolStripMenuItem.Enabled = true;
        }

        void form3DView_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.threeDViewToolStripMenuItem.Enabled = true;
            form3DView.UnSubscribe(Project, graphicsViewPZS);
        }

        // timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            this.toolStripStatusLabel1.Text = DateTime.Now.ToLongTimeString();
            if (doNotHaveProject) return; // Check for no assigned project

            // this is an effort to have only 1 thread doing the CheckFileChange
            // this is not exception safe
            if(System.Threading.Interlocked.Increment(ref timerStarted)!=1)
            {
                System.Threading.Interlocked.Decrement(ref timerStarted);
                return;
            }
            try
            {
                using (new WaitCursor())
                {
                    timer1.Interval = 60000;
                    Project.CheckFileChange();
                }
            }
            finally
            {
                System.Threading.Interlocked.Decrement(ref timerStarted);
            }
        }

        // check licesne
        private bool checkLicense()
        {
            // temperily disable license
            //return true;

            license = new PFLicense(); // this will fire lFile1_StatusChanged events
            bool hasLicense = license.CheckLicense(PFLicenseFeature.PZS);

            newToolStripMenuItem.Enabled = hasLicense;
            openToolStripMenuItem.Enabled = hasLicense;

            return hasLicense;
        }

        private void plotTemplatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPlotTemplates temps = new frmPlotTemplates();
            temps.TemplateObj = (PZSPlotTemplates)plotTemplates.Clone();
            if (temps.ShowDialog() == DialogResult.OK)
            {
                plotTemplates = temps.TemplateObj;
                plotTemplates.Save();
            }
        }

        private void graphTemplatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGraphTemplates temps = new frmGraphTemplates();
            temps.Templates = (PZSGraphTemplates)graphTemplates.Clone();
            temps.SelectOnly = false;
            if (temps.ShowDialog() == DialogResult.OK)
            {
                graphTemplates = temps.Templates;
                graphTemplates.Save();
            }
        }

        private void importHeaderIntoModelDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PFLasDBDlg dlg = new PFLasDBDlg(Project.ActualWell.WellDB, Project.ModelWell.WellDB);
            dlg.ShowDialog();
        }
    }

    public static class AppForms
    {
        public static PFPZSMainForm mainForm;
        public static PFFormMapView mapViewForm;
    }

    [Serializable]
    public class PFSerialization
    {
        public PFPZSProjectSettings ProjectSettings;
        public PFWell ModelWell;
        public PFWell SourceWell;
        public PFWell ActualWell;
        public List<PFWell> AdditionalWellList;

        public List<PFMapObject> GeometryObjectList;
        public List<PFTarget> TargetList;
        public PFGeology Geology;
        public PFHoleSizeAndImageDI HoleSizeImageDI;
        public int ResTool;
        public bool[] EvaluateCurves;
        public String RtCurveName;
        public int ResCalcTolerance;
        public double resStep;

        public PFGraphViewPZS GvPZS;
        [OptionalField(VersionAdded = 1)]
        public PFGraphViewPZS GvPZSSecondary;
        [OptionalField(VersionAdded = 1)]
        public bool IsPrimary;
        public PFGraphViewMap GvMap;

        public PFSerialization()
        {

            ProjectSettings = null;

            ModelWell = null;
            SourceWell = null;
            ActualWell = null;
            AdditionalWellList = null;
            GeometryObjectList = null;
            TargetList = null;
            Geology = null;

            GvPZS = null;
            GvMap = null;
            GvPZSSecondary = null;
            IsPrimary = true;
        }

        [OnDeserialized]
        private void InitOptionalMembers(StreamingContext sc)
        {
            if (GvPZSSecondary == null) IsPrimary = true;
        }

        private bool CheckDBVersion(String dbName)
        {
            bool convert = false;
            using (PFAccessWellDB db = new PFAccessWellDB(dbName))
            {
                if (db.Open(PFConnectionMode.ReadOnly, true))
                {
                    bool latestVersion = db.IsLatestVersion();
                    db.Close();
                    if (latestVersion)
                    {
                        return true;
                    }
                    else
                    {
                        if (MessageBox.Show(dbName + " is not the latest version. Convert?", "PZS", MessageBoxButtons.YesNo) == DialogResult.No)
                            return false;
                        else
                            convert = true;
                    }
                }
                else
                    return false;
            }

            bool r = false;
            String msg;
            if (convert)
            {
                r = PFAccessWellDB.ConvertDBVersion(dbName, out msg);
                if (!r) MessageBox.Show(msg);
            }
            return r;
        }

        private bool CheckAllDBVersion(String workingDir)
        {
            String modelWellFileName = ModelWell.FileFullName;
            if (PFFile.FileExists(workingDir, ref modelWellFileName, "Locating Model DB"))
            {
                ModelWell.FileFullName = modelWellFileName;
                if (!CheckDBVersion(modelWellFileName)) return false;
            }

            if (ProjectSettings.SourceWellFileFullName != String.Empty)
            {
	            String sourceWellFileFullName = ProjectSettings.SourceWellFileFullName;
	            if (!PFFile.FileExists(workingDir, ref sourceWellFileFullName, "Locating Source Well DB")) return false;
                else  ProjectSettings.SourceWellFileFullName = sourceWellFileFullName;
	            if (!CheckDBVersion(sourceWellFileFullName)) return false;
            }

            if (ProjectSettings.ActualWellFileFullName != String.Empty)
            {
	            String actualWellFileFullName = ProjectSettings.ActualWellFileFullName;
                if (!PFFile.FileExists(workingDir, ref actualWellFileFullName, "Locating Actual Well DB")) return false;
                else  ProjectSettings.ActualWellFileFullName = actualWellFileFullName;
	            if (!CheckDBVersion(actualWellFileFullName)) return false;
            }
            //List<String> additionalWellFileFullNameList;

            if (ProjectSettings.SrcSurveyFileFullName != String.Empty)
            {
                String srcSurveyFileFullName = ProjectSettings.SrcSurveyFileFullName;
                if (!PFFile.FileExists(workingDir, ref srcSurveyFileFullName, "Locating Source Well Survey File")) return false;
                else ProjectSettings.SrcSurveyFileFullName = srcSurveyFileFullName;
                if (PFUtility.GetFileType(srcSurveyFileFullName) == PFFileType.Access)
                {
                    if (!CheckDBVersion(srcSurveyFileFullName)) return false;
                }
            }

            if (ProjectSettings.ActSurveyFileFullName != String.Empty)
            {
                String actSurveyFileFullName = ProjectSettings.ActSurveyFileFullName;
                if (!PFFile.FileExists(workingDir, ref actSurveyFileFullName, "Locating Actual Well Survey File")) return false;
                else ProjectSettings.ActSurveyFileFullName = actSurveyFileFullName;
                if (PFUtility.GetFileType(actSurveyFileFullName) == PFFileType.Access)
                {
                    if (!CheckDBVersion(actSurveyFileFullName)) return false;
                }
            }
            return true;
        }

        //change old DB from .mdb to .pzsdb
        private bool ChangeDBExtension(String workingDir)
        {
            String newName;
            String modelWellFileName = ModelWell.FileFullName;
            if (String.Compare(Path.GetExtension(modelWellFileName), ".pzsdb") != 0)
            {
                if (!PFFile.FileExists(workingDir, ref modelWellFileName, "Locating Model DB")) return false;
                newName = Path.GetDirectoryName(modelWellFileName) + "\\" + 
                    Path.GetFileNameWithoutExtension(modelWellFileName) + ".pzsdb";
                if (!System.IO.File.Exists(newName))
                {
                    try
                    {
                        System.IO.File.Move(modelWellFileName, newName);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Failed to rename " + modelWellFileName + " to " + newName + ".");
                        return false;
                    }
                }
                ModelWell.FileFullName = newName;
            }
            
            String sourceWellFileFullName = ProjectSettings.SourceWellFileFullName;
            if (sourceWellFileFullName != String.Empty && String.Compare(Path.GetExtension(sourceWellFileFullName), ".pzsdb") != 0)
            {
                if (!PFFile.FileExists(workingDir, ref sourceWellFileFullName, "Locating Source Well DB")) return false;
                newName = Path.GetDirectoryName(sourceWellFileFullName)+"\\"+
                    Path.GetFileNameWithoutExtension(sourceWellFileFullName) + ".pzsdb";
                if (!System.IO.File.Exists(newName))
                {
                    try
                    {
                        System.IO.File.Move(sourceWellFileFullName, newName);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Failed to rename " + sourceWellFileFullName + " to " + newName + ".");
                        return false;
                    }
                }
                ProjectSettings.SourceWellFileFullName = newName;
            }

            String actualWellFileFullName = ProjectSettings.ActualWellFileFullName;
            if (actualWellFileFullName != String.Empty && String.Compare(Path.GetExtension(actualWellFileFullName), ".pzsdb") != 0)
            {
                if (!PFFile.FileExists(workingDir, ref actualWellFileFullName, "Locating Actual Well DB")) return false;
                newName = Path.GetDirectoryName(actualWellFileFullName)+"\\"+
                    Path.GetFileNameWithoutExtension(actualWellFileFullName) + ".pzsdb";
                if (!System.IO.File.Exists(newName))
                {
                    try
                    {
                        System.IO.File.Move(actualWellFileFullName, newName);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Failed to rename " + actualWellFileFullName + " to " + newName + ".");
                        return false;
                    }
                }
                ProjectSettings.ActualWellFileFullName = newName;
            }

            String srcSurveyFileFullName = ProjectSettings.SrcSurveyFileFullName;
            if (PFUtility.GetFileType(srcSurveyFileFullName) == PFFileType.Access)
            {
                if (srcSurveyFileFullName != String.Empty && String.Compare(Path.GetExtension(srcSurveyFileFullName), ".pzsdb") != 0)
                {
                    if (!PFFile.FileExists(workingDir, ref srcSurveyFileFullName, "Locating Source Well Survey File")) return false;
                    newName = Path.GetDirectoryName(srcSurveyFileFullName) + "\\" +
                        Path.GetFileNameWithoutExtension(srcSurveyFileFullName) + ".pzsdb";
                    if (!System.IO.File.Exists(newName))
                    {
                        try
                        {
                            System.IO.File.Move(srcSurveyFileFullName, newName);
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Failed to rename " + actualWellFileFullName + " to " + newName + ".");
                            return false;
                        }
                    }
                    ProjectSettings.SrcSurveyFileFullName = newName;
                }
            }

            String actSurveyFileFullName = ProjectSettings.ActSurveyFileFullName;
            if (actSurveyFileFullName != String.Empty && PFUtility.GetFileType(actSurveyFileFullName) == PFFileType.Access)
            {
                if (String.Compare(Path.GetExtension(actSurveyFileFullName), ".pzsdb") != 0)
                {
                    if (!PFFile.FileExists(workingDir, ref actSurveyFileFullName, "Locating Actual Well Survey File")) return false;
                    newName = Path.GetDirectoryName(actSurveyFileFullName) + "\\" +
                        Path.GetFileNameWithoutExtension(actSurveyFileFullName) + ".pzsdb";
                    if (!System.IO.File.Exists(newName))
                    {
                        try
                        {
                            System.IO.File.Move(actSurveyFileFullName, newName);
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Failed to rename " + actualWellFileFullName + " to " + newName + ".");
                            return false;
                        }
                    }
                    ProjectSettings.ActSurveyFileFullName = newName;
                }
            }
            return true;
        }

        public bool ValidateSettings(String workingDir)
        {
            if (!ChangeDBExtension(workingDir)) return false;
            return CheckAllDBVersion(workingDir);
        }
    }
}
