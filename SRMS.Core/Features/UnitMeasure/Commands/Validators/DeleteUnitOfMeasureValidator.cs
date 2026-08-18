using FluentValidation;
using Microsoft.Extensions.Localization;
using SRMS.Core.Features.UnitMeasure.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.UnitMeasure.Commands.Validators
{
    public class DeleteUnitOfMeasureValidator : AbstractValidator<DeleteUnitOfMeasureCommand>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IUnitOfMeasureService _unitOfMeasureService;
        #endregion

        #region Constructors
        public DeleteUnitOfMeasureValidator(IStringLocalizer<SharedResources> stringLocalizer,
                                 IUnitOfMeasureService unitOfMeasureService)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfMeasureService = unitOfMeasureService;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }

        #endregion


        #region  Actions

        public void ApplyValidationsRules()
        {
            RuleFor(x => x.Id)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourcesKeys.NotEmpty])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourcesKeys.Required]);
        }

        public void ApplyCustomValidationsRules()
        {
            RuleFor(x => x.Id)
                .MustAsync(async (Key, CancellationToken) => await _unitOfMeasureService.ExistsByIdAsync(Key))
                .WithMessage(_stringLocalizer[SharedResourcesKeys.IsNotExist]);
        }

        #endregion


    }
}
