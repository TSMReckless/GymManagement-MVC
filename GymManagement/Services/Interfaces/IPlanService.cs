using GymManagement.ViewModels.PlanViewModels;

namespace GymManagement.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

    Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

    // null = not found, false = not allowed, true = saved
    Task<bool?> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
    Task<bool?> ToggleStatusAsync(int id, CancellationToken ct = default);
}
