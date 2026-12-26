using GymManagement.Mvc.Models;

namespace GymManagement.Mvc.Repositories.Contract;

public interface IPlanRepository
{
    Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct =  default);
}