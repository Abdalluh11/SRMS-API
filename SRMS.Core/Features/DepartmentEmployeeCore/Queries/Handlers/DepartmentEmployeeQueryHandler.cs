using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;

using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;


namespace SRMS.Core.Features.DepartmentEmployeeCore.Queries.Handlers
{
    public class DepartmentEmployeeQueryHandler : ResponseHandler,
        IRequestHandler<GetDepartmentEmployeePaginationQuery, PaginatedResult<GetDepartmentEmployeePaginationResponse>>,
        IRequestHandler<GetDepartmentEmployeeByIdQuery, Response<GetDepartmentEmployeeByIdResponse>>,
        IRequestHandler<GetAllDepartmentEmployeeQuery, Response<GetDepartmentEmployeeByIdResponse>>,
        IRequestHandler<GetDepartmentEmployeeAssignmentsQuery, Response<DepartmentEmployeeAssignmentResponse>>
    {


        #region Fields
        private readonly IDepartmentEmployeeService _departmentEmployeeService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IUserPartyDetailsService _userPartyDetailsService;
        #endregion

        #region Constructor
        public DepartmentEmployeeQueryHandler(
            IDepartmentEmployeeService departmentEmployeeService,
            IMapper mapper,
            IStringLocalizer<SharedResources> stringLocalizer,
            IUserPartyDetailsService userPartyDetailsService)
            : base(stringLocalizer)
        {
            _departmentEmployeeService = departmentEmployeeService;
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _userPartyDetailsService = userPartyDetailsService;
        }
        #endregion


        #region Function Handlers
        public async Task<PaginatedResult<GetDepartmentEmployeePaginationResponse>> Handle(GetDepartmentEmployeePaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _departmentEmployeeService.GetQueryable();

            var result = await _mapper
                .ProjectTo<GetDepartmentEmployeePaginationResponse>(query)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }

        public async Task<Response<GetDepartmentEmployeeByIdResponse>> Handle(GetDepartmentEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            if (!await _departmentEmployeeService.ExistsByIdAsync(request.Id))
                return NotFound<GetDepartmentEmployeeByIdResponse>(_sharedResources[SharedResourcesKeys.NotFound]);

            var DepartmentEmp = await _departmentEmployeeService.Get_ByIdAsync(request.Id);

            var mappedDepartmentEmp = _mapper.Map<GetDepartmentEmployeeByIdResponse>(DepartmentEmp);


            List<GetDepartmentEmployeeByIdResponse> list = new List<GetDepartmentEmployeeByIdResponse>();
            list.Add(mappedDepartmentEmp);

            return Success<GetDepartmentEmployeeByIdResponse>(list);
        }

        public async Task<Response<GetDepartmentEmployeeByIdResponse>> Handle(GetAllDepartmentEmployeeQuery request, CancellationToken cancellationToken)
        {
            List<DepartmentEmployee> result = await _departmentEmployeeService.GetListAsync();
            List<GetDepartmentEmployeeByIdResponse> list = _mapper.Map<List<GetDepartmentEmployeeByIdResponse>>(result);

            return Success<GetDepartmentEmployeeByIdResponse>(list);
        }

        public async Task<Response<DepartmentEmployeeAssignmentResponse>> Handle(GetDepartmentEmployeeAssignmentsQuery request, CancellationToken cancellationToken)
        {
            var employees = await _userPartyDetailsService.GetEmployeesAsync();
            var result = employees
                .Where(employee => employee.EmployeeId.HasValue && employee.EmployeeId.Value > 0)
                .Select(employee => new DepartmentEmployeeAssignmentResponse
                {
                    EmployeeId = employee.EmployeeId!.Value,
                    UserId = employee.UserId,
                    UserName = employee.UserName,
                    FullName = employee.FullName,
                    JobName = employee.JobName,
                    DepartmentId = employee.DepartmentId,
                    DepartmentName = employee.DepartmentName
                })
                .ToList();

            return Success(result);
        }


        #endregion





    }
}
