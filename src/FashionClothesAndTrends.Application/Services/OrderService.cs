using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Domain.Specifications;

namespace FashionClothesAndTrends.Application.Services;

public class OrderService : IOrderService
{
    private readonly IBasketService _basketService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderHistoryService _orderHistoryService;
    private readonly IMapper _mapper;

    public OrderService(IBasketService basketService, IUnitOfWork unitOfWork, IOrderHistoryService orderHistoryService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _basketService = basketService;
        _orderHistoryService = orderHistoryService;
        _mapper = mapper;
    }

    public async Task<Order> CreateOrderAsync(string buyerEmail, Guid deliveryMethodId, string basketId,
        AddressAggregate shippingAddress, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.UserManager.FindByEmailAsync(buyerEmail)
                   ?? throw new NotFoundException("User not found.");
        var userId = user.Id;

        var basket = await _basketService.GetBasketAsync(userId, basketId, cancellationToken)
                     ?? throw new NotFoundException("Basket not found.");

        if (string.IsNullOrWhiteSpace(basket.PaymentIntentId))
        {
            throw new BadRequestException("Payment intent ID is required to create an order.",
                "orders.payment-intent-missing");
        }

        // The payment intent was priced with the basket's delivery method; ordering with another one
        // would charge one amount and record a different total.
        if (basket.DeliveryMethodId != deliveryMethodId)
        {
            throw new ConflictException(
                "The delivery method changed after the payment was prepared. Review your order and try again.",
                "orders.delivery-mismatch");
        }

        var products = await BasketProducts.LoadAsync(_unitOfWork, basket.Items, cancellationToken);
        var items = basket.Items
            .Select(item =>
            {
                var product = products[item.Id];
                var itemOrdered = new ClothingItemOrdered(product.Id, product.Name, product.ClothingItemPhotos);
                return new OrderItem(itemOrdered, product.GetFinalPrice(), item.Quantity);
            })
            .ToList();

        var deliveryMethod = await _unitOfWork.GenericRepository<DeliveryMethod>().GetByIdAsync(deliveryMethodId,
            cancellationToken);
        if (deliveryMethod == null)
        {
            throw new NotFoundException($"Delivery method with ID '{deliveryMethodId}' not found.");
        }

        var subtotal = items.Sum(item => item.Price * item.Quantity);

        var spec = new OrderByPaymentIntentIdSpecification(basket.PaymentIntentId);
        var order = await _unitOfWork.GenericRepository<Order>().GetEntityWithSpec(spec, cancellationToken);
        var isNewOrder = order == null;

        if (order != null)
        {
            if (order.Status == OrderStatus.PaymentReceived)
            {
                throw new ConflictException("This order has already been paid.", "orders.already-paid");
            }

            // After a declined card Stripe keeps the same payment intent open for another attempt.
            order.Status = OrderStatus.Pending;
            order.ShipToAddress = shippingAddress;
            order.DeliveryMethod = deliveryMethod;
            order.Subtotal = subtotal;
            // The link from a line to its order is optional, so dropping lines from the list would only orphan them.
            foreach (var line in order.OrderItems.ToList())
            {
                _unitOfWork.GenericRepository<OrderItem>().Delete(line);
            }

            order.OrderItems = items;
            _unitOfWork.GenericRepository<Order>().Update(order);
        }
        else
        {
            order = new Order(items, buyerEmail, shippingAddress, deliveryMethod,
                subtotal, basket.PaymentIntentId);
            _unitOfWork.GenericRepository<Order>().Add(order);
        }

        var result = await _unitOfWork.SaveAsync(cancellationToken);

        if (result <= 0)
        {
            throw new InternalServerException("Failed to save the order.");
        }

        // Re-submitting the same checkout updates the order; it must not add a second history entry.
        if (!isNewOrder)
        {
            return order;
        }

        var orderHistoryDto = new OrderHistoryDto
        {
            OrderId = order.Id,
            OrderDate = order.OrderDate.DateTime,
            TotalAmount = order.GetTotal(),
            Status = order.Status.ToString(),
            ShippingAddress = order.ShipToAddress.AddressLine,
            OrderItems = order.OrderItems.Select(item => new OrderItemHistoryDto
            {
                ClothingItemId = item.ItemOrdered.ClothingItemId,
                ClothingItemName = item.ItemOrdered.ClothingItemName,
                Quantity = item.Quantity,
                PriceAtPurchase = item.Price
            }).ToList()
        };

        // The order is committed and a re-submit skips this step, so a cancelled request must still write the history.
        await _orderHistoryService.CreateOrderHistoryAsync(orderHistoryDto, userId, CancellationToken.None);

        return order;
    }

    public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync(CancellationToken cancellationToken)
    {
        return await _unitOfWork.GenericRepository<DeliveryMethod>().ListAllAsync(cancellationToken);
    }

    public async Task<Order> GetOrderByIdAsync(Guid id, string buyerEmail, CancellationToken cancellationToken)
    {
        var spec = new OrdersWithItemsAndOrderingSpecification(id, buyerEmail);
        var order = await _unitOfWork.GenericRepository<Order>().GetEntityWithSpec(spec, cancellationToken);

        if (order == null)
        {
            throw new NotFoundException($"Order with ID '{id}' not found.");
        }

        return order;
    }

    public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail,
        CancellationToken cancellationToken)
    {
        var spec = new OrdersWithItemsAndOrderingSpecification(buyerEmail);
        return await _unitOfWork.GenericRepository<Order>().ListAsync(spec, cancellationToken);
    }

    public async Task EditUserOrderAsync(Guid orderId, OrderUpdateDto orderUpdateDto,
        CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.GenericRepository<Order>()
            .GetEntityWithSpec(new OrderWithDeliveryMethodSpecification(orderId), cancellationToken);
        if (order == null)
        {
            throw new NotFoundException($"Order with ID '{orderId}' not found.");
        }

        if (orderUpdateDto.DeliveryMethodId.HasValue && orderUpdateDto.DeliveryMethodId != order.DeliveryMethod.Id)
        {
            // The buyer was charged for the delivery on the order; another one would change the total afterwards.
            if (order.Status == OrderStatus.PaymentReceived)
            {
                throw new ConflictException("The delivery method of a paid order cannot be changed.",
                    "orders.delivery-locked");
            }

            var deliveryMethod = await _unitOfWork.GenericRepository<DeliveryMethod>()
                .GetByIdAsync(orderUpdateDto.DeliveryMethodId.Value, cancellationToken);
            if (deliveryMethod == null)
            {
                throw new NotFoundException($"Delivery method with ID '{orderUpdateDto.DeliveryMethodId}' not found.");
            }

            order.DeliveryMethod = deliveryMethod;
        }

        order.ShipToAddress = _mapper.Map<AddressAggregate>(orderUpdateDto.ShipToAddress);

        _unitOfWork.GenericRepository<Order>().Update(order);

        var result = await _unitOfWork.SaveAsync(cancellationToken);
        if (result <= 0)
        {
            throw new InternalServerException("Failed to update the order.");
        }
    }

    public async Task<IReadOnlyList<OrderToReturnDto>> GetOrdersByUserEmailAsync(string buyerEmail,
        CancellationToken cancellationToken)
    {
        var spec = new OrdersWithItemsAndOrderingSpecification(buyerEmail);
        var orders = await _unitOfWork.GenericRepository<Order>().ListAsync(spec, cancellationToken);

        if (orders == null || !orders.Any())
        {
            throw new NotFoundException($"No orders found for user with email '{buyerEmail}'.");
        }

        var orderDtos = orders.Select(order => new OrderToReturnDto
        {
            Id = order.Id,
            BuyerEmail = order.BuyerEmail,
            OrderDate = order.OrderDate,
            ShipToAddress = order.ShipToAddress,
            DeliveryMethod = order.DeliveryMethod.ShortName,
            ShippingPrice = order.DeliveryMethod.Price,
            OrderItems = order.OrderItems.Select(item => new OrderItemDto
            {
                ClothingItemId = item.ItemOrdered.ClothingItemId,
                ClothingItemName = item.ItemOrdered.ClothingItemName,
                PictureUrl = item.ItemOrdered.MainPictureUrl ?? string.Empty,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList(),
            Subtotal = order.Subtotal,
            Total = order.GetTotal(),
            Status = order.Status.ToString()
        }).ToList();

        return orderDtos;
    }

    public async Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken)
    {
        var spec = new OrdersWithItemsAndOrderingSpecification();
        return await _unitOfWork.GenericRepository<Order>().ListAsync(spec, cancellationToken);
    }
}
