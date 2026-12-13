using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class OrdersController : BaseApiController
{
    private readonly IOrderService _orderService;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public OrdersController(IOrderService orderService, IUserService userService, IMapper mapper)
    {
        _mapper = mapper;
        _orderService = orderService;
        _userService = userService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
    {
        var address = _mapper.Map<AddressDto, AddressAggregate>(orderDto.ShipToAddress);
        var order = await _orderService.CreateOrderAsync(GetRequiredEmail(), orderDto.DeliveryMethodId,
            orderDto.BasketId, address);

        return Ok(_mapper.Map<OrderToReturnDto>(order));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser()
    {
        var orders = await _orderService.GetOrdersForUserAsync(GetRequiredEmail());
        return Ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdForUser(Guid id)
    {
        var order = await _orderService.GetOrderByIdAsync(id, GetRequiredEmail());
        return Ok(_mapper.Map<OrderToReturnDto>(order));
    }

    [HttpGet("delivery-methods")]
    public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
    {
        return Ok(await _orderService.GetDeliveryMethodsAsync());
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("user-orders")]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersByUserEmailAsync(
        [FromQuery] string userName)
    {
        var user = await _userService.GetUserByUsernameAsync(userName);
        if (string.IsNullOrEmpty(user.Email))
        {
            throw new NotFoundException($"User '{userName}' has no email address.");
        }

        return Ok(await _orderService.GetOrdersByUserEmailAsync(user.Email));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPut("{orderId}")]
    public async Task<ActionResult> EditUserOrderAsync(Guid orderId, OrderUpdateDto orderUpdateDto)
    {
        await _orderService.EditUserOrderAsync(orderId, orderUpdateDto);
        return Ok();
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("all")]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
    }

    private string GetRequiredEmail() =>
        User.GetUserEmail() is { Length: > 0 } email
            ? email
            : throw new UnauthorizedException("The access token has no email claim.");
}
