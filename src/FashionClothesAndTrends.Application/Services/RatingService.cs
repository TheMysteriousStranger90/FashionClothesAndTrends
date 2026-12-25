using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

public class RatingService : IRatingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RatingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task AddRatingAsync(RatingDto ratingDto, string userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ratingDto);

        var rating = _mapper.Map<Rating>(ratingDto);
        // The rater comes from the access token, never from the request body.
        rating.UserId = userId;
        await _unitOfWork.RatingRepository.AddRatingToClothingItemAsync(rating, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task<double?> GetAverageRatingAsync(Guid clothingItemId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.RatingRepository.GetAverageRatingByClothingItemIdAsync(clothingItemId,
            cancellationToken);
    }

    public async Task<RatingDto?> GetUserRatingAsync(string userId, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        var rating = await _unitOfWork.RatingRepository.GetUserRatingAsync(userId, clothingItemId, cancellationToken);
        return rating != null ? _mapper.Map<RatingDto>(rating) : null;
    }
}
