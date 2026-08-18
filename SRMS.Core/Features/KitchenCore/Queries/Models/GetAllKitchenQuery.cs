using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenCore.Queries.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.KitchenCore.Queries.Models
{
    public class GetAllKitchenQuery: IRequest<Response<GetAllKitchenResponse>>
    {

    }
}
