using BlazorAppWithMDM.Api.Models;
using BlazorAppWithMDM.Components;
using BlazorAppWithMDM.Data;
using BlazorAppWithMDM.Services;
using Microsoft.EntityFrameworkCore;

using BlazorAppWithMDM.Api.Models;
using BlazorAppWithMDM.Data;
using BlazorAppWithMDM.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<MdmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MdmDb")));

builder.Services.AddScoped<DeviceIngestionService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/api/source-devices", async (
    IngestSourceDeviceRequest req,
    DeviceIngestionService ingestion) =>
{
    // basic normalization (beginner level)
    var manufacturer = req.Manufacturer.Trim();
    var serial = req.SerialNumber.Trim();

    var source = new SourceDevice
    {
        SourceSystem = req.SourceSystem.Trim(),
        SourceRecordId = req.SourceRecordId.Trim(),
        Manufacturer = manufacturer,
        SerialNumber = serial,
        Model = req.Model?.Trim(),
        Department = req.Department?.Trim(),
        Status = req.Status?.Trim()
    };

    var (masterId, sourceId) = await ingestion.IngestAsync(source);

    return Results.Created($"/api/master-devices/{masterId}", new
    {
        masterDeviceId = masterId,
        sourceDeviceId = sourceId
    });
});

app.Run();
