namespace Template
{
    public abstract class BackupTemplate
    {
        public string BackupLog { get; private set; } = string.Empty;

        public void RunBackup()
        {
            BackupLog = string.Empty;
            Log("=== Backup Started ===");
            // Спочатку перевірка параметрів, потім підключення: раніше журнал
            // встигав показати "Authenticating with API key" для порожнього ключа.
            Validate();
            Connect();
            PerformBackup();
            Compress();
            Notify();
            Log("=== Backup Completed ===");
        }

        protected abstract void Connect();
        protected abstract void Validate();
        protected abstract void PerformBackup();

        protected virtual void Compress()
        {
            Log("Compressing backup data...");
        }

        protected virtual void Notify()
        {
            Log("Sending backup notification...");
        }

        protected void Log(string message)
        {
            BackupLog += $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}";
        }
    }
}
