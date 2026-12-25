using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

// Loads only what user-facing DTOs need (roles, photos, address). Pulling every user collection in one
// JOIN multiplied rows (cartesian explosion); split queries keep the remaining collections independent.
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByIdAsync(string userId, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }

    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetUserByUserNameAsync(string userName, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.UserName == userName, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetUsersByRoleAsync(AppUserRole role, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Where(u => u.UserRoles.Any(ur => ur.RoleId == role.RoleId))
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<User>> SearchUsersByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Where(u => u.UserName != null && u.UserName.Contains(name))
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }
}
