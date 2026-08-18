using SRMS.Core.Features.UnitMeasure.Commands.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.UnitOfMeasureMapping
{
    public partial class UnitOfMeasureProfile
    {
        public void AddUnitOfMeasureMapping()
        {
            CreateMap<AddUnitOfMeasureCommand, UnitOfMeasure>();
            CreateMap<UnitOfMeasure, GetUnitOfMeasureByIdResponse>();
        }
    }
}
