using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Classes;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult IndexTest()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            
            return View(plans);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var result = await _planService.GetPlanToUpdateAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Can't edit this plan";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute]int id,UpdatedPlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }
            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to update this plan");
                return View(updatedPlan);
            }
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActvationAsync(id, ct);
            if (result)
                TempData["successMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan";
            return RedirectToAction(nameof(Index));
        }
    }
    
}
