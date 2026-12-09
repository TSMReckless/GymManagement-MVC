using GymManagement.ViewModels.PlanViewModels;

namespace GymManagement.Services.Interfaces;

public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAllPlans();

    UpdatePlanViewModel? GetPlanToUpdate(int id);

    // null = not found, false = not allowed, true = saved
    bool? UpdatePlan(int id, UpdatePlanViewModel model);
    bool? ToggleStatus(int id);
}
