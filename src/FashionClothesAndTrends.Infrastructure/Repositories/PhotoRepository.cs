using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class PhotoRepository : IPhotoRepository
{
    private readonly ApplicationDbContext _context;

    public PhotoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserPhoto?> GetUserPhotoByIdAsync(Guid userPhotoId, CancellationToken cancellationToken)
    {
        return await _context.UserPhotos.FindAsync([userPhotoId], cancellationToken);
    }

    public async Task<ClothingItemPhoto?> GetClothingItemPhotoByIdAsync(Guid clothingItemPhotoId,
        CancellationToken cancellationToken)
    {
        return await _context.ClothingItemPhotos.FindAsync([clothingItemPhotoId], cancellationToken);
    }

    public async Task<UserPhoto?> GetUserPhotoByIdAndUserNameAsync(Guid userPhotoId, string appUserName,
        CancellationToken cancellationToken)
    {
        return await _context.UserPhotos
            .Include(up => up.User)
            .FirstOrDefaultAsync(up => up.Id == userPhotoId && up.User.UserName == appUserName, cancellationToken);
    }

    public async Task<ClothingItemPhoto?> GetClothingItemByIdAndClothingItemIdAsync(Guid clothingItemPhotoId,
        Guid clothingItemId, CancellationToken cancellationToken)
    {
        return await _context.ClothingItemPhotos
            .Include(cp => cp.ClothingItem)
            .FirstOrDefaultAsync(cp => cp.Id == clothingItemPhotoId && cp.ClothingItemId == clothingItemId,
                cancellationToken);
    }

    public void RemoveUserPhoto(UserPhoto photo)
    {
        _context.UserPhotos.Remove(photo);
    }

    public void RemoveClothingItemPhoto(ClothingItemPhoto photo)
    {
        _context.ClothingItemPhotos.Remove(photo);
    }
}
