using System.Linq.Expressions;
using GymManagement.Models;

namespace GymManagement.Repositories.Interfaces;

// The methods every entity needs. TEntity must be an entity (BaseEntity), so it has an Id
// and a table in the DbContext.
public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    // Read-only list (AsNoTracking)
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);

    // Tracked entity (for Update / Delete)
    Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

    // Expression (not Func) so EF translates it to SQL EXISTS
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    // tracking = false → read-only (display); true → tracked (edit / delete)
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false,
        CancellationToken ct = default);

    // These only mark the change; nothing is written until SaveChangesAsync,
    // so they don't talk to the database and stay synchronous
    void Add(TEntity entity);
    // Only for an entity that is NOT tracked (marks every column as changed).
    // A tracked entity (from GetByIdAsync) needs just SaveChangesAsync.
    void Update(TEntity entity);
    void Delete(TEntity entity);

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
