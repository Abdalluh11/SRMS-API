
using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.ProductCore.Queries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductCore.Queries.Models
{
    public class GetProductByDepartmentQuery: IRequest<Response<GetProductByDepartmentResponse>>
    {
        public int Id { get; set; }
        public GetProductByDepartmentQuery(int id)
        {
            Id = id;
        }

      
    }
}
