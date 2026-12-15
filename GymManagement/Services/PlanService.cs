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

    public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return plans.Select(p => new PlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        });
    }

    public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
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

    public async Task<bool?> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
        if (plan is null)
        {
            return null;
        }

        // Inactive plans, or plans with active memberships, can't be edited
        if (!plan.IsActive || await _planRepository.HasActiveMembershipsAsync(id, ct))
        {
            return false;
        }

        // Name stays the same
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        // plan is tracked (GetByIdAsync uses FindAsync), so SaveChanges writes only the changed columns
        return await _planRepository.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool?> ToggleStatusAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
        if (plan is null)
        {
            return null;
        }

        // Can't deactivate while members are still on the plan
        if (plan.IsActive && await _planRepository.HasActiveMembershipsAsync(id, ct))
        {
            return false;
        }

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;

        return await _planRepository.SaveChangesAsync(ct) > 0;
    }
}
