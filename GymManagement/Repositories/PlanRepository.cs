using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _context;

    public PlanRepository(GymDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Plan> GetAll()
    {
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
        return _context.Memberships
            .Any(m => m.PlanId == planId && m.EndDate > DateTime.Now);
    }
}
