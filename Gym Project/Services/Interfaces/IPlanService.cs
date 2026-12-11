using Gym_Project.ViewModel.Plan;

namespace Gym_Project.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync( int id ,CancellationToken ct = default);
        Task<bool> UpdatePlanAsync( int id , EditPlanViewModel PlanVM , CancellationToken ct = default);
        Task<bool> ToggleActivationAsync( int id , CancellationToken ct = default);


    }
}
