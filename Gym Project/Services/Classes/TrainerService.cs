using AutoMapper;
using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Trainer;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly IMapper mapper;
        private readonly GymDbContext dbContext;

        public TrainerService(ITrainerRepository trainerRepo, IMapper mapper, GymDbContext dbContext)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;

            return mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            bool exists = await trainerRepo.CheckEmailPhoneAsync(
                t => t.Email == createTrainer.Email || t.PhoneNumber == createTrainer.Phone, ct);

            if (exists) return false;

            var trainer = mapper.Map<Trainer>(createTrainer);
            return await trainerRepo.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;

            return mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(t => t.ID == id, ct);
            if (trainer is null) return false;

            bool exists = await trainerRepo.CheckEmailPhoneAsync(
                t => t.ID != id && (t.Email == updateTrainer.Email || t.PhoneNumber == updateTrainer.Phone), ct);

            if (exists) return false;

            mapper.Map(updateTrainer, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(t => t.ID == id, ct);
            if (trainer is null) return false;

            bool hasSessions = await dbContext.Sessions.AnyAsync(s => s.TrainerId == id, ct);
            if (hasSessions) return false;

            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }
    }
}