namespace GymManagement.Mvc.Models;

// 1:M [junction table] M:1
public class Membership : BaseEntity
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public int PlanId { get; set; }
    public Plan Plan { get; set; } = default!;
    
    public int MemberId { get; set; }
    public Member Member { get; set; } = default!;
    
    public string Status
        => StartDate > DateTime.Now ? "UpComing" : EndDate > DateTime.Now ? "Active" : "Expired";
}