using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.SupplierCore.Queries.Models;
using SRMS.Core.Features.SupplierCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.SupplierCore.Queries.Handlers
{
    public class SupplierQueryHandler : ResponseHandler,
     IRequestHandler<GetAllSupplierQuery, Response<GetAllSupplierResponse>>
    {

        #region Fields
        private readonly ISystemServiceManager _systemServiceManager;
        private readonly IMapper _mapper;
        #endregion

        #region Constructors
        public SupplierQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                    IMapper mapper,
                                    ISystemServiceManager systemServiceManager) : base(stringLocalizer)
        {
            _mapper = mapper;
            _systemServiceManager = systemServiceManager;
        }
        #endregion


        public async Task<Response<GetAllSupplierResponse>> Handle(GetAllSupplierQuery request, CancellationToken cancellationToken)
        {
            var suppliers = await _systemServiceManager.userPartyDetailsService.GetSuppliersAsync();
            List<GetAllSupplierResponse> supplier = _mapper.Map<List<GetAllSupplierResponse>>(suppliers);
            return Success<GetAllSupplierResponse>(supplier);
        }
    }


}
