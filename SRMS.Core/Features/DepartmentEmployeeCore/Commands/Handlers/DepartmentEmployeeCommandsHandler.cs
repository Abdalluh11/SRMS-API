using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models;

using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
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
            IRequestHandler<EditDepartmentEmployeeCommand, Response<string>>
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
                Name = request.Name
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

            if (result == "Success") return Deleted<string>(_stringLocalizer[SharedResourcesKeys.Deleted]);
            else
                return BadRequest<string>("Falid");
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
    }
}
