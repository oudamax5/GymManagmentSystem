

using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repository.Classes
{
    public class SessionsRepository : Repository<Session>, ISessionsRepository
    {
        public SessionsRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategory(Expression<Func<Session, bool>>? expression, CancellationToken ct = default!)
        {
            IQueryable<Session> Query = _dbContext.Sessions.AsNoTracking().Include(x => x.Trainer).Include(x => x.Category); 
            if(expression != null)
            {
                Query = Query.Where(expression);
            }
            return await Query.ToListAsync(ct);
            
        }

        public async Task<Dictionary<int, int>> GetBookedSlotsCountAsync(IEnumerable<int> sessionIds)
        {
            return await _dbContext.Bookings 
        .Where(b => sessionIds.Contains(b.SessionId))
        .GroupBy(b => b.SessionId)
        .Select(g => new { SessionId = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.SessionId, x => x.Count);
        }
        

        public async Task<int> GetCountBookedSlotsAsync(int SessionId)
        {
            return await _dbContext.MemberSessions.AsNoTracking().Where(x=> x.SessionId == SessionId).CountAsync();
        }

        public async Task<Session?> GetSessionsByIdWithTrainerAndCategory(int SessionId, CancellationToken ct = default)
        {
           return await _dbContext.Sessions.AsNoTracking()
                                           .Include(x => x.Trainer)
                                           .Include(x => x.Category)
                                           .FirstOrDefaultAsync(s=> s.id == SessionId);
        }
    }
}
