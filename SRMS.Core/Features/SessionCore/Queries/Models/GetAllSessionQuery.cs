using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenDepartmentCore.Queries.Responses;
using SRMS.Core.Features.SessionCore.Queries.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.SessionCore.Queries.Models
{
    public class GetAllSessionQuery : IRequest<Response<GetAllSessionResponse>>
    {
    }
}
