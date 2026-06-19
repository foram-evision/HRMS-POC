using HRMS.Application.Common;
using HRMS.Application.DTOs.Auth;

namespace HRMS.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<bool>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<TokenResponseDto>> RefreshTokenAsync(string token);
    Task<ApiResponse<bool>> LogoutAsync(string token);
}
