using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagmentSystem.DAL.Models
{
    public class Plan : BaseEntity
    {
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Decription { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip> MemberShips { get; set; } = default!;
    }
}
