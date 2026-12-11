using Gym_Project.ViewModel.Member;

namespace Gym_Project.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync( int id ,CancellationToken ct = default);
    }
}