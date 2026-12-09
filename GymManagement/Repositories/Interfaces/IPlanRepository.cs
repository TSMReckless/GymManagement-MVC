using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

public interface IPlanRepository
{
    IEnumerable<Plan> GetAll();
    Plan? GetById(int id);
    int Update(Plan plan);

    // True if the plan has a membership that hasn't ended yet
    bool HasActiveMemberships(int planId);
}
