namespace BWNSLWDSurface
{
    partial class BWLicenseInfoDlg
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
            this.labelCompany = new System.Windows.Forms.Label();
            this.labelHostID = new System.Windows.Forms.Label();
            this.labelMessage = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelPhone = new System.Windows.Forms.Label();
            this.buttonOK = new System.Windows.Forms.Button();
            this.textBoxHostID = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labelCompany
            // 
            this.labelCompany.AutoSize = true;
            this.labelCompany.Location = new System.Drawing.Point(12, 99);
            this.labelCompany.Name = "labelCompany";
            this.labelCompany.Size = new System.Drawing.Size(118, 13);
            this.labelCompany.TabIndex = 0;
            this.labelCompany.Text = "Company: Bitswave Inc";
            // 
            // labelHostID
            // 
            this.labelHostID.AutoSize = true;
            this.labelHostID.Location = new System.Drawing.Point(12, 203);
            this.labelHostID.Name = "labelHostID";
            this.labelHostID.Size = new System.Drawing.Size(40, 13);
            this.labelHostID.TabIndex = 3;
            this.labelHostID.Text = "HostID";
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Location = new System.Drawing.Point(12, 9);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(50, 13);
            this.labelMessage.TabIndex = 4;
            this.labelMessage.Text = "Message";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(12, 125);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(105, 13);
            this.labelName.TabIndex = 5;
            this.labelName.Text = "Contact: Suming Wu";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(12, 151);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(154, 13);
            this.labelEmail.TabIndex = 6;
            this.labelEmail.Text = "Email: swu@bitswavetech.com";
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Location = new System.Drawing.Point(12, 177);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(100, 13);
            this.labelPhone.TabIndex = 7;
            this.labelPhone.Text = "Tel: (281) 968-0064";
            // 
            // buttonOK
            // 
            this.buttonOK.Location = new System.Drawing.Point(187, 231);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 8;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // textBoxHostID
            // 
            this.textBoxHostID.Location = new System.Drawing.Point(66, 200);
            this.textBoxHostID.Name = "textBoxHostID";
            this.textBoxHostID.ReadOnly = true;
            this.textBoxHostID.Size = new System.Drawing.Size(100, 20);
            this.textBoxHostID.TabIndex = 9;
            // 
            // BWLicenseInfoDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(274, 266);
            this.Controls.Add(this.textBoxHostID);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.labelPhone);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.labelHostID);
            this.Controls.Add(this.labelCompany);
            this.Name = "BWLicenseInfoDlg";
            this.Text = "License Information Dialog";
            this.Load += new System.EventHandler(this.BWLicenseInfoDlg_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCompany;
        private System.Windows.Forms.Label labelHostID;
        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.TextBox textBoxHostID;
    }
}