using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dpContext;

        public MemberRepository(GymDbContext dpContext)
        {
            _dpContext = dpContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dpContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithMemberAsync(int id, CancellationToken ct = default)
        {
           return await _dpContext.Members.AsNoTracking()
                                           .Include(M=>M.MemberShips
                                                          .OrderByDescending(Mb=>Mb.StartDate)
                                                          .Take(1))
                                           .ThenInclude(Mb=>Mb.Plan)
                                           .FirstOrDefaultAsync(Mb=>Mb.Id== id, ct);
  
        }
    }
}
