namespace SRMS.Data.Commons
{
    public interface IAuditableEntity : ISoftDelete
    {
        int Id { get; set; }
        DateTime CreatedAt { get; set; }
        string? CreatedBy { get; set; }
        DateTime? UpdatedAt { get; set; }
        string? UpdatedBy { get; set; }
    }
}
