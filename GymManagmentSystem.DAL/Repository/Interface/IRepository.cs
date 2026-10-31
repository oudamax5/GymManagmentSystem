using GymManagmentSystem.DAL.Models;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repository.Interface;

public interface IRepository<TEntity> where TEntity : BaseEntity, new()
{
    public Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false);
    public Task<TEntity?> GetByIdAsync(int id);
    public Task AddAsync(TEntity entity);
    public Task DeleteAsync(TEntity entity);
    public Task UpdateAsync(TEntity entity);
    public Task<int> CountAsync(Expression<Func<TEntity, bool>>? Condition = null);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default!);

}
