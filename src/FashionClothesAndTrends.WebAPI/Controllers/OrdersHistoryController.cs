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
    public async Task<ActionResult<IReadOnlyList<OrderHistoryToReturnDto>>> GetOrderHistoriesByUserId()
    {
        return Ok(await _orderHistoryService.GetOrderHistoriesByUserIdAsync(User.GetUserId()));
    }

    [HttpGet("order/{id}")]
    public async Task<ActionResult<OrderHistoryDto>> GetOrderHistoryById(Guid id)
    {
        return Ok(await _orderHistoryService.GetOrderHistoryByIdAsync(id, User.GetUserId()));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderHistoryToReturnDto>>> GetAllOrderHistories()
    {
        return Ok(await _orderHistoryService.GatAllOrderHistoriesAsync());
    }
}
