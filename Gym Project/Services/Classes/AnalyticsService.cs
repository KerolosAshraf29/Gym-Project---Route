using Gym_Project.Contexts;
using Gym_Project.Services.Interfaces;
using GymManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly GymDbContext _context;

        public AnalyticsService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // CHECK: MemberId, EndDate, IsActive and StartDate must match the names in your entities
            return new AnalyticsViewModel
            {
                TotalMembers = await _context.Members.CountAsync(ct),

                // Distinct: a member with two running memberships is counted once
                ActiveMembers = await _context.Memberships
                    .Where(m => m.EndDate > now)
                    .Select(m => m.MemberId)
                    .Distinct()
                    .CountAsync(ct),

                TotalTrainers = await _context.Trainers.CountAsync(ct),
                ActivePlans = await _context.plans.CountAsync(p => p.IsActivity, ct),

                UpcomingSessions = await _context.Sessions.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await _context.Sessions.CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct),
                CompletedSessions = await _context.Sessions.CountAsync(s => s.EndDate < now, ct)
            };
        }
    }
}