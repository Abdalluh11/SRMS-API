using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.UnitMeasure.Commands.Models
{
    public class DeleteUnitOfMeasureCommand : IRequest<Response<string>>
    {


        public int Id { get; set; }
        public DeleteUnitOfMeasureCommand(int id)
        {
            Id = id;
        }
    }
}
