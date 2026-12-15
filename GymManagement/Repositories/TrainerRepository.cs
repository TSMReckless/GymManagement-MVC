using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

// The CRUD methods are inherited from GenericRepository<Trainer>
public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
{
    public TrainerRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    // Trainers list is shown by name
    public override async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
    {
        return await Table
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync(ct);
    }

    public Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default)
        => AnyAsync(t => t.Email == email && t.Id != excludeId, ct);

    public Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default)
        => AnyAsync(t => t.Phone == phone && t.Id != excludeId, ct);

    // Past or upcoming: deleting the trainer would cascade-delete these sessions
    public Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
        => _dbContext.Sessions.AnyAsync(s => s.TrainerId == trainerId, ct);
}
