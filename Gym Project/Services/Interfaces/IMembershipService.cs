using Gym_Project.ViewModel.Memberships;
using GymManagement.ViewModels.Memberships;

namespace Gym_Project.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetCurrentMembershipsAsync();
        Task<IEnumerable<MemberSelectListViewModel>> GetAvailableMembersForDropdownAsync();
        Task<IEnumerable<PlanSelectListViewModel>> GetActivePlansForDropdownAsync();
        Task<(bool Success, string Message)> CreateMembershipAsync(CreateMemberShipViewModel model);
        Task<(bool Success, string Message)> CancelMembershipAsync(int id);
    }
}