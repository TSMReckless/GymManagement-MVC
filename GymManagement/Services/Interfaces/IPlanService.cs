using GymManagement.ViewModels.PlanViewModels;

namespace GymManagement.Services.Interfaces;

// Business logic for plans. Speaks ViewModels; the repository speaks entities.
public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAllPlans();

    // null → the plan doesn't exist
    UpdatePlanViewModel? GetPlanToUpdate(int id);

    // null → not found / false → not allowed (inactive or has active memberships) / true → saved
    bool? UpdatePlan(int id, UpdatePlanViewModel model);

    // null → not found / false → can't deactivate (active memberships) / true → switched
    bool? ToggleStatus(int id);
}
