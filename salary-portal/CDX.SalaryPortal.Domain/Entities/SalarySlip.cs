using CDX.SalaryPortal.Domain.Enums;

namespace CDX.SalaryPortal.Domain.Entities;

public class SalarySlip
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public Guid PayPeriodId { get; set; }
    public PayPeriod? PayPeriod { get; set; }

    public decimal GrossPay { get; set; }
    public decimal NetPay { get; set; }
    public string Currency { get; set; } = "INR";

    /// <summary>Object-storage key/path of the generated PDF.</summary>
    public string DocumentKey { get; set; } = string.Empty;
    public string? FileHash { get; set; }
    public int Version { get; set; } = 1;

    public PublishStatus Status { get; set; } = PublishStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<SalaryComponent> Components { get; set; } = new List<SalaryComponent>();
}
