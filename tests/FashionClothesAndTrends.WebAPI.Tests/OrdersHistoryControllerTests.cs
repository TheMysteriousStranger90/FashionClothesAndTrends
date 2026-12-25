using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class OrdersHistoryControllerTests
{
    private readonly Mock<IOrderHistoryService> _orderHistoryServiceMock;
    private readonly OrdersHistoryController _controller;

    public OrdersHistoryControllerTests()
    {
        _orderHistoryServiceMock = new Mock<IOrderHistoryService>();
        _controller = new OrdersHistoryController(_orderHistoryServiceMock.Object).WithUser("user-1");
    }

    [Fact]
    public async Task GetOrderHistoryById_ReturnsOkResult_WithOrderHistory()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var orderHistory = new OrderHistoryToReturnDto
        { Id = orderId, TotalAmount = 100, Status = OrderStatus.Pending.ToString() };
        _orderHistoryServiceMock.Setup(service => service.GetOrderHistoryByIdAsync(orderId, "user-1",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderHistory);

        // Act
        var result = await _controller.GetOrderHistoryById(orderId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrderHistory = Assert.IsType<OrderHistoryToReturnDto>(okResult.Value);
        Assert.Equal(orderId, returnedOrderHistory.Id);
    }

    [Fact]
    public async Task GetAllOrderHistories_ReturnsOkResult_WithOrderHistories()
    {
        // Arrange
        var orderHistories = new List<OrderHistoryToReturnDto>
        {
            new OrderHistoryToReturnDto
                { Id = Guid.NewGuid(), TotalAmount = 100, Status = OrderStatus.Pending.ToString() },
            new OrderHistoryToReturnDto
                { Id = Guid.NewGuid(), TotalAmount = 200, Status = OrderStatus.PaymentReceived.ToString() }
        };
        _orderHistoryServiceMock.Setup(service => service.GatAllOrderHistoriesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderHistories);

        // Act
        var result = await _controller.GetAllOrderHistories(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrderHistories = Assert.IsType<List<OrderHistoryToReturnDto>>(okResult.Value);
        Assert.Equal(orderHistories.Count, returnedOrderHistories.Count);
    }

}
