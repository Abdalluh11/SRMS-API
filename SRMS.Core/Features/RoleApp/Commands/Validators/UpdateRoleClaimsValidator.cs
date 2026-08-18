using FluentValidation;
using Microsoft.Extensions.Localization;
using SRMS.Core.Features.RoleApp.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.RoleApp.Commands.Validators
{
    public class UpdateRoleClaimsValidator : AbstractValidator<UpdateRolePermissionsCommand>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IRoleService _roleService;
        #endregion
        #region Constructors

        #endregion
        public UpdateRoleClaimsValidator(IStringLocalizer<SharedResources> stringLocalizer,
             IRoleService roleService)
        {
            _roleService = roleService;
            _stringLocalizer = stringLocalizer;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }

        #region Actions
        public void ApplyValidationsRules()
        {
            RuleFor(x => x.Id)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourcesKeys.NotEmpty])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourcesKeys.Required]);
        }

        public void ApplyCustomValidationsRules()
        {
            RuleFor(x => x.Id)
               .MustAsync(async (Key, CancellationToken) => await _roleService.IsRoleExistById(Key))
               .WithMessage(_stringLocalizer[SharedResourcesKeys.RoleNotExist]);
        }

        #endregion
    }
}
