using HRMS.Application.Common;
using HRMS.Application.DTOs.Employee;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HRMS.Application.Services;

/// <summary>
/// Employee service. 
/// Admin: can view all employees in their organization.
/// HR: can only CRUD employees they created.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        UserManager<ApplicationUser> userManager)
    {
        _employeeRepository = employeeRepository;
        _userManager = userManager;
    }

    public async Task<ApiResponse<EmployeeResponseDto>> CreateEmployeeAsync(CreateEmployeeDto dto, Guid hrUserId)
    {
        var hrUser = await _userManager.FindByIdAsync(hrUserId.ToString());
        if (hrUser == null)
            return ApiResponse<EmployeeResponseDto>.Failure(AppConstants.Messages.UserNotFound);

        if (!hrUser.OrganizationId.HasValue)
            return ApiResponse<EmployeeResponseDto>.Failure(AppConstants.Messages.NoOrganization);

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            CreatedBy = hrUserId,
            OrganizationId = hrUser.OrganizationId.Value
        };

        var created = await _employeeRepository.CreateAsync(employee);
        return ApiResponse<EmployeeResponseDto>.SuccessResult(
            MapToDto(created, hrUser.FullName),
            "Employee created successfully.");
    }

    public async Task<ApiResponse<List<EmployeeResponseDto>>> GetAllEmployeesAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return ApiResponse<List<EmployeeResponseDto>>.Failure(AppConstants.Messages.UserNotFound);

        List<Employee> employees;

        if (role == AppConstants.Roles.Admin)
        {
            // Admin sees all employees under their organization
            employees = await _employeeRepository.GetAllAsync(user.OrganizationId, null);
        }
        else
        {
            // HR sees only employees they created
            employees = await _employeeRepository.GetAllAsync(null, userId);
        }

        var dtos = new List<EmployeeResponseDto>();
        foreach (var emp in employees)
        {
            var creator = await _userManager.FindByIdAsync(emp.CreatedBy.ToString());
            dtos.Add(MapToDto(emp, creator?.FullName ?? "Unknown"));
        }

        return ApiResponse<List<EmployeeResponseDto>>.SuccessResult(dtos);
    }

    public async Task<ApiResponse<EmployeeResponseDto>> GetEmployeeByIdAsync(Guid id, Guid userId, string role)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return ApiResponse<EmployeeResponseDto>.Failure(AppConstants.Messages.EmployeeNotFound);

        // HR can only view employees they created
        if (role == AppConstants.Roles.HR && employee.CreatedBy != userId)
            return ApiResponse<EmployeeResponseDto>.Failure(AppConstants.Messages.Unauthorized);

        var creator = await _userManager.FindByIdAsync(employee.CreatedBy.ToString());
        return ApiResponse<EmployeeResponseDto>.SuccessResult(
            MapToDto(employee, creator?.FullName ?? "Unknown"));
    }

    public async Task<ApiResponse<EmployeeResponseDto>> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto dto, Guid hrUserId)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return ApiResponse<EmployeeResponseDto>.Failure(AppConstants.Messages.EmployeeNotFound);

        // HR can only update employees they created
        if (employee.CreatedBy != hrUserId)
            return ApiResponse<EmployeeResponseDto>.Failure(AppConstants.Messages.Unauthorized);

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.Address = dto.Address;

        var updated = await _employeeRepository.UpdateAsync(employee);
        var creator = await _userManager.FindByIdAsync(updated.CreatedBy.ToString());

        return ApiResponse<EmployeeResponseDto>.SuccessResult(
            MapToDto(updated, creator?.FullName ?? "Unknown"),
            "Employee updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteEmployeeAsync(Guid id, Guid hrUserId)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return ApiResponse<bool>.Failure(AppConstants.Messages.EmployeeNotFound);

        // HR can only delete employees they created
        if (employee.CreatedBy != hrUserId)
            return ApiResponse<bool>.Failure(AppConstants.Messages.Unauthorized);

        await _employeeRepository.DeleteAsync(employee);
        return ApiResponse<bool>.SuccessResult(true, "Employee deleted successfully.");
    }

    private static EmployeeResponseDto MapToDto(Employee emp, string creatorName) => new()
    {
        Id = emp.Id,
        FirstName = emp.FirstName,
        LastName = emp.LastName,
        Email = emp.Email,
        PhoneNumber = emp.PhoneNumber,
        Address = emp.Address,
        CreatedBy = emp.CreatedBy,
        CreatedByName = creatorName,
        OrganizationId = emp.OrganizationId
    };
}
