

namespace GymManagmentSystem.PLL.Services.MemberShip.ViewModels;

public class MemberShipForMemberShipViewModel
{
    public string MemberName { get; set; }
    public string PlanName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Status { get; set; }
    public int? RemainingDays
    {
        get
        {
            return (EndDate - DateTime.Now)?.Days;
        }
    }
}
