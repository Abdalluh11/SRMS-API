using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.BankCore.Queries.Models;
using SRMS.Core.Features.BankCore.Queries.Results;
using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.BankCore.Queries.Handlers
{
    public class BankQueryHandler : ResponseHandler,
        IRequestHandler<GetAllBankQuery, Response<GetBankByIdResponse>>,
        IRequestHandler<GetBankByIdQuery, Response<GetBankByIdResponse>>,
        IRequestHandler<GetBankPaginationQuery, PaginatedResult<GetBankPaginationResponse>>
    {
        #region Fields
        private readonly ISystemServiceManager _systemServiceManager;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        #endregion


        #region Constructor
        public BankQueryHandler(
            ISystemServiceManager systemServiceManager,
            IMapper mapper,
            IStringLocalizer<SharedResources> stringLocalizer)
            : base(stringLocalizer)
        {
            _systemServiceManager = systemServiceManager;
            _mapper = mapper;
            _sharedResources = stringLocalizer;
        }
        #endregion
        public async Task<Response<GetBankByIdResponse>> Handle(GetAllBankQuery request, CancellationToken cancellationToken)
        {
            List<BankDto> result = await _systemServiceManager.bankService.GetBankListAsync();
            List<GetBankByIdResponse> list = _mapper.Map<List<GetBankByIdResponse>>(result);

            return Success<GetBankByIdResponse>(list);
        }   

        public async Task<Response<GetBankByIdResponse>> Handle(GetBankByIdQuery request, CancellationToken cancellationToken)
        {
            if (!await _systemServiceManager.bankService.ExistsByIdAsync(request.Id))
                return NotFound<GetBankByIdResponse>(_sharedResources[SharedResourcesKeys.NotFound]);

            List<BankDto> bank = await _systemServiceManager.bankService.GetBankByIDAsync(request.Id);

            var mappedBank = _mapper.Map<GetBankByIdResponse>(bank.FirstOrDefault());


            List<GetBankByIdResponse> list = new List<GetBankByIdResponse>();
            list.Add(mappedBank);

            return Success<GetBankByIdResponse>(list);
        }

        public async Task<PaginatedResult<GetBankPaginationResponse>> Handle(GetBankPaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _systemServiceManager.bankService.GetQueryable();

            var result = await _mapper
                .ProjectTo<GetBankPaginationResponse>(query)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
