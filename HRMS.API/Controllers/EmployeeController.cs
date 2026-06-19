using System.Security.Claims;
using HRMS.Application.Common;
using HRMS.Application.DTOs.Employee;
using HRMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpPost]
    [Authorize(Roles = AppConstants.Roles.HR)]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
    {
        var hrIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(hrIdClaim, out var hrUserId))
        {
            return Unauthorized(ApiResponse<EmployeeResponseDto>.Failure("HR user ID claim not found or invalid."));
        }

        var result = await _employeeService.CreateEmployeeAsync(dto, hrUserId);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = $"{AppConstants.Roles.Admin},{AppConstants.Roles.HR}")]
    public async Task<IActionResult> GetAllEmployees()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(ApiResponse<List<EmployeeResponseDto>>.Failure("User ID claim not found or invalid."));
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await _employeeService.GetAllEmployeesAsync(userId, role);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AppConstants.Roles.Admin},{AppConstants.Roles.HR}")]
    public async Task<IActionResult> GetEmployeeById(Guid id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(ApiResponse<EmployeeResponseDto>.Failure("User ID claim not found or invalid."));
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await _employeeService.GetEmployeeByIdAsync(id, userId, role);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AppConstants.Roles.HR)]
    public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeDto dto)
    {
        var hrIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(hrIdClaim, out var hrUserId))
        {
            return Unauthorized(ApiResponse<EmployeeResponseDto>.Failure("HR user ID claim not found or invalid."));
        }

        var result = await _employeeService.UpdateEmployeeAsync(id, dto, hrUserId);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppConstants.Roles.HR)]
    public async Task<IActionResult> DeleteEmployee(Guid id)
    {
        var hrIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(hrIdClaim, out var hrUserId))
        {
            return Unauthorized(ApiResponse<bool>.Failure("HR user ID claim not found or invalid."));
        }

        var result = await _employeeService.DeleteEmployeeAsync(id, hrUserId);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
