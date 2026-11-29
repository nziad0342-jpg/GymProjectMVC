using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Classes;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.View_Model;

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
            var planViewModel = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
            }); 
            return View(planViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited ";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentmemberships = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hascurrentmemberships)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited ";
                return RedirectToAction(nameof(Index));
            }
            var viewModel = new UpdatedPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute]int id,UpdatedPlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited ";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentmemberships = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hascurrentmemberships)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited ";
               return RedirectToAction(nameof(Index));
            }
            plan.Description = updatedPlan.Description;
            plan.DurationDays= updatedPlan.DurationDays;
            plan.Price=updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

           var result = await _planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Plan"); 
                return View(updatedPlan);
            }

        }
    }
    
}
