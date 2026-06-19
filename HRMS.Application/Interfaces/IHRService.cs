using HRMS.Application.Common;
using HRMS.Application.DTOs.HR;

namespace HRMS.Application.Interfaces;

public interface IHRService
{
    Task<ApiResponse<HRResponseDto>> CreateHRAsync(CreateHRDto dto, Guid adminUserId);
    Task<ApiResponse<List<HRResponseDto>>> GetAllHRsAsync(Guid adminUserId);
    Task<ApiResponse<bool>> RemoveHRAsync(Guid hrId, Guid adminUserId);
}
