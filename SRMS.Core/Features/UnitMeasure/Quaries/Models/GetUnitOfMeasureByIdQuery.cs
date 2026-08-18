using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.UnitMeasure.Quaries.Models
{
    public class GetUnitOfMeasureByIdQuery : IRequest<Response<GetUnitOfMeasureByIdResponse>>
    {
        public int Id { get; set; }
        public GetUnitOfMeasureByIdQuery(int id)
        {
            Id = id;
        }
    }
}
