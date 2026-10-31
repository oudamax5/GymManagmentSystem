
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Booking.BookingViewModels;
using GymManagmentSystem.PLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.PLL.Services.Sessions.ViewModel;

namespace GymManagmentSystem.PLL.Services.Booking.Interface;

public interface IBookingServices
{
    Task<IEnumerable<SessionsViewModel>> GetAllSessionAsync(CancellationToken ct = default!);
    Task<IEnumerable<MemberForSessionViewModels>> GetMemberForOnComingSessionByIdAsync(int SessionId, CancellationToken ct = default!);
    Task<IEnumerable<MemberForSessionViewModels>> GetMemberForUpComingSessionByIdAsync(int SessionId, CancellationToken ct = default!);
    Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(int SessionId, CancellationToken ct = default!);
    Task<Result> CreateNewBookingAsync(CreateBookingViewModels model, CancellationToken ct = default!);
    Task<Result> CancelBooking(int MemberId, int SessionId, CancellationToken ct = default!);
    Task<Result> MarkIsAttend(int Memberid, int SessionId, CancellationToken ct = default!);
}
