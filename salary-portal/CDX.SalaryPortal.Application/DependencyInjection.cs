using CDX.SalaryPortal.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CDX.SalaryPortal.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPayslipService, PayslipService>();
        return services;
    }
}
