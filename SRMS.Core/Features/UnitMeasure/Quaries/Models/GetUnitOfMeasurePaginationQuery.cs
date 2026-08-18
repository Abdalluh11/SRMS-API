using MediatR;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Core.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.UnitMeasure.Quaries.Models
{
    public class GetUnitOfMeasurePaginationQuery : IRequest<PaginatedResult<GetUnitOfMeasurePaginationResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
