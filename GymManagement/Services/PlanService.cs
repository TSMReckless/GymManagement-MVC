using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.PlanViewModels;

namespace GymManagement.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;

    public PlanService(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    public IEnumerable<PlanViewModel> GetAllPlans()
    {
        return _planRepository.GetAll().Select(p => new PlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        });
    }

    public UpdatePlanViewModel? GetPlanToUpdate(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
        {
            return null;
        }

        return new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public bool? UpdatePlan(int id, UpdatePlanViewModel model)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
        {
            return null;
        }

        // Business rules: inactive plans and plans with active memberships are locked
        if (!plan.IsActive || _planRepository.HasActiveMemberships(id))
        {
            return false;
        }

        // Copy ONLY the allowed fields (Name is never changed)
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        return _planRepository.Update(plan) > 0;
    }

    public bool? ToggleStatus(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
        {
            return null;
        }

        // Activating is always allowed; deactivating isn't while members are still on the plan
        if (plan.IsActive && _planRepository.HasActiveMemberships(id))
        {
            return false;
        }

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;

        return _planRepository.Update(plan) > 0;
    }
}
