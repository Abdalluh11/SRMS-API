using SRMS.Core.Features.UnitMeasure.Commands.Models;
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

        public void EditUnitOfMeasureMapping()
        {
            CreateMap<EditUnitOfMeasureCommand, UnitOfMeasure>();
        }
            
    }
    

}
