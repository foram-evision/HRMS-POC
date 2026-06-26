using System.Security.Claims;
using HRMS.Application.Common;
using HRMS.Application.DTOs.HR;
using HRMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HRController : ControllerBase
{
    private readonly IHRService _hrService;

    public HRController(IHRService hrService)
    {
        _hrService = hrService;
    }

    // Only Admin can create HR
    [HttpPost]
    [Authorize(Roles = AppConstants.Roles.Admin)]
    public async Task<IActionResult> CreateHR([FromBody] CreateHRDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var adminUserId))
        {
            return Unauthorized(ApiResponse<HRResponseDto>.Failure("User ID claim not found or invalid."));
        }

        var result = await _hrService.CreateHRAsync(dto, adminUserId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // Admin and HR can view all HRs
    [HttpGet]
    [Authorize(Roles = $"{AppConstants.Roles.Admin},{AppConstants.Roles.HR}")]
    public async Task<IActionResult> GetAllHRs()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(ApiResponse<List<HRResponseDto>>.Failure("User ID claim not found or invalid."));
        }

        var result = await _hrService.GetAllHRsAsync(userId);

        return Ok(result);
    }

    // Only Admin can delete HR
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppConstants.Roles.Admin)]
    public async Task<IActionResult> RemoveHR(Guid id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var adminUserId))
        {
            return Unauthorized(ApiResponse<bool>.Failure("User ID claim not found or invalid."));
        }

        var result = await _hrService.RemoveHRAsync(id, adminUserId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}