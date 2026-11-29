using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
