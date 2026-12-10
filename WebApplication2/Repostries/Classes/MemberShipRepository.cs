using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.Classes;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberhsipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
        {
           _dbContext = dbContext;
        }

        public Task<DateTime?> GetLatestEndDateAsync(int memberid,DateTime dateTime ,CancellationToken ct = default)
        {
            return _dbContext.MemberShips.AsNoTracking()
                                         .Where(M => M.MemberId == memberid && M.EndDate > dateTime)
                                         .Select(M => M.EndDate)
                                         .MaxAsync(endDate =>(DateTime?) endDate, ct);
        }

        public async Task<IEnumerable<MemberShip>> GetMembershipWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking()
                                              .Include(M => M.Member)
                                              .Include(M => M.Plan);
            if(predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(M => M.StartDate).ToListAsync(ct);
        }
    }
}
