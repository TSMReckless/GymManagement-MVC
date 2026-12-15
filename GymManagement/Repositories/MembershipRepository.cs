using System.Linq.Expressions;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

// The CRUD methods are inherited from GenericRepository<Membership>
public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    public MembershipRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(
        Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
    {
        // Built step by step; nothing goes to the database until ToListAsync.
        // Include is required: without it Member and Plan are null and the names map to nothing.
        IQueryable<Membership> query = Table.AsNoTracking()
            .Include(m => m.Member)
            .Include(m => m.Plan);

        if (predicate is not null)
            query = query.Where(predicate);   // Where returns a NEW query, so keep the result

        return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
    }

    public Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
    {
        // (DateTime?) is required: MaxAsync over no rows throws "Sequence contains no elements"
        // for a plain DateTime, but returns null for a nullable one (a member's first membership)
        return Table
            .Where(m => m.MemberId == memberId && m.EndDate > now)
            .MaxAsync(m => (DateTime?)m.EndDate, ct);
    }
}
