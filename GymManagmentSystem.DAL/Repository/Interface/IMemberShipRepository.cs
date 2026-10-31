

using GymManagmentSystem.DAL.Models;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repository.Interface;

public interface IMemberShipRepository : IRepository<MemberShip>
{
    Task<List<MemberShip>> GetAllMembershipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? expression, CancellationToken cancellationToken = default!);
}
