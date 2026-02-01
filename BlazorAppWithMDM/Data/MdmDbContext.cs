using Microsoft.EntityFrameworkCore;

namespace BlazorAppWithMDM.Data
{
    public class MdmDbContext : DbContext
    {
        public MdmDbContext(DbContextOptions<MdmDbContext> options) : base(options) { }

        public DbSet<MasterDevice> MasterDevices => Set<MasterDevice>();
        public DbSet<SourceDevice> SourceDevices => Set<SourceDevice>();
        public DbSet<DeviceLink> DeviceLinks => Set<DeviceLink>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Natural key uniqueness (Manufacturer + Serial) at MASTER level
            modelBuilder.Entity<MasterDevice>()
                .HasIndex(x => new { x.Manufacturer, x.SerialNumber })
                .IsUnique();

            // A source record should be unique per system + source id
            modelBuilder.Entity<SourceDevice>()
                .HasIndex(x => new { x.SourceSystem, x.SourceRecordId })
                .IsUnique();

            // Prevent linking same source to same master multiple times
            modelBuilder.Entity<DeviceLink>()
                .HasIndex(x => new { x.MasterDeviceId, x.SourceDeviceId })
                .IsUnique();
        }
    }
}
