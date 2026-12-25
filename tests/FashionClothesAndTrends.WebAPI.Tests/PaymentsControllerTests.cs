using System.Security.Claims;
using System.Text;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Stripe;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class PaymentsControllerTests
{
    private readonly Mock<IPaymentService> _paymentServiceMock;
    private readonly Mock<ILogger<PaymentsController>> _loggerMock;
    private readonly PaymentsController _controller;
    private readonly string _whSecret = "whsec_test_secret";

    public PaymentsControllerTests()
    {
        _paymentServiceMock = new Mock<IPaymentService>();
        _loggerMock = new Mock<ILogger<PaymentsController>>();

        var configMock = new Mock<IConfiguration>();
        configMock.Setup(config => config.GetSection("StripeSettings:WhSecret").Value).Returns(_whSecret);

        _controller = new PaymentsController(_paymentServiceMock.Object, _loggerMock.Object, configMock.Object);

        // Set up the user context
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-1"),
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task CreateOrUpdatePaymentIntent_ReturnsBasket_WhenSuccessful()
    {
        // Arrange
        var basketId = "test_basket";
        var basket = new CustomerBasket(basketId);
        _paymentServiceMock.Setup(service => service.CreateOrUpdatePaymentIntent(basketId, "user-1",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(basket);

        // Act
        var result = await _controller.CreateOrUpdatePaymentIntent(basketId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        var actionResult = Assert.IsType<ActionResult<CustomerBasket>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBasket = Assert.IsType<CustomerBasket>(okResult.Value);
        Assert.Equal(basketId, returnedBasket.Id);
    }

    [Fact]
    public async Task StripeWebhook_WithInvalidSignature_ThrowsBadRequestWithWebhookCode()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.Request.Body =
            new MemoryStream(Encoding.UTF8.GetBytes("{\"id\":\"evt_test\"}"));
        _controller.ControllerContext.HttpContext.Request.Headers["Stripe-Signature"] = "t=1,v1=invalid";

        // Act
        var act = () => _controller.StripeWebhook(CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<BadRequestException>(act);
        Assert.Equal("payments.invalid-webhook", exception.ErrorCode);
        _paymentServiceMock.VerifyNoOtherCalls();
    }
}
