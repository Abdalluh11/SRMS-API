using MediatR;
using SRMS.Core.Wrappers;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Data.DTOs;

namespace SRMS.Core.Features.ApplicationUser.Queries.Models
{
    public class GetUserPaginationQuery : IRequest<PaginatedResult<UserDTOs>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
