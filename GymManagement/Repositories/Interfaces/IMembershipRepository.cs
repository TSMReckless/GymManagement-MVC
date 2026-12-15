using System.Linq.Expressions;
using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

// The CRUD methods come from IGenericRepository<Membership>.
// Membership-specific queries (with Member and Plan included) go here.
public interface IMembershipRepository : IGenericRepository<Membership>
{
    // predicate = null → all memberships; otherwise only the ones that match
    Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(
        Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);

    // Latest EndDate of the member's memberships that haven't ended at "now";
    // null = no active or upcoming membership (a new one can start when the user chose)
    Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
}
