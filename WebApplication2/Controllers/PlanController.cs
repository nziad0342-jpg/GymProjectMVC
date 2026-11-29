using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Repostries.Classes;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepo;
        private readonly IMemberShipRepository _memberShipRepo;

        public PlanController(IPlanRepository planRepo,
                              IMemberShipRepository memberShipRepo)
        {
           _planRepo = planRepo;
           _memberShipRepo = memberShipRepo;
        }

        public IActionResult IndexTest()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct);
            return View(plans);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var hascurrentmemberships = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hascurrentmemberships)
            {
                RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}
