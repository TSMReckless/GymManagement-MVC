using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

public interface IMemberRepository
{
    IEnumerable<Member> GetAll();

    // Tracked entity (for Update / Delete)
    Member? GetById(int id);

    // Read-only, with memberships and their plans (for Details / Delete page)
    Member? GetByIdWithMemberships(int id);

    void Add(Member member);
    void Update(Member member);
    void Delete(Member member);
    int SaveChanges();

    // excludeId = the member being edited (so his own email doesn't count as "taken")
    bool IsEmailTaken(string email, int excludeId = 0);
    bool IsPhoneTaken(string phone, int excludeId = 0);

    bool HasActiveMembership(int memberId);
}
