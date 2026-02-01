using BlazorAppWithMDM.Data; 
using Microsoft.EntityFrameworkCore;

namespace BlazorAppWithMDM.Services;

public class DeviceIngestionService
{
    private readonly MdmDbContext _db;

    public DeviceIngestionService(MdmDbContext db)
    {
        _db = db;
    }

    public async Task<(Guid masterDeviceId, Guid sourceDeviceId)> IngestAsync(SourceDevice incoming)
    {
        // 0) If same source record already exists, treat as idempotent
        var existingSource = await _db.SourceDevices
            .FirstOrDefaultAsync(s =>
                s.SourceSystem == incoming.SourceSystem &&
                s.SourceRecordId == incoming.SourceRecordId);

        SourceDevice source;
        if (existingSource is not null)
        {
            // Option A (simple): just reuse existing and DO NOT overwrite fields
            source = existingSource;
        }
        else
        {
            _db.SourceDevices.Add(incoming);
            await _db.SaveChangesAsync();
            source = incoming;
        }

        var master = await _db.MasterDevices
            .FirstOrDefaultAsync(m =>
                m.Manufacturer == source.Manufacturer &&
                m.SerialNumber == source.SerialNumber);

        if (master == null)
        {
            master = new MasterDevice
            {
                Manufacturer = source.Manufacturer,
                SerialNumber = source.SerialNumber,
                Model = source.Model,
                OwningDepartment = source.Department,
                LifecycleStatus = source.Status ?? "Active"
            };

            _db.MasterDevices.Add(master);
            await _db.SaveChangesAsync();
        }

        // avoid duplicate link if same source is ingested twice
        var exists = await _db.DeviceLinks.AnyAsync(l =>
            l.MasterDeviceId == master.MasterDeviceId &&
            l.SourceDeviceId == source.SourceDeviceId);

        if (!exists)
        {
            _db.DeviceLinks.Add(new DeviceLink
            {
                MasterDeviceId = master.MasterDeviceId,
                SourceDeviceId = source.SourceDeviceId,
                MatchConfidence = 100,
                MatchRule = "Manufacturer + Serial exact",
                IsApproved = true
            });

            await _db.SaveChangesAsync();
        }

        return (master.MasterDeviceId, source.SourceDeviceId);
    }
}
