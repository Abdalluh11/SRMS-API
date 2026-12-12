using FluentValidation;
using Microsoft.Extensions.Localization;
using SRMS.Core.Features.ProductSizeCore.Commands.Models;
using SRMS.Core.Features.UnitMeasure.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SRMS.Core.Features.ProductSizeCore.Commands.Validators
{
    internal class AddProductSizeValidator : AbstractValidator<AddProductSizeCommand>
        {
            #region Fields
            private readonly IStringLocalizer<SharedResources> _stringLocalizer;
            private readonly IProductSizeService _productSizeService;
            #endregion
            #region Constructors
            public AddProductSizeValidator(IStringLocalizer<SharedResources> stringLocalizer,
                                  IProductSizeService productSizeService)
            {
                _stringLocalizer = stringLocalizer;
                _productSizeService = productSizeService;
                ApplyValidationsRules();
                ApplyCustomValidationsRules();
            }

            #endregion

            #region Actions
            public void ApplyValidationsRules()
            {
                RuleFor(x => x.SizeName)
                    .NotEmpty().WithMessage(_stringLocalizer[SharedResourcesKeys.NotEmpty]);
                RuleFor(x => x.QuantityInUnit)
                    .GreaterThan(0).WithMessage("Quantity in unit must be greater than zero.");
                RuleFor(x => x.BasePrice)
                    .GreaterThanOrEqualTo(0).WithMessage("Base price cannot be negative.");
                RuleFor(x => x.CostOfGoods)
                    .GreaterThanOrEqualTo(0).WithMessage("Cost of goods cannot be negative.");
                RuleFor(x => x.ProductId)
                    .GreaterThan(0).WithMessage("A product is required.");
            }

            public void ApplyCustomValidationsRules()
            {
            RuleFor(x => new { x.ProductId, x.BasePrice })
                                                 .MustAsync(async (model, CancellationToken) =>
                                                     !await _productSizeService.IsProductPriceExists(model.ProductId, model.BasePrice))
                                                 .WithMessage(_stringLocalizer[SharedResourcesKeys.IsExist]);
                                                        }

            #endregion
      


}
}
