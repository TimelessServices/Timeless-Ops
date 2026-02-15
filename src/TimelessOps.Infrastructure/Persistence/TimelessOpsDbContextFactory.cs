using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TimelessOps.Infrastructure.Persistence;

public sealed class TimelessOpsDbContextFactory : IDesignTimeDbContextFactory<TimelessOpsDbContext>
{
    public TimelessOpsDbContext CreateDbContext(string[] args)
    {
        // Try to load configuration from the API project (startup project).
        // This keeps your connection string in ONE place: TimelessOps.Api/appsettings*.json

        var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "TimelessOps.Api"));

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connStr = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connStr))
            throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in API appsettings.");

        var optionsBuilder = new DbContextOptionsBuilder<TimelessOpsDbContext>();
        optionsBuilder.UseSqlServer(connStr);

        return new TimelessOpsDbContext(optionsBuilder.Options);
    }
}