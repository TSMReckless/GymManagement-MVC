using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

public interface ITrainerRepository
{
    IEnumerable<Trainer> GetAll();

    // Tracked entity (for Update / Delete)
    Trainer? GetById(int id);

    void Add(Trainer trainer);
    void Update(Trainer trainer);
    void Delete(Trainer trainer);
    int SaveChanges();

    // excludeId = the trainer being edited
    bool IsEmailTaken(string email, int excludeId = 0);
    bool IsPhoneTaken(string phone, int excludeId = 0);

    bool HasSessions(int trainerId);
}
