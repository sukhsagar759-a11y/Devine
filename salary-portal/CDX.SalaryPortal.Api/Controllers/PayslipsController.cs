using CDX.SalaryPortal.Api.Auth;
using CDX.SalaryPortal.Application.Dtos;
using CDX.SalaryPortal.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CDX.SalaryPortal.Api.Controllers;

/// <summary>
/// Employee self-service. Every action is scoped to the logged-in employee:
/// a user can only ever see or download their own published payslips.
/// </summary>
[ApiController]
[Authorize]
[Route("api/me/payslips")]
public class PayslipsController : ControllerBase
{
    private readonly IPayslipService _payslips;

    public PayslipsController(IPayslipService payslips) => _payslips = payslips;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PayslipSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyPayslips([FromQuery] int? year, CancellationToken ct)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId is null)
        {
            return Forbid();
        }

        var slips = await _payslips.GetMyPayslipsAsync(employeeId.Value, year, ct);
        return Ok(slips);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PayslipDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyPayslip(Guid id, CancellationToken ct)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId is null)
        {
            return Forbid();
        }

        var slip = await _payslips.GetMyPayslipAsync(employeeId.Value, id, ct);
        return slip is null ? NotFound() : Ok(slip);
    }

    [HttpGet("{id:guid}/download")]
    [ProducesResponseType(typeof(DownloadLinkDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var employeeId = User.GetEmployeeId();
        if (employeeId is null)
        {
            return Forbid();
        }

        var link = await _payslips.GetMyPayslipDownloadAsync(employeeId.Value, id, ct);
        return link is null ? NotFound() : Ok(link);
    }
}
