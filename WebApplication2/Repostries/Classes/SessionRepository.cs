using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.Classes;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetSessionsWithTrainerAsync(Expression<Func<Session, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions.AsNoTracking()
                                                  .Include(S => S.Trainer);
            if(predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(S => S.StartDate).ToListAsync(ct);
        }
    }
}
