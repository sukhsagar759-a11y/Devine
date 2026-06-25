using CDX.SalaryPortal.Application.Abstractions;
using CDX.SalaryPortal.Infrastructure.Persistence;
using CDX.SalaryPortal.Infrastructure.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CDX.SalaryPortal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("SqlServer")
            ?? "Server=localhost,1433;Database=cdx_salary;Trusted_Connection=False;Encrypt=True;TrustServerCertificate=True;";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 10;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.AddScoped<IPayslipRepository, PayslipRepository>();
        services.AddSingleton<IDocumentStorage, LocalDocumentStorage>();

        return services;
    }
}
