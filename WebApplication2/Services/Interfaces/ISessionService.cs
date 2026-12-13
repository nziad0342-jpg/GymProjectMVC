using WebApplication2.View_Model.Sessions;

namespace WebApplication2.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default);
        Task<string?> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<CreateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
    }
}
