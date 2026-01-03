using FluentResults;
using MediatR;
using ShopFast.Application.DTOs.Payment;
using ShopFast.Application.Stripe;
using ShopFast.Application.UseCases.Payment.Request.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Payment.Handler.Command
{
    public class PaymentCommandHandler : IRequestHandler<PaymentCommand, Result<string>>
    {
        private readonly IPaymentService paymentService;

        public PaymentCommandHandler(IPaymentService paymentService)
        {
            this.paymentService = paymentService;
        }

        public async Task<Result<string>> Handle(PaymentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var paymentResult = await paymentService.ChargeCardAsync(request.PaymentCreateDto);
                return Result.Ok(paymentResult);
            }
            catch (Exception ex)
            {
                return Result.Fail<string>(ex.Message);
            }
        }
    }
}
