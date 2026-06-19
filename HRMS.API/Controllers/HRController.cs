using System.Security.Claims;
using HRMS.Application.Common;
using HRMS.Application.DTOs.HR;
using HRMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppConstants.Roles.Admin)]
public class HRController : ControllerBase
{
    private readonly IHRService _hrService;

    public HRController(IHRService hrService)
    {
        _hrService = hrService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateHR([FromBody] CreateHRDto dto)
    {
        var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(adminIdClaim, out var adminUserId))
        {
            return Unauthorized(ApiResponse<HRResponseDto>.Failure("Admin user ID claim not found or invalid."));
        }

        var result = await _hrService.CreateHRAsync(dto, adminUserId);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllHRs()
    {
        var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(adminIdClaim, out var adminUserId))
        {
            return Unauthorized(ApiResponse<List<HRResponseDto>>.Failure("Admin user ID claim not found or invalid."));
        }

        var result = await _hrService.GetAllHRsAsync(adminUserId);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemoveHR(Guid id)
    {
        var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(adminIdClaim, out var adminUserId))
        {
            return Unauthorized(ApiResponse<bool>.Failure("Admin user ID claim not found or invalid."));
        }

        var result = await _hrService.RemoveHRAsync(id, adminUserId);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
