using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext _context;

    public TrainerRepository(GymDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Trainer> GetAll()
    {
        return _context.Trainers
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToList();
    }

    public Trainer? GetById(int id) => _context.Trainers.Find(id);

    public void Add(Trainer trainer) => _context.Trainers.Add(trainer);

    public void Update(Trainer trainer) => _context.Trainers.Update(trainer);

    public void Delete(Trainer trainer) => _context.Trainers.Remove(trainer);

    public int SaveChanges() => _context.SaveChanges();

    public bool IsEmailTaken(string email, int excludeId = 0)
    {
        return _context.Trainers.Any(t => t.Email == email && t.Id != excludeId);
    }

    public bool IsPhoneTaken(string phone, int excludeId = 0)
    {
        return _context.Trainers.Any(t => t.Phone == phone && t.Id != excludeId);
    }

    // Past or upcoming: deleting the trainer would cascade-delete these sessions
    public bool HasSessions(int trainerId) => _context.Sessions.Any(s => s.TrainerId == trainerId);
}
