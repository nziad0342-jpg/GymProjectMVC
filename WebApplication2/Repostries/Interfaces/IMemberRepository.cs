using System.Linq.Expressions;
using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.interfaces;

namespace WebApplication2.Repostries.Interfaces
{
    public interface IMemberRepository :IGenericRepository<Member>
    {
       Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);
    }
}
