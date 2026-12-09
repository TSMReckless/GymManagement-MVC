using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _context;

    public MemberRepository(GymDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Member> GetAll()
    {
        return _context.Members
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ToList();
    }

    public Member? GetById(int id)
    {
        // Without Include, Memberships would be empty and PlanName always null
        return _context.Members
            .AsNoTracking()
            .Include(m => m.Memberships)
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefault(m => m.Id == id);
    }
}
