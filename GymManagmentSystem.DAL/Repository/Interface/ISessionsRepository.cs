

using GymManagmentSystem.DAL.Models;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repository.Interface
{
    public interface ISessionsRepository : IRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategory(Expression<Func<Session, bool>>? expression, CancellationToken ct = default!);
        Task<Session?> GetSessionsByIdWithTrainerAndCategory(int SessionId, CancellationToken ct = default!);
        Task<int> GetCountBookedSlotsAsync(int SessionId);
        public  Task<Dictionary<int, int>> GetBookedSlotsCountAsync(IEnumerable<int> sessionIds);
    }
}
