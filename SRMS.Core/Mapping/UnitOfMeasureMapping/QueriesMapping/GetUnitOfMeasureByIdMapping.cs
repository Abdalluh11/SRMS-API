using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Data.Entities;

namespace SRMS.Core.Mapping.UnitOfMeasureMapping
{


    public partial class UnitOfMeasureProfile
    {
        public void GetUnitOfMeasureByIdMapping()
        {
            CreateMap<UnitOfMeasure, GetUnitOfMeasureByIdResponse>();
        }
    }

}
