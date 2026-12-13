using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.WebAPI.Errors;
using FashionClothesAndTrends.WebAPI.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace FashionClothesAndTrends.WebAPI.Controllers;

public class PaymentsController : BaseApiController
{
    private readonly string _whSecret;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger,
        IConfiguration config)
    {
        _logger = logger;
        _paymentService = paymentService;
        _whSecret = config.GetSection("StripeSettings:WhSecret").Value
                    ?? throw new InvalidOperationException("Configuration key 'StripeSettings:WhSecret' is missing.");
    }

    [Authorize]
    [HttpPost("{basketId}")]
    public async Task<ActionResult<CustomerBasket>> CreateOrUpdatePaymentIntent(string basketId)
    {
        try
        {
            var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);

            if (basket == null)
            {
                return BadRequest(new ApiResponse(400, "Problem with your basket"));
            }

            return Ok(basket);
        }
        catch (Exception ex)
        {
            _logger.PaymentIntentFailed(ex, basketId);
            return StatusCode(500, new ApiResponse(500, "An error occurred while processing your request"));
        }
    }

    [HttpPost("webhook")]
    public async Task<ActionResult> StripeWebhook()
    {
        try
        {
            var json = await new StreamReader(Request.Body).ReadToEndAsync();

            var stripeEvent = EventUtility.ConstructEvent(json,
                Request.Headers["Stripe-Signature"], _whSecret);

            PaymentIntent intent;
            Order order;

            switch (stripeEvent.Type)
            {
                case "payment_intent.succeeded":
                    intent = (PaymentIntent)stripeEvent.Data.Object;
                    _logger.PaymentSucceeded(intent.Id);
                    order = await _paymentService.UpdateOrderPaymentSucceeded(intent.Id);
                    _logger.OrderPaymentStatusUpdated(order.Id, order.Status);
                    break;
                case "payment_intent.payment_failed":
                    intent = (PaymentIntent)stripeEvent.Data.Object;
                    _logger.PaymentFailed(intent.Id);
                    order = await _paymentService.UpdateOrderPaymentFailed(intent.Id);
                    _logger.OrderPaymentStatusUpdated(order.Id, order.Status);
                    break;
            }

            return new EmptyResult();
        }
        catch (StripeException ex)
        {
            _logger.StripeWebhookRejected(ex);
            return BadRequest(new ApiResponse(400, "Stripe webhook error"));
        }
        catch (Exception ex)
        {
            _logger.StripeWebhookFailed(ex);
            return StatusCode(500, new ApiResponse(500, "An error occurred while processing your request"));
        }
    }
}
