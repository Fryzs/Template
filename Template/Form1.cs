namespace Template
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            UpdateLabels();
        }

        private void btnRunBackup_Click(object sender, EventArgs e)
        {
            txtLog.Clear();

            try
            {
                BackupTemplate backup;

                if (rbFile.Checked)
                {
                    backup = new FileBackup(txtParam1.Text, txtParam2.Text);
                }
                else if (rbDatabase.Checked)
                {
                    backup = new DatabaseBackup(txtParam1.Text, txtParam2.Text, txtParam3.Text);
                }
                else
                {
                    backup = new CloudBackup(txtParam1.Text, txtParam2.Text, txtParam3.Text);
                }

                backup.RunBackup();
                txtLog.Text = backup.BackupLog;
            }
            catch (Exception ex)
            {
                txtLog.Text = $"Error: {ex.Message}";
            }
        }

        private void rbFile_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }
        private void rbDatabase_CheckedChanged(object sender, EventArgs e)
        { 
            UpdateLabels(); 
        }
          
        private void rbCloud_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            if (rbFile.Checked)
            {
                lblParam1.Text = "Source Path:";
                lblParam2.Text = "Destination Path:";
                lblParam3.Visible = false;
                txtParam3.Visible = false;
                txtParam1.Text = "C:\\Data\\Source";
                txtParam2.Text = "C:\\Data\\Backup";
                txtParam3.Text = "";
            }
            else if (rbDatabase.Checked)
            {
                lblParam1.Text = "Connection String:";
                lblParam2.Text = "Database Name:";
                lblParam3.Text = "Output Path:";
                lblParam3.Visible = true;
                txtParam3.Visible = true;
                txtParam1.Text = "Server=localhost;Port=5432";
                txtParam2.Text = "mydb";
                txtParam3.Text = "C:\\Backups\\db.sql";
            }
            else
            {
                lblParam1.Text = "API Key:";
                lblParam2.Text = "Bucket Name:";
                lblParam3.Text = "Local Path:";
                lblParam3.Visible = true;
                txtParam3.Visible = true;
                txtParam1.Text = "ABCD1234SECRETKEY";
                txtParam2.Text = "my-backup-bucket";
                txtParam3.Text = "C:\\Data\\Upload";
            }
        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
