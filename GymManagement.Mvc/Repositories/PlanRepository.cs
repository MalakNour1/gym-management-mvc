using GymManagement.Mvc.Contexts;
using GymManagement.Mvc.Models;
using GymManagement.Mvc.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Mvc.Repositories;

// Data-access Class
public class PlanRepository : IPlanRepository
{
    private GymDbContext _dbContext = new GymDbContext(); //Resolved by DI

    // Heavy Operation (Talks to DB) , We need to not block the thread and make it free and return to the thread pool
    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) // we pass the ct whenever the op can be canceled 
    {
        //AsNoTracking() :(read-only mode). So stopping the tracker enhance performance.
        var plans = await _dbContext.Plans.AsNoTracking().ToListAsync();
        return plans;
    }
}