using CDX.SalaryPortal.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CDX.SalaryPortal.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PayPeriod> PayPeriods => Set<PayPeriod>();
    public DbSet<SalarySlip> SalarySlips => Set<SalarySlip>();
    public DbSet<SalaryComponent> SalaryComponents => Set<SalaryComponent>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Employee>(e =>
        {
            e.HasIndex(x => x.EmployeeCode).IsUnique();
            e.HasIndex(x => x.WorkEmail).IsUnique();
            e.Property(x => x.EmployeeCode).HasMaxLength(64).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(256).IsRequired();
            e.Property(x => x.WorkEmail).HasMaxLength(256).IsRequired();
        });

        builder.Entity<PayPeriod>(e =>
        {
            e.HasIndex(x => new { x.Year, x.Month }).IsUnique();
        });

        builder.Entity<SalarySlip>(e =>
        {
            e.HasIndex(x => new { x.EmployeeId, x.PayPeriodId, x.Version }).IsUnique();
            e.HasIndex(x => new { x.EmployeeId, x.PayPeriodId });
            e.Property(x => x.GrossPay).HasColumnType("decimal(18,2)");
            e.Property(x => x.NetPay).HasColumnType("decimal(18,2)");
            e.Property(x => x.Currency).HasMaxLength(3);

            e.HasOne(x => x.Employee)
                .WithMany(x => x.SalarySlips)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.PayPeriod)
                .WithMany(x => x.SalarySlips)
                .HasForeignKey(x => x.PayPeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SalaryComponent>(e =>
        {
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Label).HasMaxLength(128);

            e.HasOne(x => x.SalarySlip)
                .WithMany(x => x.Components)
                .HasForeignKey(x => x.SalarySlipId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AuditLog>(e =>
        {
            e.HasIndex(x => x.Timestamp);
        });

        builder.Entity<ApplicationUser>(e =>
        {
            e.HasOne(x => x.Employee)
                .WithOne()
                .HasForeignKey<ApplicationUser>(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
