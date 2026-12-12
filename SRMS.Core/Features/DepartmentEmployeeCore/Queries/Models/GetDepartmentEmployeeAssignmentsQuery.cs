using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models
{
    public class GetDepartmentEmployeeAssignmentsQuery : IRequest<Response<DepartmentEmployeeAssignmentResponse>>
    {
    }
}
