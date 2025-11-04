namespace CuttingIncidentWorker.Models
{
    // This class maps to the "WorkerSettings" section in appsettings.json
    public class WorkerSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public int PollIntervalSeconds { get; set; } = 60; // Default to 60 seconds
    }
}
