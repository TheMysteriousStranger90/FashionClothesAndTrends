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

    public async Task<User?> GetUserByIdAsync(string userId)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserByUserNameAsync(string userName)
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.UserName == userName);
    }

    public async Task<IReadOnlyList<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> GetUsersByRoleAsync(AppUserRole role)
    {
        return await _context.Users
            .Where(u => u.UserRoles.Any(ur => ur.RoleId == role.RoleId))
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> SearchUsersByNameAsync(string name)
    {
        return await _context.Users
            .Where(u => u.UserName != null && u.UserName.Contains(name))
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.UserPhotos)
            .Include(u => u.Address)
            .AsSplitQuery()
            .ToListAsync();
    }
}
