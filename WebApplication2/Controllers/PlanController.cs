using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext=new GymDbContext();
        public IActionResult IndexTest()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
