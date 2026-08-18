using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models
{
    public class GetDepartmentEmployeeByIdQuery : IRequest<Response<GetDepartmentEmployeeByIdResponse>>
    {
        public int Id { get; set; }
        public GetDepartmentEmployeeByIdQuery(int id)
        {
            Id = id;
        }
    }
    }
