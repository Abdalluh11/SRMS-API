using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenDepartmetnCore.Queries.Modlels;
using SRMS.Core.Features.KitchenDepartmetnCore.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.OrderMenuCore.Queries.Handlers
{
    public class OrderMenuQueriesHandler : ResponseHandler, IRequestHandler<GetKitchenDepartmentNameQueries, Response<GetkitchenDepartmentNameResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IKitchenDepartmentService _kitchenDepartmentService;
        public OrderMenuQueriesHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                       IMapper mapper,
                                       IKitchenDepartmentService kitchenDepartmentService) : base(stringLocalizer)
        {
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _kitchenDepartmentService = kitchenDepartmentService;
        }

        public async Task<Response<GetkitchenDepartmentNameResponse>> Handle(GetKitchenDepartmentNameQueries request, CancellationToken cancellationToken)
        {
            List<KitchenDepartment> result = await _kitchenDepartmentService.GetListAsync();
            List<GetkitchenDepartmentNameResponse> list = _mapper.Map<List<GetkitchenDepartmentNameResponse>>(result);

            return Success<GetkitchenDepartmentNameResponse>(list);
        }

      
    }
}
