using AutoMapper;
using WebApplication2.Entities;
using WebApplication2.Repostries.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.View_Model.Member;
using WebApplication2.View_Model.Trainer;

namespace WebApplication2.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepo;
        private readonly ISessionRepository _sessionRepo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepo,
                               ISessionRepository sessionRepo,
                                IMapper mapper)
        {
            
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var allowAge = DateOnly.FromDateTime(DateTime.Today.AddYears(-18));
            var IsOldEnough = model.DateOfBirth > allowAge;
            if (IsOldEnough)
                return false;

            var IsPhoneExists = await _trainerRepo.AnyAsync(T => T.Phone == model.Phone, ct);
            if (IsPhoneExists)
                return false;
            var IsEmailExists = await _trainerRepo.AnyAsync(T => T.Email == model.Email, ct);
            if (IsEmailExists)
                return false;
            var trainer = _mapper.Map<Trainer>(model);
            var result = await _trainerRepo.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var hasSessions = await _sessionRepo.AnyAsync(S => S.TrainerId == id, ct);
            if (hasSessions)
                return false;
            var trainer = await _trainerRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (trainer is null)
                return false;
            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTrainerWithSessionAsync(id, ct);
            if (trainer is null)
                return null;
            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, false, ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {

            var trainer = await _trainerRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (trainer is null)
                return false;

            var IsPhoneExists = await _trainerRepo.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct);
            if (IsPhoneExists)
                return false;
            var IsEmailExists = await _trainerRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (IsEmailExists)
                return false;

            _mapper.Map<UpdateTrainerViewModel, Trainer>(model, trainer);
            var result = await _trainerRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
