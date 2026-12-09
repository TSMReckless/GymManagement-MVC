using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

public interface IMemberRepository
{
    IEnumerable<Member> GetAll();

    // Includes the member's memberships and their plans
    Member? GetById(int id);
}
