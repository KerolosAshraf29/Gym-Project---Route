using Gym_Project.ViewModel.Session;

namespace Gym_Project.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync();
        Task<SessionViewModel?> GetSessionByIdAsync(int id);
        Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropdownAsync();
        Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel model);
        Task<(bool Success, string Message)> UpdateSessionAsync(int id, UpdateSessionViewModel model);
        Task<(bool Success, string Message)> DeleteSessionAsync(int id);
    }
}
