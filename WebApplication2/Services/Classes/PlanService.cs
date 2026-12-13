using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model;

namespace WebApplication2.Services.Classes
{
    public class PlanService : IPlanService
    {

        private readonly IPlanRepository _planRepo;
        private readonly IMemberhsipRepository _memberShipRepo;

        public PlanService(IPlanRepository planRepo,
                              IMemberhsipRepository memberShipRepo)
        {
            _planRepo = planRepo;
            _memberShipRepo = memberShipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {

            var plans = await _planRepo.GetAllAsync(ct:ct);
            var plansViewModel = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
            });
            return plansViewModel;
        }

        public async Task<UpdatedPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return null;

            var hascurrentmemberships = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hascurrentmemberships)
                return null;
          
            var viewModel = new UpdatedPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return viewModel;
        }

        public async Task<bool> ToggleActvationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if(plan is null)
                return false;

            var hasCurrentMemberShips = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberShips)
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct = default)
        {

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var hascurrentmemberships = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hascurrentmemberships)
                return false;

            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
