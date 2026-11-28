namespace Template
{
    public class DatabaseBackup : BackupTemplate
    {
        private readonly string _connectionString;
        private readonly string _databaseName;
        private readonly string _outputPath;

        public DatabaseBackup(string connectionString, string databaseName, string outputPath)
        {
            _connectionString = connectionString;
            _databaseName = databaseName;
            _outputPath = outputPath;
        }

        protected override void Connect()
        {
            Log($"Connecting to database server...");
            Log($"Connection: {MaskSecrets(_connectionString)}");
            Log($"Database: {_databaseName}");
        }

        protected override void Validate()
        {
            Log("Validating database connection parameters...");
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("Connection string is empty.");
            if (string.IsNullOrWhiteSpace(_databaseName))
                throw new InvalidOperationException("Database name is empty.");
            Log("Database parameters are valid.");
        }

        protected override void PerformBackup()
        {
            Log($"Dumping database '{_databaseName}'...");
            Log($"Writing backup to '{_outputPath}'...");
            Log("Database backup completed successfully.");
        }

        protected override void Compress()
        {
            Log("Compressing database dump with GZip...");
        }

        protected override void Notify()
        {
            Log($"Database backup notification sent. Backup stored at '{_outputPath}'.");
        }

        /// <summary>Приховує значення Password/Pwd у рядку підключення перед записом у журнал.</summary>
        private static string MaskSecrets(string connectionString) =>
            System.Text.RegularExpressions.Regex.Replace(
                connectionString, @"(?i)\b(password|pwd)\s*=\s*[^;]*", "$1=****");
    }
}
