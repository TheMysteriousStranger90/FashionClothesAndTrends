using System.Security.Claims;
using System.Text;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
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
    public async Task StripeWebhook_PaymentSucceeded_MarksTheOrderPaid()
    {
        _paymentServiceMock.Setup(s => s.UpdateOrderPaymentSucceeded("pi_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Order { Status = OrderStatus.PaymentReceived });
        GivenSignedEvent(PaymentEvent("payment_intent.succeeded"));

        var result = await _controller.StripeWebhook(CancellationToken.None);

        Assert.IsType<EmptyResult>(result);
        _paymentServiceMock.Verify(s => s.UpdateOrderPaymentSucceeded("pi_1", It.IsAny<CancellationToken>()),
            Times.Once);
        _paymentServiceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task StripeWebhook_PaymentFailed_MarksTheOrderFailed()
    {
        _paymentServiceMock.Setup(s => s.UpdateOrderPaymentFailed("pi_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Order { Status = OrderStatus.PaymentFailed });
        GivenSignedEvent(PaymentEvent("payment_intent.payment_failed"));

        await _controller.StripeWebhook(CancellationToken.None);

        _paymentServiceMock.Verify(s => s.UpdateOrderPaymentFailed("pi_1", It.IsAny<CancellationToken>()), Times.Once);
        _paymentServiceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task StripeWebhook_WithAnEventTheShopDoesNotUse_IsAcknowledged()
    {
        GivenSignedEvent(PaymentEvent("payment_intent.created"));

        var result = await _controller.StripeWebhook(CancellationToken.None);

        Assert.IsType<EmptyResult>(result);
        _paymentServiceMock.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nonsense")]
    [InlineData("v1=abc")]
    [InlineData("t=1,v1=invalid")]
    public async Task StripeWebhook_WithoutAValidSignature_IsRejected(string? signature)
    {
        GivenRequest(PaymentEvent("payment_intent.succeeded"), signature);

        await AssertRejectedAsync();
    }

    [Fact]
    public async Task StripeWebhook_WithABodyChangedAfterSigning_IsRejected()
    {
        var signature = EventUtility.GenerateSignatureHeader(PaymentEvent("payment_intent.succeeded"), _whSecret);
        GivenRequest(PaymentEvent("payment_intent.succeeded").Replace("pi_1", "pi_2"), signature);

        await AssertRejectedAsync();
    }

    [Fact]
    public async Task StripeWebhook_ReplayedAfterTheToleranceWindow_IsRejected()
    {
        var json = PaymentEvent("payment_intent.succeeded");
        var tenMinutesAgo = DateTimeOffset.UtcNow.AddMinutes(-10).ToUnixTimeSeconds();
        GivenRequest(json, EventUtility.GenerateSignatureHeader(json, _whSecret, tenMinutesAgo));

        await AssertRejectedAsync();
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("")]
    [InlineData("{\"object\":\"v2.core.event\",\"id\":\"evt_1\",\"type\":\"v1.billing.meter.no_meter_found\"}")]
    public async Task StripeWebhook_SignedButNotASnapshotEvent_IsRejected(string body)
    {
        GivenSignedEvent(body);

        await AssertRejectedAsync();
    }

    // An endpoint left on an older API version sends objects this SDK may misread.
    [Fact]
    public async Task StripeWebhook_FromAnotherApiReleaseTrain_IsRejected()
    {
        GivenSignedEvent(PaymentEvent("payment_intent.succeeded", apiVersion: "2025-02-24.acacia"));

        await AssertRejectedAsync();
    }

    private async Task AssertRejectedAsync()
    {
        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            _controller.StripeWebhook(CancellationToken.None));

        Assert.Equal("payments.invalid-webhook", exception.ErrorCode);
        _paymentServiceMock.VerifyNoOtherCalls();
    }

    private void GivenSignedEvent(string json) =>
        GivenRequest(json, EventUtility.GenerateSignatureHeader(json, _whSecret));

    private void GivenRequest(string json, string? signature)
    {
        var request = _controller.ControllerContext.HttpContext.Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        if (signature is not null) request.Headers["Stripe-Signature"] = signature;
    }

    private static string PaymentEvent(string type, string? apiVersion = null) =>
        $$"""
          {
            "id": "evt_1", "object": "event", "type": "{{type}}",
            "api_version": "{{apiVersion ?? StripeConfiguration.ApiVersion}}",
            "data": { "object": { "id": "pi_1", "object": "payment_intent", "amount": 15599, "currency": "usd" } }
          }
          """;
}
