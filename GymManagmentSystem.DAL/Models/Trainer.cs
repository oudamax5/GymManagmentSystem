using GymManagmentSystem.DAL.Models.Enum;
namespace GymManagmentSystem.DAL.Models;

public class Trainer : GymUser
{
    public Specialty Specialty { get; set; }
    public ICollection<Session> Sessions { get; set; } = default!;
}
