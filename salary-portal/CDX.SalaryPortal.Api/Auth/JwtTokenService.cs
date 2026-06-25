using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CDX.SalaryPortal.Api.Auth;

public class JwtTokenService
{
    private readonly IConfiguration _config;

    public JwtTokenService(IConfiguration config) => _config = config;

    public (string Token, DateTime ExpiresAt) Create(
        string userId, string email, Guid? employeeId, IEnumerable<string> roles)
    {
        var jwt = _config.GetSection("Jwt");
        var key = jwt["Key"] ?? "dev-only-insecure-key-change-me-please-32bytes!";
        var expiresAt = DateTime.UtcNow.AddMinutes(jwt.GetValue("ExpiryMinutes", 60));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (employeeId is not null)
        {
            claims.Add(new Claim("employeeId", employeeId.Value.ToString()));
        }

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"] ?? "cdx-salary-portal",
            audience: jwt["Audience"] ?? "cdx-salary-portal",
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
