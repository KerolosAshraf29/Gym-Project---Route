using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Plan;

namespace Gym_Project.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync();

            //Cast From Plan to PlanViewModel

            var PlanVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.ID,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActivity
            });

            return PlanVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            // 1) Get Plan from database
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActivity) return null;

            // check if plan have current membership
            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
            };

            return PlanVM;
        }


        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel PlanVM, CancellationToken ct = default)
        {
            var planDb = await planRepo.GetByIdAsync(id, ct);

            if (planDb is null || !planDb.IsActivity) return false;

            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            planDb.Price = PlanVM.Price;
            planDb.Description = PlanVM.Description;
            planDb.DurationDays = PlanVM.DurationDays;
            planDb.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);

            return result > 0;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            //Get plan from DB
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var HasMemberShips = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate >= DateTime.Now, ct);
            if (HasMemberShips) return false;

            //Soft delete
            plan.IsActivity = !plan.IsActivity;
            plan.UpdatedAt = DateTime.Now;

            //SaveChanges
           return await planRepo.UpdateAsync(ct) > 0;
        }
    }
}