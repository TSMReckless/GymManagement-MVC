using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

// GetAll, GetById, Update, SaveChanges come from IGenericRepository<Plan>
public interface IPlanRepository : IGenericRepository<Plan>
{
    // True if the plan has a membership that hasn't ended yet
    Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken ct = default);

    // Plans that can still be sold (IsActive), for the New membership dropdown
    Task<IEnumerable<Plan>> GetActivePlansAsync(CancellationToken ct = default);
}
