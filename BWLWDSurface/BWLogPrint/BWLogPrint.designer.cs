namespace BWNSLWDSurface
{
    partial class BWLogPrint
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
            this.panelCurves = new System.Windows.Forms.Panel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.plotPropertyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonPrintPreview = new System.Windows.Forms.Button();
            this.buttonPrint = new System.Windows.Forms.Button();
            this.buttonConfig = new System.Windows.Forms.Button();
            this.buttonLasFile = new System.Windows.Forms.Button();
            this.textBoxLasFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxScale = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCurves
            // 
            this.panelCurves.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCurves.ContextMenuStrip = this.contextMenuStrip1;
            this.panelCurves.Location = new System.Drawing.Point(12, 48);
            this.panelCurves.Name = "panelCurves";
            this.panelCurves.Size = new System.Drawing.Size(780, 665);
            this.panelCurves.TabIndex = 1;
            this.panelCurves.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCurves_Paint);
            this.panelCurves.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelCurves_MouseMove);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plotPropertyToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(156, 26);
            this.contextMenuStrip1.Click += new System.EventHandler(this.contextMenuStrip1_Click);
            // 
            // plotPropertyToolStripMenuItem
            // 
            this.plotPropertyToolStripMenuItem.Name = "plotPropertyToolStripMenuItem";
            this.plotPropertyToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.plotPropertyToolStripMenuItem.Text = "Plot Property ...";
            // 
            // buttonPrintPreview
            // 
            this.buttonPrintPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPrintPreview.Location = new System.Drawing.Point(608, 719);
            this.buttonPrintPreview.Name = "buttonPrintPreview";
            this.buttonPrintPreview.Size = new System.Drawing.Size(103, 23);
            this.buttonPrintPreview.TabIndex = 5;
            this.buttonPrintPreview.Text = "Print Preview";
            this.buttonPrintPreview.UseVisualStyleBackColor = true;
            this.buttonPrintPreview.Click += new System.EventHandler(this.buttonPrintPreview_Click);
            // 
            // buttonPrint
            // 
            this.buttonPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPrint.Location = new System.Drawing.Point(717, 719);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(75, 23);
            this.buttonPrint.TabIndex = 4;
            this.buttonPrint.Text = "Print";
            this.buttonPrint.UseVisualStyleBackColor = true;
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // buttonConfig
            // 
            this.buttonConfig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonConfig.Location = new System.Drawing.Point(12, 719);
            this.buttonConfig.Name = "buttonConfig";
            this.buttonConfig.Size = new System.Drawing.Size(83, 23);
            this.buttonConfig.TabIndex = 6;
            this.buttonConfig.Text = "Configure";
            this.buttonConfig.UseVisualStyleBackColor = true;
            this.buttonConfig.Click += new System.EventHandler(this.buttonConfig_Click);
            // 
            // buttonLasFile
            // 
            this.buttonLasFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLasFile.Location = new System.Drawing.Point(717, 10);
            this.buttonLasFile.Name = "buttonLasFile";
            this.buttonLasFile.Size = new System.Drawing.Size(75, 23);
            this.buttonLasFile.TabIndex = 20;
            this.buttonLasFile.Text = "Browse ...";
            this.buttonLasFile.UseVisualStyleBackColor = true;
            this.buttonLasFile.Click += new System.EventHandler(this.buttonLasFile_Click);
            // 
            // textBoxLasFile
            // 
            this.textBoxLasFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxLasFile.Location = new System.Drawing.Point(73, 12);
            this.textBoxLasFile.Name = "textBoxLasFile";
            this.textBoxLasFile.Size = new System.Drawing.Size(638, 20);
            this.textBoxLasFile.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 18;
            this.label1.Text = "LAS File";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(268, 724);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 25;
            this.label4.Text = "Scale";
            // 
            // comboBoxScale
            // 
            this.comboBoxScale.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.comboBoxScale.FormattingEnabled = true;
            this.comboBoxScale.Location = new System.Drawing.Point(338, 721);
            this.comboBoxScale.Name = "comboBoxScale";
            this.comboBoxScale.Size = new System.Drawing.Size(121, 21);
            this.comboBoxScale.TabIndex = 24;
            this.comboBoxScale.SelectedIndexChanged += new System.EventHandler(this.comboBoxScale_SelectedIndexChanged);
            // 
            // BWLogPrint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 754);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboBoxScale);
            this.Controls.Add(this.buttonLasFile);
            this.Controls.Add(this.textBoxLasFile);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonConfig);
            this.Controls.Add(this.buttonPrintPreview);
            this.Controls.Add(this.buttonPrint);
            this.Controls.Add(this.panelCurves);
            this.Name = "BWLogPrint";
            this.Text = "Bitswave Log Print";
            this.Load += new System.EventHandler(this.BWLogPrint_Load);
            this.Resize += new System.EventHandler(this.BWLogPrint_Resize);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelCurves;
        private System.Windows.Forms.Button buttonPrint;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem plotPropertyToolStripMenuItem;
        private System.Windows.Forms.Button buttonPrintPreview;
        private System.Windows.Forms.Button buttonConfig;
        private System.Windows.Forms.Button buttonLasFile;
        private System.Windows.Forms.TextBox textBoxLasFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxScale;
    }
}

