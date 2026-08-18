using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models
{
    public class EditDepartmentEmployeeCommand: EditDepartmentEmployeeRequest, IRequest<Response<string>>
    {
    }
}
