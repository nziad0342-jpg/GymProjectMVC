using WebApplication2.Entities;
using WebApplication2.Repostries.Generic.interfaces;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model;

namespace WebApplication2.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        private readonly IPlanRepository _planRepo;

        public AnalyticsService(IGenericRepository<Member> memberRepo,
                                IGenericRepository<Trainer> trainerRepo,
                                IGenericRepository<Session> sessionRepo,
                                IPlanRepository planRepo)
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _planRepo = planRepo;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _memberRepo.CountAsync(M => M.MemberShips.Any(Mb => Mb.StartDate < DateTime.Now && Mb.EndDate > DateTime.Now), ct),
                ActivePlans = (await _planRepo.GetAllAsync(P => P.IsActive, ct)).Count(),
                TotalTrainers = await _trainerRepo.CountAsync(),
                UpcomingSessions = await _sessionRepo.CountAsync(S => S.StartDate > DateTime.Now,ct),
                OngoingSessions = await _sessionRepo.CountAsync(S => S.StartDate < DateTime.Now && S.EndDate > DateTime.Now,ct),
                CompletedSessions = await _sessionRepo.CountAsync(S => S.EndDate < DateTime.Now , ct)


            };
        }
    }
}
