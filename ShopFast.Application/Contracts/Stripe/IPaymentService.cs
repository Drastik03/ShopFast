using MediatR;
using ShopFast.Application.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Stripe
{
    public interface IPaymentService
    {
        Task<string> ChargeCardAsync(List<PaymentCreateDto> payment);
        //WebHook Event
        Task<Unit> WebhookEventAsync(string json, string stripeSignature);
    }
}
