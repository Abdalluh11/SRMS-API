using MediatR;
using SRMS.Core.Bases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models
{
    public class AddDepartmentEmployeeCommand: IRequest<Response<string>>
    {
        public string Name { get; set; } = null!;
    }
}
