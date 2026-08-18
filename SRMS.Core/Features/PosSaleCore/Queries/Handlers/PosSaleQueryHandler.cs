using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.MainInventoryCore.Queries.Models;
using SRMS.Core.Features.MainInventoryCore.Queries.Responses;
using SRMS.Core.Features.PosSaleCore.Queries.Models;
using SRMS.Core.Features.PosSaleCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.PosSaleCore.Queries.Handlers
{
    public class PosSaleQueryHandler : ResponseHandler,
     IRequestHandler<GetAllPosSaleQuery, Response<GetAllPosSaleResponse>>
    {

        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IUserViewRepository _userViewRepository;
        private readonly IMapper _mapper;
        #endregion

        #region Constructors
        public PosSaleQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                    IMapper mapper,
                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _userViewRepository = userViewRepository;
            _mapper = mapper;
        }
        #endregion


        public async Task<Response<GetAllPosSaleResponse>> Handle(GetAllPosSaleQuery request, CancellationToken cancellationToken)
        {
            //var result = await _userViewRepository();
            List<GetAllPosSaleResponse> posSale = _mapper.Map<List<GetAllPosSaleResponse>>(request);
            return Success<GetAllPosSaleResponse>(posSale);
        }
    }


}


