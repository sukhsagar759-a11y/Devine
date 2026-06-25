using CDX.SalaryPortal.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CDX.SalaryPortal.Infrastructure.Persistence;

/// <summary>
/// Login account. Linked 1:1 to an <see cref="Employee"/> for self-service access.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTime? LastLoginAt { get; set; }
}
