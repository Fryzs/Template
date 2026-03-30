namespace Template
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpType = new GroupBox();
            rbCloud = new RadioButton();
            rbDatabase = new RadioButton();
            rbFile = new RadioButton();
            grpParams = new GroupBox();
            lblParam1 = new Label();
            txtParam1 = new TextBox();
            lblParam2 = new Label();
            txtParam2 = new TextBox();
            lblParam3 = new Label();
            txtParam3 = new TextBox();
            btnRunBackup = new Button();
            grpLog = new GroupBox();
            txtLog = new RichTextBox();
            grpType.SuspendLayout();
            grpParams.SuspendLayout();
            grpLog.SuspendLayout();
            SuspendLayout();
            // 
            // grpType
            // 
            grpType.Controls.Add(rbCloud);
            grpType.Controls.Add(rbDatabase);
            grpType.Controls.Add(rbFile);
            grpType.Location = new Point(12, 12);
            grpType.Name = "grpType";
            grpType.Size = new Size(849, 55);
            grpType.TabIndex = 0;
            grpType.TabStop = false;
            grpType.Text = "Backup Type";
            // 
            // rbCloud
            // 
            rbCloud.AutoSize = true;
            rbCloud.Location = new Point(690, 22);
            rbCloud.Name = "rbCloud";
            rbCloud.Size = new Size(99, 19);
            rbCloud.TabIndex = 0;
            rbCloud.Text = "Cloud Backup";
            rbCloud.CheckedChanged += rbCloud_CheckedChanged;
            // 
            // rbDatabase
            // 
            rbDatabase.AutoSize = true;
            rbDatabase.Location = new Point(333, 22);
            rbDatabase.Name = "rbDatabase";
            rbDatabase.Size = new Size(115, 19);
            rbDatabase.TabIndex = 1;
            rbDatabase.Text = "Database Backup";
            rbDatabase.CheckedChanged += rbDatabase_CheckedChanged;
            // 
            // rbFile
            // 
            rbFile.AutoSize = true;
            rbFile.Checked = true;
            rbFile.Location = new Point(10, 22);
            rbFile.Name = "rbFile";
            rbFile.Size = new Size(85, 19);
            rbFile.TabIndex = 2;
            rbFile.TabStop = true;
            rbFile.Text = "File Backup";
            rbFile.CheckedChanged += rbFile_CheckedChanged;
            // 
            // grpParams
            // 
            grpParams.Controls.Add(lblParam1);
            grpParams.Controls.Add(txtParam1);
            grpParams.Controls.Add(lblParam2);
            grpParams.Controls.Add(txtParam2);
            grpParams.Controls.Add(lblParam3);
            grpParams.Controls.Add(txtParam3);
            grpParams.Location = new Point(12, 75);
            grpParams.Name = "grpParams";
            grpParams.Size = new Size(849, 120);
            grpParams.TabIndex = 1;
            grpParams.TabStop = false;
            grpParams.Text = "Parameters";
            // 
            // lblParam1
            // 
            lblParam1.AutoSize = true;
            lblParam1.Location = new Point(10, 25);
            lblParam1.Name = "lblParam1";
            lblParam1.Size = new Size(53, 15);
            lblParam1.TabIndex = 0;
            lblParam1.Text = "Param 1:";
            // 
            // txtParam1
            // 
            txtParam1.Location = new Point(160, 22);
            txtParam1.Name = "txtParam1";
            txtParam1.Size = new Size(385, 23);
            txtParam1.TabIndex = 1;
            // 
            // lblParam2
            // 
            lblParam2.AutoSize = true;
            lblParam2.Location = new Point(10, 58);
            lblParam2.Name = "lblParam2";
            lblParam2.Size = new Size(53, 15);
            lblParam2.TabIndex = 2;
            lblParam2.Text = "Param 2:";
            // 
            // txtParam2
            // 
            txtParam2.Location = new Point(160, 55);
            txtParam2.Name = "txtParam2";
            txtParam2.Size = new Size(385, 23);
            txtParam2.TabIndex = 3;
            // 
            // lblParam3
            // 
            lblParam3.AutoSize = true;
            lblParam3.Location = new Point(10, 91);
            lblParam3.Name = "lblParam3";
            lblParam3.Size = new Size(53, 15);
            lblParam3.TabIndex = 4;
            lblParam3.Text = "Param 3:";
            lblParam3.Visible = false;
            // 
            // txtParam3
            // 
            txtParam3.Location = new Point(160, 88);
            txtParam3.Name = "txtParam3";
            txtParam3.Size = new Size(385, 23);
            txtParam3.TabIndex = 5;
            txtParam3.Visible = false;
            // 
            // btnRunBackup
            // 
            btnRunBackup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunBackup.Location = new Point(12, 205);
            btnRunBackup.Name = "btnRunBackup";
            btnRunBackup.Size = new Size(849, 35);
            btnRunBackup.TabIndex = 2;
            btnRunBackup.Text = "Run Backup";
            btnRunBackup.Click += btnRunBackup_Click;
            // 
            // grpLog
            // 
            grpLog.Controls.Add(txtLog);
            grpLog.Location = new Point(12, 250);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(849, 280);
            grpLog.TabIndex = 3;
            grpLog.TabStop = false;
            grpLog.Text = "Backup Log";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.LimeGreen;
            txtLog.Location = new Point(3, 19);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(843, 258);
            txtLog.TabIndex = 0;
            txtLog.Text = "";
            txtLog.TextChanged += txtLog_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(873, 541);
            Controls.Add(grpType);
            Controls.Add(grpParams);
            Controls.Add(btnRunBackup);
            Controls.Add(grpLog);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            grpType.ResumeLayout(false);
            grpType.PerformLayout();
            grpParams.ResumeLayout(false);
            grpParams.PerformLayout();
            grpLog.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpType;
        private RadioButton rbFile;
        private RadioButton rbDatabase;
        private RadioButton rbCloud;
        private GroupBox grpParams;
        private Label lblParam1;
        private TextBox txtParam1;
        private Label lblParam2;
        private TextBox txtParam2;
        private Label lblParam3;
        private TextBox txtParam3;
        private Button btnRunBackup;
        private GroupBox grpLog;
        private RichTextBox txtLog;
    }
}
