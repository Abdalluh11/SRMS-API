using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.SessionCore.Queries.Models;
using SRMS.Core.Features.SessionCore.Queries.Responses;
using SRMS.Core.Features.SupplierCore.Queries.Models;
using SRMS.Core.Features.SupplierCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.SupplierCore.Queries.Handlers
{
    public class SupplierQueryHandler : ResponseHandler,
     IRequestHandler<GetAllSupplierQuery, Response<GetAllSupplierResponse>>
    {

        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IUserViewRepository _userViewRepository;
        private readonly IMapper _mapper;
        #endregion

        #region Constructors
        public SupplierQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                    IMapper mapper,
                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _userViewRepository = userViewRepository;
            _mapper = mapper;
        }
        #endregion


        public async Task<Response<GetAllSupplierResponse>> Handle(GetAllSupplierQuery request, CancellationToken cancellationToken)
        {
            //var result = await _userViewRepository.GetAllKitchenDepartment();
            List<GetAllSupplierResponse> supplier = _mapper.Map<List<GetAllSupplierResponse>>(request);
            return Success<GetAllSupplierResponse>(supplier);
        }
    }


}

