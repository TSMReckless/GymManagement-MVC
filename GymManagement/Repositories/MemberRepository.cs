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

    public Member? GetById(int id) => _context.Members.Find(id);

    public Member? GetByIdWithMemberships(int id)
    {
        // Without Include, Memberships would be empty and PlanName always null
        return _context.Members
            .AsNoTracking()
            .Include(m => m.Memberships)
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefault(m => m.Id == id);
    }

    public void Add(Member member) => _context.Members.Add(member);

    public void Update(Member member) => _context.Members.Update(member);

    public void Delete(Member member) => _context.Members.Remove(member);

    public int SaveChanges() => _context.SaveChanges();

    public bool IsEmailTaken(string email, int excludeId = 0)
    {
        return _context.Members.Any(m => m.Email == email && m.Id != excludeId);
    }

    public bool IsPhoneTaken(string phone, int excludeId = 0)
    {
        return _context.Members.Any(m => m.Phone == phone && m.Id != excludeId);
    }

    public bool HasActiveMembership(int memberId)
    {
        return _context.Memberships.Any(ms => ms.MemberId == memberId && ms.EndDate > DateTime.Now);
    }
}
