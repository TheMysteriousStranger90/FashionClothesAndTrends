using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IUserService
{
    Task<AddressDto> GetUserAddress(string userName, CancellationToken cancellationToken);
    Task<AddressDto> UpdateUserAddress(AddressDto address, string userName, CancellationToken cancellationToken);
    Task<UserDto> GetUserByUsernameAsync(string userName, CancellationToken cancellationToken);
    Task<UserDto> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
    Task<UserDto> GetUserByIdAsync(string id, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<UserDto>> SearchUsersByNameAsync(string name, CancellationToken cancellationToken);
    Task<UserPhotoDto> AddPhotoByUser(PhotoUploadResultDto result, string userName,
        CancellationToken cancellationToken);
    Task SetMainUserPhotoByUser(Guid userPhotoId, string userName, CancellationToken cancellationToken);
    Task DeleteUserPhotoByUser(Guid userPhotoId, string userName, CancellationToken cancellationToken);
}
