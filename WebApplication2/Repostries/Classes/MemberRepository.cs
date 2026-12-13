using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.Classes;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking()
                                           .Include(M=>M.MemberShips
                                                          .OrderByDescending(Mb=>Mb.StartDate)
                                                          .Take(1))
                                           .ThenInclude(Mb=>Mb.Plan)
                                           .FirstOrDefaultAsync(Mb=>Mb.Id== id, ct);
  
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Where(M => M.Id == id)
                                           .Select(M => M.Photo)
                                           .FirstOrDefaultAsync(ct);
        }
    }
}
