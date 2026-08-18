using MediatR;
using SRMS.Core.Features.BankCore.Queries.Results;
using SRMS.Core.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.BankCore.Queries.Models
{
    public class GetBankPaginationQuery: IRequest<PaginatedResult<GetBankPaginationResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
}

}
