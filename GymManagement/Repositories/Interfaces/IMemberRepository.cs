using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

// GetAll, GetById, Any, Add, Update, Delete, SaveChanges come from IGenericRepository<Member>
public interface IMemberRepository : IGenericRepository<Member>
{
    // Read-only, with memberships and their plans (for Details / Delete page)
    Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default);

    // excludeId = the member being edited (so his own email doesn't count as "taken")
    Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default);
    Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default);

    Task<bool> HasActiveMembershipAsync(int memberId, CancellationToken ct = default);
}
