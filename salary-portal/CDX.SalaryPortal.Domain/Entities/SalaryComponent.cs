using CDX.SalaryPortal.Domain.Enums;

namespace CDX.SalaryPortal.Domain.Entities;

public class SalaryComponent
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SalarySlipId { get; set; }
    public SalarySlip? SalarySlip { get; set; }

    public SalaryComponentType Type { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
