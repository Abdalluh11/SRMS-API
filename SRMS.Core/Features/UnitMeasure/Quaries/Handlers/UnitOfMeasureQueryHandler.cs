




using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.UnitMeasure.Queries.Handlers
{
    public class UnitOfMeasureQueryHandler : ResponseHandler,
        IRequestHandler<GetUnitOfMeasurePaginationQuery, PaginatedResult<GetUnitOfMeasurePaginationResponse>>,
        IRequestHandler<GetUnitOfMeasureByIdQuery, Response<GetUnitOfMeasureByIdResponse>>,
        IRequestHandler<GetAllUnitOfMeasureQuery, Response<GetUnitOfMeasureByIdResponse>>

    {
        #region Fields
        private readonly IUnitOfMeasureService _unitOfMeasureService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        #endregion

        #region Constructor
        public UnitOfMeasureQueryHandler(
            IUnitOfMeasureService unitOfMeasureService,
            IMapper mapper,
            IStringLocalizer<SharedResources> stringLocalizer)
            : base(stringLocalizer)
        {
            _unitOfMeasureService = unitOfMeasureService;
            _mapper = mapper;
            _sharedResources = stringLocalizer;
        }
        #endregion

        #region Handle Functions

        public async Task<PaginatedResult<GetUnitOfMeasurePaginationResponse>> Handle(
            GetUnitOfMeasurePaginationQuery request,
            CancellationToken cancellationToken)
        {
            var query = _unitOfMeasureService.GetUOMQueryable();

            var result = await _mapper
                .ProjectTo<GetUnitOfMeasurePaginationResponse>(query)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }


        public async Task<Response<GetUnitOfMeasureByIdResponse>> Handle(GetUnitOfMeasureByIdQuery request, CancellationToken cancellationToken)
        {
            if (!await _unitOfMeasureService.ExistsByIdAsync(request.Id))
                return NotFound<GetUnitOfMeasureByIdResponse>(_sharedResources[SharedResourcesKeys.NotFound]);

            var unit = await _unitOfMeasureService.GetUOM_ByIdAsync(request.Id);

            var mappedUnit = _mapper.Map<GetUnitOfMeasureByIdResponse>(unit);


            List<GetUnitOfMeasureByIdResponse> list = new List<GetUnitOfMeasureByIdResponse>();
            list.Add(mappedUnit);

            return Success<GetUnitOfMeasureByIdResponse>(list);
        }

        public async Task<Response<GetUnitOfMeasureByIdResponse>> Handle(GetAllUnitOfMeasureQuery request, CancellationToken cancellationToken)
        {
            List<UnitOfMeasure> result = await _unitOfMeasureService.GetUOMListAsync();
            List<GetUnitOfMeasureByIdResponse> list = _mapper.Map<List<GetUnitOfMeasureByIdResponse>>(result);

            return Success<GetUnitOfMeasureByIdResponse>(list);
        }


        #endregion
    }
}
