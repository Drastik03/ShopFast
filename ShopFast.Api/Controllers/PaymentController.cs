using FluentResults;
using FluentResults.Extensions.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Payment;
using ShopFast.Application.Stripe;
using ShopFast.Application.UseCases.Payment.Request.Command;
using Stripe.Checkout;
using System.Threading.Tasks;

namespace ShopFast.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPaymentService _paymentService;

        public PaymentController(IMediator mediator, IPaymentService paymentService)
        {
            _mediator = mediator;
            _paymentService = paymentService;
        }

        [HttpPost("checkout")]
        public async Task<ActionResult> Create([FromBody] List<PaymentCreateDto> paymentDto)
        {
            var command = new PaymentCommand() { PaymentCreateDto = paymentDto };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                foreach (var error in result.Errors)
                {
                    if (error.Metadata.ContainsKey("StatusCode"))
                    {
                        var statusCode = (int)error.Metadata["StatusCode"];
                        return StatusCode(statusCode, new { error = error.Message });
                    }
                }
            }

            return Ok(new
            {
                checkout_url = result.Value
            });

        }



        [HttpGet("session-status")]
        public ActionResult SessionStatus([FromQuery] string session_id)
        {
            var sessionService = new SessionService();
            Session session = sessionService.Get(session_id);

            return Ok(new { status = session.Status, customer_email = session.CustomerDetails.Email });
        }
    
        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var stripeSignature = Request.Headers["Stripe-Signature"];

            await _paymentService.WebhookEventAsync(json, stripeSignature);
            return Ok();
        }

    }
}