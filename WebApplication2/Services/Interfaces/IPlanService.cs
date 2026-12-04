using WebApplication2.View_Model;

namespace WebApplication2.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatedPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleActvationAsync(int id, CancellationToken ct = default);
    }
}
