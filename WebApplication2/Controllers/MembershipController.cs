using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Services.Classes;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Memberships;

namespace WebApplication2.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
        public async Task<IActionResult> Create(int? memberid, CancellationToken ct)
        {
            await PopulateDropDownList(ct);
            return View(new CreateMembershipViewModel() { MemberId = memberid ?? 0, StartDate = DateTime.Now });
        }

        private async Task PopulateDropDownList(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreteMembershipAsnc(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed To Create Membership");
            }
            await PopulateDropDownList(ct);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Memership Cancelled Successfully";
            else
                TempData["ErrorMessage"] = "Can't Cancel This Membership";
            return RedirectToAction(nameof(Index));
        }
    }
}
