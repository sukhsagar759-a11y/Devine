using System.Security.Claims;

namespace CDX.SalaryPortal.Api.Auth;

public static class CurrentUserExtensions
{
    /// <summary>The employee the logged-in user is linked to, or null.</summary>
    public static Guid? GetEmployeeId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("employeeId");
        return Guid.TryParse(value, out var id) ? id : null;
    }
}
