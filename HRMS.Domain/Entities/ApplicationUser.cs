using Microsoft.AspNetCore.Identity;

namespace HRMS.Domain.Entities;

/// <summary>
/// Application user entity extending ASP.NET Core Identity with Guid primary key.
/// Maps to the "Users" table (renamed from AspNetUsers via DbContext configuration).
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public Guid? OrganizationId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Organization? Organization { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
