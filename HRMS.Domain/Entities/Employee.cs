using HRMS.Domain.Base;

namespace HRMS.Domain.Entities;

/// <summary>
/// Employee entity. Maps to "Employees" table as per ER diagram.
/// CreatedBy = UUID FK to Users (the HR who created this employee).
/// OrganizationId = UUID FK to Organizations.
/// </summary>
public class Employee : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // FK → Users.Id (HR who created this employee)
    public Guid CreatedBy { get; set; }

    // FK → Organizations.Id
    public Guid OrganizationId { get; set; }

    // Navigation properties
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public Organization Organization { get; set; } = null!;
}
