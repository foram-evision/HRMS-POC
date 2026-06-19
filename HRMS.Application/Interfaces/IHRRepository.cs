using HRMS.Domain.Entities;

namespace HRMS.Application.Interfaces;

public interface IHRRepository
{
    Task<List<ApplicationUser>> GetHRsByOrganizationAsync(Guid organizationId);
    Task<ApplicationUser?> GetHRByIdAsync(Guid hrId);
}
