
using System.Threading.Tasks;

namespace GymManagmentSystem.PLL.Services.Members.ViewModels;

public class MemberDetailsViewModels
{
    public int Id { get; set; }
    public string? Photo { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Gender { get; set; } = default!;
    public string? DateOfBirth { get; set; } = default!;
    public String Address { get; set; } = default!;
    public String? MemberShipStartData { get; set; }
    public String? MemberShipEndData { get; set; } 
    public String? PlanName { get; set; }
}
