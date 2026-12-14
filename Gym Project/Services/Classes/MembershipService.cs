using AutoMapper;
using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Memberships;
using GymManagement.ViewModels.Memberships;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMapper mapper;
        private readonly GymDbContext dbContext;

        public MembershipService(IMapper mapper, GymDbContext dbContext)
        {
            this.mapper = mapper;
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetCurrentMembershipsAsync()
        {
            var now = DateTime.Now;

            var memberships = await dbContext.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .Where(m => m.EndDate >= now)
                .OrderBy(m => m.StartDate)
                .ToListAsync();

            var list = mapper.Map<List<MembershipViewModel>>(memberships);

            foreach (var item in list)
            {
                item.Status = item.StartDate <= now ? "Active" : "Upcoming";
            }

            return list;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAvailableMembersForDropdownAsync()
        {
            var now = DateTime.Now;

            var busyMemberIds = await dbContext.Memberships
                .Where(m => m.EndDate >= now)
                .Select(m => m.MemberId)
                .Distinct()
                .ToListAsync();

            var availableMembers = await dbContext.Members
                .Where(m => !busyMemberIds.Contains(m.ID))
                .OrderBy(m => m.Name)
                .ToListAsync();

            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableMembers);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetActivePlansForDropdownAsync()
        {
            var activePlans = await dbContext.plans
                .Where(p => p.IsActivity)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(activePlans);
        }

        public async Task<(bool Success, string Message)> CreateMembershipAsync(CreateMemberShipViewModel model)
        {
            var startDate = (model.StartDate ?? DateTime.Today).Date;
            if (startDate < DateTime.Today)
                return (false, "Start date cannot be in the past.");

            var now = DateTime.Now;
            var hasCurrentMembership = await dbContext.Memberships
                .AnyAsync(m => m.MemberId == model.MemberId && m.EndDate >= now);

            if (hasCurrentMembership)
                return (false, "This member already has an active or upcoming membership.");

            var plan = await dbContext.plans.FirstOrDefaultAsync(p => p.ID == model.PlanId && p.IsActivity);
            if (plan is null)
                return (false, "Please choose a valid active plan.");

            var memberExists = await dbContext.Members.AnyAsync(m => m.ID == model.MemberId);
            if (!memberExists)
                return (false, "Please choose a valid member.");

            var entity = mapper.Map<Membership>(model);
            entity.StartDate = startDate;
            entity.EndDate = startDate.AddDays(plan.DurationDays);

            await dbContext.Memberships.AddAsync(entity);
            await dbContext.SaveChangesAsync();

            return (true, "Membership created successfully.");
        }

        public async Task<(bool Success, string Message)> CancelMembershipAsync(int id)
        {
            var membership = await dbContext.Memberships.FirstOrDefaultAsync(m => m.ID == id);
            if (membership is null)
                return (false, "Membership not found.");

            if (membership.EndDate < DateTime.Now)
                return (false, "Expired memberships cannot be cancelled.");

            dbContext.Memberships.Remove(membership);
            await dbContext.SaveChangesAsync();

            return (true, "Membership cancelled successfully.");
        }
    }
}