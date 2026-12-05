using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Reposotries.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
