using System.Linq.Expressions;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.interfaces;

namespace WebApplication2.Repostries.Interfaces
{
    public interface IMemberhsipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetMembershipWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberid, DateTime dateTime, CancellationToken ct = default);
    }
}
