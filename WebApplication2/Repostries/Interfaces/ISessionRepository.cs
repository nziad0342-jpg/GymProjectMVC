using System.Linq.Expressions;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.interfaces;

namespace WebApplication2.Repostries.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetSessionsWithTrainerAsync(Expression<Func<Session,bool>> predicate = null, CancellationToken ct = default);
    }
}
