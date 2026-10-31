using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repository.Classes;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity, new()
{
    protected readonly GymDbContext _dbContext;
    private readonly DbSet<TEntity> _set;

    public Repository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<TEntity>();
    }
    public async Task AddAsync(TEntity entity)
    {
       await _set.AddAsync(entity);
    }

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default)
    {
        return _set.AsNoTracking().AnyAsync(expression, cancellationToken); 
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? Condition = null)
    {
        return Condition == null ? await _set.AsNoTracking().CountAsync() : await _set.AsNoTracking().CountAsync(Condition);
    }

    public Task DeleteAsync(TEntity entity)
    {
        _set.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false)
    {
        return tracking ? await _set.ToListAsync() : await _set.AsNoTracking().ToListAsync();

    }

    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _set.FindAsync(id);
    }

    public async Task UpdateAsync(TEntity entity)
    {
         _set.Update(entity);
       
    }
}
