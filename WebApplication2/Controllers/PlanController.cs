using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Repostries.Classes;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo = new PlanRepository();
        public IActionResult IndexTest()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepo.GetAllAsync(ct);
            return View(plans);
        }
    }
}
