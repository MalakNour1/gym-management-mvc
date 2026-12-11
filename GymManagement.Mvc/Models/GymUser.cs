using GymManagement.Mvc.Models.Enums;

namespace GymManagement.Mvc.Models;

public abstract class GymUser : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public Address Address { get; set; } = default!;
    public Gender Gender { get; set; }
}