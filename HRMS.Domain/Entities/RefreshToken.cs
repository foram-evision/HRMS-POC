using HRMS.Domain.Base;

namespace HRMS.Domain.Entities;

/// <summary>
/// RefreshToken entity. Maps to "RefreshTokens" table as per ER diagram.
/// Fields: Id, Token, Expires, Created, Revoked, UserId (FK → Users).
/// </summary>
public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime? Revoked { get; set; }

    // FK → Users.Id
    public Guid UserId { get; set; }

    // Navigation property
    public ApplicationUser User { get; set; } = null!;

    // Computed helpers (not mapped to DB)
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public bool IsRevoked => Revoked != null;
    public bool IsActive => !IsRevoked && !IsExpired;
}
