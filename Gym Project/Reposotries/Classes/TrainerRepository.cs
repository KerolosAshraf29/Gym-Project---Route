using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FirstOrDefaultAsync(t => t.ID == id, ct);
        }

        public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            await dbContext.Trainers.AddAsync(entity, ct);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default)
        {
            dbContext.Trainers.Remove(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FirstOrDefaultAsync(exp, ct);
        }
    }
}