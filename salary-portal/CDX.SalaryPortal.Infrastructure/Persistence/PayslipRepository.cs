using CDX.SalaryPortal.Application.Abstractions;
using CDX.SalaryPortal.Domain.Entities;
using CDX.SalaryPortal.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CDX.SalaryPortal.Infrastructure.Persistence;

public class PayslipRepository : IPayslipRepository
{
    private readonly AppDbContext _db;

    public PayslipRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<SalarySlip>> GetPublishedForEmployeeAsync(
        Guid employeeId, int? year, CancellationToken ct = default)
    {
        var query = _db.SalarySlips
            .AsNoTracking()
            .Include(s => s.PayPeriod)
            .Where(s => s.EmployeeId == employeeId && s.Status == PublishStatus.Published);

        if (year is not null)
        {
            query = query.Where(s => s.PayPeriod!.Year == year);
        }

        return await query
            .OrderByDescending(s => s.PayPeriod!.Year)
            .ThenByDescending(s => s.PayPeriod!.Month)
            .ToListAsync(ct);
    }

    public async Task<SalarySlip?> GetPublishedOwnedAsync(
        Guid slipId, Guid employeeId, CancellationToken ct = default)
    {
        return await _db.SalarySlips
            .AsNoTracking()
            .Include(s => s.PayPeriod)
            .Include(s => s.Components)
            .FirstOrDefaultAsync(
                s => s.Id == slipId
                     && s.EmployeeId == employeeId
                     && s.Status == PublishStatus.Published,
                ct);
    }
}
