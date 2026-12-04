using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanCardViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToEditAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlanViewModel, CancellationToken ct = default);
        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);
    }
}