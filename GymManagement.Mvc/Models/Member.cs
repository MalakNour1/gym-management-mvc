namespace GymManagement.Mvc.Models;

public class Member : GymUser
{
    public string? Photo { get; set; } //URL

    public ICollection<Membership> MemberSubscriptions { get; set; } = default!;
}