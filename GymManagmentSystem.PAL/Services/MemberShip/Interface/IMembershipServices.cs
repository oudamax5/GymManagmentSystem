

using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.MemberShip.ViewModels;

namespace GymManagmentSystem.PLL.Services.MemberShip.Interface;

public interface IMembershipServices
{
    Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken cancellationToken = default!);
    Task<IEnumerable<MemberSelectListViewModel>> memberSelectListViewModels(CancellationToken cancellationToken = default!);
    Task<IEnumerable<PlanSelestListViewModel>> planSelestListViewModels(CancellationToken cancellationToken = default!);
    Task<Result> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken cancellation = default!);
    Task<Result> DeleteActiveMemberShip(int memberid, CancellationToken cancellation = default!);
}
