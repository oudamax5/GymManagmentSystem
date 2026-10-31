
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.PLL.Services.Members.ViewModels;

public class MemberToUpdateViewModel
{
    public int id { get; set; } = default!;
    public string? Name { get; set; } 
    public string? Photo { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public int BuildingNumber { get; set; }
    public string City { get; set; } = default!;
    public string Street { get; set; } = default!;



}
