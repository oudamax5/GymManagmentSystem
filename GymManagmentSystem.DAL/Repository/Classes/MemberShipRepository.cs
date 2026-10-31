

using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repository.Classes;

public class MemberShipRepository : Repository<MemberShip>, IMemberShipRepository
{
    public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
    {

    }

    public Task<List<MemberShip>> GetAllMembershipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? expression, CancellationToken cancellationToken = default)
    {
        IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking().Include(x => x.Plan).Include(x => x.Member);
        if(expression != null)
        {
            query = query.Where(expression);
        }
        return query.ToListAsync(cancellationToken);
    }
}