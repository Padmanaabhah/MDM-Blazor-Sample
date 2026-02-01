namespace BlazorAppWithMDM.Data
{
    public class DeviceLink
    {
        public Guid DeviceLinkId { get; set; } = Guid.NewGuid();

        public Guid MasterDeviceId { get; set; }
        public MasterDevice MasterDevice { get; set; } = default!;

        public Guid SourceDeviceId { get; set; }
        public SourceDevice SourceDevice { get; set; } = default!;

        public int MatchConfidence { get; set; } = 100;     // start simple
        public string MatchRule { get; set; } = "mfr+sn exact";
        public bool IsApproved { get; set; } = true;        // start simple

        public DateTime LinkedUtc { get; set; } = DateTime.UtcNow;
    }
}
