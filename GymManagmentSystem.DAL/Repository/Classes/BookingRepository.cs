using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repository.Classes;

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Booking>> GetSessionByIdAsync(int SessionId, CancellationToken ct = default)
    
        => await _dbContext.Bookings.AsNoTracking().Include(m=> m.Member).Where(s=> s.SessionId == SessionId).ToListAsync(ct);
}
