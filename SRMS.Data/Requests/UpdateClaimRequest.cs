

namespace SRMS.Data.Requests
{
    public class UpdatePermissionRequest
    {
        public int Id { get; set; }
        public List<UpdatePermission> RequestPermissions { get; set; } = new();
    }

    public class UpdatePermission
    {
        public string Type { get; set; } = null!;
        public bool Value { get; set; }
    }
}
