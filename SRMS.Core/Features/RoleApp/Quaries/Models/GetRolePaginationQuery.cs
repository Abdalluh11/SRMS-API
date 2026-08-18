using MediatR;
using SRMS.Core.Features.RoleApp.Quaries.Results;

using SRMS.Core.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.RoleApp.Quaries.Models
{
    public class GetRolePaginationQuery : IRequest<PaginatedResult<GetRolePaginationResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
