using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models
{
    public class AssignEmployeeToDepartmentCommand : IRequest<Response<string>>
    {
        public int EmployeeId { get; set; }
        public int DepartmentId { get; set; }
    }
}
