namespace SRMS.Core.Features.DepartmentEmployeeCore.Queries.Results
{
    public class DepartmentEmployeeAssignmentResponse
    {
        public int EmployeeId { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? JobName { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
    }
}
