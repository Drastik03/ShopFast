using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Favorites.Handler.Command
{
    public class DeleteFavoriteProductCommand : IRequest<Result<Unit>>
    {
        public string UserId { get; set; }
        public Guid ProductId { get; set; }
    }
}
