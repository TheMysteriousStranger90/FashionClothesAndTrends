using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IAdminService
{
    Task<IEnumerable<object>> GetUsersWithRoles(CancellationToken cancellationToken);
    Task<IEnumerable<string>> EditRoles(string userName, string roles);
    Task<IEnumerable<object>> GetRoles(CancellationToken cancellationToken);
    Task<bool> AddRole(string roleName);
    Task<bool> DeleteRole(string roleName);
}
