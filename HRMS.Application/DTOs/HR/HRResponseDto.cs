namespace HRMS.Application.DTOs.HR;

/// <summary>
/// Response DTO for HR user data.
/// </summary>
public class HRResponseDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Guid? OrganizationId { get; set; }
    public DateTime CreatedAt { get; set; }
}
