namespace Gym_Project.ViewModel.Member
{
    public class MemberDetailsViewModel :MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        public string? PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
    }
}
