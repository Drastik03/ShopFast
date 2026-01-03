using FluentValidation;
using ShopFast.Application.DTOs.Product;
using ShopFast.Domain.Enums;
using System.Linq;

namespace ShopFast.Application.Validations
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(p => p.Title)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(100);

            RuleFor(p => p.Description)
                .NotEmpty()
                .MinimumLength(10)
                .MaximumLength(1500);

            RuleFor(p => p.Slug)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(p => p.Price)
                .GreaterThan(0);

            RuleFor(p => p.ProductType)
                .IsInEnum()
                .WithMessage("Invalid ProductType.");

            RuleFor(p => p.CategoryIds)
                .NotEmpty();

            RuleFor(p => p.Variants)
                .NotEmpty();

            RuleForEach(p => p.Variants).ChildRules(variant =>
            {
                variant.RuleFor(v => v.ColorName)
                       .NotEmpty()
                       .WithMessage("ColorName is required.");

                variant.RuleFor(v => v.ColorHex)
                       .Matches("^#([A-Fa-f0-9]{6})$")
                       .When(v => !string.IsNullOrWhiteSpace(v.ColorHex))
                       .WithMessage("Invalid ColorHex format.");

                variant.RuleFor(v => v.Stock)
                       .GreaterThanOrEqualTo(0);

                variant.RuleFor(v => v.ExtraPrice)
                       .GreaterThanOrEqualTo(0);
            });

            RuleFor(p => p)
                .Must(p =>
                    p.Variants.All(v =>
                        v.ShoeSize.HasValue &&
                        v.ShoeSize.Value >= 30 &&
                        v.ShoeSize.Value <= 50 &&
                        !v.Size.HasValue
                    )
                )
                .WithMessage(
                    "Shoes require ShoeSize (30–50) and must not have Size."
                )
                .When(p => p.ProductType == ProductType.Shoes);

            RuleFor(p => p)
                .Must(p =>
                    p.Variants.All(v =>
                        v.Size.HasValue &&
                        !v.ShoeSize.HasValue
                    )
                )
                .WithMessage(
                    "Clothing requires Size and must not have ShoeSize."
                )
                .When(p => p.ProductType == ProductType.Clothing);

            RuleFor(p => p)
                .Must(p =>
                    p.Variants.All(v =>
                        !v.Size.HasValue &&
                        !v.ShoeSize.HasValue
                    )
                )
                .WithMessage(
                    "Accessories must not have Size or ShoeSize."
                )
                .When(p => p.ProductType == ProductType.Accessory);
        }
    }
}
