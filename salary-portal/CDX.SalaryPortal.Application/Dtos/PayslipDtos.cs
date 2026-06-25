namespace CDX.SalaryPortal.Application.Dtos;

public record PayslipSummaryDto(
    Guid Id,
    int Year,
    int Month,
    decimal NetPay,
    string Currency,
    DateTime CreatedAt);

public record PayslipDetailDto(
    Guid Id,
    int Year,
    int Month,
    decimal GrossPay,
    decimal NetPay,
    string Currency,
    IReadOnlyList<PayslipComponentDto> Components);

public record PayslipComponentDto(string Type, string Label, decimal Amount);

public record DownloadLinkDto(string Url, DateTime ExpiresAt);
