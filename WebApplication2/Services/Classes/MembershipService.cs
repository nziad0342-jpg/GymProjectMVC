using AutoMapper;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Memberships;

namespace WebApplication2.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMemberhsipRepository _membershipRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepository _planRepo;
        private readonly IMapper _mapper;

        public MembershipService(IMemberhsipRepository membershipRepo,
                                 IMemberRepository memberRepo,
                                 IPlanRepository planRepo,
                                 IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int memberid, CancellationToken ct = default)
        {
            var membership = await _membershipRepo.FirstOrDefaultAsync(M => M.MemberId == memberid && M.EndDate > DateTime.Now, true, ct);
            if (membership is null)
                return false;
            if (membership.StartDate > DateTime.Now)
            {
                return await _membershipRepo.DeleteAsync(membership, ct) > 0;

            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepo.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreteMembershipAsnc(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var isMemberExits = await _memberRepo.AnyAsync(M => M.Id == model.MemberId, ct);
            if (!isMemberExits)
                return false;
            var plan = await _planRepo.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;
            var startDate = model.StartDate ?? DateTime.Now;
            if (startDate < DateTime.Now)
                return false;
            var latestEndDate = await _membershipRepo.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);
            if(latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;
            var membership = new MemberShip()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now
            };
            return await _membershipRepo.AddAsync(membership, ct) > 0;
            
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetMembershipWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _mapper.Map< IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
