using WebApplication2.Entities;

namespace WebApplication2.Repostries.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithMemberAsync(int id, CancellationToken ct = default);
    }
}
