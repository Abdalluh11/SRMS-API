using SRMS.Core.Features.KitchenDepartmetnCore.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.OrderMenuMapping
{
    public partial class OrderMenuProfile {
    public void  GetKitchenDepartmentNameQueriesMapping()
    {
            CreateMap<KitchenDepartment, GetkitchenDepartmentNameResponse>();
        }

    }
}
