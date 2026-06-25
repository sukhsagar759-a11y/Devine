namespace CDX.SalaryPortal.Domain.Enums;

public enum PublishStatus
{
    Draft = 0,
    Published = 1
}

public enum SalaryComponentType
{
    Earning = 0,
    Deduction = 1
}

public enum AuditAction
{
    Login = 0,
    View = 1,
    Download = 2,
    Upload = 3,
    Publish = 4
}

public static class Roles
{
    public const string Employee = "EMPLOYEE";
    public const string HrAdmin = "HR_ADMIN";
    public const string Finance = "FINANCE";
    public const string SuperAdmin = "SUPER_ADMIN";
}
