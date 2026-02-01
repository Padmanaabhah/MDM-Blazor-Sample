namespace BlazorAppWithMDM.Data
{
    public class MasterDevice
    {
        public Guid MasterDeviceId { get; set; } = Guid.NewGuid();

        public string Manufacturer { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;

        public string? Model { get; set; }

        public string? OwningDepartment { get; set; }
        public string LifecycleStatus { get; set; } = "Active";

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

        public List<DeviceLink> Links { get; set; } = new();
    }
}
