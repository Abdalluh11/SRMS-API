
using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.BankCore.Queries.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.BankCore.Queries.Models
{
    public class GetBankByIdQuery: IRequest<Response<GetBankByIdResponse>>
    {
        public int Id { get; set; }
        public GetBankByIdQuery(int id) {
        Id = id;
        }
    }
}
