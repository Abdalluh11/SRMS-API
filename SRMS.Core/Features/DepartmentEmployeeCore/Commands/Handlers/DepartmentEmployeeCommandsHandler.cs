using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models;

using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using SRMS.Service.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Commands.Handlers
{
    public class DepartmentEmployeeCommandsHandler(IStringLocalizer<SharedResources> stringLocalizer,
        IDepartmentEmployeeService departmentEmployeeService,
         IMapper mapper
        ) : ResponseHandler(stringLocalizer),
            IRequestHandler<AddDepartmentEmployeeCommand, Response<string>>,
            IRequestHandler<DeleteDepartmentEmployeeCommand, Response<string>>,
            IRequestHandler<EditDepartmentEmployeeCommand, Response<string>>,
            IRequestHandler<AssignEmployeeToDepartmentCommand, Response<string>>
    {

        #region Field
        private readonly IStringLocalizer<SharedResources> _stringLocalizer = stringLocalizer;
        private readonly IDepartmentEmployeeService _departmentEmployeeService = departmentEmployeeService;
        private readonly IMapper _mapper = mapper;

        #endregion

        public async Task<Response<string>> Handle(AddDepartmentEmployeeCommand request, CancellationToken cancellationToken)
        {
            var departmentEmployee = new DepartmentEmployee
            {
                Name = request.Name.Trim()
            };
            var createResult = await _departmentEmployeeService.AddAsync(departmentEmployee);
            switch (createResult)
            {
                case "Success": return Success<string>(new List<string>());
                default: return BadRequest<string>(Message: createResult);
            }
        }

        public async Task<Response<string>> Handle(DeleteDepartmentEmployeeCommand request, CancellationToken cancellationToken)
        {
            var result = await _departmentEmployeeService.DeleteByIdAsync(request.Id);
            return result switch
            {
                DepartmentEmployeeOperationResult.Success => Deleted<string>(_stringLocalizer[SharedResourcesKeys.Deleted]),
                DepartmentEmployeeOperationResult.HasAssignedEmployees => Conflict<string>("لا يمكن حذف القسم لوجود موظفين مرتبطين به. انقلهم إلى قسم آخر أولاً."),
                DepartmentEmployeeOperationResult.NotFound => NotFound<string>(_stringLocalizer[SharedResourcesKeys.NotFound]),
                _ => BadRequest<string>("تعذر حذف القسم.")
            };
        }

        public async Task<Response<string>> Handle(EditDepartmentEmployeeCommand request, CancellationToken cancellationToken)
        {
            //mapping
            var newDepartmentEmployee = _mapper.Map<DepartmentEmployee>(request);

            var result = await _departmentEmployeeService.EditAsync(newDepartmentEmployee);
            if (result == "notFound") return NotFound<string>("");
            else if (result == "Success") return Updated<string>(_stringLocalizer[SharedResourcesKeys.Updated]);
            else
                return BadRequest<string>(result);
        }

        public async Task<Response<string>> Handle(AssignEmployeeToDepartmentCommand request, CancellationToken cancellationToken)
        {
            var result = await _departmentEmployeeService.AssignEmployeeToDepartmentAsync(request.EmployeeId, request.DepartmentId);
            return result switch
            {
                DepartmentEmployeeOperationResult.Success => Updated<string>("تم إسناد الموظف إلى القسم بنجاح."),
                DepartmentEmployeeOperationResult.EmployeeNotFound => NotFound<string>("الموظف المطلوب غير موجود."),
                DepartmentEmployeeOperationResult.DepartmentNotFound => NotFound<string>("القسم المطلوب غير موجود."),
                _ => BadRequest<string>("تعذر إسناد الموظف إلى القسم.")
            };
        }
    }
}
