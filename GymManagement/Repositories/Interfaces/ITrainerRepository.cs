using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

// GetAll, GetById, Any, Add, Update, Delete, SaveChanges come from IGenericRepository<Trainer>
public interface ITrainerRepository : IGenericRepository<Trainer>
{
    // excludeId = the trainer being edited
    Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default);
    Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default);

    Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
}
