using AutoMapper;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Favorites;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.UseCases.AddCart.Request.Command;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShopFast.Application.Mappers
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Product, ProductDTO>()
                .ForMember(dest => dest.CategoryNames,
                    opt => opt.MapFrom(src =>
                        src.CategoryProducts != null
                            ? src.CategoryProducts.Select(x => x.Category.Name).ToList()
                            : new List<string>()
                    ))
                .ForMember(dest => dest.Variants,
                    opt => opt.MapFrom(src => src.ProductVariants ?? new List<ProductVariant>()))
                .ForMember(dest => dest.ImageUrls,
                    opt => opt.MapFrom(src =>
                        src.ProductImages != null
                            ? src.ProductImages.Select(x => x.ImageUrl).ToList()
                            : new List<string>()
                    ));


            CreateMap<CreateProductDTO, Product>()
                .ForMember(dest => dest.CategoryProducts,
                    opt => opt.MapFrom(src =>
                        src.CategoryIds != null
                            ? src.CategoryIds.Select(id =>
                                new CategoryProduct { CategoryId = id }).ToList()
                            : new List<CategoryProduct>()
                    ))
                .ForMember(dest => dest.ProductVariants,
                    opt => opt.MapFrom(src => src.Variants ?? new List<CreateProductVariantDTO>()));


            CreateMap<ProductVariant, ProductVariantDTO>()
                .ForMember(dest => dest.ColorName,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrWhiteSpace(src.ColorName)
                            ? "Default"
                            : src.ColorName
                    ))
                .ForMember(dest => dest.ColorHex,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrWhiteSpace(src.ColorHex)
                            ? null
                            : src.ColorHex
                    ))
                .ForMember(dest => dest.Size,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrWhiteSpace(src.Size)
                            ? null
                            : src.Size
                    ))
                .ForMember(dest => dest.ShoeSize,
                    opt => opt.MapFrom(src =>
                        src.ShoeSize.HasValue && src.ShoeSize.Value > 0
                            ? src.ShoeSize
                            : null
                    ));


            CreateMap<CreateProductVariantDTO, ProductVariant>()
                .ForMember(dest => dest.ColorName,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrWhiteSpace(src.ColorName)
                            ? "Default"
                            : src.ColorName
                    ))
                .ForMember(dest => dest.ColorHex,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrWhiteSpace(src.ColorHex)
                            ? null
                            : src.ColorHex
                    ))
                .ForMember(dest => dest.Size,
                    opt => opt.MapFrom(src =>
                        src.Size.HasValue
                            ? src.Size.Value.ToString()
                            : null
                    ))
                .ForMember(dest => dest.ShoeSize,
                    opt => opt.MapFrom(src =>
                        src.ShoeSize.HasValue && src.ShoeSize.Value > 0
                            ? src.ShoeSize
                            : null
                    ));

            CreateMap<CreateFavoriteDTO, Favorites>();

            CreateMap<Favorites, FavoriteDto>()
                .ForMember(dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Title))
                .ForMember(dest => dest.ProductPrice,
                    opt => opt.MapFrom(src =>
                        src.Product.DiscountPrice > 0
                            ? src.Product.DiscountPrice
                            : src.Product.Price
                    ))
                .ForMember(dest => dest.ProductImageUrl,
                    opt => opt.MapFrom(src =>
                        src.Product.ProductImages
                            .Select(pi => pi.ImageUrl)
                            .FirstOrDefault() ?? string.Empty
                    ));


            CreateMap<AddProductToCartCommand, CartItem>();

            CreateMap<Cart, CartDTO>()
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.CartItems ?? new List<CartItem>()))
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src =>
                        src.CartItems != null
                            ? src.CartItems.Sum(item =>
                                (item.Product!.DiscountPrice > 0
                                    ? item.Product.DiscountPrice
                                    : item.Product.Price) * item.Quantity
                            )
                            : 0
                    ));

            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.Title,
                    opt => opt.MapFrom(src => src.Product!.Title))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.Product!.Description))
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src => src.Product!.Price))
                .ForMember(dest => dest.Quantity,
                    opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.DiscountPrice,
                    opt => opt.MapFrom(src => src.Product!.DiscountPrice))
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.MapFrom(src =>
                        src.Product.ProductImages
                            .Select(i => i.ImageUrl)
                            .FirstOrDefault()
                    ))
                .ForMember(dest => dest.Total,
                    opt => opt.MapFrom(src =>
                        src.Quantity * src.Product.Price
                    ));
        }
    }
}
