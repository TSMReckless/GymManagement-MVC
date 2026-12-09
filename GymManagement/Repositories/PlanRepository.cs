using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

// All the database code for plans lives here (and only here)
public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _context;

    // GymDbContext is injected by the DI container (registered in Program.cs)
    public PlanRepository(GymDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Plan> GetAll()
    {
        // IQueryable until ToList(): OrderBy runs in SQL, not in memory
        return _context.Plans
            .AsNoTracking()
            .OrderBy(p => p.Price)
            .ToList();
    }

    public Plan? GetById(int id)
    {
        return _context.Plans.Find(id);
    }

    public int Update(Plan plan)
    {
        _context.Plans.Update(plan);
        return _context.SaveChanges();
    }

    public bool HasActiveMemberships(int planId)
    {
        // Translated to SQL: SELECT CASE WHEN EXISTS (...)
        return _context.Memberships
            .Any(m => m.PlanId == planId && m.EndDate > DateTime.Now);
    }
}
