

using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repository.Interface;

public interface IBookingRepository : IRepository<Booking>
{
    public Task<IEnumerable<Booking>> GetSessionByIdAsync(int SessionId, CancellationToken ct = default!);
}
