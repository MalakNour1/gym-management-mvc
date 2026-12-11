using GymManagement.Mvc.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Mvc.Controllers;

public class PlanController : Controller
{
    private GymDbContext _dbContext = new GymDbContext(); //Resolved by DI
    
    // Heavy-Operation action , talks to db -> async , return type is Task
    public async Task<IActionResult> Index()
        //get all cards of all gym plans  
    {
        var plans = await _dbContext.Plans.ToListAsync();
        return View(plans);
    }
}