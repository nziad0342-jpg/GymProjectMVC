using System.Linq.Expressions;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.interfaces;

namespace WebApplication2.Repostries.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<Trainer?> GetTrainerWithSessionAsync(int id, CancellationToken ct = default);
    }
}
