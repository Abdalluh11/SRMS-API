using Azure.Core;
using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;

//using SRMS.Core.Features.Authorization.Quaries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.UnitMeasure.Commands.Models
{
    public class AddUnitOfMeasureCommand : IRequest<Response<GetUnitOfMeasureByIdResponse>>
    {
        public int Id { get; set;  }
        public string Name { get; set; } = null!;
        public string Symbol { get; set; } = null!;

    }
}
