

namespace GymManagmentSystem.PLL.Services.Booking.BookingViewModels;

public class MemberForSessionViewModels
{
    public int MemberId { get; set; }
    public int SessionId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string BookingDate { get; set; } = string.Empty;
    public bool IsAttended { get; set; }
}
