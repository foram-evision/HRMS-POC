using HRMS.Application.Common;
using HRMS.Application.DTOs.HR;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HRMS.Application.Services;

/// <summary>
/// HR management service. Admin creates/lists/removes HR users within their organization.
/// </summary>
public class HRService : IHRService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHRRepository _hrRepository;

    public HRService(
        UserManager<ApplicationUser> userManager,
        IHRRepository hrRepository)
    {
        _userManager = userManager;
        _hrRepository = hrRepository;
    }

    public async Task<ApiResponse<HRResponseDto>> CreateHRAsync(CreateHRDto dto, Guid adminUserId)
    {
        var admin = await _userManager.FindByIdAsync(adminUserId.ToString());
        if (admin == null)
            return ApiResponse<HRResponseDto>.Failure(AppConstants.Messages.UserNotFound);

        if (!admin.OrganizationId.HasValue)
            return ApiResponse<HRResponseDto>.Failure(AppConstants.Messages.NoOrganization);

        // Ensure email is not already taken
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return ApiResponse<HRResponseDto>.Failure(AppConstants.Messages.UserAlreadyExists);

        var hrUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email,
            NormalizedEmail = dto.Email.ToUpperInvariant(),
            NormalizedUserName = dto.Email.ToUpperInvariant(),
            OrganizationId = admin.OrganizationId.Value,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(hrUser, dto.Password);
        if (!result.Succeeded)
            return ApiResponse<HRResponseDto>.Failure(
                "Failed to create HR user.",
                result.Errors.Select(e => e.Description).ToList());

        // Assign the HR role
        var roleResult = await _userManager.AddToRoleAsync(hrUser, AppConstants.Roles.HR);
        if (!roleResult.Succeeded)
        {
            // Rollback: delete the user we just created
            await _userManager.DeleteAsync(hrUser);
            return ApiResponse<HRResponseDto>.Failure(
                "Failed to assign HR role.",
                roleResult.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<HRResponseDto>.SuccessResult(MapToDto(hrUser), "HR user created successfully.");
    }

    public async Task<ApiResponse<List<HRResponseDto>>> GetAllHRsAsync(Guid adminUserId)
    {
        var admin = await _userManager.FindByIdAsync(adminUserId.ToString());
        if (admin == null)
            return ApiResponse<List<HRResponseDto>>.Failure(AppConstants.Messages.UserNotFound);

        if (!admin.OrganizationId.HasValue)
            return ApiResponse<List<HRResponseDto>>.Failure(AppConstants.Messages.NoOrganization);

        var hrUsers = await _hrRepository.GetHRsByOrganizationAsync(admin.OrganizationId.Value);
        return ApiResponse<List<HRResponseDto>>.SuccessResult(
            hrUsers.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<bool>> RemoveHRAsync(Guid hrId, Guid adminUserId)
    {
        var admin = await _userManager.FindByIdAsync(adminUserId.ToString());
        if (admin == null)
            return ApiResponse<bool>.Failure(AppConstants.Messages.UserNotFound);

        if (!admin.OrganizationId.HasValue)
            return ApiResponse<bool>.Failure(AppConstants.Messages.NoOrganization);

        var hrUser = await _hrRepository.GetHRByIdAsync(hrId);
        if (hrUser == null)
            return ApiResponse<bool>.Failure("HR user not found.");

        // Ensure HR belongs to the same organization as Admin
        if (hrUser.OrganizationId != admin.OrganizationId)
            return ApiResponse<bool>.Failure(AppConstants.Messages.Unauthorized);

        // Check user actually has HR role
        var isHR = await _userManager.IsInRoleAsync(hrUser, AppConstants.Roles.HR);
        if (!isHR)
            return ApiResponse<bool>.Failure("This user does not have the HR role.");

        var result = await _userManager.RemoveFromRoleAsync(hrUser, AppConstants.Roles.HR);
        if (!result.Succeeded)
            return ApiResponse<bool>.Failure(
                "Failed to remove HR role.",
                result.Errors.Select(e => e.Description).ToList());

        return ApiResponse<bool>.SuccessResult(true, "HR role removed successfully.");
    }

    private static HRResponseDto MapToDto(ApplicationUser user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email ?? string.Empty,
        OrganizationId = user.OrganizationId,
        CreatedAt = user.CreatedAt
    };
}
