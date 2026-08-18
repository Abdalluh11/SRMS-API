namespace SRMS.Data.Commons;

public abstract class BaseEntity : IAuditableEntity
{
    public virtual int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; } = null;
    public string? UpdatedBy { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; } = null;
    public string? DeletedBy { get; set; } = string.Empty;
}
