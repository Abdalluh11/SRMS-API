using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models
{
    public class GetAllDepartmentEmployeeQuery : IRequest<Response<GetDepartmentEmployeeByIdResponse>>
    {
    
    }
}
