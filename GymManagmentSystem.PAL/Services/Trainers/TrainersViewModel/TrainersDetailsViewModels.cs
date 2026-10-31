using GymManagmentSystem.DAL.Models.Enum;

namespace GymManagmentSystem.PLL.Services.Trainers.TrainersViewModel;

public class TrainersDetailsViewModels
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public Specialty Specialty { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Address { get; set; } = default!;

}
