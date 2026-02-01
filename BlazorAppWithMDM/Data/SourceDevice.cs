namespace BlazorAppWithMDM.Data
{
    public class SourceDevice
    {
        public Guid SourceDeviceId { get; set; } = Guid.NewGuid();

        public string SourceSystem { get; set; } = string.Empty;     // "Asset", "Service", "IoT"
        public string SourceRecordId { get; set; } = string.Empty;   // id in that system

        public string Manufacturer { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string? Model { get; set; }

        public string? Department { get; set; }
        public string? Status { get; set; }

        public DateTime IngestedUtc { get; set; } = DateTime.UtcNow;

        public List<DeviceLink> Links { get; set; } = new();
    }
}
