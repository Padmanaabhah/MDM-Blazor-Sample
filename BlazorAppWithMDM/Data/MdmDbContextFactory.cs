using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BlazorAppWithMDM.Data;

public class MdmDbContextFactory : IDesignTimeDbContextFactory<MdmDbContext>
{
    public MdmDbContext CreateDbContext(string[] args)
    {
        var currentDir = Directory.GetCurrentDirectory();

        // If we are already inside the project folder, use it.
        // Otherwise, append the project folder name.
        var basePath = File.Exists(Path.Combine(currentDir, "appsettings.json"))
            ? currentDir
            : Path.Combine(currentDir, "BlazorAppWithMDM");

        if (!File.Exists(Path.Combine(basePath, "appsettings.json")))
            throw new FileNotFoundException("appsettings.json not found at: " + basePath);

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var cs = config.GetConnectionString("MdmDb");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("ConnectionStrings:MdmDb is missing in appsettings.json");

        var optionsBuilder = new DbContextOptionsBuilder<MdmDbContext>();
        optionsBuilder.UseSqlServer(cs);

        return new MdmDbContext(optionsBuilder.Options);
    }
}
