using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.CustomerCore.Queries.Responses;
using SRMS.Core.Features.EmployeeCore.Queries.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.CustomerCore.Queries.Models
{
    public class GetAllCustomerQuery : IRequest<Response<GetAllCustomerResponse>>
    {
        public int? UserId { get; internal set; }
        public string? UserName { get; internal set; }

        public static implicit operator GetAllCustomerQuery(GetAllCustomerResponse v)
        {
            throw new NotImplementedException();
        }
    }
}
