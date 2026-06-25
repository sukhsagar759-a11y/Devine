using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CDX.SalaryPortal.Infrastructure.Persistence;

/// <summary>
/// Enables `dotnet ef migrations` at design time without a running host or live DB.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=cdx_salary;Encrypt=False;")
            .Options;

        return new AppDbContext(options);
    }
}
