using AutoMapper;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Sessions;

namespace WebApplication2.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepos;
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepos,
                              ITrainerRepository trainerRepo,
                              IMapper mapper)
        {
            _sessionRepos = sessionRepos;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepos.GetSessionsWithTrainerAsync(ct: ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<string?> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var error = await CheckTrainerAsync(model, null, ct);
            if (error is not null)
                return error;

            var session = new Session()
            {
                TrainerId = model.TrainerId,
                Dscription = model.Description,
                Capacity = model.Capacity,
                StartDate = model.StartDate,
                EndDate = model.EndDate
            };
            return await _sessionRepos.AddAsync(session, ct) > 0 ? null : "Failed To Schedule Session";
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var sessions = await _sessionRepos.GetSessionsWithTrainerAsync(S => S.Id == id, ct);
            var session = sessions.FirstOrDefault();
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<CreateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepos.FirstOrDefaultAsync(S => S.Id == id, false, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return new CreateSessionViewModel()
            {
                TrainerId = session.TrainerId,
                Description = session.Dscription,
                Capacity = session.Capacity,
                StartDate = session.StartDate,
                EndDate = session.EndDate
            };
        }

        public async Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepos.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return "Only upcoming sessions can be edited.";

            var error = await CheckTrainerAsync(model,id, ct);
            if (error is not null)
                return error;

            session.TrainerId = model.TrainerId;
            session.Dscription = model.Description;
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.UpdatedAt = DateTime.Now;
            return await _sessionRepos.UpdateAsync(ct) > 0 ? null : "Failed To Update Session";
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepos.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return false;
            return await _sessionRepos.DeleteAsync(session, ct) > 0;
        }

        private async Task<string?> CheckTrainerAsync(UpdateSessionViewModel model, int? currentSessionId, CancellationToken ct)
        {
            if (!await _trainerRepo.AnyAsync(T => T.Id == model.TrainerId, ct))
                return "Trainer not found.";

           
            var isBusy = await _sessionRepos.AnyAsync(S => S.TrainerId == model.TrainerId
                                                        && (currentSessionId == null || S.Id != currentSessionId)
                                                        && S.StartDate < model.EndDate
                                                        && S.EndDate > model.StartDate, ct);
            return isBusy ? "This trainer already has a session during that time." : null;
        }
        private async Task<string?> CheckTrainerAsync(CreateSessionViewModel model, int? currentSessionId, CancellationToken ct)
        {
            if (!await _trainerRepo.AnyAsync(T => T.Id == model.TrainerId, ct))
                return "Trainer not found.";


            var isBusy = await _sessionRepos.AnyAsync(S => S.TrainerId == model.TrainerId
                                                        && (currentSessionId == null || S.Id != currentSessionId)
                                                        && S.StartDate < model.EndDate
                                                        && S.EndDate > model.StartDate, ct);
            return isBusy ? "This trainer already has a session during that time." : null;
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);

        }
    }
}
