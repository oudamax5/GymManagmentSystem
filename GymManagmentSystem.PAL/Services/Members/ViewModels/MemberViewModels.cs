

using GymManagmentSystem.DAL.Models.Enum;

namespace GymManagmentSystem.PLL.Services.Members.ViewModels
{
    public class MemberViewModels
    {
        public int id { get; set; }
        public string? Photo { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;

        
    }
}
