using FluentValidation;
using Microsoft.Extensions.Localization;
using SRMS.Core.Features.UnitMeasure.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.UnitMeasure.Commands.Validators
{
    public class AddUnitOfMeasureValidators : AbstractValidator<AddUnitOfMeasureCommand>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IUnitOfMeasureService _unitOfMeasureService;
        #endregion
        #region Constructors
        public AddUnitOfMeasureValidators(IStringLocalizer<SharedResources> stringLocalizer,
                              IUnitOfMeasureService unitOfMeasureService)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfMeasureService = unitOfMeasureService;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }

        #endregion

        #region Actions
        public void ApplyValidationsRules()
        {
            RuleFor(x => x.Name)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourcesKeys.NotEmpty])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourcesKeys.Required]);
        }

        public void ApplyCustomValidationsRules()
        {
            RuleFor(x => x.Name)
                .MustAsync(async (Key, CancellationToken) => !await _unitOfMeasureService.IsNameExits(Key))
                .WithMessage(_stringLocalizer[SharedResourcesKeys.IsExist]);
            RuleFor(x => x.Symbol)
                .MustAsync(async (Key, CancellationToken) => !await _unitOfMeasureService.IsSymbolExits(Key))
                .WithMessage(_stringLocalizer[SharedResourcesKeys.IsExist]);
        }

        #endregion
    }
}

