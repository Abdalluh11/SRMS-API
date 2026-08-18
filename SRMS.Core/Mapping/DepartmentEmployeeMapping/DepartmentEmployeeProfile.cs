using AutoMapper;

namespace SRMS.Core.Mapping.DepartmentEmployeeMapping
{
    public partial class DepartmentEmployeeProfile: Profile
    {

        public DepartmentEmployeeProfile()
        {
            GetDepartmentEmployeePaginationMapping();
            GetDepartmentEmployeeByIdMapping();
            EditDepartmentEmployeeMapping();
        }
    }
}
