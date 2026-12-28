namespace GymManagement.ViewModels
{
    public class AnalyticsViewModel
    {
        // KPI cards
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int ActivePlans { get; set; }

        // Sessions by time
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotalSessions => UpcomingSessions + OngoingSessions + CompletedSessions;

        // Active members / all members as a percentage (for the ring)
        public int ActiveMembersPercentage => TotalMembers == 0 ? 0 : (int)Math.Round(ActiveMembers * 100.0 / TotalMembers);
    }
}