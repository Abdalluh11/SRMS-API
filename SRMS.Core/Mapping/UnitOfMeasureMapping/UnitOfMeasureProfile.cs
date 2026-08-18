using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.UnitOfMeasureMapping
{
    public partial class UnitOfMeasureProfile : Profile
    {
        public UnitOfMeasureProfile()
        {
            AddUnitOfMeasureMapping();
            GetUnitOfMeasurePaginationMapping();
            GetUnitOfMeasureByIdMapping();
            EditUnitOfMeasureMapping();
            //GetAllUnitOfMeasureByIdMapping();
        }
    }
}
