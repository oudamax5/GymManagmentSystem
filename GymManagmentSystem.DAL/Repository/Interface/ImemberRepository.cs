

using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repository.Interface
{
    public interface ImemberRepository
    {
        public IQueryable<Member> GetMemberWithRealtedData(int id);
    }
}
