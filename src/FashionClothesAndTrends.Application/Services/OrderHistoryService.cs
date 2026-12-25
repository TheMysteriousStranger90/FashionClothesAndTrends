using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;

namespace FashionClothesAndTrends.Application.Services;

public class OrderHistoryService : IOrderHistoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderHistoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task CreateOrderHistoryAsync(OrderHistoryDto orderHistoryDto, string userId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orderHistoryDto);

        var orderHistory = new OrderHistory
        {
            OrderId = orderHistoryDto.OrderId,
            OrderDate = orderHistoryDto.OrderDate,
            TotalAmount = orderHistoryDto.TotalAmount,
            Status = Enum.Parse<OrderStatus>(orderHistoryDto.Status),
            ShippingAddress = orderHistoryDto.ShippingAddress,
            UserId = userId,
            OrderItems = orderHistoryDto.OrderItems.Select(item => new OrderItemHistory
            {
                ClothingItemId = item.ClothingItemId,
                ClothingItemName = item.ClothingItemName,
                Quantity = item.Quantity,
                PriceAtPurchase = item.PriceAtPurchase
            }).ToList()
        };

        _unitOfWork.OrderHistoryRepository.Add(orderHistory);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OrderHistoryToReturnDto>> GetOrderHistoriesByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        var orderHistories = await _unitOfWork.OrderHistoryRepository.GetOrderHistoryByUserIdAsync(userId,
            cancellationToken);
        if (orderHistories == null)
            return new List<OrderHistoryToReturnDto>();

        return _mapper.Map<IReadOnlyList<OrderHistoryToReturnDto>>(orderHistories);
    }

    public async Task<OrderHistoryToReturnDto> GetOrderHistoryByIdAsync(Guid id, string userId,
        CancellationToken cancellationToken)
    {
        var orderHistory = await _unitOfWork.OrderHistoryRepository.GetOrderHistoryForUserAsync(id, userId,
            cancellationToken);
        if (orderHistory == null)
        {
            throw new NotFoundException($"Order history with ID '{id}' not found.");
        }

        return _mapper.Map<OrderHistoryToReturnDto>(orderHistory);
    }

    public async Task<IReadOnlyList<OrderHistoryToReturnDto>> GatAllOrderHistoriesAsync(
        CancellationToken cancellationToken)
    {
        var orderHistories = await _unitOfWork.OrderHistoryRepository.ListAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<OrderHistoryToReturnDto>>(orderHistories);
    }
}
