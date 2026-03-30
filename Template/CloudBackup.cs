namespace Template
{
    public class CloudBackup : BackupTemplate
    {
        private readonly string _apiKey;
        private readonly string _bucketName;
        private readonly string _localPath;

        public CloudBackup(string apiKey, string bucketName, string localPath)
        {
            _apiKey = apiKey;
            _bucketName = bucketName;
            _localPath = localPath;
        }

        protected override void Connect()
        {
            Log("Connecting to cloud storage provider...");
            Log($"Authenticating with API key: {MaskKey(_apiKey)}");
            Log($"Target bucket: {_bucketName}");
        }

        protected override void Validate()
        {
            Log("Validating cloud credentials and bucket...");
            if (string.IsNullOrWhiteSpace(_apiKey))
                throw new InvalidOperationException("API key is empty.");
            if (string.IsNullOrWhiteSpace(_bucketName))
                throw new InvalidOperationException("Bucket name is empty.");
            if (string.IsNullOrWhiteSpace(_localPath))
                throw new InvalidOperationException("Local path is empty.");
            Log("Cloud credentials validated successfully.");
        }

        protected override void PerformBackup()
        {
            Log($"Uploading '{_localPath}' to cloud bucket '{_bucketName}'...");
            Log("Calculating checksum for integrity verification...");
            Log("Upload completed. Verifying checksum on remote...");
            Log("Cloud backup completed successfully.");
        }

        protected override void Compress()
        {
            Log("Encrypting and compressing data before upload...");
        }

        protected override void Notify()
        {
            Log($"Cloud backup notification sent. Data stored in bucket '{_bucketName}'.");
        }

        private static string MaskKey(string key)
        {
            if (key.Length <= 4) return "****";
            return key[..4] + new string('*', key.Length - 4);
        }
    }
}
