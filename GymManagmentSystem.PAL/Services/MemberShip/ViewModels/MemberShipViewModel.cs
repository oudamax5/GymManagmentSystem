

namespace GymManagmentSystem.PLL.Services.MemberShip.ViewModels;

public class MemberShipViewModel
{
    public int MemberId { get; set; }
    public int PlanId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
