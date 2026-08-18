namespace SRMS.Data.Results
{
    public class ManagePermissionsResult
    {
        public int Id { get; set; }
        public List<ManagePermission> ResultPermissions { get; set; } = new();

    }

    public class ManagePermission
    {
        public string Type { get; set; } = string.Empty;
        public bool Value { get; set; }
    }

}
