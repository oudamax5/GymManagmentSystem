using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models;

public class Member : GymUser
{
    public string? Photo { get; set; }
    public HealthRecord HealthRecord { get; set; } = default!;
    public ICollection<MemberShip> MemberShips { get; set; } = default!;
    public ICollection<MemberSession> MemberSessions { get; set; } = default!;


}
