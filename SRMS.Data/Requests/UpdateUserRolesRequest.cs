namespace SRMS.Data.Requests
{
    public class UpdateUserRolesRequest
    {

        public int UserId { get; set; }
        public List<UpdateURoles> userRoles { get; set; } = new();
    }
    public class UpdateURoles
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool HasRole { get; set; }
    }
}
