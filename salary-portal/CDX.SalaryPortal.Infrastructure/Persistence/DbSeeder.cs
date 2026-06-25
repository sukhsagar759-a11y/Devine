using CDX.SalaryPortal.Domain.Entities;
using CDX.SalaryPortal.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CDX.SalaryPortal.Infrastructure.Persistence;

/// <summary>
/// Applies migrations and seeds roles plus a demo employee/user with one
/// published payslip. Intended for development only.
/// </summary>
public static class DbSeeder
{
    public const string DemoEmail = "asha@cdx.example";
    public const string DemoPassword = "Demo!Passw0rd";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.Employee, Roles.HrAdmin, Roles.Finance, Roles.SuperAdmin })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        if (await db.Employees.AnyAsync())
        {
            return;
        }

        var employee = new Employee
        {
            EmployeeCode = "CDX-001",
            FullName = "Asha Rao",
            WorkEmail = DemoEmail,
            Department = "Engineering",
            Designation = "Senior Engineer",
            DateOfJoining = new DateOnly(2022, 4, 1),
            BankAccountMasked = "XXXX1234"
        };

        var period = new PayPeriod
        {
            Year = 2026,
            Month = 5,
            Status = PublishStatus.Published,
            PublishedAt = DateTime.UtcNow,
            PublishedBy = "seed"
        };

        var slip = new SalarySlip
        {
            Employee = employee,
            PayPeriod = period,
            GrossPay = 120000m,
            NetPay = 98000m,
            Currency = "INR",
            DocumentKey = "CDX-001/2026-05.pdf",
            Status = PublishStatus.Published,
            Components =
            {
                new SalaryComponent { Type = SalaryComponentType.Earning, Label = "Basic", Amount = 60000m },
                new SalaryComponent { Type = SalaryComponentType.Earning, Label = "HRA", Amount = 60000m },
                new SalaryComponent { Type = SalaryComponentType.Deduction, Label = "Tax", Amount = 18000m },
                new SalaryComponent { Type = SalaryComponentType.Deduction, Label = "PF", Amount = 4000m }
            }
        };

        db.Employees.Add(employee);
        db.PayPeriods.Add(period);
        db.SalarySlips.Add(slip);
        await db.SaveChangesAsync();

        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser
        {
            UserName = DemoEmail,
            Email = DemoEmail,
            EmailConfirmed = true,
            EmployeeId = employee.Id
        };
        var result = await userManager.CreateAsync(user, DemoPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, Roles.Employee);
        }
    }
}
