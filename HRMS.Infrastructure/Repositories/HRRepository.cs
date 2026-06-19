using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using HRMS.Domain.Enums;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Repositories;

public class HRRepository : IHRRepository
{
    private readonly ApplicationDbContext _context;

    public HRRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ApplicationUser>> GetHRsByOrganizationAsync(Guid organizationId)
    {
        var hrRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == UserRole.HR);
        if (hrRole == null) return new List<ApplicationUser>();

        return await _context.Users
            .Where(u => u.OrganizationId == organizationId)
            .Join(_context.UserRoles,
                u => u.Id,
                ur => ur.UserId,
                (u, ur) => new { User = u, UserRole = ur })
            .Where(x => x.UserRole.RoleId == hrRole.Id)
            .Select(x => x.User)
            .ToListAsync();
    }

    public async Task<ApplicationUser?> GetHRByIdAsync(Guid hrId)
    {
        var hrRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == UserRole.HR);
        if (hrRole == null) return null;

        return await _context.Users
            .Where(u => u.Id == hrId)
            .Join(_context.UserRoles,
                u => u.Id,
                ur => ur.UserId,
                (u, ur) => new { User = u, UserRole = ur })
            .Where(x => x.UserRole.RoleId == hrRole.Id)
            .Select(x => x.User)
            .FirstOrDefaultAsync();
    }
}
