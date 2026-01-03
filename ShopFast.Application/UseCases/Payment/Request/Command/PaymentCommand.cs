using FluentResults;
using MediatR;
using ShopFast.Application.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Payment.Request.Command
{
    public class PaymentCommand: IRequest<Result<string>>
    {
        public List<PaymentCreateDto> PaymentCreateDto { get; set; } = new List<PaymentCreateDto>();
    }
}
