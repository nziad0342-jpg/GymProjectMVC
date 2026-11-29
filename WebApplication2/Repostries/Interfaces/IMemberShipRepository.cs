using System.Linq.Expressions;
using WebApplication2.Entities;

namespace WebApplication2.Repostries.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct);
    }
}
