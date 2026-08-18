using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.UnitMeasure.Commands.Models
{
    public class EditUnitOfMeasureCommand: UnitMeasureDtos, IRequest<Response<string>>
    {

    }
}
