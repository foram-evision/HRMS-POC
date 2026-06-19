using HRMS.Application.Common;
using HRMS.Application.DTOs.Employee;

namespace HRMS.Application.Interfaces;

public interface IEmployeeService
{
    Task<ApiResponse<EmployeeResponseDto>> CreateEmployeeAsync(CreateEmployeeDto dto, Guid hrUserId);
    Task<ApiResponse<List<EmployeeResponseDto>>> GetAllEmployeesAsync(Guid userId, string role);
    Task<ApiResponse<EmployeeResponseDto>> GetEmployeeByIdAsync(Guid id, Guid userId, string role);
    Task<ApiResponse<EmployeeResponseDto>> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto dto, Guid hrUserId);
    Task<ApiResponse<bool>> DeleteEmployeeAsync(Guid id, Guid hrUserId);
}
