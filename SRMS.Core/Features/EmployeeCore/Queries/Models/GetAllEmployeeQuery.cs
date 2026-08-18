using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.EmployeeCore.Queries.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.EmployeeCore.Queries.Models
{
    public class GetAllEmployeeQuery: IRequest<Response<GetAllEmployeeResponse>>
    {

    }
}
