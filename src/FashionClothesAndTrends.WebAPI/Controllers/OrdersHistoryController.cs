using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class OrdersHistoryController : BaseApiController
{
    private readonly IOrderHistoryService _orderHistoryService;

    public OrdersHistoryController(IOrderHistoryService orderHistoryService)
    {
        _orderHistoryService = orderHistoryService;
    }

    [HttpGet("user")]
    public async Task<ActionResult<IReadOnlyList<OrderHistoryToReturnDto>>> GetOrderHistoriesByUserId(
        CancellationToken cancellationToken)
    {
        return Ok(await _orderHistoryService.GetOrderHistoriesByUserIdAsync(User.GetUserId(), cancellationToken));
    }

    [HttpGet("order/{id}")]
    public async Task<ActionResult<OrderHistoryDto>> GetOrderHistoryById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _orderHistoryService.GetOrderHistoryByIdAsync(id, User.GetUserId(), cancellationToken));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderHistoryToReturnDto>>> GetAllOrderHistories(
        CancellationToken cancellationToken)
    {
        return Ok(await _orderHistoryService.GatAllOrderHistoriesAsync(cancellationToken));
    }
}
