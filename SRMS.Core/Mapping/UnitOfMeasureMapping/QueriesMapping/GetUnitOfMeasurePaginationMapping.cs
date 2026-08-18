using SRMS.Core.Features.UnitMeasure.Quaries.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.UnitOfMeasureMapping
{
    public partial class UnitOfMeasureProfile
    {
        public void GetUnitOfMeasurePaginationMapping()
        {
            CreateMap<UnitOfMeasure, GetUnitOfMeasurePaginationResponse>();
            CreateMap<UnitOfMeasure, GetUnitOfMeasurePaginationQuery>();

        }
    }
}
