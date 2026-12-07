using System.Linq.Expressions;
using WebApplication2.Entities;

namespace WebApplication2.Repostries.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session,bool>> predicate, CancellationToken ct);
    }
}
