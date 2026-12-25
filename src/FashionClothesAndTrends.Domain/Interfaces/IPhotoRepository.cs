using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IPhotoRepository
{
    Task<UserPhoto?> GetUserPhotoByIdAsync(Guid userPhotoId, CancellationToken cancellationToken);
    Task<ClothingItemPhoto?> GetClothingItemPhotoByIdAsync(Guid clothingItemPhotoId,
        CancellationToken cancellationToken);

    Task<UserPhoto?> GetUserPhotoByIdAndUserNameAsync(Guid userPhotoId, string appUserName,
        CancellationToken cancellationToken);
    Task<ClothingItemPhoto?> GetClothingItemByIdAndClothingItemIdAsync(Guid clothingItemPhotoId, Guid clothingItemId,
        CancellationToken cancellationToken);

    void RemoveUserPhoto(UserPhoto photo);
    void RemoveClothingItemPhoto(ClothingItemPhoto photo);
}
