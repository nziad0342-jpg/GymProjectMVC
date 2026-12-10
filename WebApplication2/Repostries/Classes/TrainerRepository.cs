using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.Classes;
using WebApplication2.Repostries.Interfaces;

namespace WebApplication2.Repostries.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>,ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

       

        public async Task<Trainer?> GetTrainerWithSessionAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking()
                                            .Include(T => T.Sessions
                                            .OrderByDescending(S => S.CreatedAt)
                                            .Take(1))
                                            .FirstOrDefaultAsync(S => S.Id == id, ct);
                                            
        }
    }
}
