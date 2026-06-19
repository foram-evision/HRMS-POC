using HRMS.Application.Common;
using HRMS.Application.DTOs.Organization;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HRMS.Application.Services;

/// <summary>
/// Organization service. Authenticated user creates their organization and becomes Admin.
/// </summary>
public class OrganizationService : IOrganizationService
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrganizationService(
        IOrganizationRepository organizationRepository,
        UserManager<ApplicationUser> userManager)
    {
        _organizationRepository = organizationRepository;
        _userManager = userManager;
    }

    public async Task<ApiResponse<OrganizationResponseDto>> CreateOrganizationAsync(
        CreateOrganizationDto dto,
        Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return ApiResponse<OrganizationResponseDto>.Failure(AppConstants.Messages.UserNotFound);

        // User can only belong to one organization
        if (user.OrganizationId.HasValue)
            return ApiResponse<OrganizationResponseDto>.Failure(AppConstants.Messages.OrganizationAlreadyExists);

        var organization = new Organization
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Address = dto.Address,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _organizationRepository.CreateAsync(organization);

        // Link user to the new organization
        user.OrganizationId = created.Id;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        // Assign Admin role to the creating user
        if (!await _userManager.IsInRoleAsync(user, AppConstants.Roles.Admin))
        {
            var roleResult = await _userManager.AddToRoleAsync(user, AppConstants.Roles.Admin);
            if (!roleResult.Succeeded)
                return ApiResponse<OrganizationResponseDto>.Failure(
                    "Organization created but failed to assign Admin role.",
                    roleResult.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<OrganizationResponseDto>.SuccessResult(
            MapToDto(created),
            "Organization created successfully. You have been assigned the Admin role.");
    }

    public async Task<ApiResponse<List<OrganizationResponseDto>>> GetAllOrganizationsAsync()
    {
        var organizations = await _organizationRepository.GetAllAsync();
        return ApiResponse<List<OrganizationResponseDto>>.SuccessResult(
            organizations.Select(MapToDto).ToList());
    }

    private static OrganizationResponseDto MapToDto(Organization org) => new()
    {
        Id = org.Id,
        Name = org.Name,
        Address = org.Address,
        CreatedAt = org.CreatedAt
    };
}
