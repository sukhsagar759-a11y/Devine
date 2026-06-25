using CDX.SalaryPortal.Domain.Entities;

namespace CDX.SalaryPortal.Application.Abstractions;

/// <summary>
/// Persistence boundary for payslips. Implemented in Infrastructure via EF Core.
/// </summary>
public interface IPayslipRepository
{
    /// <summary>Published slips owned by the given employee, optionally filtered by year.</summary>
    Task<IReadOnlyList<SalarySlip>> GetPublishedForEmployeeAsync(
        Guid employeeId, int? year, CancellationToken ct = default);

    /// <summary>A single published slip owned by the employee, or null. Enforces ownership.</summary>
    Task<SalarySlip?> GetPublishedOwnedAsync(
        Guid slipId, Guid employeeId, CancellationToken ct = default);
}
