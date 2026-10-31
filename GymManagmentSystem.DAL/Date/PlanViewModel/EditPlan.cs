

namespace GymManagmentSystem.DAL.Date.PlanViewModel
{
    public class EditPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Decription { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
