using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.BankCore.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.BankCore.Commands.Handlers
{
    public class BankCommandsHandlers(
        IStringLocalizer<SharedResources> stringLocalizer,
        ISystemServiceManager systemServiceManager
        ) : ResponseHandler(stringLocalizer),
            IRequestHandler<AddBankCommand, Response<string>>,
            IRequestHandler<DeleteBankCommand, Response<string>>,
            IRequestHandler<EditBankCommand, Response<string>>
    {

        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer = stringLocalizer;
        private readonly ISystemServiceManager _systemServiceManager = systemServiceManager;

        #endregion


        #region  Function Handlers
        public async Task<Response<string>> Handle(AddBankCommand request, CancellationToken cancellationToken)
        {
            var createResult = await _systemServiceManager.bankService.AddAsync(request);
            switch (createResult)
            {
                case "Success": return Success<string>(new List<string>());
                default: return BadRequest<string>(Message: createResult);
            }
        }

        public async Task<Response<string>> Handle(EditBankCommand request, CancellationToken cancellationToken)
        {
          
            var result = await _systemServiceManager.bankService.EditAsync(request);
            if (result == "notFound") return NotFound<string>("");
            else if (result == "Success") return Updated<string>(_stringLocalizer[SharedResourcesKeys.Updated]);
            else
                return BadRequest<string>(result);
        }

        public async Task<Response<string>> Handle(DeleteBankCommand request, CancellationToken cancellationToken)
        {
            List<BankDto> bankDto = await _systemServiceManager.bankService.GetBankByIDAsync(request.Id);


            var result = await _systemServiceManager.bankService.DeleteAsync(bankDto.FirstOrDefault()!);

            if (result == "Success") return Deleted<string>(_stringLocalizer[SharedResourcesKeys.Deleted]);
            else
                return BadRequest<string>("Falid");
        }



        #endregion




    }
}
