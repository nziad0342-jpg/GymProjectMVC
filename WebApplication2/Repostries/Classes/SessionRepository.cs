using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.Sessions.AnyAsync(predicate, ct);
        }
    }
}
