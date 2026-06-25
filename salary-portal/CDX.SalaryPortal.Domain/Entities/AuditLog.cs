using CDX.SalaryPortal.Domain.Enums;

namespace CDX.SalaryPortal.Domain.Entities;

public class AuditLog
{
    public long Id { get; set; }
    public string? ActorUserId { get; set; }
    public AuditAction Action { get; set; }
    public string? Target { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
