namespace GymManagement.Mvc.Models;

// No object Creation -> Abstract
// Not a table in db -> No DbSet<>
public abstract class BaseEntity 
    // = BaseModel = AuditEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } //administration information
    public DateTime? UpdatedAt { get; set; } //nullable as it won't have value at first. (Creation) 
}