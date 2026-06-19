using HRMS.Domain.Base;

namespace HRMS.Domain.Entities;

/// <summary>
/// Organization entity. Maps to the "Organizations" table exactly as per ER diagram.
/// </summary>
public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
