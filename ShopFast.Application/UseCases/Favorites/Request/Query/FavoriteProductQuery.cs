using FluentResults;
using MediatR;
using ShopFast.Application.DTOs.Favorites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Favorites.Request.Query
{
    public class FavoriteProductQuery : IRequest<Result<List<FavoriteDto>>>
    {
        public Guid UserId { get; set; }
    }
}
