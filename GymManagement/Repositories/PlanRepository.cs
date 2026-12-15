using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

// The CRUD methods are inherited from GenericRepository<Plan>
public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    // Plans list is shown cheapest first
    public override async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
    {
        return await Table
            .AsNoTracking()
            .OrderBy(p => p.Price)
            .ToListAsync(ct);
    }

    public Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken ct = default)
    {
        return _dbContext.Memberships
            .AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
    }

    // Filtered in the database (WHERE IsActive = 1), same order as the Plans page
    public async Task<IEnumerable<Plan>> GetActivePlansAsync(CancellationToken ct = default)
    {
        return await Table
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Price)
            .ToListAsync(ct);
    }
}
