using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.DepartmentEmployeeMapping
{
    public partial class DepartmentEmployeeProfile
    {
        public void EditDepartmentEmployeeMapping()
        {
            CreateMap<EditDepartmentEmployeeCommand, DepartmentEmployee>();
           
        }
       
    }
}
