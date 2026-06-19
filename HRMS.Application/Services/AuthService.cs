using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HRMS.Application.Common;
using HRMS.Application.DTOs.Auth;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HRMS.Application.Services;

/// <summary>
/// Handles registration, login, JWT generation, refresh token rotation, and logout.
/// JWT claims use ClaimTypes.NameIdentifier for user ID to ensure proper authorization.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IRefreshTokenRepository refreshTokenRepository,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _refreshTokenRepository = refreshTokenRepository;
        _configuration = configuration;
    }

    public async Task<ApiResponse<bool>> RegisterAsync(RegisterDto dto)
    {
        // Check for duplicate email
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return ApiResponse<bool>.Failure(AppConstants.Messages.UserAlreadyExists);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email,   // Identity requires UserName
            NormalizedEmail = dto.Email.ToUpperInvariant(),
            NormalizedUserName = dto.Email.ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return ApiResponse<bool>.Failure(
                "Registration failed.",
                result.Errors.Select(e => e.Description).ToList());

        // By default, the registering user is the Admin who will create the organization
        var roleResult = await _userManager.AddToRoleAsync(user, AppConstants.Roles.Admin);
        if (!roleResult.Succeeded)
        {
            // Rollback user creation if role assignment fails
            await _userManager.DeleteAsync(user);
            return ApiResponse<bool>.Failure(
                "Registration failed to assign Admin role.",
                roleResult.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<bool>.SuccessResult(true, "Registration successful. Please log in.");
    }

    public async Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return ApiResponse<TokenResponseDto>.Failure(AppConstants.Messages.InvalidCredentials);

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid)
            return ApiResponse<TokenResponseDto>.Failure(AppConstants.Messages.InvalidCredentials);

        await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);

        // Update last login time
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var accessToken = GenerateJwtToken(user, roles);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        return ApiResponse<TokenResponseDto>.SuccessResult(new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
            FullName = user.FullName,
            Email = user.Email!,
            UserId = user.Id,
            OrganizationId = user.OrganizationId,
            Roles = roles
        }, "Login successful.");
    }

    public async Task<ApiResponse<TokenResponseDto>> RefreshTokenAsync(string token)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(token);

        if (refreshToken == null)
            return ApiResponse<TokenResponseDto>.Failure(AppConstants.Messages.InvalidToken);

        if (!refreshToken.IsActive)
            return ApiResponse<TokenResponseDto>.Failure("Token has expired or been revoked.");

        // Revoke old token (token rotation for security)
        refreshToken.Revoked = DateTime.UtcNow;
        await _refreshTokenRepository.UpdateAsync(refreshToken);

        var user = await _userManager.FindByIdAsync(
    refreshToken.UserId.ToString());

        if (user == null)
        {
            refreshToken.Revoked = DateTime.UtcNow;

            await _refreshTokenRepository.UpdateAsync(refreshToken);

            return ApiResponse<TokenResponseDto>.Failure(
                AppConstants.Messages.UserNotFound);
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var newAccessToken = GenerateJwtToken(user, roles);
        var newRefreshToken = await CreateRefreshTokenAsync(user.Id);

        return ApiResponse<TokenResponseDto>.SuccessResult(new TokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
            FullName = user.FullName,
            Email = user.Email!,
            UserId = user.Id,
            OrganizationId = user.OrganizationId,
            Roles = roles
        }, "Token refreshed successfully.");
    }

    public async Task<ApiResponse<bool>> LogoutAsync(string token)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(token);

        if (refreshToken == null)
            return ApiResponse<bool>.Failure(AppConstants.Messages.InvalidToken);

        if (!refreshToken.IsActive)
            return ApiResponse<bool>.SuccessResult(true, "Already logged out.");

        refreshToken.Revoked = DateTime.UtcNow;
        await _refreshTokenRepository.UpdateAsync(refreshToken);

        return ApiResponse<bool>.SuccessResult(true, "Logged out successfully.");
    }

    // ─── JWT Generation ───────────────────────────────────────────────────────

    private string GenerateJwtToken(ApplicationUser user, List<string> roles)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is not configured in appsettings.json.");
        var issuer = jwtSettings["Issuer"] ?? "HRMS.API";
        var audience = jwtSettings["Audience"] ?? "HRMS.Client";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            // Use both Sub and ClaimTypes.NameIdentifier so controllers can read userId reliably
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim("fullName", user.FullName),
            new Claim("organizationId", user.OrganizationId?.ToString() ?? string.Empty),
        };

        // Add each role as a separate claim so [Authorize(Roles="...")] works correctly
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }

    private async Task<RefreshToken> CreateRefreshTokenAsync(Guid userId)
    {
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            // Cryptographically secure random token
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            Created = DateTime.UtcNow,
            Expires = DateTime.UtcNow.AddDays(7),
            UserId = userId
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        return refreshToken;
    }

    private int GetJwtExpiryMinutes()
    {
        var expiryStr = _configuration["JwtSettings:ExpiryMinutes"];
        return int.TryParse(expiryStr, out var expiry) ? expiry : 60;
    }
}
