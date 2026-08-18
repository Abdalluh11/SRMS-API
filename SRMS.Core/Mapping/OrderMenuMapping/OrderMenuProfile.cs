using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.OrderMenuMapping
{
    public partial class OrderMenuProfile: Profile
    {

        public OrderMenuProfile() {
            GetKitchenDepartmentNameQueriesMapping();
        }
    }
}
