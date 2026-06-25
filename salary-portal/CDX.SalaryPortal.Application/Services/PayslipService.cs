using CDX.SalaryPortal.Application.Abstractions;
using CDX.SalaryPortal.Application.Dtos;
using CDX.SalaryPortal.Domain.Entities;

namespace CDX.SalaryPortal.Application.Services;

public class PayslipService : IPayslipService
{
    private readonly IPayslipRepository _repository;
    private readonly IDocumentStorage _storage;

    public PayslipService(IPayslipRepository repository, IDocumentStorage storage)
    {
        _repository = repository;
        _storage = storage;
    }

    public async Task<IReadOnlyList<PayslipSummaryDto>> GetMyPayslipsAsync(
        Guid employeeId, int? year, CancellationToken ct = default)
    {
        var slips = await _repository.GetPublishedForEmployeeAsync(employeeId, year, ct);
        return slips
            .Select(s => new PayslipSummaryDto(
                s.Id,
                s.PayPeriod!.Year,
                s.PayPeriod.Month,
                s.NetPay,
                s.Currency,
                s.CreatedAt))
            .ToList();
    }

    public async Task<PayslipDetailDto?> GetMyPayslipAsync(
        Guid employeeId, Guid slipId, CancellationToken ct = default)
    {
        var slip = await _repository.GetPublishedOwnedAsync(slipId, employeeId, ct);
        if (slip is null)
        {
            return null;
        }

        var components = slip.Components
            .Select(c => new PayslipComponentDto(c.Type.ToString(), c.Label, c.Amount))
            .ToList();

        return new PayslipDetailDto(
            slip.Id,
            slip.PayPeriod!.Year,
            slip.PayPeriod.Month,
            slip.GrossPay,
            slip.NetPay,
            slip.Currency,
            components);
    }

    public async Task<DownloadLinkDto?> GetMyPayslipDownloadAsync(
        Guid employeeId, Guid slipId, CancellationToken ct = default)
    {
        var slip = await _repository.GetPublishedOwnedAsync(slipId, employeeId, ct);
        if (slip is null || string.IsNullOrEmpty(slip.DocumentKey))
        {
            return null;
        }

        var (url, expiresAt) = await _storage.GetDownloadUrlAsync(slip.DocumentKey, ct);
        return new DownloadLinkDto(url, expiresAt);
    }
}
