using System.Security.Claims;
using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _orderServiceMock;
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _userServiceMock = new Mock<IUserService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new OrdersController(_orderServiceMock.Object, _userServiceMock.Object, _mapperMock.Object);

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.Email, "test@example.com")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task GetOrdersForUser_ReturnsOrders_WhenOrdersExist()
    {
        // Arrange
        var email = "test@example.com";
        var orders = new List<Order> { new Order() };
        _orderServiceMock.Setup(service => service.GetOrdersForUserAsync(email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);
        _mapperMock.Setup(mapper => mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders))
            .Returns(new List<OrderToReturnDto>());

        // Act
        var result = await _controller.GetOrdersForUser(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrders = Assert.IsType<List<OrderToReturnDto>>(okResult.Value);
        Assert.NotNull(returnedOrders);
    }

}
