using GymManagement.Mvc.Repositories;
using GymManagement.Mvc.Repositories.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Mvc.Controllers;

public class PlanController : Controller
{
    private IPlanRepository _planRepository = new PlanRepository();
    // Heavy-Operation action , talks to db -> async , return type is Task
    public async Task<IActionResult> Index(CancellationToken ct)
        //get all cards of all gym plans  
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return View(plans);
    }
}