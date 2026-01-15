using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastruction.dbContext;

/// <summary>
/// Factory for creating ApplicationDbContext at design time (for EF Core Migrations).
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Try to find appsettings.json in the startup project directory
        var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), ".."));
        var startupProjectPath = Path.Combine(basePath, "Mini ERP – Door & Window Manufacturing System");
        
        // If that doesn't exist, try current directory
        if (!Directory.Exists(startupProjectPath))
        {
            startupProjectPath = Directory.GetCurrentDirectory();
        }

        // Build configuration from appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(startupProjectPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
            .Build();

        // Get connection string or use default
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            // Fallback to hardcoded connection string if not found in config
            connectionString = "Server=DESKTOP-NHIS43V\\SQLEXPRESS;Database=MiniERP;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        }

        // Configure DbContext options
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
