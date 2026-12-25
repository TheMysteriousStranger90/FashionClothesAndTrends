using System.Text.Json;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.WebAPI.Extensions;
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
    public async Task<ActionResult<CustomerBasket>> CreateOrUpdatePaymentIntent(string basketId,
        CancellationToken cancellationToken)
    {
        return Ok(await _paymentService.CreateOrUpdatePaymentIntent(basketId, User.GetUserId(), cancellationToken));
    }

    // Stripe calls this without a user token; authenticity comes from the Stripe-Signature check.
    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<ActionResult> StripeWebhook(CancellationToken cancellationToken)
    {
        var json = await new StreamReader(Request.Body).ReadToEndAsync(cancellationToken);

        Event stripeEvent;
        try
        {
            // ToString() turns a missing header into an empty signature, which Stripe.net rejects like a wrong one.
            var signature = Request.Headers["Stripe-Signature"].ToString();
            stripeEvent = EventUtility.ConstructEvent(json, signature, _whSecret);
        }
        // Besides a bad signature: an endpoint on another API version, one set to "thin" events, or a broken body.
        catch (Exception ex) when (ex is StripeException or ArgumentException or JsonException)
        {
            _logger.StripeWebhookRejected(ex);
            throw new BadRequestException("The Stripe webhook payload or signature is invalid.",
                "payments.invalid-webhook");
        }

        switch (stripeEvent.Type)
        {
            case EventTypes.PaymentIntentSucceeded:
                {
                    var intent = (PaymentIntent)stripeEvent.Data.Object;
                    _logger.PaymentSucceeded(intent.Id);
                    var order = await _paymentService.UpdateOrderPaymentSucceeded(intent.Id, cancellationToken);
                    _logger.OrderPaymentStatusUpdated(order.Id, order.Status);
                    break;
                }
            case EventTypes.PaymentIntentPaymentFailed:
                {
                    var intent = (PaymentIntent)stripeEvent.Data.Object;
                    _logger.PaymentFailed(intent.Id);
                    var order = await _paymentService.UpdateOrderPaymentFailed(intent.Id, cancellationToken);
                    _logger.OrderPaymentStatusUpdated(order.Id, order.Status);
                    break;
                }
        }

        return new EmptyResult();
    }
}
