using CDX.SalaryPortal.Application.Dtos;

namespace CDX.SalaryPortal.Application.Services;

public interface IPayslipService
{
    Task<IReadOnlyList<PayslipSummaryDto>> GetMyPayslipsAsync(
        Guid employeeId, int? year, CancellationToken ct = default);

    Task<PayslipDetailDto?> GetMyPayslipAsync(
        Guid employeeId, Guid slipId, CancellationToken ct = default);

    /// <summary>
    /// Returns a short-lived download link for a slip the employee owns,
    /// or null if it does not exist / is not owned by them.
    /// </summary>
    Task<DownloadLinkDto?> GetMyPayslipDownloadAsync(
        Guid employeeId, Guid slipId, CancellationToken ct = default);
}
