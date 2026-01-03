using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Request.Command
{
    public class ConfirmEmailCommand : IRequest<Result<string>>
    {
        public string UserId { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
