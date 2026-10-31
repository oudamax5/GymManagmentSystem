

using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repository.Interface;

public interface IUnitOfWork
{
    public ImemberRepository MemberRepository { get; }
    public ISessionsRepository sessionsRepository { get; }
    public IMemberShipRepository memberShip { get; }
    public IBookingRepository BookingRepository { get; }
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity , new();
    Task<int> SaveChangesAsync();
}
