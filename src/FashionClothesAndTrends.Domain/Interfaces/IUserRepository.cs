using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByIdAsync(string userId, CancellationToken cancellationToken);
    Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
    Task<User?> GetUserByUserNameAsync(string userName, CancellationToken cancellationToken);
    Task<IReadOnlyList<User>> GetAllUsersAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<User>> GetUsersByRoleAsync(AppUserRole role, CancellationToken cancellationToken);
    Task<IReadOnlyList<User>> SearchUsersByNameAsync(string name, CancellationToken cancellationToken);
}
