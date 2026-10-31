using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repository.Classes
{
    public class MemberRepository : Repository<Member>, ImemberRepository
    {
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<Member> GetMemberWithRealtedData(int id)
        {
            return _dbContext.Members.Where(x=>x.id == id).Include(x => x.MemberShips).ThenInclude(x => x.Plan);
        }
    }
}
