namespace HRMS.Application.DTOs.Auth;

/// <summary>
/// Response DTO returned on successful login or register containing JWT access token and refresh token.
/// </summary>
public class TokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid? OrganizationId { get; set; }
    public List<string> Roles { get; set; } = new();
}
