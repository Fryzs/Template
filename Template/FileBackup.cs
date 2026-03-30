namespace Template
{
    public class FileBackup : BackupTemplate
    {
        private readonly string _sourcePath;
        private readonly string _destinationPath;

        public FileBackup(string sourcePath, string destinationPath)
        {
            _sourcePath = sourcePath;
            _destinationPath = destinationPath;
        }

        protected override void Connect()
        {
            Log($"Connecting to file system...");
            Log($"Source: {_sourcePath}");
            Log($"Destination: {_destinationPath}");
        }

        protected override void Validate()
        {
            Log("Validating file paths...");
            if (string.IsNullOrWhiteSpace(_sourcePath))
                throw new InvalidOperationException("Source path is empty.");
            if (string.IsNullOrWhiteSpace(_destinationPath))
                throw new InvalidOperationException("Destination path is empty.");
            Log("File paths are valid.");
        }

        protected override void PerformBackup()
        {
            Log($"Copying files from '{_sourcePath}' to '{_destinationPath}'...");
            Log("File backup completed successfully.");
        }

        protected override void Compress()
        {
            Log("Compressing files into ZIP archive...");
        }

        protected override void Notify()
        {
            Log("File backup notification sent to administrator.");
        }
    }
}
