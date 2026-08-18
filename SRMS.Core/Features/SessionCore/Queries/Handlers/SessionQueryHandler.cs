using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.PosSaleCore.Queries.Models;
using SRMS.Core.Features.PosSaleCore.Queries.Responses;
using SRMS.Core.Features.SessionCore.Queries.Models;
using SRMS.Core.Features.SessionCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.SessionCore.Queries.Handlers
{
    public class SessionQueryHandler : ResponseHandler,
     IRequestHandler<GetAllSessionQuery, Response<GetAllSessionResponse>>
    {

        #region Fields
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IUserViewRepository _userViewRepository;
        private readonly IMapper _mapper;
        #endregion

        #region Constructors
        public SessionQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                    IMapper mapper,
                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _userViewRepository = userViewRepository;
            _mapper = mapper;
        }
        #endregion


        public async Task<Response<GetAllSessionResponse>> Handle(GetAllSessionQuery request, CancellationToken cancellationToken)
        {
            //var result = await _userViewRepository.GetAllKitchenDepartment();
            List<GetAllSessionResponse> session = _mapper.Map<List<GetAllSessionResponse>>(request);
            return Success<GetAllSessionResponse>(session);
        }
    }


}


