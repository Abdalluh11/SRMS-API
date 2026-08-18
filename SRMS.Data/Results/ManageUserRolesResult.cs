namespace SRMS.Data.Results
{
    public class ManageUserRolesResult
    {
        public int UserId { get; set; }
        public List<UserRoles> userRoles { get; set; } = new();
    }
    public class UserRoles
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool HasRole { get; set; }
    }
}
