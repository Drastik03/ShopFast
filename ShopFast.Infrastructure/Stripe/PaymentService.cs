using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ShopFast.Application.Contracts.Service;
using ShopFast.Application.DTOs.Payment;
using ShopFast.Application.Stripe;
using Stripe;
using Stripe.Checkout;
using Stripe.Climate;
using Stripe.Forwarding;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopFast.Infrastructure.Stripe
{
    public class PaymentService : IPaymentService
    {
        private readonly StripeModel stripeModel;
        private readonly IHttpContextAccessor _http;
        private readonly IProductStockService _productService;
        private readonly ILogger<PaymentAttemptRecord> _logger;
        public PaymentService(IOptions<StripeModel> stripeModel, IHttpContextAccessor http, IProductStockService productService, ILogger<PaymentAttemptRecord> logger)
        {
            this.stripeModel = stripeModel.Value;
            this._http = http;
            this._productService = productService;
            _logger = logger;
        }

        public async Task<string> ChargeCardAsync(List<PaymentCreateDto> payments)
        {
            StripeConfiguration.ApiKey = stripeModel.SecretKey;

            var lineItems = new List<SessionLineItemOptions>();

            foreach (var payment in payments)
            {
                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = payment.Currency,
                        UnitAmount = (long)(payment.Amount ),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = payment.ProductName,
                            Description = payment.ProductDescription,
                            Images = payment.ImageUrl != null ? new List<string> { payment.ImageUrl } : null,
                            Metadata = new Dictionary<string, string>
                            {
                                { "productId", payment.ProductId.ToString() },
                                { "variantId", payment.VariantId.ToString() }
                            }
                        },
                    },
                    
                    Quantity = payment.Quantity > 0 ? payment.Quantity : 1
                });
            }

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = lineItems,
                Mode = "payment",
                SuccessUrl = "http://localhost:4200/payment/success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = "http://localhost:4200/cart"

            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return session.Url ?? string.Empty;
        }

        public async Task<Unit> WebhookEventAsync(string json, string stripeSignature)
        {
            Event stripeEvent;
            try
            {
                // 3. Verify and construct the event
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    stripeSignature,
                    stripeModel.WebhookSecret
                );
            }
            catch (StripeException e)
            {
                _logger.LogError(e, "Stripe webhook error: {Message}", e.Message);
                return Unit.Value;
            }
            switch (stripeEvent.Type)
            {
                case "checkout.session.completed":
                    _logger.LogInformation("Checkout session completed!");
                    var session = stripeEvent.Data.Object as Session;
                    if (session != null)
                    {
                        // Here you can handle post-payment fulfillment, e.g., decrease stock
                        _logger.LogInformation("Session ID: {SessionId}", session.Id);
                        return Unit.Value;
                    }

                    var lineItemService = new SessionLineItemService();
                    var lineItems = await lineItemService.ListAsync(session.Id);

                    if (lineItems?.Data == null) return Unit.Value;

                    foreach (var item in lineItems.Data)
                    {
                        if (item.Price == null || item.Price.Metadata == null) continue;
                        if (!item.Price.Metadata.ContainsKey("variantId")) continue;

                        if (!Guid.TryParse(item.Price.ProductId, out var productId)) continue;
                        if (!Guid.TryParse(item.Price.Metadata["variantId"], out var variantId)) continue;

                        await _productService.DecreaseStockAsync(productId, variantId, (int)item.Quantity);
                    }
                    break;
                case "payment_intent.succeeded":
                    _logger.LogInformation("PaymentIntent was successful!");
                    break;
                case "payment_method.attached":
                    _logger.LogInformation("PaymentMethod was attached to a Customer!");
                    break;
                default:
                    _logger.LogInformation("Unhandled event type: {EventType}", stripeEvent.Type);
                    break;
            }
            return Unit.Value;
        }


    }
}
