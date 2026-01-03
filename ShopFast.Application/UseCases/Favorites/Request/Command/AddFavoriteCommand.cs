using FluentResults;
using MediatR;
using ShopFast.Application.DTOs.Favorites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Favorites.Request.Command
{
    public class AddFavoriteCommand : IRequest<Result<Unit>>    
    {
        public required CreateFavoriteDTO FavoriteDTO { get; set; }
    }
}
