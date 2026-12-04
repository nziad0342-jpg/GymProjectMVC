using System.Linq.Expressions;
using WebApplication2.Entities;

namespace WebApplication2.Repostries.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithMemberAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int > AddAsync(Member member, CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate,bool tracking = false, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
