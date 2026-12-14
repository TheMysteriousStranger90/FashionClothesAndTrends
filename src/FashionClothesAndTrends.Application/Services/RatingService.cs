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

    public async Task AddRatingAsync(RatingDto ratingDto, string userId)
    {
        ArgumentNullException.ThrowIfNull(ratingDto);

        var rating = _mapper.Map<Rating>(ratingDto);
        // The rater comes from the access token, never from the request body.
        rating.UserId = userId;
        await _unitOfWork.RatingRepository.AddRatingToClothingItemAsync(rating);
        await _unitOfWork.SaveAsync();
    }

    public async Task<double?> GetAverageRatingAsync(Guid clothingItemId)
    {
        return await _unitOfWork.RatingRepository.GetAverageRatingByClothingItemIdAsync(clothingItemId);
    }

    public async Task<RatingDto?> GetUserRatingAsync(string userId, Guid clothingItemId)
    {
        var rating = await _unitOfWork.RatingRepository.GetUserRatingAsync(userId, clothingItemId);
        return rating != null ? _mapper.Map<RatingDto>(rating) : null;
    }
}
