namespace HRMS.Application.DTOs.HR;

/// <summary>
/// DTO for Admin to create a new HR user under their organization.
/// </summary>
public class CreateHRDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
