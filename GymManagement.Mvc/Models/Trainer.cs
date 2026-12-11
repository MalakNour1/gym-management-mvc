using GymManagement.Mvc.Models.Enums;

namespace GymManagement.Mvc.Models;

public class Trainer : GymUser
{
    public DateTime HireDate { get; set; }
    public Speciality Speciality { get; set; }

    public ICollection<Session> Sessions { get; set; } = default!;
}