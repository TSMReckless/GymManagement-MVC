using System.Linq.Expressions;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    // protected: the specific repositories need it for their own queries (Memberships, Sessions)
    protected readonly GymDbContext _dbContext;

    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Set<TEntity>() = the DbSet for whatever type TEntity is (Members, Plans, Trainers...)
    protected DbSet<TEntity> Table => _dbContext.Set<TEntity>();

    // virtual: a specific repository can override it to add ordering
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await Table.AsNoTracking().ToListAsync(ct);

    // [id] in brackets: FindAsync takes "params object[]", so FindAsync(id, ct)
    // would treat ct as a second key value and fail at runtime
    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        => await Table.FindAsync([id], ct);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Table.AnyAsync(predicate, ct);

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false,
        CancellationToken ct = default)
    {
        // IQueryable written out: Table is DbSet and AsNoTracking() is IQueryable,
        // so "var" with the ?: operator wouldn't know which type to pick
        IQueryable<TEntity> query = tracking ? Table : Table.AsNoTracking();
        return query.FirstOrDefaultAsync(predicate, ct);
    }

    public void Add(TEntity entity) => Table.Add(entity);

    public void Update(TEntity entity) => Table.Update(entity);

    public void Delete(TEntity entity) => Table.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _dbContext.SaveChangesAsync(ct);
}
