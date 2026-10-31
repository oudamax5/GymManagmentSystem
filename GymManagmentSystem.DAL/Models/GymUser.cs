

using GymManagmentSystem.DAL.Models.Enum;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Models
{
    public abstract class  GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public Address Address { get; set; } = default!;
    }
    [Owned]
    public class Address
    {
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public int BuildingNumber { get; set; }
    }
}
