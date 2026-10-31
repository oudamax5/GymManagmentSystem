

using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;

namespace GymManagmentSystem.DAL.Repository.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _dbContext;
        public ImemberRepository MemberRepository { get; }
        public IBookingRepository BookingRepository { get; }

        public ISessionsRepository sessionsRepository { get; }

        public IMemberShipRepository memberShip {  get; }

        private readonly Dictionary<string, object> Repo = [];

        public UnitOfWork(GymDbContext dbContext, ImemberRepository memberRepository, ISessionsRepository sessionsRepository, IMemberShipRepository memberShip, IBookingRepository bookingRepository)
        {
            _dbContext = dbContext;
            this.MemberRepository = memberRepository;
            this.sessionsRepository = sessionsRepository;
            this.memberShip = memberShip;
            BookingRepository = bookingRepository;
        }

        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var type = typeof(TEntity).Name;
            if (!string.IsNullOrEmpty(type) && Repo.TryGetValue(type, out object value))
            {
                return (IRepository<TEntity>)Repo[type];
            }
            var Repos = new Repository<TEntity>(_dbContext);
            Repo[type] = Repos;
            return Repos;
        }

        public async Task<int> SaveChangesAsync()
        {
           return await _dbContext.SaveChangesAsync();
        }
    }
}
