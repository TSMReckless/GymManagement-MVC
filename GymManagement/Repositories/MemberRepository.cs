using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

// The CRUD methods are inherited from GenericRepository<Member>
public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    public MemberRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    // Members list is shown by name
    public override async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
    {
        return await Table
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ToListAsync(ct);
    }

    public Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default)
    {
        // Without Include, Memberships would be empty and PlanName always null
        return Table
            .AsNoTracking()
            .Include(m => m.Memberships)
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default)
        => AnyAsync(m => m.Email == email && m.Id != excludeId, ct);

    public Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default)
        => AnyAsync(m => m.Phone == phone && m.Id != excludeId, ct);

    public Task<bool> HasActiveMembershipAsync(int memberId, CancellationToken ct = default)
    {
        return _dbContext.Memberships
            .AnyAsync(ms => ms.MemberId == memberId && ms.EndDate > DateTime.Now, ct);
    }
}
