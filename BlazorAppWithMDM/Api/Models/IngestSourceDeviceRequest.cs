using System.ComponentModel.DataAnnotations;

namespace BlazorAppWithMDM.Api.Models;

public class IngestSourceDeviceRequest
{
    [Required] public string SourceSystem { get; set; } = string.Empty;
    [Required] public string SourceRecordId { get; set; } = string.Empty;

    [Required] public string Manufacturer { get; set; } = string.Empty;
    [Required] public string SerialNumber { get; set; } = string.Empty;

    public string? Model { get; set; }
    public string? Department { get; set; }
    public string? Status { get; set; }
}
