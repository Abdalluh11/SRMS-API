
using MediatR;
using SRMS.Core.Bases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models
{
    public class DeleteDepartmentEmployeeCommand: IRequest<Response<string>>
    {
        public int Id { get; set; }
        public DeleteDepartmentEmployeeCommand(int id) {
            Id = id;
        }
    }
}
