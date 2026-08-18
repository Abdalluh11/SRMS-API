using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenDepartmentCore.Queries.Responses;
using SRMS.Core.Features.SupplierCore.Queries.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.SupplierCore.Queries.Models
{
    public class GetAllSupplierQuery : IRequest<Response<GetAllSupplierResponse>>
    {
    }
}
