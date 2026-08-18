using MediatR;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;
using SRMS.Core.Wrappers;


namespace SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models
{
    public class GetDepartmentEmployeePaginationQuery : IRequest<PaginatedResult<GetDepartmentEmployeePaginationResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
