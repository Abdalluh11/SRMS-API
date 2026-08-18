using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Commands.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
//using SRMS.Service.AuthServices.Interfaces;

namespace SRMS.Core.Features.UnitMeasure.Commands.Handlers
{
    public class UnitOfMeasureCommandHandler : ResponseHandler,
        IRequestHandler<AddUnitOfMeasureCommand, Response<GetUnitOfMeasureByIdResponse>>,
        IRequestHandler<DeleteUnitOfMeasureCommand, Response<string>>,
        IRequestHandler<EditUnitOfMeasureCommand, Response<string>>
    {
        #region MyRegion
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IUnitOfMeasureService _unitOfMeasureServie;
        private readonly IMapper _mapper;
        //private readonly ICurrentUserService _currentUserService;

        #endregion
        #region Constructor
        public UnitOfMeasureCommandHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                  IMapper mapper,
                                  IUnitOfMeasureService unitOfMeasureServie
            //ICurrentUserService currentUserService
            ) : base(stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfMeasureServie = unitOfMeasureServie;
            _mapper = mapper;
            //_currentUserService = currentUserService;
        }

        public async Task<Response<GetUnitOfMeasureByIdResponse>> Handle(AddUnitOfMeasureCommand request, CancellationToken cancellationToken)
        {
            var unitOfMeasure = _mapper.Map<UnitOfMeasure>(request);
            //int userId = _currentUserService.GetUserId();

            //unitOfMeasure.CreatedBy = userId.ToString();

            var result = await _unitOfMeasureServie.AddAsync(unitOfMeasure);

            if (result != "Success")
            {
                return BadRequest<GetUnitOfMeasureByIdResponse>(_stringLocalizer[SharedResourcesKeys.AddFailed]);
            }

            List<GetUnitOfMeasureByIdResponse> list = new List<GetUnitOfMeasureByIdResponse>();
            var response = _mapper.Map<GetUnitOfMeasureByIdResponse>(unitOfMeasure);
            list.Add(response);

            return Success<GetUnitOfMeasureByIdResponse>(list, "Success");
        }



        public async Task<Response<string>> Handle(DeleteUnitOfMeasureCommand request, CancellationToken cancellationToken)
        {

            var result = await _unitOfMeasureServie.DeleteByIdAsync(request.Id);

            if (result == "Success") return Deleted<string>(_stringLocalizer[SharedResourcesKeys.Deleted]);
            else
                return BadRequest<string>("Falid");
        }

        public async Task<Response<string>> Handle(EditUnitOfMeasureCommand request, CancellationToken cancellationToken)
        {
            var UOM = _mapper.Map<UnitOfMeasure>(request);
            var result = await _unitOfMeasureServie.EditAsync(UOM);
        
            if (result == "notFound") 
                return NotFound<string>("");
            else if (result == "Success")
                return Updated<string>(_stringLocalizer[SharedResourcesKeys.Updated]);
            else
                return BadRequest<string>(result);
        }

        #endregion
    }
}
