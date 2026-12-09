using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

// What the app can do with plans. Controllers depend on this interface,
// not on EF Core or GymDbContext.
public interface IPlanRepository
{
    IEnumerable<Plan> GetAll();

    Plan? GetById(int id);

    // Saves the changes and returns the number of affected rows
    int Update(Plan plan);
}
