using CDX.SalaryPortal.Domain.Enums;

namespace CDX.SalaryPortal.Domain.Entities;

public class PayPeriod
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Year { get; set; }
    public int Month { get; set; }
    public PublishStatus Status { get; set; } = PublishStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public string? PublishedBy { get; set; }

    public ICollection<SalarySlip> SalarySlips { get; set; } = new List<SalarySlip>();
}
