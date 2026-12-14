using AutoMapper;
using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Session;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IMapper mapper;
        private readonly GymDbContext dbContext;

        public SessionService(IMapper mapper, GymDbContext dbContext)
        {
            this.mapper = mapper;
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync()
        {
            var sessions = await dbContext.Sessions
                .Include(s => s.Trainer)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();

            return mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int id)
        {
            var session = await dbContext.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.ID == id);

            return session is null ? null : mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id)
        {
            var session = await dbContext.Sessions
                .FirstOrDefaultAsync(s => s.ID == id);

            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropdownAsync()
        {
            var trainers = await dbContext.Trainers
                .OrderBy(t => t.Name)
                .ToListAsync();

            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel model)
        {
            if (model.StartDate <= DateTime.Now)
                return (false, "Start date and time must be in the future.");

            if (model.EndDate <= model.StartDate)
                return (false, "End date and time must be after the start date and time.");

            var trainerExists = await dbContext.Trainers.AnyAsync(t => t.ID == model.TrainerId);
            if (!trainerExists)
                return (false, "Please choose a valid trainer.");

            var hasConflict = await HasTrainerTimeConflictAsync(
                model.TrainerId, model.StartDate, model.EndDate, excludeSessionId: null);

            if (hasConflict)
                return (false, "The selected trainer already has another session during this time.");

            var entity = mapper.Map<Session>(model);
            await dbContext.Sessions.AddAsync(entity);
            await dbContext.SaveChangesAsync();

            return (true, "Session scheduled successfully.");
        }

        public async Task<(bool Success, string Message)> UpdateSessionAsync(int id, UpdateSessionViewModel model)
        {
            var session = await dbContext.Sessions
                .FirstOrDefaultAsync(s => s.ID == id);

            if (session is null)
                return (false, "Session not found.");

            if (session.StartDate <= DateTime.Now)
                return (false, "Only upcoming sessions that haven't started yet can be edited.");

            if (model.StartDate <= DateTime.Now)
                return (false, "Start date and time must be in the future.");

            if (model.EndDate <= model.StartDate)
                return (false, "End date and time must be after the start date and time.");

            var trainerExists = await dbContext.Trainers.AnyAsync(t => t.ID == model.TrainerId);
            if (!trainerExists)
                return (false, "Please choose a valid trainer.");

            var hasConflict = await HasTrainerTimeConflictAsync(
                model.TrainerId, model.StartDate, model.EndDate, excludeSessionId: id);

            if (hasConflict)
                return (false, "The selected trainer already has another session during this time.");

            mapper.Map(model, session);
            await dbContext.SaveChangesAsync();

            return (true, "Session updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteSessionAsync(int id)
        {
            var session = await dbContext.Sessions
                .FirstOrDefaultAsync(s => s.ID == id);

            if (session is null)
                return (false, "Session not found.");

            if (session.StartDate <= DateTime.Now)
                return (false, "Only upcoming sessions that haven't started yet can be deleted.");

            dbContext.Sessions.Remove(session);
            await dbContext.SaveChangesAsync();

            return (true, "Session deleted successfully.");
        }

        private async Task<bool> HasTrainerTimeConflictAsync(
            int trainerId, DateTime startDate, DateTime endDate, int? excludeSessionId)
        {
            return await dbContext.Sessions.AnyAsync(s =>
                s.TrainerId == trainerId &&
                (!excludeSessionId.HasValue || s.ID != excludeSessionId.Value) &&
                s.StartDate < endDate &&
                s.EndDate > startDate);
        }
    }
}
