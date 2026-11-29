using WebApplication2.Entities;

namespace WebApplication2.Repostries.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    }
}
