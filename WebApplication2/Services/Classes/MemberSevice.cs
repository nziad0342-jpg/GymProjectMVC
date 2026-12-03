using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Member;

namespace WebApplication2.Services.Classes
{
    public class MemberSevice : IMemberService
    {
        private readonly IMemberRepository _memberRepo;

        public MemberSevice(IMemberRepository memberRepo)
        {
            _memberRepo = memberRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMemberAsync(id, ct);
            if (member is null)
                return null;
            return new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.City} - {member.Address.Country}",
                PlanName = member.MemberShips.FirstOrDefault()?.Plan.Name,
                MembershipStatus = member.MemberShips.FirstOrDefault()?.Status,
                MembershipStartDate = member.MemberShips.FirstOrDefault()?.StartDate.ToString(),
                MembershipEndDate = member.MemberShips.FirstOrDefault()?.EndDate.ToString()
            };
        }
    }
}
