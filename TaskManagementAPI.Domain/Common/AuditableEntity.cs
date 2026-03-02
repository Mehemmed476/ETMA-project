namespace TaskManagementAPI.Domain.Common;

public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow.AddHours(4);
    public DateTime? ModifiedAt { get; set; }
    
    public Guid? CreatedBy { get; set; }
    public Guid? ModifiedBy { get; set; }
}