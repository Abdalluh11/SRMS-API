using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;
using SRMS.Data.Entities;


namespace SRMS.Core.Mapping.DepartmentEmployeeMapping
{
    public partial class DepartmentEmployeeProfile
    {
        public void GetDepartmentEmployeePaginationMapping()
        {
            CreateMap<DepartmentEmployee, GetDepartmentEmployeePaginationResponse>();
            CreateMap<DepartmentEmployee, GetDepartmentEmployeePaginationQuery>();
        }
    }
}
