using MediatR;
using SRMS.Core.Features.ProductCore.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Core.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductCore.Queries.Models
{
    public class GetProductPaginationQuery : IRequest<PaginatedResult<GetProductByDepartmentResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
