using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;

using SRMS.Core.Features.PaymentMethodCore.Commands.Models;
using SRMS.Core.Features.RoleApp.Commands.Models;
using SRMS.Core.Features.RoleApp.Quaries.Results;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.PaymentMethodCore.Commands.Handlers
{
    public class PaymentMethodCommandHandlers(IStringLocalizer<SharedResources> stringLocalizer,
                                 
                                              IPaymentMethodService paymentMethodService ) : ResponseHandler(stringLocalizer),
                                                                                             IRequestHandler<AddPaymentMethodCommand, Response<string>>

    {
        #region Field
        private readonly IStringLocalizer<SharedResources> _stringLocalizer = stringLocalizer;
        private readonly IPaymentMethodService _paymentMethodService = paymentMethodService;
    

        #endregion




        public async Task<Response<string>> Handle(AddPaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var paymentMethod = new PaymentMethod
            {
                Name = request.Name,
                ImageUrl = request.ImageUrl ?? string.Empty
            };



            var createResult = await _paymentMethodService.AddAsync(paymentMethod);

            switch (createResult)
            {
                case "Success": return Success<string>(new List<string>());
                default: return BadRequest<string>(Message: createResult);
            }




        }
    }
}