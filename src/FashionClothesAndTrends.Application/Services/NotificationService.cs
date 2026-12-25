using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public NotificationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken)
    {
        await _unitOfWork.NotificationRepository.AddNotificationAsync(notification);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationDto>> GetNotificationsByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.NotificationRepository.GetNotificationsByUserIdAsync(userId,
            cancellationToken);

        if (notifications == null || !notifications.Any())
            return Enumerable.Empty<NotificationDto>();

        return _mapper.Map<IEnumerable<NotificationDto>>(notifications);
    }

    public async Task<IEnumerable<NotificationDto>> GetUnreadNotificationsByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.NotificationRepository.GetUnreadNotificationsByUserIdAsync(userId,
            cancellationToken);

        if (notifications == null || !notifications.Any())
            return Enumerable.Empty<NotificationDto>();

        return _mapper.Map<IEnumerable<NotificationDto>>(notifications);
    }

    public async Task MarkNotificationAsReadAsync(string userId, Guid notificationId,
        CancellationToken cancellationToken)
    {
        var notification = await _unitOfWork.NotificationRepository.GetByIdAsync(notificationId, cancellationToken);

        if (notification == null || notification.UserId != userId)
        {
            throw new NotFoundException("Notification not found.");
        }

        notification.IsRead = true;
        await _unitOfWork.SaveAsync(cancellationToken);
    }
}
