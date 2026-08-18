using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results;

using SRMS.Data.Entities;


namespace SRMS.Core.Mapping.DepartmentEmployeeMapping
{
    public partial class DepartmentEmployeeProfile
    {
        public void GetDepartmentEmployeeByIdMapping()
        {
            CreateMap<DepartmentEmployee, GetDepartmentEmployeeByIdResponse>();
        }
    }
}
